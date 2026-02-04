using System.Globalization;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using PayHub.Reconciler.Application.Dtos;
using PayHub.Reconciler.Application.Interfaces;
using PayHub.Reconciler.Application.Services;
using PayHub.Reconciler.Domain.Common;
using PayHub.Reconciler.Infrastructure.Configuration;

namespace PayHub.Reconciler.Infrastructure.Services;

/// <summary>
/// Service for processing files from different providers
/// </summary>
public class FileProcessorService : IFileProcessorService
{
    private readonly IFileProcessingRepository _fileProcessingRepository;
    private readonly IReconciliationRepository _reconciliationRepository;
    private readonly ILogger<FileProcessorService> _logger;
    private readonly FileWatcherOptions _options;
    private readonly NibssFileParser _nibssParser;
    private readonly ETranzactFileParser _etranzactParser;
    private readonly IMessageProducer<string, NibssTransactionDto> _nibssKafkaProducer;
    private readonly IMessageProducer<string, ETranzactTransactionDto> _etranzactKafkaProducer;
    private readonly PerSessionReconciliationService _reconciliationService;
    private const string NibssKafkaTopic = "nibss-transactions";
    private const string ETranzactKafkaTopic = "etranzact-transactions";

    public FileProcessorService(
        IFileProcessingRepository fileProcessingRepository,
        IReconciliationRepository reconciliationRepository,
        ILogger<FileProcessorService> logger,
        IOptions<FileWatcherOptions> options,
        NibssFileParser nibssParser,
        ETranzactFileParser etranzactParser,
        IMessageProducer<string, NibssTransactionDto> nibssKafkaProducer,
        IMessageProducer<string, ETranzactTransactionDto> etranzactKafkaProducer,
        PerSessionReconciliationService reconciliationService)
    {
        _fileProcessingRepository = fileProcessingRepository;
        _reconciliationRepository = reconciliationRepository;
        _logger = logger;
        _options = options.Value;
        _nibssParser = nibssParser;
        _etranzactParser = etranzactParser;
        _nibssKafkaProducer = nibssKafkaProducer;
        _etranzactKafkaProducer = etranzactKafkaProducer;
        _reconciliationService = reconciliationService;
    }

    public async Task<Result<FileProcessingRecord>> ProcessFileAsync(
        string filePath,
        string providerName,
        CancellationToken cancellationToken = default)
    {
        var fileName = Path.GetFileName(filePath);
        var fileInfo = new FileInfo(filePath);

        try
        {
            _logger.LogInformation("Starting to process file: {FileName} from provider: {Provider}", fileName, providerName);

            // Calculate file hash for idempotency
            var fileHash = await FileHashHelper.CalculateFileHashAsync(filePath, cancellationToken);

            // Check if file already processed by hash (content-based deduplication)
            var existingRecordByHash = await _fileProcessingRepository.GetByFileHashAsync(fileHash, cancellationToken);
            if (existingRecordByHash != null && existingRecordByHash.Status == FileProcessingStatus.Completed)
            {
                _logger.LogWarning(
                    "File {FileName} has already been processed (identical content). Hash: {FileHash}, Original: {OriginalFileName}",
                    fileName,
                    fileHash,
                    existingRecordByHash.FileName);
                return Result<FileProcessingRecord>.Failure($"File {fileName} has already been processed (duplicate content detected)");
            }

            // Check if file already processed by filename (fallback check)
            var existingRecord = await _fileProcessingRepository.GetByFileNameAsync(fileName, cancellationToken);
            if (existingRecord != null && existingRecord.Status == FileProcessingStatus.Completed)
            {
                _logger.LogWarning("File {FileName} has already been processed", fileName);
                return Result<FileProcessingRecord>.Failure($"File {fileName} has already been processed");
            }

            // Create or update processing record
            var processingRecord = existingRecord ?? new FileProcessingRecord(
                fileName,
                filePath,
                providerName,
                fileInfo.Length,
                fileHash,
                "FileWatcherService");

            if (existingRecord == null)
            {
                processingRecord = await _fileProcessingRepository.CreateAsync(processingRecord, cancellationToken);
            }

            processingRecord.StartProcessing();
            await _fileProcessingRepository.UpdateAsync(processingRecord, cancellationToken);

            int recordsProcessed = 0;

            // Special handling for NIBSS files
            if (providerName.Equals("NIBSS", StringComparison.OrdinalIgnoreCase))
            {
                recordsProcessed = await ProcessNibssFileAsync(filePath, processingRecord.Id, cancellationToken);
            }
            // Special handling for eTranzact files
            else if (providerName.Equals("eTranzact", StringComparison.OrdinalIgnoreCase))
            {
                recordsProcessed = await ProcessETranzactFileAsync(filePath, processingRecord.Id, cancellationToken);
            }
            else
            {
                // Process file based on extension for other providers
                var extension = Path.GetExtension(filePath).ToLowerInvariant();
                var records = extension switch
                {
                    ".csv" => await ProcessCsvFileAsync(filePath, providerName, processingRecord.Id, cancellationToken),
                    ".txt" => await ProcessTextFileAsync(filePath, providerName, processingRecord.Id, cancellationToken),
                    ".json" => await ProcessJsonFileAsync(filePath, providerName, processingRecord.Id, cancellationToken),
                    ".xml" => await ProcessXmlFileAsync(filePath, providerName, processingRecord.Id, cancellationToken),
                    _ => throw new NotSupportedException($"File type {extension} is not supported")
                };

                // Save records to database
                if (records.Any())
                {
                    await _reconciliationRepository.CreateBulkAsync(records, cancellationToken);
                }

                recordsProcessed = records.Count;
            }

            // Move file to processed directory
            var processedFilePath = MoveFileToProcessed(filePath);

            // Update processing record
            processingRecord.CompleteProcessing(recordsProcessed, 0, processedFilePath);
            await _fileProcessingRepository.UpdateAsync(processingRecord, cancellationToken);

            _logger.LogInformation(
                "Successfully processed file: {FileName}. Records processed: {Count}",
                fileName,
                recordsProcessed);

            return Result<FileProcessingRecord>.Success(processingRecord);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error processing file: {FileName}", fileName);

            var existingRecord = await _fileProcessingRepository.GetByFileNameAsync(fileName, cancellationToken);
            if (existingRecord != null)
            {
                existingRecord.MarkAsFailed(ex.Message);
                await _fileProcessingRepository.UpdateAsync(existingRecord, cancellationToken);
            }

            // Move file to failed directory
            MoveFileToFailed(filePath);

            return Result<FileProcessingRecord>.Failure($"Failed to process file: {ex.Message}");
        }
    }

    public string? DetectProvider(string fileName)
    {
        // Detect provider from file name pattern
        // Examples: ProviderA_20231215.csv, providerb-transactions.txt

        fileName = fileName.ToLowerInvariant();

        foreach (var provider in _options.SupportedProviders)
        {
            if (fileName.Contains(provider.ToLowerInvariant()))
            {
                return provider;
            }
        }

        // Try to extract from prefix (e.g., "ProviderA_...")
        var parts = fileName.Split('_', '-');
        if (parts.Length > 0)
        {
            var potentialProvider = parts[0];
            if (_options.SupportedProviders.Any(p => p.Equals(potentialProvider, StringComparison.OrdinalIgnoreCase)))
            {
                return _options.SupportedProviders.First(p => p.Equals(potentialProvider, StringComparison.OrdinalIgnoreCase));
            }
        }

        _logger.LogWarning("Could not detect provider from file name: {FileName}", fileName);
        return null;
    }

    public async Task<Result<bool>> ValidateFileAsync(
        string filePath,
        int maxSizeMB,
        CancellationToken cancellationToken = default)
    {
        try
        {
            if (!File.Exists(filePath))
            {
                return Result<bool>.Failure("File does not exist");
            }

            var fileInfo = new FileInfo(filePath);
            var maxSizeBytes = maxSizeMB * 1024L * 1024L;

            if (fileInfo.Length > maxSizeBytes)
            {
                return Result<bool>.Failure($"File size ({fileInfo.Length / 1024.0 / 1024.0:F2} MB) exceeds maximum allowed size ({maxSizeMB} MB)");
            }

            // Check if file is locked
            try
            {
                using var stream = File.Open(filePath, FileMode.Open, FileAccess.Read, FileShare.None);
            }
            catch (IOException)
            {
                return Result<bool>.Failure("File is currently locked or in use");
            }

            return Result<bool>.Success(true);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error validating file: {FilePath}", filePath);
            return Result<bool>.Failure($"Error validating file: {ex.Message}");
        }
    }

    private async Task<List<ReconciliationRecord>> ProcessCsvFileAsync(
        string filePath,
        string providerName,
        Guid fileProcessingRecordId,
        CancellationToken cancellationToken)
    {
        var records = new List<ReconciliationRecord>();
        var lines = await File.ReadAllLinesAsync(filePath, cancellationToken);

        // Skip header row
        for (int i = 1; i < lines.Length; i++)
        {
            if (string.IsNullOrWhiteSpace(lines[i]))
            {
                continue;
            }

            try
            {
                var columns = lines[i].Split(',');

                // Expected format: TransactionId,Amount,Currency,TransactionDate,CustomerReference,Description
                if (columns.Length >= 4)
                {
                    var record = new ReconciliationRecord(
                        fileProcessingRecordId,
                        transactionId: columns[0].Trim(),
                        providerName: providerName,
                        amount: decimal.Parse(columns[1].Trim(), CultureInfo.InvariantCulture),
                        currency: columns[2].Trim(),
                        transactionDate: DateTimeOffset.Parse(columns[3].Trim(), CultureInfo.InvariantCulture),
                        createdBy: "FileWatcherService"
                    );

                    if (columns.Length > 4)
                    {
                        record.UpdateCustomerReference(columns[4].Trim());
                    }

                    if (columns.Length > 5)
                    {
                        record.UpdateDescription(columns[5].Trim());
                    }

                    records.Add(record);
                }
            }
            catch (Exception ex)
            {
                _logger.LogWarning(ex, "Failed to parse line {LineNumber} in file {FilePath}", i + 1, filePath);
            }
        }

        return records;
    }

    private async Task<List<ReconciliationRecord>> ProcessTextFileAsync(
        string filePath,
        string providerName,
        Guid fileProcessingRecordId,
        CancellationToken cancellationToken)
    {
        // Similar to CSV but with tab or pipe delimiter
        var records = new List<ReconciliationRecord>();
        var lines = await File.ReadAllLinesAsync(filePath, cancellationToken);

        for (int i = 1; i < lines.Length; i++)
        {
            if (string.IsNullOrWhiteSpace(lines[i]))
            {
                continue;
            }

            try
            {
                var columns = lines[i].Split('\t', '|');

                if (columns.Length >= 4)
                {
                    var record = new ReconciliationRecord(
                        fileProcessingRecordId,
                        transactionId: columns[0].Trim(),
                        providerName: providerName,
                        amount: decimal.Parse(columns[1].Trim(), CultureInfo.InvariantCulture),
                        currency: columns[2].Trim(),
                        transactionDate: DateTimeOffset.Parse(columns[3].Trim(), CultureInfo.InvariantCulture),
                        createdBy: "FileWatcherService"
                    );

                    records.Add(record);
                }
            }
            catch (Exception ex)
            {
                _logger.LogWarning(ex, "Failed to parse line {LineNumber} in file {FilePath}", i + 1, filePath);
            }
        }

        return records;
    }

    private Task<List<ReconciliationRecord>> ProcessJsonFileAsync(
        string filePath,
        string providerName,
        Guid fileProcessingRecordId,
        CancellationToken cancellationToken)
    {
        // TODO: Implement JSON processing based on provider-specific schema
        _logger.LogInformation("JSON file processing not yet implemented for {FilePath}", filePath);
        return Task.FromResult(new List<ReconciliationRecord>());
    }

    private Task<List<ReconciliationRecord>> ProcessXmlFileAsync(
        string filePath,
        string providerName,
        Guid fileProcessingRecordId,
        CancellationToken cancellationToken)
    {
        // TODO: Implement XML processing based on provider-specific schema
        _logger.LogInformation("XML file processing not yet implemented for {FilePath}", filePath);
        return Task.FromResult(new List<ReconciliationRecord>());
    }

    /// <summary>
    /// Processes NIBSS-specific file format and sends transactions to Kafka
    /// </summary>
    private async Task<int> ProcessNibssFileAsync(
        string filePath,
        Guid fileProcessingRecordId,
        CancellationToken cancellationToken)
    {
        try
        {
            _logger.LogInformation("Processing NIBSS file: {FilePath}", filePath);

            // Parse NIBSS file to get transaction DTOs
            var transactions = await _nibssParser.ParseAsync(filePath, cancellationToken);

            if (transactions.Count == 0)
            {
                _logger.LogWarning("No transactions found in NIBSS file: {FilePath}", filePath);
                return 0;
            }

            _logger.LogInformation("Found {Count} transactions in NIBSS file, sending to Kafka topic: {Topic}",
                transactions.Count, NibssKafkaTopic);

            // Send transactions to Kafka in batches
            var batchMessages = transactions.Select(t => (
                Key: t.SessionId,
                Value: t
            )).ToList();

            var successCount = await _nibssKafkaProducer.ProduceBatchAsync(
                NibssKafkaTopic,
                batchMessages,
                cancellationToken);

            _logger.LogInformation(
                "Successfully sent {SuccessCount}/{TotalCount} NIBSS transactions to Kafka topic: {Topic}",
                successCount,
                transactions.Count,
                NibssKafkaTopic);

            // Trigger per-session reconciliation for NIBSS settlement file
            try
            {
                _logger.LogInformation("Triggering per-session reconciliation for NIBSS file: {FilePath}", filePath);
                var session = await _reconciliationService.ReconcileNibssSessionAsync(filePath, null, cancellationToken);

                _logger.LogInformation(
                    "NIBSS Reconciliation completed - Session: {SessionId}, Matched: {Matched}, Mismatched: {Mismatched}, Reversals: {Reversals}",
                    session.SessionId,
                    session.TotalTransactionsMatched,
                    session.TotalTransactionsMismatched,
                    session.TotalAutoReversals);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error during NIBSS reconciliation for file: {FilePath}. Transaction processing succeeded but reconciliation failed.", filePath);
                // Don't throw - file processing succeeded even if reconciliation failed
            }

            return successCount;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error processing NIBSS file: {FilePath}", filePath);
            throw;
        }
    }

    /// <summary>
    /// Processes eTranzact-specific file format and sends transactions to Kafka
    /// </summary>
    private async Task<int> ProcessETranzactFileAsync(
        string filePath,
        Guid fileProcessingRecordId,
        CancellationToken cancellationToken)
    {
        try
        {
            _logger.LogInformation("Processing eTranzact file: {FilePath}", filePath);

            // Parse eTranzact file to get transaction DTOs
            var transactions = await _etranzactParser.ParseAsync(filePath, cancellationToken);

            if (transactions.Count == 0)
            {
                _logger.LogWarning("No transactions found in eTranzact file: {FilePath}", filePath);
                return 0;
            }

            _logger.LogInformation("Found {Count} transactions in eTranzact file, sending to Kafka topic: {Topic}",
                transactions.Count, ETranzactKafkaTopic);

            // Send transactions to Kafka in batches
            var batchMessages = transactions.Select(t => (
                Key: t.EtranzactReference,
                Value: t
            )).ToList();

            var successCount = await _etranzactKafkaProducer.ProduceBatchAsync(
                ETranzactKafkaTopic,
                batchMessages,
                cancellationToken);

            _logger.LogInformation(
                "Successfully sent {SuccessCount}/{TotalCount} eTranzact transactions to Kafka topic: {Topic}",
                successCount,
                transactions.Count,
                ETranzactKafkaTopic);

            // Trigger per-session reconciliation for eTranzact settlement file
            try
            {
                _logger.LogInformation("Triggering per-session reconciliation for eTranzact file: {FilePath}", filePath);
                var session = await _reconciliationService.ReconcileETranzactSessionAsync(filePath, null, cancellationToken);

                _logger.LogInformation(
                    "eTranzact Reconciliation completed - Session: {SessionId}, Matched: {Matched}, Mismatched: {Mismatched}, Reversals: {Reversals}",
                    session.SessionId,
                    session.TotalTransactionsMatched,
                    session.TotalTransactionsMismatched,
                    session.TotalAutoReversals);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error during eTranzact reconciliation for file: {FilePath}. Transaction processing succeeded but reconciliation failed.", filePath);
                // Don't throw - file processing succeeded even if reconciliation failed
            }

            return successCount;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error processing eTranzact file: {FilePath}", filePath);
            throw;
        }
    }

    private string MoveFileToProcessed(string filePath)
    {
        try
        {
            var fileName = Path.GetFileName(filePath);
            var processedDir = _options.ProcessedDirectory;

            if (!Directory.Exists(processedDir))
            {
                Directory.CreateDirectory(processedDir);
            }

            var timestamp = DateTime.Now.ToString("yyyyMMdd_HHmmss");
            var newFileName = $"{Path.GetFileNameWithoutExtension(fileName)}_{timestamp}{Path.GetExtension(fileName)}";
            var destinationPath = Path.Combine(processedDir, newFileName);

            File.Move(filePath, destinationPath);

            _logger.LogInformation("Moved file {FileName} to processed directory", fileName);

            return destinationPath;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to move file {FilePath} to processed directory", filePath);
            throw;
        }
    }

    private string MoveFileToFailed(string filePath)
    {
        try
        {
            var fileName = Path.GetFileName(filePath);
            var failedDir = _options.FailedDirectory;

            if (!Directory.Exists(failedDir))
            {
                Directory.CreateDirectory(failedDir);
            }

            var timestamp = DateTime.Now.ToString("yyyyMMdd_HHmmss");
            var newFileName = $"{Path.GetFileNameWithoutExtension(fileName)}_{timestamp}{Path.GetExtension(fileName)}";
            var destinationPath = Path.Combine(failedDir, newFileName);

            if (File.Exists(filePath))
            {
                File.Move(filePath, destinationPath);
                _logger.LogInformation("Moved file {FileName} to failed directory", fileName);
            }

            return destinationPath;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to move file {FilePath} to failed directory", filePath);
            return filePath;
        }
    }
}

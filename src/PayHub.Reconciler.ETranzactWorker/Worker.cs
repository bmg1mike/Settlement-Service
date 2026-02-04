using Microsoft.Extensions.Options;
using PayHub.Reconciler.Application.Interfaces;
using PayHub.Reconciler.Infrastructure.Configuration;

namespace PayHub.Reconciler.ETranzactWorker;

/// <summary>
/// eTranzact Reconciliation Worker Service
/// Monitors eTranzact settlement files and triggers per-session reconciliation
/// </summary>
public class Worker : BackgroundService
{
    private readonly ILogger<Worker> _logger;
    private readonly IFileProcessorService _fileProcessorService;
    private readonly IServiceProvider _serviceProvider;
    private const string ProviderName = "eTranzact";
    private const int DefaultCheckIntervalSeconds = 180; // 3 minutes (can be configured per provider)

    public Worker(
        ILogger<Worker> logger,
        IFileProcessorService fileProcessorService,
        IServiceProvider serviceProvider)
    {
        _logger = logger;
        _fileProcessorService = fileProcessorService;
        _serviceProvider = serviceProvider;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        _logger.LogInformation("{Provider} Reconciliation Worker starting at: {Time}", ProviderName, DateTimeOffset.UtcNow);

        var monitorDirectory = Path.Combine(Directory.GetCurrentDirectory(), "settlement", "etranzact");
        var processingDirectory = Path.Combine(monitorDirectory, "processing");
        var processedDirectory = Path.Combine(monitorDirectory, "processed");
        var failedDirectory = Path.Combine(monitorDirectory, "failed");

        // Create directories if they don't exist
        Directory.CreateDirectory(monitorDirectory);
        Directory.CreateDirectory(processingDirectory);
        Directory.CreateDirectory(processedDirectory);
        Directory.CreateDirectory(failedDirectory);

        _logger.LogInformation(
            "{Provider} Worker monitoring directory: {Directory} every {Interval} seconds",
            ProviderName,
            monitorDirectory,
            DefaultCheckIntervalSeconds);

        while (!stoppingToken.IsCancellationRequested)
        {
            try
            {
                await ProcessETranzactFilesAsync(monitorDirectory, processingDirectory, processedDirectory, failedDirectory, stoppingToken);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "{Provider} Worker error in processing cycle", ProviderName);
            }

            await Task.Delay(TimeSpan.FromSeconds(DefaultCheckIntervalSeconds), stoppingToken);
        }

        _logger.LogInformation("{Provider} Reconciliation Worker stopping at: {Time}", ProviderName, DateTimeOffset.UtcNow);
    }

    private async Task ProcessETranzactFilesAsync(
        string monitorDirectory,
        string processingDirectory,
        string processedDirectory,
        string failedDirectory,
        CancellationToken cancellationToken)
    {
        _logger.LogDebug("Checking for new eTranzact settlement files in: {Directory}", monitorDirectory);

        var files = Directory.GetFiles(monitorDirectory, "232_INCOMING_TRANSFERS_DETAILS_*.csv")
            .Where(f => !f.Contains("processed") && !f.Contains("failed") && !f.Contains("processing"))
            .OrderBy(f => File.GetCreationTime(f))
            .ToList();

        if (!files.Any())
        {
            _logger.LogDebug("No new eTranzact files found");
            return;
        }

        _logger.LogInformation("Found {Count} eTranzact file(s) to process", files.Count);

        foreach (var filePath in files)
        {
            var fileName = Path.GetFileName(filePath);
            string? processingPath = null;

            try
            {
                // IDEMPOTENCY: Move file to processing directory first (file locking)
                processingPath = Path.Combine(processingDirectory, fileName);

                // This move acts as a lock - only one worker can successfully move the file
                File.Move(filePath, processingPath);

                _logger.LogInformation("Locked eTranzact file for processing: {FileName}", fileName);

                // Process the file from processing directory
                await _fileProcessorService.ProcessFileAsync(processingPath, ProviderName, cancellationToken);

                // Move to processed directory
                var processedPath = Path.Combine(processedDirectory, $"{DateTime.UtcNow:yyyyMMddHHmmss}_{fileName}");
                File.Move(processingPath, processedPath);

                _logger.LogInformation("Successfully processed and moved eTranzact file: {FileName} -> {ProcessedPath}", fileName, processedPath);
            }
            catch (IOException ioEx) when (ioEx.Message.Contains("already exists") || ioEx.Message.Contains("being used"))
            {
                // Another worker already locked this file - skip it
                _logger.LogDebug("eTranzact file already being processed by another worker: {FileName}", fileName);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to process eTranzact file: {FileName}", fileName);

                try
                {
                    // Move from processing to failed directory
                    var sourceFile = processingPath ?? filePath;
                    if (File.Exists(sourceFile))
                    {
                        var failedPath = Path.Combine(failedDirectory, $"{DateTime.UtcNow:yyyyMMddHHmmss}_{fileName}");
                        File.Move(sourceFile, failedPath);
                        _logger.LogWarning("Moved failed eTranzact file to: {FailedPath}", failedPath);
                    }
                }
                catch (Exception moveEx)
                {
                    _logger.LogError(moveEx, "Failed to move eTranzact file to failed directory: {FileName}", fileName);
                }
            }
        }
    }
}

using Microsoft.Extensions.Options;
using PayHub.Reconciler.Application.Interfaces;
using PayHub.Reconciler.Infrastructure.Configuration;

namespace PayHub.Reconciler.MainWorker;

/// <summary>
/// File Watcher Worker Service - Monitors directory for new files from providers
/// </summary>
public class Worker : BackgroundService
{
    private readonly ILogger<Worker> _logger;
    private readonly IFileProcessorService _fileProcessorService;
    private readonly FileWatcherOptions _options;
    private readonly IServiceProvider _serviceProvider;

    public Worker(
        ILogger<Worker> logger,
        IFileProcessorService fileProcessorService,
        IOptions<FileWatcherOptions> options,
        IServiceProvider serviceProvider)
    {
        _logger = logger;
        _fileProcessorService = fileProcessorService;
        _options = options.Value;
        _serviceProvider = serviceProvider;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        _logger.LogInformation("File Watcher Worker starting at: {Time}", DateTimeOffset.UtcNow);

        if (!_options.Enabled)
        {
            _logger.LogWarning("File Watcher is disabled in configuration");
            return;
        }

        // Create monitor directory if it doesn't exist
        if (!Directory.Exists(_options.MonitorDirectory))
        {
            _logger.LogInformation("Creating monitor directory: {Directory}", _options.MonitorDirectory);
            Directory.CreateDirectory(_options.MonitorDirectory);
        }

        // Create provider subdirectories
        foreach (var provider in _options.ProviderDirectories)
        {
            var providerPath = Path.Combine(_options.MonitorDirectory, provider);
            if (!Directory.Exists(providerPath))
            {
                _logger.LogInformation("Creating provider directory: {Provider}", providerPath);
                Directory.CreateDirectory(providerPath);
            }
        }

        // Create processed and failed directories
        Directory.CreateDirectory(_options.ProcessedDirectory);
        Directory.CreateDirectory(_options.FailedDirectory);

        _logger.LogInformation(
            "File Watcher monitoring directory: {Directory} every {Interval} seconds",
            _options.MonitorDirectory,
            _options.CheckIntervalSeconds);

        while (!stoppingToken.IsCancellationRequested)
        {
            try
            {
                await ProcessNewFilesAsync(stoppingToken);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error in file watcher processing cycle");
            }

            // Wait for the configured interval (2 minutes by default)
            await Task.Delay(TimeSpan.FromSeconds(_options.CheckIntervalSeconds), stoppingToken);
        }

        _logger.LogInformation("File Watcher Worker stopping at: {Time}", DateTimeOffset.UtcNow);
    }

    private async Task ProcessNewFilesAsync(CancellationToken cancellationToken)
    {
        _logger.LogInformation("Checking for new files in provider directories");

        var files = new List<string>();

        // Scan each provider directory for files
        foreach (var provider in _options.ProviderDirectories)
        {
            var providerPath = Path.Combine(_options.MonitorDirectory, provider);

            if (!Directory.Exists(providerPath))
            {
                _logger.LogWarning("Provider directory does not exist: {Provider}", providerPath);
                continue;
            }

            // Collect files matching configured patterns from this provider directory
            foreach (var pattern in _options.FilePatterns)
            {
                var matchingFiles = Directory.GetFiles(providerPath, pattern, SearchOption.TopDirectoryOnly);
                if (matchingFiles.Length > 0)
                {
                    _logger.LogInformation(
                        "Found {Count} {Pattern} file(s) in {Provider} directory",
                        matchingFiles.Length,
                        pattern,
                        provider);
                }
                files.AddRange(matchingFiles);
            }
        }

        if (files.Count == 0)
        {
            _logger.LogInformation("No new files found in any provider directory");
            return;
        }

        _logger.LogInformation(
            "Found {Count} total file(s) to process (max {MaxParallel} in parallel)",
            files.Count,
            _options.MaxParallelFiles);

        // Process files in parallel with configurable concurrency
        var parallelOptions = new ParallelOptions
        {
            MaxDegreeOfParallelism = _options.MaxParallelFiles,
            CancellationToken = cancellationToken
        };

        await Parallel.ForEachAsync(files, parallelOptions, async (filePath, ct) =>
        {
            await ProcessFileAsync(filePath, ct);
        });

        _logger.LogInformation("Completed processing {Count} file(s)", files.Count);
    }

    private async Task ProcessFileAsync(string filePath, CancellationToken cancellationToken)
    {
        var fileName = Path.GetFileName(filePath);

        try
        {
            _logger.LogInformation("Processing file: {FileName}", fileName);

            // Validate file
            var validationResult = await _fileProcessorService.ValidateFileAsync(
                filePath,
                _options.MaxFileSizeMB,
                cancellationToken);

            if (validationResult.IsFailure)
            {
                _logger.LogWarning("File validation failed for {FileName}: {Error}", fileName, validationResult.Error);

                // Move invalid file to failed directory
                var failedPath = Path.Combine(_options.FailedDirectory, fileName);
                if (File.Exists(filePath))
                {
                    File.Move(filePath, failedPath, overwrite: true);
                }
                return;
            }

            // Detect provider from directory name (more reliable than filename)
            var providerName = DetectProviderFromPath(filePath);

            if (string.IsNullOrEmpty(providerName))
            {
                // Fallback to filename detection
                providerName = _fileProcessorService.DetectProvider(fileName);

                if (string.IsNullOrEmpty(providerName))
                {
                    _logger.LogWarning("Could not detect provider for file: {FileName}. Using 'Unknown' as provider", fileName);
                    providerName = "Unknown";
                }
            }

            _logger.LogInformation("Detected provider: {Provider} for file: {FileName}", providerName, fileName);

            // Process the file
            var result = await _fileProcessorService.ProcessFileAsync(filePath, providerName, cancellationToken);

            if (result.IsSuccess)
            {
                _logger.LogInformation(
                    "Successfully processed file: {FileName}. Records: {RecordsProcessed}",
                    fileName,
                    result.Value?.RecordsProcessed ?? 0);
            }
            else
            {
                _logger.LogError("Failed to process file: {FileName}. Error: {Error}", fileName, result.Error);
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Unhandled error processing file: {FileName}", fileName);

            // Move file to failed directory
            try
            {
                var failedPath = Path.Combine(
                    _options.FailedDirectory,
                    $"{Path.GetFileNameWithoutExtension(fileName)}_{DateTime.Now:yyyyMMdd_HHmmss}{Path.GetExtension(fileName)}");

                if (File.Exists(filePath))
                {
                    File.Move(filePath, failedPath, overwrite: true);
                }
            }
            catch (Exception moveEx)
            {
                _logger.LogError(moveEx, "Failed to move error file to failed directory: {FileName}", fileName);
            }
        }
    }

    /// <summary>
    /// Detects provider from the directory path
    /// </summary>
    private string? DetectProviderFromPath(string filePath)
    {
        try
        {
            var directory = Path.GetDirectoryName(filePath);
            if (string.IsNullOrEmpty(directory))
            {
                return null;
            }

            var directoryName = new DirectoryInfo(directory).Name;

            // Check if directory name matches any configured provider
            foreach (var provider in _options.ProviderDirectories)
            {
                if (directoryName.Equals(provider, StringComparison.OrdinalIgnoreCase))
                {
                    return provider;
                }
            }

            return null;
        }
        catch (Exception ex)
        {
            _logger.LogWarning(ex, "Error detecting provider from path: {FilePath}", filePath);
            return null;
        }
    }
}

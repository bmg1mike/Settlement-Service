namespace PayHub.Reconciler.Infrastructure.Configuration;

/// <summary>
/// Configuration options for file watcher service
/// </summary>
public class FileWatcherOptions
{
    public const string SectionName = "FileWatcher";

    /// <summary>
    /// Root directory path containing provider subdirectories
    /// </summary>
    public string MonitorDirectory { get; set; } = "./FileDrops";

    /// <summary>
    /// Directory to move processed files (will create provider subdirectories)
    /// </summary>
    public string ProcessedDirectory { get; set; } = "./FileDrops/Processed";

    /// <summary>
    /// Directory to move failed files (will create provider subdirectories)
    /// </summary>
    public string FailedDirectory { get; set; } = "./FileDrops/Failed";

    /// <summary>
    /// Provider directory names to monitor (subdirectories under MonitorDirectory)
    /// </summary>
    public string[] ProviderDirectories { get; set; } = new[] { "NIBSS", "Interswitch", "moniepoint", "eTranzact" };

    /// <summary>
    /// Interval in seconds to check for new files (default: 120 seconds = 2 minutes)
    /// </summary>
    public int CheckIntervalSeconds { get; set; } = 120;

    /// <summary>
    /// File patterns to monitor (e.g., "*.csv", "*.txt", "*.json")
    /// </summary>
    public string[] FilePatterns { get; set; } = new[] { "*.csv", "*.txt", "*.json", "*.xml" };

    /// <summary>
    /// Maximum file size in MB to process
    /// </summary>
    public int MaxFileSizeMB { get; set; } = 100;

    /// <summary>
    /// Enable processing
    /// </summary>
    public bool Enabled { get; set; } = true;

    /// <summary>
    /// Number of retry attempts for failed file processing
    /// </summary>
    public int RetryAttempts { get; set; } = 3;

    /// <summary>
    /// Delay between retry attempts in seconds
    /// </summary>
    public int RetryDelaySeconds { get; set; } = 30;

    /// <summary>
    /// Supported provider types
    /// </summary>
    public string[] SupportedProviders { get; set; } = new[] { "ProviderA", "ProviderB", "ProviderC" };

    /// <summary>
    /// Maximum number of files to process in parallel (default: 5)
    /// Set to 1 for sequential processing
    /// </summary>
    public int MaxParallelFiles { get; set; } = 5;
}

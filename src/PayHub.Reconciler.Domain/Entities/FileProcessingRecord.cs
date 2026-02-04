namespace PayHub.Reconciler.Domain.Entities;

/// <summary>
/// Represents a record of file processing activity
/// </summary>
public class FileProcessingRecord : BaseEntity
{
    private FileProcessingRecord() : base() { }

    public FileProcessingRecord(
        string fileName,
        string filePath,
        string providerName,
        long fileSizeBytes,
        string fileHash,
        string? processedBy = null) : base()
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(fileName, nameof(fileName));
        ArgumentException.ThrowIfNullOrWhiteSpace(filePath, nameof(filePath));
        ArgumentException.ThrowIfNullOrWhiteSpace(providerName, nameof(providerName));
        ArgumentException.ThrowIfNullOrWhiteSpace(fileHash, nameof(fileHash));

        FileName = fileName;
        FilePath = filePath;
        ProviderName = providerName;
        FileSizeBytes = fileSizeBytes;
        FileHash = fileHash;
        IdempotencyKey = $"{providerName}_{fileName}_{fileHash}";
        Status = FileProcessingStatus.Pending;
        ReceivedDate = DateTimeOffset.UtcNow;
        CreatedBy = processedBy;
        RetryCount = 0;
    }

    public string FileName { get; private set; } = string.Empty;
    public string FilePath { get; private set; } = string.Empty;
    public string ProviderName { get; private set; } = string.Empty;
    public long FileSizeBytes { get; private set; }

    /// <summary>
    /// SHA256 hash of file content for deduplication
    /// </summary>
    public string FileHash { get; private set; } = string.Empty;

    /// <summary>
    /// Unique idempotency key for this file processing
    /// </summary>
    public string IdempotencyKey { get; private set; } = string.Empty;

    public FileProcessingStatus Status { get; private set; }
    public DateTimeOffset ReceivedDate { get; private set; }
    public DateTimeOffset? ProcessingStartedDate { get; private set; }
    public DateTimeOffset? ProcessingCompletedDate { get; private set; }
    public int RecordsProcessed { get; private set; }
    public int RecordsFailed { get; private set; }
    public int RetryCount { get; private set; }
    public string? ErrorMessage { get; private set; }
    public string? ProcessedFilePath { get; private set; }

    public void StartProcessing()
    {
        Status = FileProcessingStatus.Processing;
        ProcessingStartedDate = DateTimeOffset.UtcNow;
        UpdateModified();
    }

    public void CompleteProcessing(int recordsProcessed, int recordsFailed, string? processedFilePath)
    {
        Status = FileProcessingStatus.Completed;
        ProcessingCompletedDate = DateTimeOffset.UtcNow;
        RecordsProcessed = recordsProcessed;
        RecordsFailed = recordsFailed;
        ProcessedFilePath = processedFilePath;
        UpdateModified();
    }

    public void MarkAsFailed(string errorMessage)
    {
        Status = FileProcessingStatus.Failed;
        ProcessingCompletedDate = DateTimeOffset.UtcNow;
        ErrorMessage = errorMessage;
        UpdateModified();
    }

    public void IncrementRetry()
    {
        RetryCount++;
        Status = FileProcessingStatus.Retrying;
        UpdateModified();
    }

    public void MarkAsSkipped(string reason)
    {
        Status = FileProcessingStatus.Skipped;
        ErrorMessage = reason;
        UpdateModified();
    }
}

public enum FileProcessingStatus
{
    Pending = 0,
    Processing = 1,
    Completed = 2,
    Failed = 3,
    Retrying = 4,
    Skipped = 5
}

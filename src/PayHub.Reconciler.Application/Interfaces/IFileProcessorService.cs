using PayHub.Reconciler.Domain.Entities;

namespace PayHub.Reconciler.Application.Interfaces;

/// <summary>
/// Service interface for processing files from different providers
/// </summary>
public interface IFileProcessorService
{
    /// <summary>
    /// Process a file from a specific provider
    /// </summary>
    /// <param name="filePath">Full path to the file</param>
    /// <param name="providerName">Name of the provider</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>File processing record with results</returns>
    Task<Result<FileProcessingRecord>> ProcessFileAsync(string filePath, string providerName, CancellationToken cancellationToken = default);

    /// <summary>
    /// Detect provider from file name or content
    /// </summary>
    /// <param name="fileName">Name of the file</param>
    /// <returns>Provider name or null if not detected</returns>
    string? DetectProvider(string fileName);

    /// <summary>
    /// Validate if file can be processed
    /// </summary>
    /// <param name="filePath">Full path to the file</param>
    /// <param name="maxSizeMB">Maximum file size in MB</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>Validation result</returns>
    Task<Result<bool>> ValidateFileAsync(string filePath, int maxSizeMB, CancellationToken cancellationToken = default);
}

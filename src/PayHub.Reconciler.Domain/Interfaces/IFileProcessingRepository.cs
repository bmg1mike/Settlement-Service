using PayHub.Reconciler.Domain.Entities;

namespace PayHub.Reconciler.Domain.Interfaces;

/// <summary>
/// Repository interface for FileProcessingRecord entity
/// </summary>
public interface IFileProcessingRepository
{
    Task<FileProcessingRecord?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task<FileProcessingRecord?> GetByFileNameAsync(string fileName, CancellationToken cancellationToken = default);
    Task<FileProcessingRecord?> GetByIdempotencyKeyAsync(string idempotencyKey, CancellationToken cancellationToken = default);
    Task<FileProcessingRecord?> GetByFileHashAsync(string fileHash, CancellationToken cancellationToken = default);
    Task<IEnumerable<FileProcessingRecord>> GetAllAsync(CancellationToken cancellationToken = default);
    Task<IEnumerable<FileProcessingRecord>> GetByStatusAsync(FileProcessingStatus status, CancellationToken cancellationToken = default);
    Task<IEnumerable<FileProcessingRecord>> GetPendingRetryAsync(CancellationToken cancellationToken = default);
    Task<FileProcessingRecord> CreateAsync(FileProcessingRecord record, CancellationToken cancellationToken = default);
    Task<FileProcessingRecord> UpdateAsync(FileProcessingRecord record, CancellationToken cancellationToken = default);
    Task<bool> ExistsAsync(string fileName, CancellationToken cancellationToken = default);
}

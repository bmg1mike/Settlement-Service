using PayHub.Reconciler.Domain.Entities;

namespace PayHub.Reconciler.Domain.Interfaces;

/// <summary>
/// Repository interface for ReconciliationRecord entity
/// </summary>
public interface IReconciliationRepository
{
    Task<ReconciliationRecord?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task<ReconciliationRecord?> GetByTransactionIdAsync(string transactionId, string providerName, CancellationToken cancellationToken = default);
    Task<IEnumerable<ReconciliationRecord>> GetAllAsync(CancellationToken cancellationToken = default);
    Task<IEnumerable<ReconciliationRecord>> GetByStatusAsync(ReconciliationStatus status, CancellationToken cancellationToken = default);
    Task<IEnumerable<ReconciliationRecord>> GetByFileProcessingRecordIdAsync(Guid fileProcessingRecordId, CancellationToken cancellationToken = default);
    Task<IEnumerable<ReconciliationRecord>> GetByProviderAsync(string providerName, CancellationToken cancellationToken = default);
    Task<ReconciliationRecord> CreateAsync(ReconciliationRecord record, CancellationToken cancellationToken = default);
    Task<IEnumerable<ReconciliationRecord>> CreateBulkAsync(IEnumerable<ReconciliationRecord> records, CancellationToken cancellationToken = default);
    Task<ReconciliationRecord> UpdateAsync(ReconciliationRecord record, CancellationToken cancellationToken = default);
}

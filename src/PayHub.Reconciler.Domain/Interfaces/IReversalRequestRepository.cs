using PayHub.Reconciler.Domain.Entities;

namespace PayHub.Reconciler.Domain.Interfaces;

/// <summary>
/// Repository interface for ReversalRequest entity
/// </summary>
public interface IReversalRequestRepository
{
    Task<ReversalRequest?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task<ReversalRequest?> GetByPayHubReferenceAsync(string payHubReference, CancellationToken cancellationToken = default);
    Task<ReversalRequest?> GetByIdempotencyKeyAsync(string idempotencyKey, CancellationToken cancellationToken = default);
    Task<IEnumerable<ReversalRequest>> GetPendingReversalsAsync(CancellationToken cancellationToken = default);
    Task<IEnumerable<ReversalRequest>> GetRetryableReversalsAsync(CancellationToken cancellationToken = default);
    Task<IEnumerable<ReversalRequest>> GetUrgentReversalsAsync(CancellationToken cancellationToken = default);
    Task<IEnumerable<ReversalRequest>> GetBySessionAsync(Guid sessionId, CancellationToken cancellationToken = default);
    Task<IEnumerable<ReversalRequest>> GetByStatusAsync(ReversalStatus status, CancellationToken cancellationToken = default);
    Task<ReversalRequest> CreateAsync(ReversalRequest reversalRequest, CancellationToken cancellationToken = default);
    Task<ReversalRequest> UpdateAsync(ReversalRequest reversalRequest, CancellationToken cancellationToken = default);
    Task<bool> DeleteAsync(Guid id, CancellationToken cancellationToken = default);
}

using PayHub.Reconciler.Domain.Entities;

namespace PayHub.Reconciler.Domain.Interfaces;

/// <summary>
/// Repository interface for ReconciliationSession entity
/// </summary>
public interface IReconciliationSessionRepository
{
    Task<ReconciliationSession?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task<ReconciliationSession?> GetBySessionIdAsync(string switchName, string sessionId, CancellationToken cancellationToken = default);
    Task<ReconciliationSession?> GetByIdempotencyKeyAsync(string idempotencyKey, CancellationToken cancellationToken = default);
    Task<IEnumerable<ReconciliationSession>> GetBySwitchAsync(string switchName, CancellationToken cancellationToken = default);
    Task<IEnumerable<ReconciliationSession>> GetByDateRangeAsync(DateTime startDate, DateTime endDate, CancellationToken cancellationToken = default);
    Task<IEnumerable<ReconciliationSession>> GetPendingSessionsAsync(CancellationToken cancellationToken = default);
    Task<ReconciliationSession> CreateAsync(ReconciliationSession session, CancellationToken cancellationToken = default);
    Task<ReconciliationSession> UpdateAsync(ReconciliationSession session, CancellationToken cancellationToken = default);
    Task<bool> DeleteAsync(Guid id, CancellationToken cancellationToken = default);
    Task<bool> ExistsAsync(string switchName, string sessionId, CancellationToken cancellationToken = default);
}

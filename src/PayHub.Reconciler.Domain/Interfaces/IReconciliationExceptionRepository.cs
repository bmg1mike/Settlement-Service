using PayHub.Reconciler.Domain.Entities;

namespace PayHub.Reconciler.Domain.Interfaces;

/// <summary>
/// Repository interface for ReconciliationException entity
/// </summary>
public interface IReconciliationExceptionRepository
{
    Task<ReconciliationException?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task<IEnumerable<ReconciliationException>> GetBySessionAsync(Guid sessionId, CancellationToken cancellationToken = default);
    Task<IEnumerable<ReconciliationException>> GetByPayHubReferenceAsync(string payHubReference, CancellationToken cancellationToken = default);
    Task<IEnumerable<ReconciliationException>> GetByTypeAsync(ReconciliationExceptionType exceptionType, CancellationToken cancellationToken = default);
    Task<IEnumerable<ReconciliationException>> GetByStatusAsync(ExceptionStatus status, CancellationToken cancellationToken = default);
    Task<IEnumerable<ReconciliationException>> GetOpenExceptionsAsync(CancellationToken cancellationToken = default);
    Task<IEnumerable<ReconciliationException>> GetByDateRangeAsync(DateTime startDate, DateTime endDate, CancellationToken cancellationToken = default);
    Task<ReconciliationException> CreateAsync(ReconciliationException exception, CancellationToken cancellationToken = default);
    Task<ReconciliationException> UpdateAsync(ReconciliationException exception, CancellationToken cancellationToken = default);
    Task<bool> DeleteAsync(Guid id, CancellationToken cancellationToken = default);
}

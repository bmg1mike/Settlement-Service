using PayHub.Reconciler.Domain.Entities;

namespace PayHub.Reconciler.Application.Interfaces;

/// <summary>
/// Service interface for eTranzact-specific reconciliation operations
/// </summary>
public interface IETranzactReconciliationService
{
    /// <summary>
    /// Performs per-session reconciliation for eTranzact incoming transfers
    /// </summary>
    Task<ReconciliationSession> ReconcileSessionAsync(
        string settlementReportPath,
        string? glReportPath = null,
        CancellationToken cancellationToken = default);
}

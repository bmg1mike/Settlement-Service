using PayHub.Reconciler.Domain.Entities;

namespace PayHub.Reconciler.Application.Interfaces;

/// <summary>
/// Service interface for NIBSS-specific reconciliation operations
/// </summary>
public interface INibssReconciliationService
{
    /// <summary>
    /// Performs per-session reconciliation for NIBSS outward transfers
    /// </summary>
    Task<ReconciliationSession> ReconcileSessionAsync(
        string settlementReportPath,
        string? glReportPath = null,
        CancellationToken cancellationToken = default);
}

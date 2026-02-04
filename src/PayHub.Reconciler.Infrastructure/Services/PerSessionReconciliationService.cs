using Microsoft.Extensions.Logging;
using PayHub.Reconciler.Application.Interfaces;
using PayHub.Reconciler.Domain.Entities;

namespace PayHub.Reconciler.Infrastructure.Services;

/// <summary>
/// Orchestrator for per-session reconciliation across multiple providers
/// Delegates to provider-specific reconciliation services
/// </summary>
public class PerSessionReconciliationService
{
    private readonly INibssReconciliationService _nibssReconciliation;
    private readonly IETranzactReconciliationService _etranzactReconciliation;
    private readonly ILogger<PerSessionReconciliationService> _logger;

    public PerSessionReconciliationService(
        INibssReconciliationService nibssReconciliation,
        IETranzactReconciliationService etranzactReconciliation,
        ILogger<PerSessionReconciliationService> logger)
    {
        _nibssReconciliation = nibssReconciliation;
        _etranzactReconciliation = etranzactReconciliation;
        _logger = logger;
    }

    /// <summary>
    /// Performs per-session reconciliation for NIBSS outward transfers
    /// </summary>
    public async Task<ReconciliationSession> ReconcileNibssSessionAsync(
        string settlementReportPath,
        string? glReportPath = null,
        CancellationToken cancellationToken = default)
    {
        _logger.LogInformation("Delegating NIBSS reconciliation to NibssReconciliationService");
        return await _nibssReconciliation.ReconcileSessionAsync(settlementReportPath, glReportPath, cancellationToken);
    }

    /// <summary>
    /// Performs per-session reconciliation for eTranzact incoming transfers
    /// </summary>
    public async Task<ReconciliationSession> ReconcileETranzactSessionAsync(
        string settlementReportPath,
        string? glReportPath = null,
        CancellationToken cancellationToken = default)
    {
        _logger.LogInformation("Delegating eTranzact reconciliation to ETranzactReconciliationService");
        return await _etranzactReconciliation.ReconcileSessionAsync(settlementReportPath, glReportPath, cancellationToken);
    }
}

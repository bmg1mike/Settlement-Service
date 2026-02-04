using Microsoft.Extensions.Logging;
using PayHub.Reconciler.Application.Interfaces;
using PayHub.Reconciler.Application.Services;
using PayHub.Reconciler.Domain.Entities;
using PayHub.Reconciler.Domain.Interfaces;

namespace PayHub.Reconciler.Infrastructure.Services.Reconciliation;

/// <summary>
/// NIBSS-specific reconciliation service implementation
/// Handles per-session reconciliation for NIBSS outward transfers
/// </summary>
public class NibssReconciliationService : INibssReconciliationService
{
    private readonly IPayHubTransactionRepository _transactionRepository;
    private readonly IReconciliationSessionRepository _sessionRepository;
    private readonly ReversalService _reversalService;
    private readonly NibssFileParser _nibssFileParser;
    private readonly NibssSettlementMapper _nibssMapper;
    private readonly ILogger<NibssReconciliationService> _logger;

    public NibssReconciliationService(
        IPayHubTransactionRepository transactionRepository,
        IReconciliationSessionRepository sessionRepository,
        ReversalService reversalService,
        NibssFileParser nibssFileParser,
        NibssSettlementMapper nibssMapper,
        ILogger<NibssReconciliationService> logger)
    {
        _transactionRepository = transactionRepository;
        _sessionRepository = sessionRepository;
        _reversalService = reversalService;
        _nibssFileParser = nibssFileParser;
        _nibssMapper = nibssMapper;
        _logger = logger;
    }

    /// <summary>
    /// Performs per-session reconciliation for NIBSS outward transfers
    /// Requirement: Reconcile against settlement report, GL entries, and failed transaction list
    /// </summary>
    public async Task<ReconciliationSession> ReconcileSessionAsync(
        string settlementReportPath,
        string? glReportPath = null,
        CancellationToken cancellationToken = default)
    {
        var fileName = Path.GetFileName(settlementReportPath);
        var sessionIdStr = _nibssMapper.ExtractSessionFromFileName(fileName);

        _logger.LogInformation(
            "Starting per-session reconciliation for NIBSS session: {SessionId}, File: {FileName}",
            sessionIdStr ?? "UNKNOWN",
            fileName);

        // CRITICAL REQUIREMENT: Check if settlement report is available
        if (!File.Exists(settlementReportPath))
        {
            _logger.LogError(
                "BLOCKED: Settlement report not found: {FilePath}. Cannot proceed with reconciliation per requirements.",
                settlementReportPath);

            throw new InvalidOperationException(
                $"Per requirements: No reversal action can be executed without complete settlement report. Missing: {settlementReportPath}");
        }

        // Calculate file hash for idempotency
        var fileHash = await FileHashHelper.CalculateFileHashAsync(settlementReportPath, cancellationToken);

        // Check if this file has already been reconciled (idempotency)
        var existingSession = await _sessionRepository.GetByIdempotencyKeyAsync($"NIBSS_{sessionIdStr}_{fileHash}", cancellationToken);
        if (existingSession != null)
        {
            _logger.LogWarning(
                "Settlement file already reconciled. Session: {SessionId}, IdempotencyKey: {IdempotencyKey}, Status: {Status}",
                existingSession.SessionId,
                existingSession.IdempotencyKey,
                existingSession.Status);

            return existingSession;
        }

        // Parse NIBSS settlement report
        var settlementTransactions = await _nibssFileParser.ParseAsync(settlementReportPath, cancellationToken);

        if (!settlementTransactions.Any())
        {
            _logger.LogWarning(
                "No transactions found in NIBSS settlement report: {FileName}",
                fileName);
        }

        // Extract session info from first transaction
        var firstTxn = settlementTransactions.FirstOrDefault();
        var sessionId = firstTxn?.SessionId ?? sessionIdStr ?? Guid.NewGuid().ToString();
        var sessionTime = firstTxn?.TransactionTime ?? DateTime.UtcNow;

        // Create reconciliation session
        var session = new ReconciliationSession(
            switchName: "NIBSS",
            sessionId: sessionId,
            sessionStartTime: sessionTime,
            sessionEndTime: sessionTime.AddHours(1), // TODO: Get from actual session end
            createdBy: "System"
        );

        session.UpdateSettlementReport(settlementReportPath, fileHash);

        if (!string.IsNullOrWhiteSpace(glReportPath) && File.Exists(glReportPath))
        {
            session.UpdateGLReport(glReportPath);
        }
        else
        {
            _logger.LogWarning(
                "GL report not provided or not found for session {SessionId}. GL validation will be skipped.",
                sessionId);
        }

        // Track reconciliation statistics
        int totalExpected = settlementTransactions.Count;
        int matched = 0;
        int mismatched = 0;
        int pending = 0;
        int autoReversals = 0;
        int failedReversals = 0;
        decimal amountReconciled = 0m;
        decimal amountPending = 0m;
        decimal amountReversed = 0m;

        var exceptionsFound = new List<ReconciliationException>();
        var reversalRequests = new List<(PayHubTransaction Transaction, string Reason)>();

        // Process each settlement transaction
        foreach (var settlementTxn in settlementTransactions)
        {
            try
            {
                // Find corresponding PayHub transaction
                var payHubTxn = await _transactionRepository.GetByPayHubReferenceAsync(
                    settlementTxn.SessionId,
                    cancellationToken);

                bool isSettlementSuccessful = _nibssMapper.IsNibssResponseSuccessful(settlementTxn.Response);

                if (payHubTxn == null)
                {
                    // Transaction in settlement report but not in PayHub
                    _logger.LogWarning(
                        "Transaction found in settlement report but not in PayHub: {SessionId}",
                        settlementTxn.SessionId);

                    exceptionsFound.Add(new ReconciliationException(
                        reconciliationSessionId: session.Id,
                        payHubReference: settlementTxn.SessionId,
                        exceptionType: ReconciliationExceptionType.MissingPayHubRecord,
                        description: $"Transaction in NIBSS settlement but missing in PayHub: {settlementTxn.Narration}",
                        amount: settlementTxn.Amount,
                        createdBy: "System"
                    ));

                    pending++;
                    amountPending += settlementTxn.Amount;
                    continue;
                }

                // Determine PayHub status success
                bool isPayHubSuccessful = IsPayHubStatusSuccessful(payHubTxn.PayHubStatus);

                // Reconciliation logic per requirements
                if (isPayHubSuccessful && isSettlementSuccessful)
                {
                    // Both successful - reconciled
                    payHubTxn.MarkAsReconciled(
                        reconciliationDescription: $"NIBSS: {settlementTxn.Response}",
                        sessionId: session.Id,
                        settlementFileName: fileName);

                    matched++;
                    amountReconciled += settlementTxn.Amount;

                    _logger.LogDebug(
                        "Matched: {SessionId} - Both PayHub and NIBSS successful",
                        settlementTxn.SessionId);
                }
                else if (!isPayHubSuccessful && !isSettlementSuccessful)
                {
                    // Both failed - reconciled but needs reversal
                    payHubTxn.MarkAsReconciled(
                        reconciliationDescription: $"NIBSS: Both failed - {settlementTxn.Response}",
                        sessionId: session.Id,
                        settlementFileName: fileName);

                    matched++;

                    // Check if already auto-reversed
                    if (!payHubTxn.IsAutoReversed && !payHubTxn.IsReversed)
                    {
                        // Add to reversal queue
                        reversalRequests.Add((payHubTxn, $"Transaction failed - NIBSS Response: {settlementTxn.Response}"));
                        autoReversals++;
                        amountReversed += payHubTxn.TotalDebit;
                    }

                    _logger.LogInformation(
                        "Both failed (reversing): {SessionId} - PayHub: {PayHubStatus}, NIBSS: {NibssResponse}",
                        settlementTxn.SessionId,
                        payHubTxn.PayHubStatus,
                        settlementTxn.Response);
                }
                else
                {
                    // Mismatch - one successful, one failed
                    payHubTxn.MarkAsNotReconciled(
                        reconciliationDescription: $"MISMATCH: PayHub={payHubTxn.PayHubStatus}, NIBSS={settlementTxn.Response}");

                    mismatched++;

                    // Create exception for investigation
                    exceptionsFound.Add(new ReconciliationException(
                        reconciliationSessionId: session.Id,
                        payHubReference: payHubTxn.PayHubReference,
                        exceptionType: ReconciliationExceptionType.ResponseCodeMismatch,
                        description: $"Status mismatch - PayHub: {payHubTxn.PayHubStatus}, NIBSS: {settlementTxn.Response}",
                        amount: payHubTxn.TotalDebit,
                        createdBy: "System"
                    )
                    {
                        SwitchResponseCode = settlementTxn.Response,
                        PayHubStatus = payHubTxn.PayHubStatus
                    });

                    // Per requirements: Do NOT reverse if status is inconsistent
                    _logger.LogError(
                        "MISMATCH (holding): {SessionId} - PayHub successful={PayHubSuccessful}, NIBSS successful={NibssSuccessful}",
                        settlementTxn.SessionId,
                        isPayHubSuccessful,
                        isSettlementSuccessful);
                }

                await _transactionRepository.UpdateAsync(payHubTxn, cancellationToken);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex,
                    "Error reconciling transaction {SessionId}",
                    settlementTxn.SessionId);
                failedReversals++;
            }
        }

        // Process reversals in batch
        if (reversalRequests.Any())
        {
            _logger.LogInformation(
                "Sending {Count} reversal requests to Kafka for session {SessionId}",
                reversalRequests.Count,
                sessionId);

            var reversalCount = await _reversalService.RequestBatchReversalsAsync(
                reversalRequests,
                ReversalTriggerType.AutomaticScheduled,
                session.Id,
                triggeredBy: "PerSessionReconciliation",
                cancellationToken);

            if (reversalCount < reversalRequests.Count)
            {
                failedReversals += (reversalRequests.Count - reversalCount);
                _logger.LogWarning(
                    "Some reversals failed to send: {Failed}/{Total}",
                    reversalRequests.Count - reversalCount,
                    reversalRequests.Count);
            }
        }

        // Update session statistics
        session.UpdateStatistics(
            totalExpected: totalExpected,
            matched: matched,
            mismatched: mismatched,
            pending: pending,
            autoReversals: autoReversals,
            failedReversals: failedReversals,
            amountReconciled: amountReconciled,
            amountPending: amountPending,
            amountReversed: amountReversed);

        if (mismatched > 0 || pending > 0)
        {
            session.MarkAsPartial(
                $"Completed with {mismatched} mismatches and {pending} pending. {exceptionsFound.Count} exceptions identified.",
                "System");
        }
        else
        {
            session.MarkAsCompleted("System");
        }

        _logger.LogInformation(
            "Session reconciliation completed: {SessionId} - Matched: {Matched}/{Total}, Mismatched: {Mismatched}, Reversals: {Reversals}",
            sessionId,
            matched,
            totalExpected,
            mismatched,
            autoReversals);

        return session;
    }

    private bool IsPayHubStatusSuccessful(string status)
    {
        if (string.IsNullOrWhiteSpace(status))
        {
            return false;
        }

        var normalizedStatus = status.Trim().ToLowerInvariant();
        return normalizedStatus == "successful" ||
               normalizedStatus == "processed" ||
               normalizedStatus == "completed";
    }
}

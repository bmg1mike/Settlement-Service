using Microsoft.Extensions.Logging;
using PayHub.Reconciler.Application.Interfaces;
using PayHub.Reconciler.Application.Services;
using PayHub.Reconciler.Domain.Entities;
using PayHub.Reconciler.Domain.Interfaces;

namespace PayHub.Reconciler.Infrastructure.Services.Reconciliation;

/// <summary>
/// eTranzact-specific reconciliation service implementation
/// Handles per-session reconciliation for eTranzact incoming transfers
/// </summary>
public class ETranzactReconciliationService : IETranzactReconciliationService
{
    private readonly IPayHubTransactionRepository _transactionRepository;
    private readonly IReconciliationSessionRepository _sessionRepository;
    private readonly ReversalService _reversalService;
    private readonly ETranzactFileParser _etranzactFileParser;
    private readonly IncomingTransferMapper _etranzactMapper;
    private readonly ILogger<ETranzactReconciliationService> _logger;

    public ETranzactReconciliationService(
        IPayHubTransactionRepository transactionRepository,
        IReconciliationSessionRepository sessionRepository,
        ReversalService reversalService,
        ETranzactFileParser etranzactFileParser,
        IncomingTransferMapper etranzactMapper,
        ILogger<ETranzactReconciliationService> logger)
    {
        _transactionRepository = transactionRepository;
        _sessionRepository = sessionRepository;
        _reversalService = reversalService;
        _etranzactFileParser = etranzactFileParser;
        _etranzactMapper = etranzactMapper;
        _logger = logger;
    }

    /// <summary>
    /// Performs per-session reconciliation for eTranzact incoming transfers
    /// Requirement: Reconcile against settlement report and trigger auto-reversals
    /// </summary>
    public async Task<ReconciliationSession> ReconcileSessionAsync(
        string settlementReportPath,
        string? glReportPath = null,
        CancellationToken cancellationToken = default)
    {
        var fileName = Path.GetFileName(settlementReportPath);
        var sessionIdStr = _etranzactMapper.ExtractSessionFromFileName(fileName);

        _logger.LogInformation(
            "Starting per-session reconciliation for eTranzact session: {SessionId}, File: {FileName}",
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
        var existingSession = await _sessionRepository.GetByIdempotencyKeyAsync($"eTranzact_{sessionIdStr}_{fileHash}", cancellationToken);
        if (existingSession != null)
        {
            _logger.LogWarning(
                "Settlement file already reconciled. Session: {SessionId}, IdempotencyKey: {IdempotencyKey}, Status: {Status}",
                existingSession.SessionId,
                existingSession.IdempotencyKey,
                existingSession.Status);

            return existingSession;
        }

        // Parse eTranzact settlement report
        var settlementTransactions = await _etranzactFileParser.ParseAsync(settlementReportPath, cancellationToken);

        if (!settlementTransactions.Any())
        {
            _logger.LogWarning(
                "No transactions found in eTranzact settlement report: {FileName}",
                fileName);
        }

        // Extract session info from first transaction or filename
        var firstTxn = settlementTransactions.FirstOrDefault();
        var sessionId = sessionIdStr ?? Guid.NewGuid().ToString();
        var sessionTime = firstTxn?.TransDate ?? DateTime.UtcNow;

        // Create reconciliation session
        var session = new ReconciliationSession(
            switchName: "eTranzact",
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
                // Find corresponding PayHub transaction using eTranzact reference
                var payHubTxn = await _transactionRepository.GetByPayHubReferenceAsync(
                    settlementTxn.EtranzactReference,
                    cancellationToken);

                // Note: eTranzact incoming transfers in settlement are all successful (ResponseCode "00")
                // This is reflected in the settlement file format
                bool isSettlementSuccessful = true; // All incoming transfers in settlement are successful

                if (payHubTxn == null)
                {
                    // Transaction in settlement report but not in PayHub
                    _logger.LogWarning(
                        "Transaction found in settlement report but not in PayHub: {EtranzactRef}",
                        settlementTxn.EtranzactReference);

                    exceptionsFound.Add(new ReconciliationException(
                        reconciliationSessionId: session.Id,
                        payHubReference: settlementTxn.EtranzactReference,
                        exceptionType: ReconciliationExceptionType.MissingPayHubRecord,
                        description: $"Transaction in eTranzact settlement but missing in PayHub: {settlementTxn.TransDescr}",
                        amount: settlementTxn.TransAmount,
                        createdBy: "System"
                    ));

                    pending++;
                    amountPending += settlementTxn.TransAmount;
                    continue;
                }

                // Determine PayHub status success
                bool isPayHubSuccessful = IsPayHubStatusSuccessful(payHubTxn.PayHubStatus);

                // Reconciliation logic per requirements
                if (isPayHubSuccessful && isSettlementSuccessful)
                {
                    // Both successful - reconciled
                    payHubTxn.MarkAsReconciled(
                        reconciliationDescription: $"eTranzact: Successful",
                        sessionId: session.Id,
                        settlementFileName: fileName);

                    matched++;
                    amountReconciled += settlementTxn.TransAmount;

                    _logger.LogDebug(
                        "Matched: {EtranzactRef} - Both PayHub and eTranzact successful",
                        settlementTxn.EtranzactReference);
                }
                else if (!isPayHubSuccessful && !isSettlementSuccessful)
                {
                    // Both failed - reconciled but needs reversal
                    // Note: This case should not occur as eTranzact settlement only contains successful transactions
                    payHubTxn.MarkAsReconciled(
                        reconciliationDescription: $"eTranzact: Both failed",
                        sessionId: session.Id,
                        settlementFileName: fileName);

                    matched++;

                    // Check if already auto-reversed
                    if (!payHubTxn.IsAutoReversed && !payHubTxn.IsReversed)
                    {
                        // Add to reversal queue
                        reversalRequests.Add((payHubTxn, $"Transaction failed - eTranzact settlement mismatch"));
                        autoReversals++;
                        amountReversed += payHubTxn.TotalDebit;
                    }

                    _logger.LogInformation(
                        "Both failed (reversing): {EtranzactRef} - PayHub: {PayHubStatus}",
                        settlementTxn.EtranzactReference,
                        payHubTxn.PayHubStatus);
                }
                else
                {
                    // Mismatch - one successful, one failed
                    // This means PayHub marked as failed but eTranzact settlement shows successful
                    payHubTxn.MarkAsNotReconciled(
                        reconciliationDescription: $"MISMATCH: PayHub={payHubTxn.PayHubStatus}, eTranzact=Successful");

                    mismatched++;

                    // Create exception for investigation
                    exceptionsFound.Add(new ReconciliationException(
                        reconciliationSessionId: session.Id,
                        payHubReference: payHubTxn.PayHubReference,
                        exceptionType: ReconciliationExceptionType.ResponseCodeMismatch,
                        description: $"Status mismatch - PayHub: {payHubTxn.PayHubStatus}, eTranzact: Successful",
                        amount: payHubTxn.TotalDebit,
                        createdBy: "System"
                    )
                    {
                        SwitchResponseCode = "00",
                        PayHubStatus = payHubTxn.PayHubStatus
                    });

                    // Per requirements: Do NOT reverse if status is inconsistent
                    _logger.LogError(
                        "MISMATCH (holding): {EtranzactRef} - PayHub successful={PayHubSuccessful}, eTranzact successful={EtranzactSuccessful}",
                        settlementTxn.EtranzactReference,
                        isPayHubSuccessful,
                        isSettlementSuccessful);
                }

                await _transactionRepository.UpdateAsync(payHubTxn, cancellationToken);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex,
                    "Error reconciling transaction {EtranzactRef}",
                    settlementTxn.EtranzactReference);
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

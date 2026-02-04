using Microsoft.Extensions.Logging;
using PayHub.Reconciler.Application.Dtos;
using PayHub.Reconciler.Domain.Entities;
using PayHub.Reconciler.Domain.Interfaces;

namespace PayHub.Reconciler.Application.Services;

/// <summary>
/// Service for handling transaction reversals via Kafka
/// </summary>
public class ReversalService
{
    private readonly IMessageProducer<string, ReversalRequestDto> _reversalProducer;
    private readonly ILogger<ReversalService> _logger;
    private const string ReversalKafkaTopic = "payhub-reversals";

    public ReversalService(
        IMessageProducer<string, ReversalRequestDto> reversalProducer,
        ILogger<ReversalService> logger)
    {
        _reversalProducer = reversalProducer;
        _logger = logger;
    }

    /// <summary>
    /// Sends reversal request to Kafka for failed transaction
    /// </summary>
    public async Task<bool> RequestReversalAsync(
        PayHubTransaction transaction,
        string reason,
        ReversalTriggerType triggerType,
        Guid? reconciliationSessionId = null,
        bool allProvidersFailed = false,
        string? triggeredBy = null,
        CancellationToken cancellationToken = default)
    {
        try
        {
            // Validate sender account exists
            if (string.IsNullOrWhiteSpace(transaction.SenderAccount))
            {
                _logger.LogError(
                    "Cannot reverse transaction {PayHubReference}: Sender account is missing",
                    transaction.PayHubReference);
                return false;
            }

            // Check if reversal is urgent (within 10 minute window)
            var timeSinceTransaction = DateTime.UtcNow - transaction.TransactionDatetime;
            bool isUrgent = timeSinceTransaction.TotalMinutes <= 10;

            if (timeSinceTransaction.TotalMinutes > 10)
            {
                _logger.LogWarning(
                    "Late reversal detected for {PayHubReference}: {Minutes} minutes since transaction (exceeds 10 minute requirement)",
                    transaction.PayHubReference,
                    timeSinceTransaction.TotalMinutes);
            }

            var reversalRequest = new ReversalRequestDto
            {
                PayHubReference = transaction.PayHubReference,
                SenderAccount = transaction.SenderAccount,
                SenderName = transaction.SenderName,
                ReversalAmount = transaction.TotalDebit,
                PrincipalAmount = transaction.PrincipalAmount,
                TransactionFee = transaction.TransactionFee,
                VAT = transaction.VAT,
                OtherLevy1EMT = transaction.OtherLevy1EMT,
                OtherLevy2 = transaction.OtherLevy2,
                Reason = reason,
                TriggerType = triggerType.ToString(),
                SwitchName = transaction.SwitchName,
                SwitchReference = transaction.SwitchReference,
                SwitchResponseCode = transaction.SwitchResponseCode,
                SessionId = transaction.SessionId,
                ReconciliationSessionId = reconciliationSessionId,
                Currency = transaction.Currency,
                TransactionDatetime = transaction.TransactionDatetime,
                ReversalRequestedDatetime = DateTime.UtcNow,
                Channel = transaction.Channel,
                CustomerId = transaction.CustomerId,
                BranchCode = transaction.BranchCode,
                IsUrgent = isUrgent,
                AllProvidersFailed = allProvidersFailed,
                TriggeredBy = triggeredBy
            };

            // Send to Kafka with PayHubReference as key for ordering
            var success = await _reversalProducer.ProduceAsync(
                ReversalKafkaTopic,
                transaction.PayHubReference,
                reversalRequest,
                cancellationToken);

            if (success)
            {
                _logger.LogInformation(
                    "Reversal request sent to Kafka for {PayHubReference}: Amount={Amount}, Trigger={Trigger}, Urgent={Urgent}",
                    transaction.PayHubReference,
                    transaction.TotalDebit,
                    triggerType,
                    isUrgent);
            }
            else
            {
                _logger.LogError(
                    "Failed to send reversal request to Kafka for {PayHubReference}",
                    transaction.PayHubReference);
            }

            return success;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex,
                "Error sending reversal request for {PayHubReference}",
                transaction.PayHubReference);
            return false;
        }
    }

    /// <summary>
    /// Sends batch reversal requests to Kafka (for scheduled jobs)
    /// </summary>
    public async Task<int> RequestBatchReversalsAsync(
        IEnumerable<(PayHubTransaction Transaction, string Reason)> transactions,
        ReversalTriggerType triggerType,
        Guid? reconciliationSessionId = null,
        string? triggeredBy = null,
        CancellationToken cancellationToken = default)
    {
        try
        {
            var reversalRequests = new List<(string Key, ReversalRequestDto Value)>();

            foreach (var (transaction, reason) in transactions)
            {
                if (string.IsNullOrWhiteSpace(transaction.SenderAccount))
                {
                    _logger.LogWarning(
                        "Skipping reversal for {PayHubReference}: Sender account missing",
                        transaction.PayHubReference);
                    continue;
                }

                var timeSinceTransaction = DateTime.UtcNow - transaction.TransactionDatetime;
                bool isUrgent = timeSinceTransaction.TotalMinutes <= 10;

                var reversalRequest = new ReversalRequestDto
                {
                    PayHubReference = transaction.PayHubReference,
                    SenderAccount = transaction.SenderAccount!,
                    SenderName = transaction.SenderName,
                    ReversalAmount = transaction.TotalDebit,
                    PrincipalAmount = transaction.PrincipalAmount,
                    TransactionFee = transaction.TransactionFee,
                    VAT = transaction.VAT,
                    OtherLevy1EMT = transaction.OtherLevy1EMT,
                    OtherLevy2 = transaction.OtherLevy2,
                    Reason = reason,
                    TriggerType = triggerType.ToString(),
                    SwitchName = transaction.SwitchName,
                    SwitchReference = transaction.SwitchReference,
                    SwitchResponseCode = transaction.SwitchResponseCode,
                    SessionId = transaction.SessionId,
                    ReconciliationSessionId = reconciliationSessionId,
                    Currency = transaction.Currency,
                    TransactionDatetime = transaction.TransactionDatetime,
                    ReversalRequestedDatetime = DateTime.UtcNow,
                    Channel = transaction.Channel,
                    CustomerId = transaction.CustomerId,
                    BranchCode = transaction.BranchCode,
                    IsUrgent = isUrgent,
                    AllProvidersFailed = false,
                    TriggeredBy = triggeredBy
                };

                reversalRequests.Add((transaction.PayHubReference, reversalRequest));
            }

            if (!reversalRequests.Any())
            {
                _logger.LogWarning("No valid reversals to send in batch");
                return 0;
            }

            var successCount = await _reversalProducer.ProduceBatchAsync(
                ReversalKafkaTopic,
                reversalRequests,
                cancellationToken);

            _logger.LogInformation(
                "Sent {SuccessCount}/{TotalCount} batch reversal requests to Kafka (trigger={Trigger})",
                successCount,
                reversalRequests.Count,
                triggerType);

            return successCount;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error sending batch reversal requests");
            return 0;
        }
    }
}

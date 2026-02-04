namespace PayHub.Reconciler.Domain.Entities;

/// <summary>
/// Represents a reversal request for a failed transaction
/// </summary>
public class ReversalRequest : BaseEntity
{
    private ReversalRequest() : base() { }

    public ReversalRequest(
        Guid payHubTransactionId,
        string payHubReference,
        string senderAccount,
        decimal reversalAmount,
        string reason,
        ReversalTriggerType triggerType,
        string? triggeredBy = null) : base()
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(payHubReference, nameof(payHubReference));
        ArgumentException.ThrowIfNullOrWhiteSpace(senderAccount, nameof(senderAccount));
        ArgumentException.ThrowIfNullOrWhiteSpace(reason, nameof(reason));

        PayHubTransactionId = payHubTransactionId;
        PayHubReference = payHubReference;
        SenderAccount = senderAccount;
        ReversalAmount = reversalAmount;
        Reason = reason;
        TriggerType = triggerType;
        Status = ReversalStatus.Pending;
        RequestedDate = DateTime.UtcNow;
        CreatedBy = triggeredBy;
    }

    /// <summary>
    /// Reference to PayHub transaction
    /// </summary>
    public Guid PayHubTransactionId { get; private set; }

    /// <summary>
    /// PayHub reference number
    /// </summary>
    public string PayHubReference { get; private set; } = string.Empty;

    /// <summary>
    /// Idempotency key to prevent duplicate reversals
    /// Format: {ReconciliationSessionId}_{PayHubReference}
    /// </summary>
    public string IdempotencyKey { get; private set; } = string.Empty;

    /// <summary>
    /// Sender account to reverse to
    /// </summary>
    public string SenderAccount { get; private set; } = string.Empty;

    /// <summary>
    /// Amount to reverse
    /// </summary>
    public decimal ReversalAmount { get; private set; }

    /// <summary>
    /// Reason for reversal
    /// </summary>
    public string Reason { get; private set; } = string.Empty;

    /// <summary>
    /// How reversal was triggered
    /// </summary>
    public ReversalTriggerType TriggerType { get; private set; }

    /// <summary>
    /// Reversal status
    /// </summary>
    public ReversalStatus Status { get; private set; }

    /// <summary>
    /// When reversal was requested
    /// </summary>
    public DateTime RequestedDate { get; private set; }

    /// <summary>
    /// When reversal was processed
    /// </summary>
    public DateTime? ProcessedDate { get; private set; }

    /// <summary>
    /// Response from core banking or processing system
    /// </summary>
    public string? ProcessingResponse { get; private set; }

    /// <summary>
    /// Reconciliation session that triggered this reversal
    /// </summary>
    public Guid? ReconciliationSessionId { get; private set; }

    /// <summary>
    /// Number of retry attempts
    /// </summary>
    public int RetryCount { get; private set; }

    /// <summary>
    /// Maximum retry attempts (default 3 per requirements)
    /// </summary>
    public int MaxRetries { get; private set; } = 3;

    /// <summary>
    /// Last retry datetime
    /// </summary>
    public DateTime? LastRetryDate { get; private set; }

    /// <summary>
    /// Navigation property to PayHub transaction
    /// </summary>
    public PayHubTransaction? PayHubTransaction { get; private set; }

    /// <summary>
    /// Navigation property to reconciliation session
    /// </summary>
    public ReconciliationSession? ReconciliationSession { get; private set; }

    public void MarkAsProcessed(string response, string? processedBy = null)
    {
        Status = ReversalStatus.Completed;
        ProcessedDate = DateTime.UtcNow;
        ProcessingResponse = response;
        UpdateModified(processedBy);
    }

    public void MarkAsFailed(string response, string? modifiedBy = null)
    {
        Status = ReversalStatus.Failed;
        ProcessedDate = DateTime.UtcNow;
        ProcessingResponse = response;
        UpdateModified(modifiedBy);
    }

    public void IncrementRetry()
    {
        RetryCount++;
        LastRetryDate = DateTime.UtcNow;

        if (RetryCount >= MaxRetries)
        {
            Status = ReversalStatus.MaxRetriesExceeded;
        }

        UpdateModified();
    }

    public void SetReconciliationSession(Guid sessionId)
    {
        ReconciliationSessionId = sessionId;
        IdempotencyKey = $"{sessionId}_{PayHubReference}";
        UpdateModified();
    }

    public bool CanRetry() => RetryCount < MaxRetries && Status != ReversalStatus.Completed;
}

public enum ReversalTriggerType
{
    AutomaticScheduled = 0,     // Scheduled job (per session or end of day)
    ManualFrontEnd = 1,         // Triggered by user from dashboard
    ExceptionHandling = 2,      // After next-day reconciliation
    InternalDowntime = 3        // All debits reversed due to downtime
}

public enum ReversalStatus
{
    Pending = 0,
    Processing = 1,
    Completed = 2,
    Failed = 3,
    MaxRetriesExceeded = 4,
    OnHold = 5 // Held due to unclear status
}

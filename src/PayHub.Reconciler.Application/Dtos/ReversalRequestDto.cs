namespace PayHub.Reconciler.Application.Dtos;

/// <summary>
/// DTO for reversal requests sent to Kafka topic
/// </summary>
public record ReversalRequestDto
{
    /// <summary>
    /// PayHub reference number
    /// </summary>
    public required string PayHubReference { get; init; }

    /// <summary>
    /// Sender account to credit (auto-reversal points to originating account)
    /// </summary>
    public required string SenderAccount { get; init; }

    /// <summary>
    /// Sender name
    /// </summary>
    public string? SenderName { get; init; }

    /// <summary>
    /// Amount to reverse (total debit amount)
    /// </summary>
    public decimal ReversalAmount { get; init; }

    /// <summary>
    /// Principal amount
    /// </summary>
    public decimal PrincipalAmount { get; init; }

    /// <summary>
    /// Transaction fee to reverse
    /// </summary>
    public decimal TransactionFee { get; init; }

    /// <summary>
    /// VAT to reverse
    /// </summary>
    public decimal VAT { get; init; }

    /// <summary>
    /// Other levy 1 to reverse
    /// </summary>
    public decimal OtherLevy1EMT { get; init; }

    /// <summary>
    /// Other levy 2 to reverse
    /// </summary>
    public decimal OtherLevy2 { get; init; }

    /// <summary>
    /// Reason for reversal
    /// </summary>
    public required string Reason { get; init; }

    /// <summary>
    /// Reversal trigger type
    /// </summary>
    public string TriggerType { get; init; } = "AutomaticScheduled";

    /// <summary>
    /// Switch name that failed
    /// </summary>
    public string? SwitchName { get; init; }

    /// <summary>
    /// Switch reference
    /// </summary>
    public string? SwitchReference { get; init; }

    /// <summary>
    /// Switch response code
    /// </summary>
    public string? SwitchResponseCode { get; init; }

    /// <summary>
    /// Session ID
    /// </summary>
    public string? SessionId { get; init; }

    /// <summary>
    /// Reconciliation session ID that triggered this reversal
    /// </summary>
    public Guid? ReconciliationSessionId { get; init; }

    /// <summary>
    /// Currency
    /// </summary>
    public string Currency { get; init; } = "NGN";

    /// <summary>
    /// Original transaction datetime
    /// </summary>
    public DateTime TransactionDatetime { get; init; }

    /// <summary>
    /// Reversal requested datetime
    /// </summary>
    public DateTime ReversalRequestedDatetime { get; init; } = DateTime.UtcNow;

    /// <summary>
    /// Channel
    /// </summary>
    public string? Channel { get; init; }

    /// <summary>
    /// Customer ID
    /// </summary>
    public string? CustomerId { get; init; }

    /// <summary>
    /// Branch code
    /// </summary>
    public string? BranchCode { get; init; }

    /// <summary>
    /// Priority flag (true for urgent reversals within 10 minute window)
    /// </summary>
    public bool IsUrgent { get; init; }

    /// <summary>
    /// Whether all providers have failed (triggers final reversal)
    /// </summary>
    public bool AllProvidersFailed { get; init; }

    /// <summary>
    /// Triggered by user (for manual front-end reversals)
    /// </summary>
    public string? TriggeredBy { get; init; }
}

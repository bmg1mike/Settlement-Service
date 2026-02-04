namespace PayHub.Reconciler.Domain.Entities;

/// <summary>
/// Represents an exception identified during reconciliation that requires investigation
/// </summary>
public class ReconciliationException : BaseEntity
{
    private ReconciliationException() : base() { }

    public ReconciliationException(
        Guid reconciliationSessionId,
        string payHubReference,
        ReconciliationExceptionType exceptionType,
        string description,
        decimal amount,
        string? createdBy = null) : base()
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(payHubReference, nameof(payHubReference));
        ArgumentException.ThrowIfNullOrWhiteSpace(description, nameof(description));

        ReconciliationSessionId = reconciliationSessionId;
        PayHubReference = payHubReference;
        ExceptionType = exceptionType;
        Description = description;
        Amount = amount;
        Status = ExceptionStatus.Open;
        IdentifiedDate = DateTime.UtcNow;
        CreatedBy = createdBy;
    }

    /// <summary>
    /// Reconciliation session that identified this exception
    /// </summary>
    public Guid ReconciliationSessionId { get; private set; }

    /// <summary>
    /// PayHub reference
    /// </summary>
    public string PayHubReference { get; private set; } = string.Empty;

    /// <summary>
    /// Type of exception
    /// </summary>
    public ReconciliationExceptionType ExceptionType { get; private set; }

    /// <summary>
    /// Description of the exception
    /// </summary>
    public string Description { get; private set; } = string.Empty;

    /// <summary>
    /// Transaction amount involved
    /// </summary>
    public decimal Amount { get; private set; }

    /// <summary>
    /// Exception status
    /// </summary>
    public ExceptionStatus Status { get; private set; }

    /// <summary>
    /// When exception was identified
    /// </summary>
    public DateTime IdentifiedDate { get; private set; }

    /// <summary>
    /// When exception was resolved
    /// </summary>
    public DateTime? ResolvedDate { get; private set; }

    /// <summary>
    /// How the exception was resolved
    /// </summary>
    public string? ResolutionNotes { get; private set; }

    /// <summary>
    /// Who resolved the exception
    /// </summary>
    public string? ResolvedBy { get; private set; }

    /// <summary>
    /// Switch name
    /// </summary>
    public string? SwitchName { get; private set; }

    /// <summary>
    /// Switch reference
    /// </summary>
    public string? SwitchReference { get; private set; }

    /// <summary>
    /// PayHub status at time of exception
    /// </summary>
    public string? PayHubStatus { get; set; }

    /// <summary>
    /// Switch response code at time of exception
    /// </summary>
    public string? SwitchResponseCode { get; set; }

    /// <summary>
    /// Retry count for auto-resolution attempts
    /// </summary>
    public int RetryCount { get; private set; }

    /// <summary>
    /// Last retry date
    /// </summary>
    public DateTime? LastRetryDate { get; private set; }

    /// <summary>
    /// Navigation property to reconciliation session
    /// </summary>
    public ReconciliationSession? ReconciliationSession { get; private set; }

    public void MarkAsResolved(string resolutionNotes, string resolvedBy)
    {
        Status = ExceptionStatus.Resolved;
        ResolutionNotes = resolutionNotes;
        ResolvedBy = resolvedBy;
        ResolvedDate = DateTime.UtcNow;
        UpdateModified(resolvedBy);
    }

    public void MarkAsInvestigating()
    {
        Status = ExceptionStatus.UnderInvestigation;
        UpdateModified();
    }

    public void MarkAsEscalated(string escalationNotes)
    {
        Status = ExceptionStatus.Escalated;
        ResolutionNotes = escalationNotes;
        UpdateModified();
    }

    public void IncrementRetry()
    {
        RetryCount++;
        LastRetryDate = DateTime.UtcNow;
        UpdateModified();
    }
}

public enum ReconciliationExceptionType
{
    /// <summary>
    /// Duplicate settlement from switch for single transaction
    /// </summary>
    DuplicateSettlement = 0,

    /// <summary>
    /// Transaction not settled by switch after 24 hours
    /// </summary>
    UnsettledTransaction = 1,

    /// <summary>
    /// Auto-reversed but switch later settled
    /// </summary>
    ReversedButSettled = 2,

    /// <summary>
    /// Different response codes between bank and switch
    /// </summary>
    ResponseCodeMismatch = 3,

    /// <summary>
    /// Transaction successful but not in expected settlement cycle
    /// </summary>
    DelayedSettlement = 4,

    /// <summary>
    /// Missing GL entry for transaction
    /// </summary>
    MissingGLEntry = 5,

    /// <summary>
    /// GL amount doesn't match transaction amount
    /// </summary>
    GLAmountMismatch = 6,

    /// <summary>
    /// Transaction not found in PayHub but in settlement report
    /// </summary>
    MissingPayHubRecord = 7,

    /// <summary>
    /// Failed transaction not auto-reversed within 10 minutes
    /// </summary>
    LateReversal = 8,

    /// <summary>
    /// Unusually high number of reversals flagged for review
    /// </summary>
    HighReversalVolume = 9,

    /// <summary>
    /// Unknown or inconsistent status across systems
    /// </summary>
    InconsistentStatus = 10
}

public enum ExceptionStatus
{
    Open = 0,
    UnderInvestigation = 1,
    Resolved = 2,
    Escalated = 3,
    AutoRetrying = 4
}

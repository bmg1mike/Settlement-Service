namespace PayHub.Reconciler.Domain.Entities;

/// <summary>
/// Represents a per-session reconciliation cycle for a specific switch
/// </summary>
public class ReconciliationSession : BaseEntity
{
    private ReconciliationSession() : base() { }

    public ReconciliationSession(
        string switchName,
        string sessionId,
        DateTime sessionStartTime,
        DateTime sessionEndTime,
        string? createdBy = null) : base()
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(switchName, nameof(switchName));
        ArgumentException.ThrowIfNullOrWhiteSpace(sessionId, nameof(sessionId));

        SwitchName = switchName;
        SessionId = sessionId;
        SessionStartTime = sessionStartTime;
        SessionEndTime = sessionEndTime;
        ReconciliationStartTime = DateTime.UtcNow;
        Status = ReconciliationSessionStatus.InProgress;
        CreatedBy = createdBy;
    }

    /// <summary>
    /// Switch name (NIBSS, eTranzact, Interswitch, Moniepoint)
    /// </summary>
    public string SwitchName { get; private set; } = string.Empty;

    /// <summary>
    /// Session ID from the switch
    /// </summary>
    public string SessionId { get; private set; } = string.Empty;

    /// <summary>
    /// Session start time
    /// </summary>
    public DateTime SessionStartTime { get; private set; }

    /// <summary>
    /// Session end time
    /// </summary>
    public DateTime SessionEndTime { get; private set; }

    /// <summary>
    /// When reconciliation started
    /// </summary>
    public DateTime ReconciliationStartTime { get; private set; }

    /// <summary>
    /// When reconciliation completed
    /// </summary>
    public DateTime? ReconciliationEndTime { get; private set; }

    /// <summary>
    /// Reconciliation session status
    /// </summary>
    public ReconciliationSessionStatus Status { get; private set; }

    /// <summary>
    /// Total transactions expected in session
    /// </summary>
    public int TotalTransactionsExpected { get; private set; }

    /// <summary>
    /// Total transactions matched
    /// </summary>
    public int TotalTransactionsMatched { get; private set; }

    /// <summary>
    /// Total transactions with mismatches
    /// </summary>
    public int TotalTransactionsMismatched { get; private set; }

    /// <summary>
    /// Total transactions pending settlement
    /// </summary>
    public int TotalTransactionsPending { get; private set; }

    /// <summary>
    /// Total auto-reversals triggered
    /// </summary>
    public int TotalAutoReversals { get; private set; }

    /// <summary>
    /// Total failed reversals
    /// </summary>
    public int TotalFailedReversals { get; private set; }

    /// <summary>
    /// Settlement report file path
    /// </summary>
    public string? SettlementReportFilePath { get; private set; }

    /// <summary>
    /// SHA256 hash of settlement report file for idempotency
    /// </summary>
    public string? SettlementFileHash { get; private set; }

    /// <summary>
    /// Idempotency key for this reconciliation session
    /// Format: {SwitchName}_{SessionId}_{SettlementFileHash}
    /// </summary>
    public string IdempotencyKey { get; private set; } = string.Empty;

    /// <summary>
    /// GL report file path
    /// </summary>
    public string? GLReportFilePath { get; private set; }

    /// <summary>
    /// Whether settlement report is available
    /// </summary>
    public bool SettlementReportAvailable { get; private set; }

    /// <summary>
    /// Whether GL report is available
    /// </summary>
    public bool GLReportAvailable { get; private set; }

    /// <summary>
    /// Exception notes
    /// </summary>
    public string? ExceptionNotes { get; private set; }

    /// <summary>
    /// Total amount reconciled
    /// </summary>
    public decimal TotalAmountReconciled { get; private set; }

    /// <summary>
    /// Total amount pending
    /// </summary>
    public decimal TotalAmountPending { get; private set; }

    /// <summary>
    /// Total amount reversed
    /// </summary>
    public decimal TotalAmountReversed { get; private set; }

    public void UpdateSettlementReport(string filePath, string fileHash)
    {
        SettlementReportFilePath = filePath;
        SettlementFileHash = fileHash;
        SettlementReportAvailable = true;
        IdempotencyKey = $"{SwitchName}_{SessionId}_{fileHash}";
        UpdateModified();
    }

    public void UpdateGLReport(string filePath)
    {
        GLReportFilePath = filePath;
        GLReportAvailable = true;
        UpdateModified();
    }

    public void UpdateStatistics(
        int totalExpected,
        int matched,
        int mismatched,
        int pending,
        int autoReversals,
        int failedReversals,
        decimal amountReconciled,
        decimal amountPending,
        decimal amountReversed)
    {
        TotalTransactionsExpected = totalExpected;
        TotalTransactionsMatched = matched;
        TotalTransactionsMismatched = mismatched;
        TotalTransactionsPending = pending;
        TotalAutoReversals = autoReversals;
        TotalFailedReversals = failedReversals;
        TotalAmountReconciled = amountReconciled;
        TotalAmountPending = amountPending;
        TotalAmountReversed = amountReversed;
        UpdateModified();
    }

    public void MarkAsCompleted(string? completedBy = null)
    {
        Status = ReconciliationSessionStatus.Completed;
        ReconciliationEndTime = DateTime.UtcNow;
        UpdateModified(completedBy);
    }

    public void MarkAsFailed(string exceptionNotes, string? modifiedBy = null)
    {
        Status = ReconciliationSessionStatus.Failed;
        ExceptionNotes = exceptionNotes;
        ReconciliationEndTime = DateTime.UtcNow;
        UpdateModified(modifiedBy);
    }

    public void MarkAsPartial(string exceptionNotes, string? modifiedBy = null)
    {
        Status = ReconciliationSessionStatus.PartiallyCompleted;
        ExceptionNotes = exceptionNotes;
        ReconciliationEndTime = DateTime.UtcNow;
        UpdateModified(modifiedBy);
    }
}

public enum ReconciliationSessionStatus
{
    InProgress = 0,
    Completed = 1,
    PartiallyCompleted = 2,
    Failed = 3,
    Blocked = 4 // Blocked due to missing reports or GL integrity issues
}

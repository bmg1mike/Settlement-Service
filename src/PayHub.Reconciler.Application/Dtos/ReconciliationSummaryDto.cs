namespace PayHub.Reconciler.Application.Dtos;

/// <summary>
/// DTO for per-session reconciliation summary sent to Kafka for reporting
/// </summary>
public record ReconciliationSummaryDto
{
    /// <summary>
    /// Reconciliation session ID
    /// </summary>
    public required Guid ReconciliationSessionId { get; init; }

    /// <summary>
    /// Switch name
    /// </summary>
    public required string SwitchName { get; init; }

    /// <summary>
    /// Session ID from switch
    /// </summary>
    public required string SessionId { get; init; }

    /// <summary>
    /// Session start time
    /// </summary>
    public DateTime SessionStartTime { get; init; }

    /// <summary>
    /// Session end time
    /// </summary>
    public DateTime SessionEndTime { get; init; }

    /// <summary>
    /// Reconciliation completed datetime
    /// </summary>
    public DateTime ReconciliationCompletedDatetime { get; init; }

    /// <summary>
    /// Total transactions expected
    /// </summary>
    public int TotalTransactionsExpected { get; init; }

    /// <summary>
    /// Total transactions matched successfully
    /// </summary>
    public int TotalTransactionsMatched { get; init; }

    /// <summary>
    /// Total transactions with mismatches
    /// </summary>
    public int TotalTransactionsMismatched { get; init; }

    /// <summary>
    /// Total transactions pending settlement
    /// </summary>
    public int TotalTransactionsPending { get; init; }

    /// <summary>
    /// Total auto-reversals triggered
    /// </summary>
    public int TotalAutoReversals { get; init; }

    /// <summary>
    /// Total failed reversals
    /// </summary>
    public int TotalFailedReversals { get; init; }

    /// <summary>
    /// Total amount reconciled
    /// </summary>
    public decimal TotalAmountReconciled { get; init; }

    /// <summary>
    /// Total amount pending
    /// </summary>
    public decimal TotalAmountPending { get; init; }

    /// <summary>
    /// Total amount reversed
    /// </summary>
    public decimal TotalAmountReversed { get; init; }

    /// <summary>
    /// Reconciliation status
    /// </summary>
    public string ReconciliationStatus { get; init; } = "Completed";

    /// <summary>
    /// Exception count
    /// </summary>
    public int ExceptionCount { get; init; }

    /// <summary>
    /// Exception notes (if any)
    /// </summary>
    public string? ExceptionNotes { get; init; }

    /// <summary>
    /// Settlement report file path
    /// </summary>
    public string? SettlementReportFilePath { get; init; }

    /// <summary>
    /// GL report file path
    /// </summary>
    public string? GLReportFilePath { get; init; }

    /// <summary>
    /// Exceptions identified
    /// </summary>
    public List<ExceptionSummary> Exceptions { get; init; } = new();
}

/// <summary>
/// Summary of an exception for reporting
/// </summary>
public record ExceptionSummary
{
    public required string PayHubReference { get; init; }
    public required string ExceptionType { get; init; }
    public required string Description { get; init; }
    public decimal Amount { get; init; }
    public string? SwitchReference { get; init; }
}

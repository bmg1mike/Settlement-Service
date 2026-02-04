namespace PayHub.Reconciler.Domain.Entities;

/// <summary>
/// Represents a PayHub transaction record
/// </summary>
public class PayHubTransaction : BaseEntity
{
    /// <summary>
    /// Transaction Timestamp
    /// </summary>
    public DateTime TransactionTimestamp { get; private set; }

    /// <summary>
    /// PayHub reference
    /// </summary>
    public string PayHubReference { get; private set; } = string.Empty;

    /// <summary>
    /// Switch name (e.g., NIBSS, eTranzact, Interswitch, moniepoint)
    /// </summary>
    public string SwitchName { get; private set; } = string.Empty;

    /// <summary>
    /// Switch reference
    /// </summary>
    public string? SwitchReference { get; private set; }

    /// <summary>
    /// Channel
    /// </summary>
    public string? Channel { get; private set; }

    /// <summary>
    /// Sender name
    /// </summary>
    public string? SenderName { get; private set; }

    /// <summary>
    /// Sender account
    /// </summary>
    public string? SenderAccount { get; private set; }

    /// <summary>
    /// Sender Institution
    /// </summary>
    public string? SenderInstitution { get; private set; }

    /// <summary>
    /// Beneficiary account
    /// </summary>
    public string? BeneficiaryAccount { get; private set; }

    /// <summary>
    /// Beneficiary institution
    /// </summary>
    public string? BeneficiaryInstitution { get; private set; }

    /// <summary>
    /// PayHub status
    /// </summary>
    public string PayHubStatus { get; private set; } = string.Empty;

    /// <summary>
    /// Switch response code
    /// </summary>
    public string? SwitchResponseCode { get; private set; }

    /// <summary>
    /// Transaction datetime
    /// </summary>
    public DateTime TransactionDatetime { get; private set; }

    /// <summary>
    /// Reversed flag (yes/no)
    /// </summary>
    public bool IsReversed { get; private set; }

    /// <summary>
    /// Reversal status
    /// </summary>
    public string? ReversalStatus { get; private set; }

    /// <summary>
    /// Reversal datetime
    /// </summary>
    public DateTime? ReversalDatetime { get; private set; }

    /// <summary>
    /// Currency code (e.g., NGN, USD)
    /// </summary>
    public string Currency { get; private set; } = string.Empty;

    /// <summary>
    /// Total Debit
    /// </summary>
    public decimal TotalDebit { get; private set; }

    /// <summary>
    /// Principal Amount
    /// </summary>
    public decimal PrincipalAmount { get; private set; }

    /// <summary>
    /// Transaction Fee
    /// </summary>
    public decimal TransactionFee { get; private set; }

    /// <summary>
    /// VAT
    /// </summary>
    public decimal VAT { get; private set; }

    /// <summary>
    /// Other levy 1 EMT
    /// </summary>
    public decimal OtherLevy1EMT { get; private set; }

    /// <summary>
    /// Other levy 2
    /// </summary>
    public decimal OtherLevy2 { get; private set; }

    /// <summary>
    /// Session ID
    /// </summary>
    public string? SessionId { get; private set; }

    /// <summary>
    /// Switch response code narration
    /// </summary>
    public string? SwitchResponseCodeNarration { get; private set; }

    /// <summary>
    /// Senders BVN
    /// </summary>
    public string? SendersBVN { get; private set; }

    /// <summary>
    /// Customer ID
    /// </summary>
    public string? CustomerId { get; private set; }

    /// <summary>
    /// Branch Code
    /// </summary>
    public string? BranchCode { get; private set; }

    /// <summary>
    /// Whether the transaction has been reconciled with provider data
    /// </summary>
    public bool IsReconciled { get; private set; }

    /// <summary>
    /// Reconciliation description (provider response, match details, etc.)
    /// </summary>
    public string? ReconciliationDescription { get; private set; }

    /// <summary>
    /// Reconciliation session ID that reconciled this transaction
    /// </summary>
    public Guid? ReconciliationSessionId { get; private set; }

    /// <summary>
    /// Settlement file that this transaction was matched against
    /// </summary>
    public string? SettlementFileName { get; private set; }

    /// <summary>
    /// Whether transaction was auto-reversed
    /// </summary>
    public bool IsAutoReversed { get; private set; }

    /// <summary>
    /// Auto-reversal datetime (must be within 10 minutes per requirements)
    /// </summary>
    public DateTime? AutoReversalDateTime { get; private set; }

    /// <summary>
    /// Whether GL entry exists for this transaction
    /// </summary>
    public bool GLEntryExists { get; private set; }

    /// <summary>
    /// GL validation status
    /// </summary>
    public string? GLValidationStatus { get; private set; }

    /// <summary>
    /// Last reconciliation attempt datetime
    /// </summary>
    public DateTime? LastReconciliationAttempt { get; private set; }

    /// <summary>
    /// Number of reconciliation attempts
    /// </summary>
    public int ReconciliationAttemptCount { get; private set; }

    /// <summary>
    /// File processing record that imported this transaction
    /// </summary>
    public Guid? FileProcessingRecordId { get; private set; }

    /// <summary>
    /// Navigation property to the file processing record
    /// </summary>
    public FileProcessingRecord? FileProcessingRecord { get; private set; }

    /// <summary>
    /// Navigation property to reconciliation session
    /// </summary>
    public ReconciliationSession? ReconciliationSession { get; private set; }

    /// <summary>
    /// Private constructor for EF Core
    /// </summary>
    private PayHubTransaction() { }

    /// <summary>
    /// Creates a new PayHub transaction
    /// </summary>
    public static PayHubTransaction Create(
        string payHubReference,
        string switchName,
        DateTime transactionTimestamp,
        DateTime transactionDatetime,
        string currency,
        decimal totalDebit,
        decimal principalAmount,
        string payHubStatus,
        string? switchReference = null,
        string? channel = null,
        string? senderName = null,
        string? senderAccount = null,
        string? senderInstitution = null,
        string? beneficiaryAccount = null,
        string? beneficiaryInstitution = null,
        string? switchResponseCode = null,
        bool isReversed = false,
        string? reversalStatus = null,
        DateTime? reversalDatetime = null,
        decimal transactionFee = 0,
        decimal vat = 0,
        decimal otherLevy1EMT = 0,
        decimal otherLevy2 = 0,
        string? sessionId = null,
        string? switchResponseCodeNarration = null,
        string? sendersBVN = null,
        string? customerId = null,
        string? branchCode = null,
        Guid? fileProcessingRecordId = null)
    {
        if (string.IsNullOrWhiteSpace(payHubReference))
        {
            throw new ArgumentException("PayHub reference cannot be empty", nameof(payHubReference));
        }

        if (string.IsNullOrWhiteSpace(switchName))
        {
            throw new ArgumentException("Switch name cannot be empty", nameof(switchName));
        }

        if (string.IsNullOrWhiteSpace(currency))
        {
            throw new ArgumentException("Currency cannot be empty", nameof(currency));
        }

        if (string.IsNullOrWhiteSpace(payHubStatus))
        {
            throw new ArgumentException("PayHub status cannot be empty", nameof(payHubStatus));
        }

        return new PayHubTransaction
        {
            Id = Guid.NewGuid(),
            PayHubReference = payHubReference,
            SwitchName = switchName,
            TransactionTimestamp = transactionTimestamp,
            TransactionDatetime = transactionDatetime,
            Currency = currency.ToUpper(),
            TotalDebit = totalDebit,
            PrincipalAmount = principalAmount,
            PayHubStatus = payHubStatus,
            SwitchReference = switchReference,
            Channel = channel,
            SenderName = senderName,
            SenderAccount = senderAccount,
            SenderInstitution = senderInstitution,
            BeneficiaryAccount = beneficiaryAccount,
            BeneficiaryInstitution = beneficiaryInstitution,
            SwitchResponseCode = switchResponseCode,
            IsReversed = isReversed,
            ReversalStatus = reversalStatus,
            ReversalDatetime = reversalDatetime,
            TransactionFee = transactionFee,
            VAT = vat,
            OtherLevy1EMT = otherLevy1EMT,
            OtherLevy2 = otherLevy2,
            SessionId = sessionId,
            SwitchResponseCodeNarration = switchResponseCodeNarration,
            SendersBVN = sendersBVN,
            CustomerId = customerId,
            BranchCode = branchCode,
            FileProcessingRecordId = fileProcessingRecordId
        };
    }

    /// <summary>
    /// Updates the PayHub status
    /// </summary>
    public void UpdatePayHubStatus(string status)
    {
        PayHubStatus = status;
        DateModified = DateTimeOffset.UtcNow;
    }

    /// <summary>
    /// Updates the switch response
    /// </summary>
    public void UpdateSwitchResponse(string? responseCode, string? narration)
    {
        SwitchResponseCode = responseCode;
        SwitchResponseCodeNarration = narration;
        DateModified = DateTimeOffset.UtcNow;
    }

    /// <summary>
    /// Marks the transaction as reversed
    /// </summary>
    public void MarkAsReversed(string reversalStatus, DateTime reversalDatetime)
    {
        IsReversed = true;
        ReversalStatus = reversalStatus;
        ReversalDatetime = reversalDatetime;
        DateModified = DateTimeOffset.UtcNow;
    }

    /// <summary>
    /// Marks the transaction as reconciled
    /// </summary>
    public void MarkAsReconciled(string? reconciliationDescription = null, Guid? sessionId = null, string? settlementFileName = null)
    {
        IsReconciled = true;
        ReconciliationDescription = reconciliationDescription;
        ReconciliationSessionId = sessionId;
        SettlementFileName = settlementFileName;
        LastReconciliationAttempt = DateTime.UtcNow;
        ReconciliationAttemptCount++;
        DateModified = DateTimeOffset.UtcNow;
    }

    /// <summary>
    /// Marks the transaction as not reconciled
    /// </summary>
    public void MarkAsNotReconciled(string? reconciliationDescription = null)
    {
        IsReconciled = false;
        ReconciliationDescription = reconciliationDescription;
        LastReconciliationAttempt = DateTime.UtcNow;
        ReconciliationAttemptCount++;
        DateModified = DateTimeOffset.UtcNow;
    }

    /// <summary>
    /// Records auto-reversal (must be within 10 minutes per requirements)
    /// </summary>
    public void RecordAutoReversal()
    {
        IsAutoReversed = true;
        AutoReversalDateTime = DateTime.UtcNow;

        // Verify it's within 10 minutes of failure
        var timeSinceTransaction = DateTime.UtcNow - TransactionDatetime;
        if (timeSinceTransaction.TotalMinutes > 10)
        {
            // Log warning - this should trigger an exception
            ReconciliationDescription = $"LATE REVERSAL: Auto-reversed {timeSinceTransaction.TotalMinutes:F2} minutes after failure (exceeds 10 minute requirement)";
        }

        DateModified = DateTimeOffset.UtcNow;
    }

    /// <summary>
    /// Updates GL validation status
    /// </summary>
    public void UpdateGLValidation(bool entryExists, string validationStatus)
    {
        GLEntryExists = entryExists;
        GLValidationStatus = validationStatus;
        DateModified = DateTimeOffset.UtcNow;
    }

    /// <summary>
    /// Links transaction to reconciliation session
    /// </summary>
    public void LinkToReconciliationSession(Guid sessionId, string settlementFileName)
    {
        ReconciliationSessionId = sessionId;
        SettlementFileName = settlementFileName;
        DateModified = DateTimeOffset.UtcNow;
    }
}

/// <summary>
/// Transaction status enumeration
/// </summary>
public enum TransactionStatus
{
    Pending = 0,
    Processed = 1,
    Failed = 2,
    Reconciled = 3,
    Missing = 4,
    ProviderOnly = 5  // Transaction from provider file but not yet in PayHub system
}

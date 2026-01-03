namespace PayHub.Reconciler.Domain.Entities;

/// <summary>
/// Represents a PayHub transaction record
/// </summary>
public class PayHubTransaction : BaseEntity
{
    /// <summary>
    /// Unique transaction identifier
    /// </summary>
    public string TransactionId { get; private set; } = string.Empty;

    /// <summary>
    /// Transaction amount
    /// </summary>
    public decimal Amount { get; private set; }

    /// <summary>
    /// Currency code (e.g., NGN, USD)
    /// </summary>
    public string Currency { get; private set; } = string.Empty;

    /// <summary>
    /// Date and time when the transaction occurred
    /// </summary>
    public DateTime TransactionDate { get; private set; }

    /// <summary>
    /// Customer reference or identifier
    /// </summary>
    public string CustomerReference { get; private set; } = string.Empty;

    /// <summary>
    /// Transaction description
    /// </summary>
    public string? Description { get; private set; }

    /// <summary>
    /// Type of transaction (Credit, Debit, etc.)
    /// </summary>
    public string TransactionType { get; private set; } = string.Empty;

    /// <summary>
    /// Provider name (NIBSS, Interswitch, moniepoint, eTranzact)
    /// </summary>
    public string ProviderName { get; private set; } = string.Empty;

    /// <summary>
    /// Status of the transaction
    /// </summary>
    public string Status { get; private set; }

    /// <summary>
    /// Whether the transaction has been reconciled with provider data
    /// </summary>
    public bool IsReconciled { get; private set; }

    /// <summary>
    /// Reconciliation description (provider response, match details, etc.)
    /// </summary>
    public string? ReconciliationDescription { get; private set; }

    /// <summary>
    /// File processing record that imported this transaction
    /// </summary>
    public Guid? FileProcessingRecordId { get; private set; }

    /// <summary>
    /// Navigation property to the file processing record
    /// </summary>
    public FileProcessingRecord? FileProcessingRecord { get; private set; }

    /// <summary>
    /// Private constructor for EF Core
    /// </summary>
    private PayHubTransaction() { }

    /// <summary>
    /// Creates a new PayHub transaction
    /// </summary>
    public static PayHubTransaction Create(
        string transactionId,
        decimal amount,
        string currency,
        DateTime transactionDate,
        string customerReference,
        string? description,
        string transactionType,
        string providerName,
        Guid? fileProcessingRecordId = null,
        TransactionStatus status = TransactionStatus.Pending)
    {
        if (string.IsNullOrWhiteSpace(transactionId))
        {
            throw new ArgumentException("Transaction ID cannot be empty", nameof(transactionId));
        }

        if (amount < 0)
        {
            throw new ArgumentException("Amount cannot be negative", nameof(amount));
        }

        if (string.IsNullOrWhiteSpace(currency))
        {
            throw new ArgumentException("Currency cannot be empty", nameof(currency));
        }

        if (string.IsNullOrWhiteSpace(customerReference))
        {
            throw new ArgumentException("Customer reference cannot be empty", nameof(customerReference));
        }

        if (string.IsNullOrWhiteSpace(transactionType))
        {
            throw new ArgumentException("Transaction type cannot be empty", nameof(transactionType));
        }

        if (string.IsNullOrWhiteSpace(providerName))
        {
            throw new ArgumentException("Provider name cannot be empty", nameof(providerName));
        }

        return new PayHubTransaction
        {
            Id = Guid.NewGuid(),
            TransactionId = transactionId,
            Amount = amount,
            Currency = currency.ToUpper(),
            TransactionDate = transactionDate,
            CustomerReference = customerReference,
            Description = description,
            TransactionType = transactionType,
            ProviderName = providerName,
            Status = status.ToString(),
            FileProcessingRecordId = fileProcessingRecordId
        };
    }

    /// <summary>
    /// Updates the transaction status
    /// </summary>
    public void UpdateStatus(TransactionStatus status)
    {
        Status = status.ToString();
        DateModified = DateTimeOffset.UtcNow;
    }

    /// <summary>
    /// Updates the description
    /// </summary>
    public void UpdateDescription(string? description)
    {
        Description = description;
        DateModified = DateTimeOffset.UtcNow;
    }

    /// <summary>
    /// Marks the transaction as processed
    /// </summary>
    public void MarkAsProcessed()
    {
        Status = TransactionStatus.Processed.ToString();
        DateModified = DateTimeOffset.UtcNow;
    }

    /// <summary>
    /// Marks the transaction as failed
    /// </summary>
    public void MarkAsFailed()
    {
        Status = TransactionStatus.Failed.ToString();
        DateModified = DateTimeOffset.UtcNow;
    }

    /// <summary>
    /// Marks the transaction as reconciled
    /// </summary>
    public void MarkAsReconciled(string? reconciliationDescription = null)
    {
        IsReconciled = true;
        ReconciliationDescription = reconciliationDescription;
        DateModified = DateTimeOffset.UtcNow;
    }

    /// <summary>
    /// Marks the transaction as not reconciled
    /// </summary>
    public void MarkAsNotReconciled(string? reconciliationDescription = null)
    {
        IsReconciled = false;
        ReconciliationDescription = reconciliationDescription;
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

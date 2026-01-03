namespace PayHub.Reconciler.Domain.Entities;

/// <summary>
/// Represents a reconciliation record extracted from provider files
/// </summary>
public class ReconciliationRecord : BaseEntity
{
    private ReconciliationRecord() : base() { }

    public ReconciliationRecord(
        Guid fileProcessingRecordId,
        string transactionId,
        string providerName,
        decimal amount,
        string currency,
        DateTimeOffset transactionDate,
        string? createdBy = null) : base()
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(transactionId, nameof(transactionId));
        ArgumentException.ThrowIfNullOrWhiteSpace(providerName, nameof(providerName));
        ArgumentException.ThrowIfNullOrWhiteSpace(currency, nameof(currency));

        FileProcessingRecordId = fileProcessingRecordId;
        TransactionId = transactionId;
        ProviderName = providerName;
        Amount = amount;
        Currency = currency;
        TransactionDate = transactionDate;
        ReconciliationStatus = ReconciliationStatus.Unreconciled;
        CreatedBy = createdBy;
    }

    public Guid FileProcessingRecordId { get; private set; }
    public string TransactionId { get; private set; } = string.Empty;
    public string ProviderName { get; private set; } = string.Empty;
    public decimal Amount { get; private set; }
    public string Currency { get; private set; } = string.Empty;
    public DateTimeOffset TransactionDate { get; private set; }
    public ReconciliationStatus ReconciliationStatus { get; private set; }
    public string? CustomerReference { get; private set; }
    public string? Description { get; private set; }
    public string? AdditionalData { get; private set; }
    public DateTimeOffset? ReconciledDate { get; private set; }
    public string? ReconciledBy { get; private set; }

    public void UpdateReconciliationStatus(ReconciliationStatus status, string? reconciledBy = null)
    {
        ReconciliationStatus = status;

        if (status == ReconciliationStatus.Reconciled)
        {
            ReconciledDate = DateTimeOffset.UtcNow;
            ReconciledBy = reconciledBy;
        }

        UpdateModified(reconciledBy);
    }

    public void UpdateCustomerReference(string customerReference)
    {
        CustomerReference = customerReference;
        UpdateModified();
    }

    public void UpdateDescription(string description)
    {
        Description = description;
        UpdateModified();
    }

    public void UpdateAdditionalData(string additionalData)
    {
        AdditionalData = additionalData;
        UpdateModified();
    }
}

public enum ReconciliationStatus
{
    Unreconciled = 0,
    Reconciled = 1,
    PartiallyReconciled = 2,
    Disputed = 3,
    Reversed = 4
}

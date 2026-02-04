using PayHub.Reconciler.Domain.Entities;

namespace PayHub.Reconciler.Domain.Interfaces;

/// <summary>
/// Repository interface for PayHub transaction operations
/// </summary>
public interface IPayHubTransactionRepository
{
    /// <summary>
    /// Creates a new PayHub transaction
    /// </summary>
    Task<PayHubTransaction> CreateAsync(PayHubTransaction transaction, CancellationToken cancellationToken = default);

    /// <summary>
    /// Creates multiple PayHub transactions in bulk
    /// </summary>
    Task<IEnumerable<PayHubTransaction>> CreateBulkAsync(IEnumerable<PayHubTransaction> transactions, CancellationToken cancellationToken = default);

    /// <summary>
    /// Gets a transaction by its unique ID
    /// </summary>
    Task<PayHubTransaction?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);

    /// <summary>
    /// Gets a transaction by its transaction ID
    /// </summary>
    Task<PayHubTransaction?> GetByTransactionIdAsync(string transactionId, CancellationToken cancellationToken = default);

    /// <summary>
    /// Gets a transaction by its PayHub reference
    /// </summary>
    Task<PayHubTransaction?> GetByPayHubReferenceAsync(string payHubReference, CancellationToken cancellationToken = default);

    /// <summary>
    /// Gets transactions by provider name
    /// </summary>
    Task<IEnumerable<PayHubTransaction>> GetByProviderAsync(string providerName, CancellationToken cancellationToken = default);

    /// <summary>
    /// Gets transactions by status
    /// </summary>
    Task<IEnumerable<PayHubTransaction>> GetByStatusAsync(TransactionStatus status, CancellationToken cancellationToken = default);

    /// <summary>
    /// Gets transactions by date range
    /// </summary>
    Task<IEnumerable<PayHubTransaction>> GetByDateRangeAsync(DateTime startDate, DateTime endDate, CancellationToken cancellationToken = default);

    /// <summary>
    /// Gets transactions by customer reference
    /// </summary>
    Task<IEnumerable<PayHubTransaction>> GetByCustomerReferenceAsync(string customerReference, CancellationToken cancellationToken = default);

    /// <summary>
    /// Gets transactions for a specific file processing record
    /// </summary>
    Task<IEnumerable<PayHubTransaction>> GetByFileProcessingRecordIdAsync(Guid fileProcessingRecordId, CancellationToken cancellationToken = default);

    /// <summary>
    /// Updates an existing transaction
    /// </summary>
    Task<PayHubTransaction> UpdateAsync(PayHubTransaction transaction, CancellationToken cancellationToken = default);

    /// <summary>
    /// Deletes a transaction (soft delete)
    /// </summary>
    Task DeleteAsync(Guid id, CancellationToken cancellationToken = default);

    /// <summary>
    /// Checks if a transaction with the given transaction ID already exists
    /// </summary>
    Task<bool> ExistsAsync(string transactionId, CancellationToken cancellationToken = default);

    /// <summary>
    /// Searches for transactions matching criteria (amount, date range, account reference, statuses)
    /// </summary>
    Task<IEnumerable<PayHubTransaction>> SearchAsync(
        decimal? amount = null,
        DateTime? startDate = null,
        DateTime? endDate = null,
        string? accountReference = null,
        IEnumerable<TransactionStatus>? statuses = null,
        string? excludeProviderName = null,
        CancellationToken cancellationToken = default);
}

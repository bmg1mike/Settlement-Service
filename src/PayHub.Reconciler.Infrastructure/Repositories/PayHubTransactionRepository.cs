using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using PayHub.Reconciler.Domain.Entities;
using PayHub.Reconciler.Domain.Interfaces;
using PayHub.Reconciler.Infrastructure.Persistence;

namespace PayHub.Reconciler.Infrastructure.Repositories;

/// <summary>
/// Repository implementation for PayHub transaction operations
/// </summary>
public class PayHubTransactionRepository : IPayHubTransactionRepository
{
    private readonly AppDbContext _context;
    private readonly ILogger<PayHubTransactionRepository> _logger;

    public PayHubTransactionRepository(
        AppDbContext context,
        ILogger<PayHubTransactionRepository> logger)
    {
        _context = context;
        _logger = logger;
    }

    public async Task<PayHubTransaction> CreateAsync(PayHubTransaction transaction, CancellationToken cancellationToken = default)
    {
        _context.PayHubTransactions.Add(transaction);
        await _context.SaveChangesAsync(cancellationToken);
        _logger.LogInformation("Created PayHub transaction: {PayHubReference}", transaction.PayHubReference);
        return transaction;
    }

    public async Task<IEnumerable<PayHubTransaction>> CreateBulkAsync(IEnumerable<PayHubTransaction> transactions, CancellationToken cancellationToken = default)
    {
        var transactionList = transactions.ToList();
        _context.PayHubTransactions.AddRange(transactionList);
        await _context.SaveChangesAsync(cancellationToken);
        _logger.LogInformation("Created {Count} PayHub transactions in bulk", transactionList.Count);
        return transactionList;
    }

    public async Task<PayHubTransaction?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        return await _context.PayHubTransactions
            .Include(t => t.FileProcessingRecord)
            .FirstOrDefaultAsync(t => t.Id == id, cancellationToken);
    }

    public async Task<PayHubTransaction?> GetByTransactionIdAsync(string transactionId, CancellationToken cancellationToken = default)
    {
        return await _context.PayHubTransactions
            .Include(t => t.FileProcessingRecord)
            .FirstOrDefaultAsync(t => t.PayHubReference == transactionId, cancellationToken);
    }

    public async Task<PayHubTransaction?> GetByPayHubReferenceAsync(string payHubReference, CancellationToken cancellationToken = default)
    {
        return await _context.PayHubTransactions
            .Include(t => t.FileProcessingRecord)
            .FirstOrDefaultAsync(t => t.PayHubReference == payHubReference, cancellationToken);
    }

    public async Task<IEnumerable<PayHubTransaction>> GetByProviderAsync(string providerName, CancellationToken cancellationToken = default)
    {
        return await _context.PayHubTransactions
            .Include(t => t.FileProcessingRecord)
            .Where(t => t.SwitchName == providerName)
            .OrderByDescending(t => t.TransactionDatetime)
            .ToListAsync(cancellationToken);
    }

    public async Task<IEnumerable<PayHubTransaction>> GetByStatusAsync(TransactionStatus status, CancellationToken cancellationToken = default)
    {
        return await _context.PayHubTransactions
            .Include(t => t.FileProcessingRecord)
            .Where(t => t.PayHubStatus == status.ToString())
            .OrderByDescending(t => t.DateCreated)
            .ToListAsync(cancellationToken);
    }

    public async Task<IEnumerable<PayHubTransaction>> GetByDateRangeAsync(DateTime startDate, DateTime endDate, CancellationToken cancellationToken = default)
    {
        return await _context.PayHubTransactions
            .Include(t => t.FileProcessingRecord)
            .Where(t => t.TransactionDatetime >= startDate && t.TransactionDatetime <= endDate)
            .OrderByDescending(t => t.TransactionDatetime)
            .ToListAsync(cancellationToken);
    }

    public async Task<IEnumerable<PayHubTransaction>> GetByCustomerReferenceAsync(string customerReference, CancellationToken cancellationToken = default)
    {
        return await _context.PayHubTransactions
            .Include(t => t.FileProcessingRecord)
            .Where(t => t.BeneficiaryAccount == customerReference || t.SenderAccount == customerReference)
            .OrderByDescending(t => t.TransactionDatetime)
            .ToListAsync(cancellationToken);
    }

    public async Task<IEnumerable<PayHubTransaction>> GetByFileProcessingRecordIdAsync(Guid fileProcessingRecordId, CancellationToken cancellationToken = default)
    {
        return await _context.PayHubTransactions
            .Where(t => t.FileProcessingRecordId == fileProcessingRecordId)
            .OrderBy(t => t.TransactionDatetime)
            .ToListAsync(cancellationToken);
    }

    public async Task<PayHubTransaction> UpdateAsync(PayHubTransaction transaction, CancellationToken cancellationToken = default)
    {
        _context.PayHubTransactions.Update(transaction);
        await _context.SaveChangesAsync(cancellationToken);
        _logger.LogInformation("Updated PayHub transaction: {PayHubReference}", transaction.PayHubReference);
        return transaction;
    }

    public async Task DeleteAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var transaction = await GetByIdAsync(id, cancellationToken);
        if (transaction != null)
        {
            transaction.Delete();
            await _context.SaveChangesAsync(cancellationToken);
            _logger.LogInformation("Deleted PayHub transaction: {PayHubReference}", transaction.PayHubReference);
        }
    }

    public async Task<bool> ExistsAsync(string transactionId, CancellationToken cancellationToken = default)
    {
        return await _context.PayHubTransactions
            .AnyAsync(t => t.PayHubReference == transactionId, cancellationToken);
    }

    public async Task<IEnumerable<PayHubTransaction>> SearchAsync(
        decimal? amount = null,
        DateTime? startDate = null,
        DateTime? endDate = null,
        string? accountReference = null,
        IEnumerable<TransactionStatus>? statuses = null,
        string? excludeProviderName = null,
        CancellationToken cancellationToken = default)
    {
        var query = _context.PayHubTransactions.AsQueryable();

        // Filter by date range
        if (startDate.HasValue && endDate.HasValue)
        {
            query = query.Where(t => t.TransactionDatetime >= startDate.Value && t.TransactionDatetime <= endDate.Value);
        }

        // Filter by amount (within 1 cent tolerance)
        if (amount.HasValue)
        {
            var minAmount = amount.Value - 0.01m;
            var maxAmount = amount.Value + 0.01m;
            query = query.Where(t => t.TotalDebit >= minAmount && t.TotalDebit <= maxAmount);
        }

        // Filter by account reference (contains)
        if (!string.IsNullOrWhiteSpace(accountReference))
        {
            query = query.Where(t => (t.BeneficiaryAccount != null && t.BeneficiaryAccount.Contains(accountReference)) ||
                                     (t.SenderAccount != null && t.SenderAccount.Contains(accountReference)));
        }

        // Filter by statuses
        if (statuses != null && statuses.Any())
        {
            var statusStrings = statuses.Select(s => s.ToString()).ToList();
            query = query.Where(t => statusStrings.Contains(t.PayHubStatus));
        }

        // Exclude specific provider
        if (!string.IsNullOrWhiteSpace(excludeProviderName))
        {
            query = query.Where(t => t.SwitchName != excludeProviderName);
        }

        return await query
            .OrderByDescending(t => t.TransactionDatetime)
            .ToListAsync(cancellationToken);
    }
}

using Microsoft.EntityFrameworkCore;
using PayHub.Reconciler.Domain.Entities;
using PayHub.Reconciler.Domain.Interfaces;
using PayHub.Reconciler.Infrastructure.Persistence;

namespace PayHub.Reconciler.Infrastructure.Repositories;

/// <summary>
/// Repository implementation for ReconciliationRecord entity
/// </summary>
public class ReconciliationRepository : IReconciliationRepository
{
    private readonly AppDbContext _context;

    public ReconciliationRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<ReconciliationRecord?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        return await _context.ReconciliationRecords
            .Where(r => !r.IsDeleted)
            .FirstOrDefaultAsync(r => r.Id == id, cancellationToken);
    }

    public async Task<ReconciliationRecord?> GetByTransactionIdAsync(string transactionId, string providerName, CancellationToken cancellationToken = default)
    {
        return await _context.ReconciliationRecords
            .Where(r => !r.IsDeleted)
            .FirstOrDefaultAsync(r => r.TransactionId == transactionId && r.ProviderName == providerName, cancellationToken);
    }

    public async Task<IEnumerable<ReconciliationRecord>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        return await _context.ReconciliationRecords
            .Where(r => !r.IsDeleted)
            .OrderByDescending(r => r.TransactionDate)
            .ToListAsync(cancellationToken);
    }

    public async Task<IEnumerable<ReconciliationRecord>> GetByStatusAsync(ReconciliationStatus status, CancellationToken cancellationToken = default)
    {
        return await _context.ReconciliationRecords
            .Where(r => !r.IsDeleted && r.ReconciliationStatus == status)
            .OrderByDescending(r => r.TransactionDate)
            .ToListAsync(cancellationToken);
    }

    public async Task<IEnumerable<ReconciliationRecord>> GetByFileProcessingRecordIdAsync(Guid fileProcessingRecordId, CancellationToken cancellationToken = default)
    {
        return await _context.ReconciliationRecords
            .Where(r => !r.IsDeleted && r.FileProcessingRecordId == fileProcessingRecordId)
            .OrderByDescending(r => r.TransactionDate)
            .ToListAsync(cancellationToken);
    }

    public async Task<IEnumerable<ReconciliationRecord>> GetByProviderAsync(string providerName, CancellationToken cancellationToken = default)
    {
        return await _context.ReconciliationRecords
            .Where(r => !r.IsDeleted && r.ProviderName == providerName)
            .OrderByDescending(r => r.TransactionDate)
            .ToListAsync(cancellationToken);
    }

    public async Task<ReconciliationRecord> CreateAsync(ReconciliationRecord record, CancellationToken cancellationToken = default)
    {
        _context.ReconciliationRecords.Add(record);
        await _context.SaveChangesAsync(cancellationToken);
        return record;
    }

    public async Task<IEnumerable<ReconciliationRecord>> CreateBulkAsync(IEnumerable<ReconciliationRecord> records, CancellationToken cancellationToken = default)
    {
        var recordsList = records.ToList();
        await _context.ReconciliationRecords.AddRangeAsync(recordsList, cancellationToken);
        await _context.SaveChangesAsync(cancellationToken);
        return recordsList;
    }

    public async Task<ReconciliationRecord> UpdateAsync(ReconciliationRecord record, CancellationToken cancellationToken = default)
    {
        _context.Entry(record).State = EntityState.Modified;
        await _context.SaveChangesAsync(cancellationToken);
        return record;
    }
}

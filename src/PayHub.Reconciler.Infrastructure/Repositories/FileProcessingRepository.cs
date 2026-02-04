using Microsoft.EntityFrameworkCore;
using PayHub.Reconciler.Domain.Entities;
using PayHub.Reconciler.Domain.Interfaces;
using PayHub.Reconciler.Infrastructure.Persistence;

namespace PayHub.Reconciler.Infrastructure.Repositories;

/// <summary>
/// Repository implementation for FileProcessingRecord entity
/// </summary>
public class FileProcessingRepository : IFileProcessingRepository
{
    private readonly AppDbContext _context;

    public FileProcessingRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<FileProcessingRecord?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        return await _context.FileProcessingRecords
            .Where(f => !f.IsDeleted)
            .FirstOrDefaultAsync(f => f.Id == id, cancellationToken);
    }

    public async Task<FileProcessingRecord?> GetByFileNameAsync(string fileName, CancellationToken cancellationToken = default)
    {
        return await _context.FileProcessingRecords
            .Where(f => !f.IsDeleted)
            .FirstOrDefaultAsync(f => f.FileName == fileName, cancellationToken);
    }

    public async Task<FileProcessingRecord?> GetByIdempotencyKeyAsync(string idempotencyKey, CancellationToken cancellationToken = default)
    {
        return await _context.FileProcessingRecords
            .Where(f => !f.IsDeleted)
            .FirstOrDefaultAsync(f => f.IdempotencyKey == idempotencyKey, cancellationToken);
    }

    public async Task<FileProcessingRecord?> GetByFileHashAsync(string fileHash, CancellationToken cancellationToken = default)
    {
        return await _context.FileProcessingRecords
            .Where(f => !f.IsDeleted)
            .FirstOrDefaultAsync(f => f.FileHash == fileHash, cancellationToken);
    }

    public async Task<IEnumerable<FileProcessingRecord>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        return await _context.FileProcessingRecords
            .Where(f => !f.IsDeleted)
            .OrderByDescending(f => f.ReceivedDate)
            .ToListAsync(cancellationToken);
    }

    public async Task<IEnumerable<FileProcessingRecord>> GetByStatusAsync(FileProcessingStatus status, CancellationToken cancellationToken = default)
    {
        return await _context.FileProcessingRecords
            .Where(f => !f.IsDeleted && f.Status == status)
            .OrderByDescending(f => f.ReceivedDate)
            .ToListAsync(cancellationToken);
    }

    public async Task<IEnumerable<FileProcessingRecord>> GetPendingRetryAsync(CancellationToken cancellationToken = default)
    {
        return await _context.FileProcessingRecords
            .Where(f => !f.IsDeleted && (f.Status == FileProcessingStatus.Failed || f.Status == FileProcessingStatus.Retrying))
            .OrderBy(f => f.RetryCount)
            .ThenBy(f => f.DateModified)
            .ToListAsync(cancellationToken);
    }

    public async Task<FileProcessingRecord> CreateAsync(FileProcessingRecord record, CancellationToken cancellationToken = default)
    {
        _context.FileProcessingRecords.Add(record);
        await _context.SaveChangesAsync(cancellationToken);
        return record;
    }

    public async Task<FileProcessingRecord> UpdateAsync(FileProcessingRecord record, CancellationToken cancellationToken = default)
    {
        _context.Entry(record).State = EntityState.Modified;
        await _context.SaveChangesAsync(cancellationToken);
        return record;
    }

    public async Task<bool> ExistsAsync(string fileName, CancellationToken cancellationToken = default)
    {
        return await _context.FileProcessingRecords
            .Where(f => !f.IsDeleted)
            .AnyAsync(f => f.FileName == fileName, cancellationToken);
    }
}

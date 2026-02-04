using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using PayHub.Reconciler.Domain.Entities;
using PayHub.Reconciler.Domain.Interfaces;
using PayHub.Reconciler.Infrastructure.Persistence;

namespace PayHub.Reconciler.Infrastructure.Repositories;

/// <summary>
/// Repository implementation for ReconciliationException entity
/// </summary>
public class ReconciliationExceptionRepository : IReconciliationExceptionRepository
{
    private readonly AppDbContext _context;
    private readonly ILogger<ReconciliationExceptionRepository> _logger;

    public ReconciliationExceptionRepository(
        AppDbContext context,
        ILogger<ReconciliationExceptionRepository> logger)
    {
        _context = context;
        _logger = logger;
    }

    public async Task<ReconciliationException?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        return await _context.ReconciliationExceptions
            .Include(e => e.ReconciliationSession)
            .FirstOrDefaultAsync(e => e.Id == id, cancellationToken);
    }

    public async Task<IEnumerable<ReconciliationException>> GetBySessionAsync(Guid sessionId, CancellationToken cancellationToken = default)
    {
        return await _context.ReconciliationExceptions
            .Where(e => e.ReconciliationSessionId == sessionId)
            .OrderByDescending(e => e.IdentifiedDate)
            .ToListAsync(cancellationToken);
    }

    public async Task<IEnumerable<ReconciliationException>> GetByPayHubReferenceAsync(string payHubReference, CancellationToken cancellationToken = default)
    {
        return await _context.ReconciliationExceptions
            .Where(e => e.PayHubReference == payHubReference)
            .OrderByDescending(e => e.IdentifiedDate)
            .ToListAsync(cancellationToken);
    }

    public async Task<IEnumerable<ReconciliationException>> GetByTypeAsync(ReconciliationExceptionType exceptionType, CancellationToken cancellationToken = default)
    {
        return await _context.ReconciliationExceptions
            .Where(e => e.ExceptionType == exceptionType)
            .OrderByDescending(e => e.IdentifiedDate)
            .ToListAsync(cancellationToken);
    }

    public async Task<IEnumerable<ReconciliationException>> GetByStatusAsync(ExceptionStatus status, CancellationToken cancellationToken = default)
    {
        return await _context.ReconciliationExceptions
            .Where(e => e.Status == status)
            .OrderByDescending(e => e.IdentifiedDate)
            .ToListAsync(cancellationToken);
    }

    public async Task<IEnumerable<ReconciliationException>> GetOpenExceptionsAsync(CancellationToken cancellationToken = default)
    {
        return await _context.ReconciliationExceptions
            .Where(e => e.Status == ExceptionStatus.Open || e.Status == ExceptionStatus.UnderInvestigation || e.Status == ExceptionStatus.AutoRetrying)
            .OrderByDescending(e => e.IdentifiedDate)
            .ToListAsync(cancellationToken);
    }

    public async Task<IEnumerable<ReconciliationException>> GetByDateRangeAsync(DateTime startDate, DateTime endDate, CancellationToken cancellationToken = default)
    {
        return await _context.ReconciliationExceptions
            .Where(e => e.IdentifiedDate >= startDate && e.IdentifiedDate <= endDate)
            .OrderByDescending(e => e.IdentifiedDate)
            .ToListAsync(cancellationToken);
    }

    public async Task<ReconciliationException> CreateAsync(ReconciliationException exception, CancellationToken cancellationToken = default)
    {
        _context.ReconciliationExceptions.Add(exception);
        await _context.SaveChangesAsync(cancellationToken);

        _logger.LogInformation(
            "Created reconciliation exception: PayHubReference={PayHubReference}, Type={ExceptionType}",
            exception.PayHubReference,
            exception.ExceptionType);

        return exception;
    }

    public async Task<ReconciliationException> UpdateAsync(ReconciliationException exception, CancellationToken cancellationToken = default)
    {
        _context.ReconciliationExceptions.Update(exception);
        await _context.SaveChangesAsync(cancellationToken);

        _logger.LogInformation(
            "Updated reconciliation exception: Id={Id}, Status={Status}",
            exception.Id,
            exception.Status);

        return exception;
    }

    public async Task<bool> DeleteAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var exception = await _context.ReconciliationExceptions.FindAsync(new object[] { id }, cancellationToken);
        if (exception == null)
        {
            return false;
        }

        _context.ReconciliationExceptions.Remove(exception);
        await _context.SaveChangesAsync(cancellationToken);

        _logger.LogInformation("Deleted reconciliation exception: Id={Id}", id);

        return true;
    }
}

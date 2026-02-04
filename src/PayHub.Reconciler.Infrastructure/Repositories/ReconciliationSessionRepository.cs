using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using PayHub.Reconciler.Domain.Entities;
using PayHub.Reconciler.Domain.Interfaces;
using PayHub.Reconciler.Infrastructure.Persistence;

namespace PayHub.Reconciler.Infrastructure.Repositories;

/// <summary>
/// Repository implementation for ReconciliationSession entity
/// </summary>
public class ReconciliationSessionRepository : IReconciliationSessionRepository
{
    private readonly AppDbContext _context;
    private readonly ILogger<ReconciliationSessionRepository> _logger;

    public ReconciliationSessionRepository(
        AppDbContext context,
        ILogger<ReconciliationSessionRepository> logger)
    {
        _context = context;
        _logger = logger;
    }

    public async Task<ReconciliationSession?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        return await _context.ReconciliationSessions
            .FirstOrDefaultAsync(s => s.Id == id, cancellationToken);
    }

    public async Task<ReconciliationSession?> GetBySessionIdAsync(string switchName, string sessionId, CancellationToken cancellationToken = default)
    {
        return await _context.ReconciliationSessions
            .FirstOrDefaultAsync(s => s.SwitchName == switchName && s.SessionId == sessionId, cancellationToken);
    }

    public async Task<ReconciliationSession?> GetByIdempotencyKeyAsync(string idempotencyKey, CancellationToken cancellationToken = default)
    {
        return await _context.ReconciliationSessions
            .FirstOrDefaultAsync(s => s.IdempotencyKey == idempotencyKey, cancellationToken);
    }

    public async Task<IEnumerable<ReconciliationSession>> GetBySwitchAsync(string switchName, CancellationToken cancellationToken = default)
    {
        return await _context.ReconciliationSessions
            .Where(s => s.SwitchName == switchName)
            .OrderByDescending(s => s.SessionStartTime)
            .ToListAsync(cancellationToken);
    }

    public async Task<IEnumerable<ReconciliationSession>> GetByDateRangeAsync(DateTime startDate, DateTime endDate, CancellationToken cancellationToken = default)
    {
        return await _context.ReconciliationSessions
            .Where(s => s.SessionStartTime >= startDate && s.SessionStartTime <= endDate)
            .OrderByDescending(s => s.SessionStartTime)
            .ToListAsync(cancellationToken);
    }

    public async Task<IEnumerable<ReconciliationSession>> GetPendingSessionsAsync(CancellationToken cancellationToken = default)
    {
        return await _context.ReconciliationSessions
            .Where(s => s.Status == ReconciliationSessionStatus.InProgress)
            .OrderBy(s => s.SessionStartTime)
            .ToListAsync(cancellationToken);
    }

    public async Task<ReconciliationSession> CreateAsync(ReconciliationSession session, CancellationToken cancellationToken = default)
    {
        _context.ReconciliationSessions.Add(session);
        await _context.SaveChangesAsync(cancellationToken);

        _logger.LogInformation(
            "Created reconciliation session: Switch={SwitchName}, SessionId={SessionId}",
            session.SwitchName,
            session.SessionId);

        return session;
    }

    public async Task<ReconciliationSession> UpdateAsync(ReconciliationSession session, CancellationToken cancellationToken = default)
    {
        _context.ReconciliationSessions.Update(session);
        await _context.SaveChangesAsync(cancellationToken);

        _logger.LogInformation(
            "Updated reconciliation session: Id={Id}, Status={Status}",
            session.Id,
            session.Status);

        return session;
    }

    public async Task<bool> DeleteAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var session = await _context.ReconciliationSessions.FindAsync(new object[] { id }, cancellationToken);
        if (session == null)
        {
            return false;
        }

        _context.ReconciliationSessions.Remove(session);
        await _context.SaveChangesAsync(cancellationToken);

        _logger.LogInformation("Deleted reconciliation session: Id={Id}", id);

        return true;
    }

    public async Task<bool> ExistsAsync(string switchName, string sessionId, CancellationToken cancellationToken = default)
    {
        return await _context.ReconciliationSessions
            .AnyAsync(s => s.SwitchName == switchName && s.SessionId == sessionId, cancellationToken);
    }
}

using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using PayHub.Reconciler.Domain.Entities;
using PayHub.Reconciler.Domain.Interfaces;
using PayHub.Reconciler.Infrastructure.Persistence;

namespace PayHub.Reconciler.Infrastructure.Repositories;

/// <summary>
/// Repository implementation for ReversalRequest entity
/// </summary>
public class ReversalRequestRepository : IReversalRequestRepository
{
    private readonly AppDbContext _context;
    private readonly ILogger<ReversalRequestRepository> _logger;

    public ReversalRequestRepository(
        AppDbContext context,
        ILogger<ReversalRequestRepository> logger)
    {
        _context = context;
        _logger = logger;
    }

    public async Task<ReversalRequest?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        return await _context.ReversalRequests
            .Include(r => r.ReconciliationSession)
            .FirstOrDefaultAsync(r => r.Id == id, cancellationToken);
    }

    public async Task<ReversalRequest?> GetByPayHubReferenceAsync(string payHubReference, CancellationToken cancellationToken = default)
    {
        return await _context.ReversalRequests
            .Include(r => r.ReconciliationSession)
            .FirstOrDefaultAsync(r => r.PayHubReference == payHubReference, cancellationToken);
    }

    public async Task<ReversalRequest?> GetByIdempotencyKeyAsync(string idempotencyKey, CancellationToken cancellationToken = default)
    {
        return await _context.ReversalRequests
            .Include(r => r.ReconciliationSession)
            .FirstOrDefaultAsync(r => r.IdempotencyKey == idempotencyKey, cancellationToken);
    }

    public async Task<IEnumerable<ReversalRequest>> GetPendingReversalsAsync(CancellationToken cancellationToken = default)
    {
        return await _context.ReversalRequests
            .Where(r => r.Status == ReversalStatus.Pending)
            .OrderBy(r => r.RequestedDate)
            .ToListAsync(cancellationToken);
    }

    public async Task<IEnumerable<ReversalRequest>> GetRetryableReversalsAsync(CancellationToken cancellationToken = default)
    {
        return await _context.ReversalRequests
            .Where(r => r.Status == ReversalStatus.Failed && r.RetryCount < r.MaxRetries)
            .OrderBy(r => r.RequestedDate)
            .ToListAsync(cancellationToken);
    }

    public async Task<IEnumerable<ReversalRequest>> GetUrgentReversalsAsync(CancellationToken cancellationToken = default)
    {
        return await _context.ReversalRequests
            .Where(r => r.Status == ReversalStatus.Pending || r.Status == ReversalStatus.Processing)
            .OrderBy(r => r.RequestedDate)
            .ToListAsync(cancellationToken);
    }

    public async Task<IEnumerable<ReversalRequest>> GetBySessionAsync(Guid sessionId, CancellationToken cancellationToken = default)
    {
        return await _context.ReversalRequests
            .Where(r => r.ReconciliationSessionId == sessionId)
            .OrderBy(r => r.RequestedDate)
            .ToListAsync(cancellationToken);
    }

    public async Task<IEnumerable<ReversalRequest>> GetByStatusAsync(ReversalStatus status, CancellationToken cancellationToken = default)
    {
        return await _context.ReversalRequests
            .Where(r => r.Status == status)
            .OrderBy(r => r.RequestedDate)
            .ToListAsync(cancellationToken);
    }

    public async Task<ReversalRequest> CreateAsync(ReversalRequest reversalRequest, CancellationToken cancellationToken = default)
    {
        _context.ReversalRequests.Add(reversalRequest);
        await _context.SaveChangesAsync(cancellationToken);

        _logger.LogInformation(
            "Created reversal request: PayHubReference={PayHubReference}, Amount={Amount}",
            reversalRequest.PayHubReference,
            reversalRequest.ReversalAmount);

        return reversalRequest;
    }

    public async Task<ReversalRequest> UpdateAsync(ReversalRequest reversalRequest, CancellationToken cancellationToken = default)
    {
        _context.ReversalRequests.Update(reversalRequest);
        await _context.SaveChangesAsync(cancellationToken);

        _logger.LogInformation(
            "Updated reversal request: Id={Id}, Status={Status}, RetryCount={RetryCount}",
            reversalRequest.Id,
            reversalRequest.Status,
            reversalRequest.RetryCount);

        return reversalRequest;
    }

    public async Task<bool> DeleteAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var reversalRequest = await _context.ReversalRequests.FindAsync(new object[] { id }, cancellationToken);
        if (reversalRequest == null)
        {
            return false;
        }

        _context.ReversalRequests.Remove(reversalRequest);
        await _context.SaveChangesAsync(cancellationToken);

        _logger.LogInformation("Deleted reversal request: Id={Id}", id);

        return true;
    }
}

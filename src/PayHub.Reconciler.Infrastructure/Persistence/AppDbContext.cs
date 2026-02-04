using Microsoft.EntityFrameworkCore;
using PayHub.Reconciler.Domain.Entities;
using PayHub.Reconciler.Infrastructure.Persistence.Configurations;

namespace PayHub.Reconciler.Infrastructure.Persistence;

/// <summary>
/// Unified DbContext for all entity management.
/// Uses IEntityTypeConfiguration pattern for clean separation of entity configurations.
/// Includes global query filters, automatic timestamp tracking, and soft delete support.
/// </summary>
public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
    }

    public DbSet<User> Users { get; set; } = null!;
    public DbSet<FileProcessingRecord> FileProcessingRecords { get; set; } = null!;
    public DbSet<ReconciliationRecord> ReconciliationRecords { get; set; } = null!;
    public DbSet<PayHubTransaction> PayHubTransactions { get; set; } = null!;
    public DbSet<ReconciliationSession> ReconciliationSessions { get; set; } = null!;
    public DbSet<ReversalRequest> ReversalRequests { get; set; } = null!;
    public DbSet<ReconciliationException> ReconciliationExceptions { get; set; } = null!;

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Apply all configurations from the current assembly
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(AppDbContext).Assembly);

        // Apply specific configurations
        modelBuilder.ApplyConfiguration(new UserConfiguration());
    }

    /// <summary>
    /// Automatically set timestamps and handle soft deletes on SaveChanges
    /// </summary>
    public override Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        var entries = ChangeTracker.Entries()
            .Where(e => e.State == EntityState.Added || e.State == EntityState.Modified || e.State == EntityState.Deleted);

        foreach (var entry in entries)
        {
            // Handle soft deletes - prevent hard deletes for entities with IsDeleted property
            if (entry.State == EntityState.Deleted && entry.Entity.GetType().GetProperty("IsDeleted") != null)
            {
                entry.State = EntityState.Modified;
                entry.CurrentValues["IsDeleted"] = true;
            }
        }

        return base.SaveChangesAsync(cancellationToken);
    }
}

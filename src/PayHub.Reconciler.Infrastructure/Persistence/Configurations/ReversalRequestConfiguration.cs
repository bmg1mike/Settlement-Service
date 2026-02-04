using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using PayHub.Reconciler.Domain.Entities;

namespace PayHub.Reconciler.Infrastructure.Persistence.Configurations;

/// <summary>
/// Entity Framework configuration for ReversalRequest entity
/// </summary>
public class ReversalRequestConfiguration : IEntityTypeConfiguration<ReversalRequest>
{
    public void Configure(EntityTypeBuilder<ReversalRequest> builder)
    {
        builder.ToTable("ReversalRequests");

        builder.HasKey(r => r.Id);

        builder.Property(r => r.PayHubReference)
            .IsRequired()
            .HasMaxLength(200);

        builder.Property(r => r.SenderAccount)
            .IsRequired()
            .HasMaxLength(50);

        builder.Property(r => r.ReversalAmount)
            .IsRequired()
            .HasPrecision(18, 2);

        builder.Property(r => r.Reason)
            .IsRequired()
            .HasMaxLength(1000);

        builder.Property(r => r.TriggerType)
            .IsRequired()
            .HasConversion<int>();

        builder.Property(r => r.Status)
            .IsRequired()
            .HasConversion<int>();

        builder.Property(r => r.RequestedDate)
            .IsRequired();

        builder.Property(r => r.ProcessedDate);

        builder.Property(r => r.ProcessingResponse)
            .HasMaxLength(2000);

        builder.Property(r => r.RetryCount)
            .IsRequired()
            .HasDefaultValue(0);

        builder.Property(r => r.MaxRetries)
            .IsRequired()
            .HasDefaultValue(3);

        builder.Property(r => r.LastRetryDate);

        builder.Property(r => r.ReconciliationSessionId);

        // Indexes
        builder.HasIndex(r => r.PayHubReference);
        builder.HasIndex(r => r.Status);
        builder.HasIndex(r => r.RequestedDate);
        builder.HasIndex(r => new { r.Status, r.RetryCount });

        // Relationships
        builder.HasOne(r => r.ReconciliationSession)
            .WithMany()
            .HasForeignKey(r => r.ReconciliationSessionId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(r => r.PayHubTransaction)
            .WithMany()
            .HasForeignKey(r => r.PayHubTransactionId)
            .OnDelete(DeleteBehavior.Restrict);

        // Global query filter for soft delete
        builder.HasQueryFilter(r => !r.IsDeleted);
    }
}

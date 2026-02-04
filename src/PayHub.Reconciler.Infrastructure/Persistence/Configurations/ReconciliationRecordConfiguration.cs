using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using PayHub.Reconciler.Domain.Entities;

namespace PayHub.Reconciler.Infrastructure.Persistence.Configurations;

/// <summary>
/// Entity Framework configuration for ReconciliationRecord entity
/// </summary>
public class ReconciliationRecordConfiguration : IEntityTypeConfiguration<ReconciliationRecord>
{
    public void Configure(EntityTypeBuilder<ReconciliationRecord> builder)
    {
        builder.ToTable("ReconciliationRecords");

        builder.HasKey(r => r.Id);

        builder.Property(r => r.FileProcessingRecordId)
            .IsRequired();

        builder.Property(r => r.TransactionId)
            .IsRequired()
            .HasMaxLength(200);

        builder.Property(r => r.ProviderName)
            .IsRequired()
            .HasMaxLength(100);

        builder.Property(r => r.Amount)
            .IsRequired()
            .HasPrecision(18, 2);

        builder.Property(r => r.Currency)
            .IsRequired()
            .HasMaxLength(3);

        builder.Property(r => r.TransactionDate)
            .IsRequired();

        builder.Property(r => r.ReconciliationStatus)
            .IsRequired()
            .HasConversion<int>();

        builder.Property(r => r.CustomerReference)
            .HasMaxLength(200);

        builder.Property(r => r.Description)
            .HasMaxLength(1000);

        builder.Property(r => r.AdditionalData)
            .HasMaxLength(4000);

        builder.Property(r => r.ReconciledDate);

        builder.Property(r => r.ReconciledBy)
            .HasMaxLength(100);

        // Indexes
        builder.HasIndex(r => r.TransactionId);
        builder.HasIndex(r => r.ProviderName);
        builder.HasIndex(r => r.ReconciliationStatus);
        builder.HasIndex(r => r.TransactionDate);
        builder.HasIndex(r => r.FileProcessingRecordId);

        // Composite index for unique transaction per provider
        builder.HasIndex(r => new { r.TransactionId, r.ProviderName })
            .IsUnique()
            .HasFilter("\"IsDeleted\" = false");

        // Global query filter for soft delete
        builder.HasQueryFilter(r => !r.IsDeleted);
    }
}

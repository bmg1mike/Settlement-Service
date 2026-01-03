using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using PayHub.Reconciler.Domain.Entities;

namespace PayHub.Reconciler.Infrastructure.Persistence.Configurations;

/// <summary>
/// EF Core configuration for PayHubTransaction entity
/// </summary>
public class PayHubTransactionConfiguration : IEntityTypeConfiguration<PayHubTransaction>
{
    public void Configure(EntityTypeBuilder<PayHubTransaction> builder)
    {
        builder.ToTable("PayHubTransactions");

        builder.HasKey(t => t.Id);

        builder.Property(t => t.TransactionId)
            .IsRequired()
            .HasMaxLength(100);

        builder.HasIndex(t => t.TransactionId)
            .IsUnique();

        builder.Property(t => t.Amount)
            .IsRequired()
            .HasPrecision(18, 2);

        builder.Property(t => t.Currency)
            .IsRequired()
            .HasMaxLength(3);

        builder.Property(t => t.TransactionDate)
            .IsRequired();

        builder.HasIndex(t => t.TransactionDate);

        builder.Property(t => t.CustomerReference)
            .IsRequired()
            .HasMaxLength(200);

        builder.HasIndex(t => t.CustomerReference);

        builder.Property(t => t.Description)
            .HasMaxLength(500);

        builder.Property(t => t.TransactionType)
            .IsRequired()
            .HasMaxLength(50);

        builder.Property(t => t.ProviderName)
            .IsRequired()
            .HasMaxLength(100);

        builder.HasIndex(t => t.ProviderName);

        builder.Property(t => t.Status)
            .IsRequired()
            .HasConversion<string>()
            .HasMaxLength(50);

        builder.HasIndex(t => t.Status);

        builder.Property(t => t.FileProcessingRecordId);

        builder.HasOne(t => t.FileProcessingRecord)
            .WithMany()
            .HasForeignKey(t => t.FileProcessingRecordId)
            .OnDelete(DeleteBehavior.SetNull);

        // Inherited from BaseEntity
        builder.Property(t => t.DateCreated)
            .IsRequired();

        builder.Property(t => t.DateModified)
            .IsRequired();

        builder.Property(t => t.IsDeleted)
            .IsRequired()
            .HasDefaultValue(false);

        builder.HasIndex(t => t.IsDeleted);

        // Global query filter for soft delete
        builder.HasQueryFilter(t => !t.IsDeleted);
    }
}

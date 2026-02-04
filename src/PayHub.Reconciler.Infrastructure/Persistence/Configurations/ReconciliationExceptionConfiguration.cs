using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using PayHub.Reconciler.Domain.Entities;

namespace PayHub.Reconciler.Infrastructure.Persistence.Configurations;

/// <summary>
/// Entity Framework configuration for ReconciliationException entity
/// </summary>
public class ReconciliationExceptionConfiguration : IEntityTypeConfiguration<ReconciliationException>
{
    public void Configure(EntityTypeBuilder<ReconciliationException> builder)
    {
        builder.ToTable("ReconciliationExceptions");

        builder.HasKey(r => r.Id);

        builder.Property(r => r.ReconciliationSessionId)
            .IsRequired();

        builder.Property(r => r.PayHubReference)
            .IsRequired()
            .HasMaxLength(200);

        builder.Property(r => r.ExceptionType)
            .IsRequired()
            .HasConversion<int>();

        builder.Property(r => r.Description)
            .IsRequired()
            .HasMaxLength(2000);

        builder.Property(r => r.Amount)
            .HasPrecision(18, 2);

        builder.Property(r => r.Status)
            .IsRequired()
            .HasConversion<int>();

        builder.Property(r => r.IdentifiedDate)
            .IsRequired();

        builder.Property(r => r.ResolvedDate);

        builder.Property(r => r.ResolvedBy)
            .HasMaxLength(100);

        builder.Property(r => r.ResolutionNotes)
            .HasMaxLength(2000);

        builder.Property(r => r.SwitchName)
            .HasMaxLength(100);

        builder.Property(r => r.SwitchReference)
            .HasMaxLength(200);

        builder.Property(r => r.PayHubStatus)
            .HasMaxLength(50);

        builder.Property(r => r.SwitchResponseCode)
            .HasMaxLength(50);

        builder.Property(r => r.RetryCount)
            .IsRequired()
            .HasDefaultValue(0);

        builder.Property(r => r.LastRetryDate);

        // Indexes
        builder.HasIndex(r => r.PayHubReference);
        builder.HasIndex(r => r.ExceptionType);
        builder.HasIndex(r => r.Status);
        builder.HasIndex(r => r.IdentifiedDate);
        builder.HasIndex(r => r.ReconciliationSessionId);

        // Relationships
        builder.HasOne(r => r.ReconciliationSession)
            .WithMany()
            .HasForeignKey(r => r.ReconciliationSessionId)
            .OnDelete(DeleteBehavior.Restrict);

        // Global query filter for soft delete
        builder.HasQueryFilter(r => !r.IsDeleted);
    }
}

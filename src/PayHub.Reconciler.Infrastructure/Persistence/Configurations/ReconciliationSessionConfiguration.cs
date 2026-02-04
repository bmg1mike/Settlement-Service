using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using PayHub.Reconciler.Domain.Entities;

namespace PayHub.Reconciler.Infrastructure.Persistence.Configurations;

/// <summary>
/// Entity Framework configuration for ReconciliationSession entity
/// </summary>
public class ReconciliationSessionConfiguration : IEntityTypeConfiguration<ReconciliationSession>
{
    public void Configure(EntityTypeBuilder<ReconciliationSession> builder)
    {
        builder.ToTable("ReconciliationSessions");

        builder.HasKey(r => r.Id);

        builder.Property(r => r.SwitchName)
            .IsRequired()
            .HasMaxLength(100);

        builder.Property(r => r.SessionId)
            .IsRequired()
            .HasMaxLength(200);

        builder.Property(r => r.SessionStartTime)
            .IsRequired();

        builder.Property(r => r.SessionEndTime);

        builder.Property(r => r.Status)
            .IsRequired()
            .HasConversion<int>();

        builder.Property(r => r.TotalTransactionsMatched)
            .IsRequired()
            .HasDefaultValue(0);

        builder.Property(r => r.TotalTransactionsMismatched)
            .IsRequired()
            .HasDefaultValue(0);

        builder.Property(r => r.TotalTransactionsPending)
            .IsRequired()
            .HasDefaultValue(0);

        builder.Property(r => r.TotalAutoReversals)
            .IsRequired()
            .HasDefaultValue(0);

        builder.Property(r => r.TotalFailedReversals)
            .IsRequired()
            .HasDefaultValue(0);

        builder.Property(r => r.SettlementReportFilePath)
            .HasMaxLength(500);

        builder.Property(r => r.GLReportFilePath)
            .HasMaxLength(500);

        builder.Property(r => r.SettlementReportAvailable)
            .IsRequired()
            .HasDefaultValue(false);

        builder.Property(r => r.GLReportAvailable)
            .IsRequired()
            .HasDefaultValue(false);

        builder.Property(r => r.ExceptionNotes)
            .HasMaxLength(2000);

        builder.Property(r => r.TotalAmountReconciled)
            .HasPrecision(18, 2);

        builder.Property(r => r.TotalAmountPending)
            .HasPrecision(18, 2);

        builder.Property(r => r.TotalAmountReversed)
            .HasPrecision(18, 2);

        // Indexes
        builder.HasIndex(r => r.SwitchName);
        builder.HasIndex(r => r.SessionId);
        builder.HasIndex(r => r.SessionStartTime);
        builder.HasIndex(r => r.Status);
        builder.HasIndex(r => new { r.SwitchName, r.SessionId })
            .IsUnique();

        // Global query filter for soft delete
        builder.HasQueryFilter(r => !r.IsDeleted);
    }
}

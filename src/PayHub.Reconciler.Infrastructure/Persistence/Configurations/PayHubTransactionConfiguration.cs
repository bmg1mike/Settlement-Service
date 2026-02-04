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

        // PayHub reference (unique identifier)
        builder.Property(t => t.PayHubReference)
            .IsRequired()
            .HasMaxLength(100);

        builder.HasIndex(t => t.PayHubReference)
            .IsUnique();

        // Switch information
        builder.Property(t => t.SwitchName)
            .IsRequired()
            .HasMaxLength(100);

        builder.HasIndex(t => t.SwitchName);

        builder.Property(t => t.SwitchReference)
            .HasMaxLength(100);

        builder.Property(t => t.SessionId)
            .HasMaxLength(100);

        builder.HasIndex(t => t.SessionId);

        // Amounts with precision
        builder.Property(t => t.TotalDebit)
            .IsRequired()
            .HasPrecision(18, 2);

        builder.Property(t => t.PrincipalAmount)
            .IsRequired()
            .HasPrecision(18, 2);

        builder.Property(t => t.TransactionFee)
            .HasPrecision(18, 2);

        builder.Property(t => t.VAT)
            .HasPrecision(18, 2);

        builder.Property(t => t.OtherLevy1EMT)
            .HasPrecision(18, 2);

        builder.Property(t => t.OtherLevy2)
            .HasPrecision(18, 2);

        builder.Property(t => t.Currency)
            .IsRequired()
            .HasMaxLength(3);

        // Dates
        builder.Property(t => t.TransactionTimestamp)
            .IsRequired();

        builder.Property(t => t.TransactionDatetime)
            .IsRequired();

        builder.HasIndex(t => t.TransactionDatetime);

        builder.Property(t => t.ReversalDatetime);

        builder.Property(t => t.AutoReversalDateTime);

        builder.Property(t => t.LastReconciliationAttempt);

        // Account information
        builder.Property(t => t.SenderName)
            .HasMaxLength(200);

        builder.Property(t => t.SenderAccount)
            .HasMaxLength(50);

        builder.HasIndex(t => t.SenderAccount);

        builder.Property(t => t.SenderInstitution)
            .HasMaxLength(200);

        builder.Property(t => t.BeneficiaryAccount)
            .HasMaxLength(50);

        builder.HasIndex(t => t.BeneficiaryAccount);

        builder.Property(t => t.BeneficiaryInstitution)
            .HasMaxLength(200);

        builder.Property(t => t.SendersBVN)
            .HasMaxLength(20);

        // Status and response
        builder.Property(t => t.PayHubStatus)
            .IsRequired()
            .HasMaxLength(50);

        builder.HasIndex(t => t.PayHubStatus);

        builder.Property(t => t.SwitchResponseCode)
            .HasMaxLength(50);

        builder.Property(t => t.SwitchResponseCodeNarration)
            .HasMaxLength(500);

        builder.Property(t => t.ReversalStatus)
            .HasMaxLength(50);

        // Channel and customer info
        builder.Property(t => t.Channel)
            .HasMaxLength(50);

        builder.Property(t => t.CustomerId)
            .HasMaxLength(50);

        builder.Property(t => t.BranchCode)
            .HasMaxLength(20);

        // Reconciliation fields
        builder.Property(t => t.IsReconciled)
            .IsRequired()
            .HasDefaultValue(false);

        builder.Property(t => t.ReconciliationDescription)
            .HasMaxLength(1000);

        builder.Property(t => t.SettlementFileName)
            .HasMaxLength(255);

        builder.Property(t => t.GLValidationStatus)
            .HasMaxLength(200);

        builder.Property(t => t.ReconciliationAttemptCount)
            .HasDefaultValue(0);

        // Reversal tracking
        builder.Property(t => t.IsReversed)
            .IsRequired()
            .HasDefaultValue(false);

        builder.Property(t => t.IsAutoReversed)
            .IsRequired()
            .HasDefaultValue(false);

        builder.Property(t => t.GLEntryExists)
            .IsRequired()
            .HasDefaultValue(false);

        // Foreign keys
        builder.Property(t => t.FileProcessingRecordId);

        builder.HasOne(t => t.FileProcessingRecord)
            .WithMany()
            .HasForeignKey(t => t.FileProcessingRecordId)
            .OnDelete(DeleteBehavior.SetNull);

        builder.Property(t => t.ReconciliationSessionId);

        builder.HasOne(t => t.ReconciliationSession)
            .WithMany()
            .HasForeignKey(t => t.ReconciliationSessionId)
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

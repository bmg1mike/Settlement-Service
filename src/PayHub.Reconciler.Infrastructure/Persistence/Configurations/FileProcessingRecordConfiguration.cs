using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using PayHub.Reconciler.Domain.Entities;

namespace PayHub.Reconciler.Infrastructure.Persistence.Configurations;

/// <summary>
/// Entity Framework configuration for FileProcessingRecord entity
/// </summary>
public class FileProcessingRecordConfiguration : IEntityTypeConfiguration<FileProcessingRecord>
{
    public void Configure(EntityTypeBuilder<FileProcessingRecord> builder)
    {
        builder.ToTable("FileProcessingRecords");

        builder.HasKey(f => f.Id);

        builder.Property(f => f.FileName)
            .IsRequired()
            .HasMaxLength(500);

        builder.Property(f => f.FilePath)
            .IsRequired()
            .HasMaxLength(1000);

        builder.Property(f => f.ProviderName)
            .IsRequired()
            .HasMaxLength(100);

        builder.Property(f => f.FileSizeBytes)
            .IsRequired();

        builder.Property(f => f.Status)
            .IsRequired()
            .HasConversion<int>();

        builder.Property(f => f.ReceivedDate)
            .IsRequired();

        builder.Property(f => f.ProcessingStartedDate);

        builder.Property(f => f.ProcessingCompletedDate);

        builder.Property(f => f.RecordsProcessed)
            .HasDefaultValue(0);

        builder.Property(f => f.RecordsFailed)
            .HasDefaultValue(0);

        builder.Property(f => f.RetryCount)
            .HasDefaultValue(0);

        builder.Property(f => f.ErrorMessage)
            .HasMaxLength(2000);

        builder.Property(f => f.ProcessedFilePath)
            .HasMaxLength(1000);

        // Indexes
        builder.HasIndex(f => f.FileName);
        builder.HasIndex(f => f.ProviderName);
        builder.HasIndex(f => f.Status);
        builder.HasIndex(f => f.ReceivedDate);

        // Global query filter for soft delete
        builder.HasQueryFilter(f => !f.IsDeleted);
    }
}

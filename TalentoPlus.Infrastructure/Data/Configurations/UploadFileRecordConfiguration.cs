using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TalentoPlus.Domain.Entities;
using TalentoPlus.Domain.Enums;

namespace TalentoPlus.Infrastructure.Data.Configurations;

public class UploadFileRecordConfiguration : IEntityTypeConfiguration<UploadFileRecord>
{
    public void Configure(EntityTypeBuilder<UploadFileRecord> builder)
    {
        builder.HasKey(f => f.Id);

        builder.Property(f => f.FileName)
            .IsRequired()
            .HasMaxLength(200);

        builder.Property(f => f.UploadedAt)
            .HasDefaultValueSql("NOW()");

        builder.Property(f => f.Status)
            .HasDefaultValue(FileImportStatus.Pending);

        builder.Property(f => f.TotalRows)
            .HasDefaultValue(0);

        builder.Property(f => f.ProcessedRows)
            .HasDefaultValue(0);

        builder.Property(f => f.CreatedCount)
            .HasDefaultValue(0);

        builder.Property(f => f.UpdatedCount)
            .HasDefaultValue(0);

        builder.Property(f => f.ErrorMessage)
            .HasMaxLength(500)
            .IsRequired(false);
    }
}
using ClaimsWorkBench.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ClaimsWorkbench.Infrastructure.Data.Configurations;

public class ClaimDocumentConfiguration
    : IEntityTypeConfiguration<ClaimDocument>
{
    public void Configure(EntityTypeBuilder<ClaimDocument> builder)
    {
        builder.ToTable("ClaimDocuments");

        builder.HasKey(x => x.Id);

        builder.Property(x => x.FileName)
            .IsRequired()
            .HasMaxLength(255);

        builder.Property(x => x.StorageKey)
            .IsRequired()
            .HasMaxLength(500);

        builder.Property(x => x.ContentType)
            .IsRequired()
            .HasMaxLength(100);

        builder.Property(x => x.FileSize)
            .IsRequired();

        builder.Property(x => x.DocumentType)
            .IsRequired();

        builder.HasOne(x => x.Claim)
            .WithMany(x => x.Documents)
            .HasForeignKey(x => x.ClaimId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne(x => x.UploadedByAdjuster)
            .WithMany()
            .HasForeignKey(x => x.UploadedByAdjusterId)
            .OnDelete(DeleteBehavior.SetNull);

        builder.HasIndex(x => x.ClaimId);
    }
}

using ClaimsWorkBench.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ClaimsWorkbench.Infrastructure.Data.Configurations;

public class ClaimEventConfiguration
    : IEntityTypeConfiguration<ClaimEvent>
{
    public void Configure(EntityTypeBuilder<ClaimEvent> builder)
    {
        builder.ToTable("ClaimEvents");

        builder.HasKey(x => x.Id);

        builder.Property(x => x.EventType)
            .IsRequired();

        builder.Property(x => x.Description)
            .IsRequired()
            .HasMaxLength(2000);

        builder.HasOne(x => x.Claim)
            .WithMany(x => x.Events)
            .HasForeignKey(x => x.ClaimId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne(x => x.Adjuster)
            .WithMany(x => x.ClaimEvents)
            .HasForeignKey(x => x.AdjusterId)
            .OnDelete(DeleteBehavior.SetNull);

        builder.HasIndex(x => x.ClaimId);

        builder.HasIndex(x => x.CreatedAtUtc);
    }
}

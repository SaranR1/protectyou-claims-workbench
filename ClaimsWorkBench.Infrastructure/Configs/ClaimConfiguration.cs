
using ClaimsWorkBench.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ClaimsWorkbench.Infrastructure.Data.Configurations;

public class ClaimConfiguration
    : IEntityTypeConfiguration<Claim>
{
    public void Configure(EntityTypeBuilder<Claim> builder)
    {
        builder.ToTable("Claims");

        // Primary key
        builder.HasKey(x => x.Id);

        // Claim identification
        builder.Property(x => x.ClaimNumber)
            .IsRequired()
            .HasMaxLength(50);

        builder.HasIndex(x => x.ClaimNumber)
            .IsUnique();

        builder.Property(x => x.ClaimType)
            .IsRequired();

        builder.Property(x => x.Status)
            .IsRequired();

        // Claimant relationship
        builder.HasOne(x => x.Claimant)
            .WithMany(x => x.Claims)
            .HasForeignKey(x => x.ClaimantId)
            .OnDelete(DeleteBehavior.Restrict);

        // Policy relationship
        builder.HasOne(x => x.Policy)
            .WithMany(x => x.Claims)
            .HasForeignKey(x => x.PolicyId)
            .OnDelete(DeleteBehavior.Restrict);

        // Adjuster relationship
        builder.HasOne(x => x.Adjuster)
            .WithMany(x => x.AssignedClaims)
            .HasForeignKey(x => x.AdjusterId)
            .OnDelete(DeleteBehavior.SetNull);

        // Repairer relationship
        builder.HasOne(x => x.Repairer)
            .WithMany(x => x.Claims)
            .HasForeignKey(x => x.RepairerId)
            .OnDelete(DeleteBehavior.SetNull);

        // Incident information
        builder.Property(x => x.IncidentDescription)
            .IsRequired()
            .HasMaxLength(2000);

        builder.Property(x => x.IncidentLocation)
            .HasMaxLength(500);

        // Financial information
        builder.Property(x => x.EstimatedReserve)
            .HasPrecision(18, 2);

        builder.Property(x => x.AmountPaid)
            .HasPrecision(18, 2);

        builder.Property(x => x.CurrencyCode)
            .IsRequired()
            .HasMaxLength(3);

        // Query indexes
        builder.HasIndex(x => x.Status);

        builder.HasIndex(x => x.ClaimantId);

        builder.HasIndex(x => x.PolicyId);

        builder.HasIndex(x => x.AdjusterId);

        builder.HasIndex(x => x.ReportedDate);
    }
}

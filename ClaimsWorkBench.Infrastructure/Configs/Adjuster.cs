
using ClaimsWorkBench.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ClaimsWorkbench.Infrastructure.Data.Configurations;

public class AdjusterConfiguration
    : IEntityTypeConfiguration<Adjuster>
{
    public void Configure(EntityTypeBuilder<Adjuster> builder)
    {
        builder.ToTable("Adjusters");

        builder.HasKey(x => x.Id);

        builder.Property(x => x.EmployeeId)
            .IsRequired()
            .HasMaxLength(50);

        builder.HasIndex(x => x.EmployeeId)
            .IsUnique();

        builder.Property(x => x.FullName)
            .IsRequired()
            .HasMaxLength(200);

        builder.Property(x => x.Email)
            .IsRequired()
            .HasMaxLength(256);

        builder.Property(x => x.MarketCode)
            .IsRequired()
            .HasMaxLength(3);
    }
}

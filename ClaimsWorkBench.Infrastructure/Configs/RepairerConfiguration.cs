
using ClaimsWorkBench.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ClaimsWorkbench.Infrastructure.Data.Configurations;

public class RepairerConfiguration
    : IEntityTypeConfiguration<Repairer>
{
    public void Configure(EntityTypeBuilder<Repairer> builder)
    {
        builder.ToTable("Repairers");

        builder.HasKey(x => x.Id);

        builder.Property(x => x.Name)
            .IsRequired()
            .HasMaxLength(200);

        builder.Property(x => x.ContactPerson)
            .HasMaxLength(150);

        builder.Property(x => x.Email)
            .HasMaxLength(256);

        builder.Property(x => x.PhoneNumber)
            .HasMaxLength(30);

        builder.Property(x => x.MarketCode)
            .IsRequired()
            .HasMaxLength(3);

        builder.HasIndex(x => x.Name);
    }
}

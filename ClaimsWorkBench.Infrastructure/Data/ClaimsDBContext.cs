using ClaimsWorkBench.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;
using Claim = ClaimsWorkBench.Domain.Entities.Claim;

namespace ClaimsWorkBench.Infrastructure.Data;

public class ClaimsDbContext : DbContext
{
    public ClaimsDbContext(DbContextOptions<ClaimsDbContext> options)
        : base(options)
    {
    }

    public DbSet<Claim> Claims => Set<Claim>();

    public DbSet<Claimant> Claimants => Set<Claimant>();

    public DbSet<Policy> Policies => Set<Policy>();

    public DbSet<Adjuster> Adjusters => Set<Adjuster>();

    public DbSet<Repairer> Repairers => Set<Repairer>();

    public DbSet<ClaimEvent> ClaimEvents => Set<ClaimEvent>();

    public DbSet<ClaimDocument> ClaimDocuments => Set<ClaimDocument>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.ApplyConfigurationsFromAssembly(
            typeof(ClaimsDbContext).Assembly);
    }
}

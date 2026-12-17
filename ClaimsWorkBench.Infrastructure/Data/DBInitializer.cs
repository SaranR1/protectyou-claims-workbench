
using ClaimsWorkBench.Domain.Entities;
using ClaimsWorkBench.Domain.Enums;
using ClaimsWorkBench.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace ClaimsWorkbench.Infrastructure.Data;

public static class DbInitializer
{
    public static async Task SeedAsync(ClaimsDbContext context)
    {
        // Avoid inserting duplicate sample data.
        if (await context.Claims.AnyAsync())
            return;

        var claimant1 = new Claimant
        {
            FirstName = "Virat",
            LastName = "Kohli",
            Email = "virat.kohli@example.com",
            PhoneNumber = "+91-9876543210",
            Address = "Chennai, Tamil Nadu",
            CountryCode = "IN"
        };

        var claimant2 = new Claimant
        {
            FirstName = "Priya",
            LastName = "Sharma",
            Email = "priya.sharma@example.com",
            PhoneNumber = "+91-9876543211",
            Address = "Bengaluru, Karnataka",
            CountryCode = "IN"
        };

        var policy1 = new Policy
        {
            PolicyNumber = "POL-MOT-1001",
            PolicyHolderName = "Virat Kohli",
            CoverageType = "Comprehensive Motor",
            CoverageLimit = 1500000,
            Deductible = 10000,
            CurrencyCode = "INR",
            StartDate = DateTimeOffset.UtcNow.AddYears(-1),
            EndDate = DateTimeOffset.UtcNow.AddYears(1)
        };

        var policy2 = new Policy
        {
            PolicyNumber = "POL-PRO-1002",
            PolicyHolderName = "Priya Sharma",
            CoverageType = "Home Insurance",
            CoverageLimit = 5000000,
            Deductible = 25000,
            CurrencyCode = "INR",
            StartDate = DateTimeOffset.UtcNow.AddMonths(-6),
            EndDate = DateTimeOffset.UtcNow.AddMonths(6)
        };

        var adjuster = new Adjuster
        {
            EmployeeId = "ADJ-001",
            FullName = "Rahul Menon",
            Email = "rahul.menon@example.com",
            MarketCode = "IN"
        };

        var repairer = new Repairer
        {
            Name = "Chennai Auto Repairs",
            ContactPerson = "Vijay",
            Email = "service@example.com",
            PhoneNumber = "+91-9876543212",
            MarketCode = "IN"
        };

        var claim1 = new Claim
        {
            ClaimNumber = "CLM-2026-0001",
            ClaimType = ClaimType.Motor,
            Status = ClaimStatus.UnderReview,
            Claimant = claimant1,
            Policy = policy1,
            Adjuster = adjuster,
            Repairer = repairer,
            IncidentDate = DateTimeOffset.UtcNow.AddDays(-10),
            ReportedDate = DateTimeOffset.UtcNow.AddDays(-8),
            IncidentDescription = "Vehicle damaged in a road accident.",
            IncidentLocation = "Anna Salai, Chennai",
            EstimatedReserve = 250000,
            AmountPaid = 50000,
            CurrencyCode = "INR"
        };

        var claim2 = new Claim
        {
            ClaimNumber = "CLM-2026-0002",
            ClaimType = ClaimType.Property,
            Status = ClaimStatus.PendingDocuments,
            Claimant = claimant2,
            Policy = policy2,
            Adjuster = adjuster,
            IncidentDate = DateTimeOffset.UtcNow.AddDays(-5),
            ReportedDate = DateTimeOffset.UtcNow.AddDays(-3),
            IncidentDescription = "Water damage reported in the insured property.",
            IncidentLocation = "Whitefield, Bengaluru",
            EstimatedReserve = 400000,
            AmountPaid = 0,
            CurrencyCode = "INR"
        };

        context.AddRange(
            claimant1, claimant2,
            policy1, policy2,
            adjuster, repairer,
            claim1, claim2
        );

        await context.SaveChangesAsync();
    }
}

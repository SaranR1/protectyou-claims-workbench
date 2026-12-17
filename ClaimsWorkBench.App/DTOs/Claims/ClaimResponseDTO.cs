namespace ClaimsWorkBench.App.DTOs.Claims;

public class ClaimResponseDto
{
    public Guid Id { get; set; }
    public string ClaimNumber { get; set; } = string.Empty;
    public string ClaimType { get; set; } = string.Empty;
    public string Status { get; set; } = string.Empty;

    public DateTimeOffset IncidentDate { get; set; }
    public DateTimeOffset ReportedDate { get; set; }

    public string IncidentDescription { get; set; } = string.Empty;
    public string? IncidentLocation { get; set; }

    public decimal EstimatedReserve { get; set; }
    public decimal AmountPaid { get; set; }
    public decimal OutstandingLiability { get; set; }
    public string CurrencyCode { get; set; } = string.Empty;

    public ClaimantDto Claimant { get; set; } = new();

    public PolicyDto Policy { get; set; } = new();

    public AdjusterDto? Adjuster { get; set; }

    public RepairerDto? Repairer { get; set; }
}

public class ClaimantDto
{
    public Guid Id { get; set; }
    public string FullName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string? PhoneNumber { get; set; }
}

public class PolicyDto
{
    public Guid Id { get; set; }
    public string PolicyNumber { get; set; } = string.Empty;
    public string CoverageType { get; set; } = string.Empty;
    public decimal CoverageLimit { get; set; }
    public decimal Deductible { get; set; }
}

public class AdjusterDto
{
    public Guid Id { get; set; }
    public string EmployeeId { get; set; } = string.Empty;
    public string FullName { get; set; } = string.Empty;
}

public class RepairerDto
{
    public Guid Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? ContactPerson { get; set; }
}

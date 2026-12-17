
using ClaimsWorkBench.App.DTOs.Claims;

namespace ClaimsWorkBench.App.DTOs.Claims;

public class ClaimDetailResponseDto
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

    public List<ClaimEventDto> Events { get; set; } = [];
    public List<ClaimDocumentDto> Documents { get; set; } = [];
}

public class ClaimEventDto
{
    public Guid Id { get; set; }
    public string EventType { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string? PreviousStatus { get; set; }
    public string? NewStatus { get; set; }
    public DateTimeOffset CreatedAtUtc { get; set; }
    public string? AdjusterName { get; set; }
}

public class ClaimDocumentDto
{
    public Guid Id { get; set; }
    public string FileName { get; set; } = string.Empty;
    public string ContentType { get; set; } = string.Empty;
    public long FileSize { get; set; }
    public string DocumentType { get; set; } = string.Empty;
    public DateTimeOffset UploadedAtUtc { get; set; }
    public string? UploadedBy { get; set; }
}

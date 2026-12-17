using ClaimsWorkbench.Infrastructure.Data;
using ClaimsWorkBench.App.DTOs.Claims;
using ClaimsWorkBench.App.Interfaces.Repositories;
using ClaimsWorkBench.App.Interfaces.Services;
using ClaimsWorkBench.Domain.Entities;
using ClaimsWorkBench.Domain.Enums;
using ClaimsWorkBench.App.Validators;

namespace ClaimsWorkBench.App.Services
{
    public class ClaimService : IClaimService
    {
        private readonly IClaimRepository _claimRepository;

        public ClaimService(IClaimRepository claimRepository)
        {
            _claimRepository = claimRepository;
        }

        public async Task<IEnumerable<ClaimResponseDto>> GetClaimsAsync()
        {
            var claims = await _claimRepository.GetAllAsync();

            return claims.Select(claim => new ClaimResponseDto
            {
                Id = claim.Id,
                ClaimNumber = claim.ClaimNumber,
                ClaimType = claim.ClaimType.ToString(),
                Status = claim.Status.ToString(),
                IncidentDate = claim.IncidentDate,
                ReportedDate = claim.ReportedDate,
                IncidentDescription = claim.IncidentDescription,
                IncidentLocation = claim.IncidentLocation,
                EstimatedReserve = claim.EstimatedReserve,
                AmountPaid = claim.AmountPaid,
                OutstandingLiability = claim.OutstandingLiability,
                CurrencyCode = claim.CurrencyCode,

                Claimant = new ClaimantDto
                {
                    Id = claim.Claimant.Id,
                    FullName = $"{claim.Claimant.FirstName} {claim.Claimant.LastName}",
                    Email = claim.Claimant.Email,
                    PhoneNumber = claim.Claimant.PhoneNumber
                },

                Policy = new PolicyDto
                {
                    Id = claim.Policy.Id,
                    PolicyNumber = claim.Policy.PolicyNumber,
                    CoverageType = claim.Policy.CoverageType,
                    CoverageLimit = claim.Policy.CoverageLimit,
                    Deductible = claim.Policy.Deductible
                },

                Adjuster = claim.Adjuster == null ? null : new AdjusterDto
                {
                    Id = claim.Adjuster.Id,
                    EmployeeId = claim.Adjuster.EmployeeId,
                    FullName = claim.Adjuster.FullName
                },

                Repairer = claim.Repairer == null ? null : new RepairerDto
                {
                    Id = claim.Repairer.Id,
                    Name = claim.Repairer.Name,
                    ContactPerson = claim.Repairer.ContactPerson
                }
            }).ToList();
        }


        public async Task<ClaimDetailResponseDto?> GetClaimByIdAsync(Guid id)
        {
            var claim = await _claimRepository.GetByIdAsync(id);

            if (claim == null)
                return null;

            return new ClaimDetailResponseDto
            {
                Id = claim.Id,
                ClaimNumber = claim.ClaimNumber,
                ClaimType = claim.ClaimType.ToString(),
                Status = claim.Status.ToString(),

                IncidentDate = claim.IncidentDate,
                ReportedDate = claim.ReportedDate,

                IncidentDescription = claim.IncidentDescription,
                IncidentLocation = claim.IncidentLocation,

                EstimatedReserve = claim.EstimatedReserve,
                AmountPaid = claim.AmountPaid,
                OutstandingLiability = claim.OutstandingLiability,
                CurrencyCode = claim.CurrencyCode,

                Claimant = new ClaimantDto
                {
                    Id = claim.Claimant.Id,
                    FullName = $"{claim.Claimant.FirstName} {claim.Claimant.LastName}",
                    Email = claim.Claimant.Email,
                    PhoneNumber = claim.Claimant.PhoneNumber
                },

                Policy = new PolicyDto
                {
                    Id = claim.Policy.Id,
                    PolicyNumber = claim.Policy.PolicyNumber,
                    CoverageType = claim.Policy.CoverageType,
                    CoverageLimit = claim.Policy.CoverageLimit,
                    Deductible = claim.Policy.Deductible
                },

                Adjuster = claim.Adjuster == null ? null : new AdjusterDto
                {
                    Id = claim.Adjuster.Id,
                    EmployeeId = claim.Adjuster.EmployeeId,
                    FullName = claim.Adjuster.FullName
                },

                Repairer = claim.Repairer == null ? null : new RepairerDto
                {
                    Id = claim.Repairer.Id,
                    Name = claim.Repairer.Name,
                    ContactPerson = claim.Repairer.ContactPerson
                },

                Events = claim.Events
                    .OrderByDescending(e => e.CreatedAtUtc)
                    .Select(e => new ClaimEventDto
                    {
                        Id = e.Id,
                        EventType = e.EventType.ToString(),
                        Description = e.Description,
                        PreviousStatus = e.PreviousStatus?.ToString(),
                        NewStatus = e.NewStatus?.ToString(),
                        CreatedAtUtc = e.CreatedAtUtc,
                        AdjusterName = e.Adjuster?.FullName
                    })
                    .ToList(),

                Documents = claim.Documents
                    .OrderByDescending(d => d.CreatedAtUtc)
                    .Select(d => new ClaimDocumentDto
                    {
                        Id = d.Id,
                        FileName = d.FileName,
                        ContentType = d.ContentType,
                        FileSize = d.FileSize,
                        DocumentType = d.DocumentType.ToString(),
                        UploadedAtUtc = d.CreatedAtUtc,
                        UploadedBy = d.UploadedByAdjuster?.FullName
                    })
                    .ToList()
            };
        }


        public async Task<bool> UpdateClaimStatusAsync(
            Guid claimId,
            UpdateClaimStatusRequestDto request)
        {
            var claim = await _claimRepository.GetByIdForUpdateAsync(claimId);

            if (claim == null)
                return false;

            if (!Enum.IsDefined(typeof(ClaimStatus), request.NewStatus))
                throw new ArgumentException("Invalid claim status.");

            if (claim.Status == request.NewStatus)
                throw new InvalidOperationException(
                    "Claim is already in the requested status.");

            if (!ClaimStatusTransitionValidator.IsValidTransition(
        claim.Status, request.NewStatus))
            {
                throw new InvalidOperationException(
                    $"Cannot change claim status from {claim.Status} to {request.NewStatus}.");
            }

            var previousStatus = claim.Status;

            claim.Status = request.NewStatus;
            claim.UpdatedAtUtc = DateTimeOffset.UtcNow;

            var claimEvent = new ClaimEvent
            {
                ClaimId = claim.Id,
                EventType = ClaimEventType.StatusChanged,
                PreviousStatus = previousStatus,
                NewStatus = request.NewStatus,
                Description = request.Comments ??
                 $"Claim status changed from {previousStatus} to {request.NewStatus}.",
                AdjusterId = request.AdjusterId
            };

            _claimRepository.AddClaimEvent(claimEvent);

            await _claimRepository.SaveChangesAsync();

            return true;
        }


    }
}

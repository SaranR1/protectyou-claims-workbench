
using ClaimsWorkBench.App.DTOs.Claims;

namespace ClaimsWorkBench.App.Interfaces.Services;

public interface IClaimService
{
    Task<IEnumerable<ClaimResponseDto>> GetClaimsAsync();
    Task<ClaimDetailResponseDto?> GetClaimByIdAsync(Guid id);
    Task<bool> UpdateClaimStatusAsync(
    Guid claimId,
    UpdateClaimStatusRequestDto request);
}

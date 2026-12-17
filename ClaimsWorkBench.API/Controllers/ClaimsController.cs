using ClaimsWorkBench.App.DTOs.Claims;
using ClaimsWorkBench.App.Interfaces.Services;
using Microsoft.AspNetCore.Mvc;

namespace ClaimsWorkBench.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ClaimsController : ControllerBase
    {
        private readonly IClaimService _claimService;

        public ClaimsController(IClaimService claimService)
        {
            _claimService = claimService;
        }

        [HttpGet]
        public async Task<IActionResult> GetClaims()
        {
            var claims = await _claimService.GetClaimsAsync();
            return Ok(claims);
        }

        [HttpGet("{id:guid}")]
        public async Task<IActionResult> GetClaimById(Guid id)
        {
            var claim = await _claimService.GetClaimByIdAsync(id);

            if (claim == null)
                return NotFound(new
                {
                    message = $"Claim with ID {id} was not found."
                });

            return Ok(claim);
        }

        [HttpPatch("{id:guid}/status")]
        public async Task<IActionResult> UpdateClaimStatus(
    Guid id,
    [FromBody] UpdateClaimStatusRequestDto request)
        {
            try
            {
                var updated = await _claimService.UpdateClaimStatusAsync(id, request);

                if (!updated)
                    return NotFound(new { message = "Claim not found." });

                return Ok(new { message = "Claim status updated successfully." });
            }
            catch (ArgumentException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }
    }
}

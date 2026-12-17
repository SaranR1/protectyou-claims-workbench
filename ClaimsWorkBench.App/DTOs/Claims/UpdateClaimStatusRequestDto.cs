using ClaimsWorkBench.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace ClaimsWorkBench.App.DTOs.Claims
{
    public class UpdateClaimStatusRequestDto
    {
        public ClaimStatus NewStatus { get; set; }

        public string? Comments { get; set; }

        public Guid? AdjusterId { get; set; }
    }
}

using ClaimsWorkBench.Domain.Common;
using System;
using System.Collections.Generic;
using System.Security.Claims;
using System.Text;

namespace ClaimsWorkBench.Domain.Entities
{
    public class Adjuster : BaseEntity
    {
        public string EmployeeId { get; set; } = string.Empty;

        public string FullName { get; set; } = string.Empty;

        public string Email { get; set; } = string.Empty;

        public string MarketCode { get; set; } = string.Empty;

        // Navigation properties
        public ICollection<Claim> AssignedClaims { get; set; }
            = new List<Claim>();

        public ICollection<ClaimEvent> ClaimEvents { get; set; }
            = new List<ClaimEvent>();
    }
}
    
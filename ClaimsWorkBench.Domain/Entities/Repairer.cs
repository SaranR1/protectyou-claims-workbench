using ClaimsWorkBench.Domain.Common;
using System;
using System.Collections.Generic;
using System.Security.Claims;
using System.Text;

namespace ClaimsWorkBench.Domain.Entities
{
    public class Repairer : BaseEntity
    {
        public string Name { get; set; } = string.Empty;

        public string ContactPerson { get; set; } = string.Empty;

        public string Email { get; set; } = string.Empty;

        public string PhoneNumber { get; set; } = string.Empty;

        public string MarketCode { get; set; } = string.Empty;

        // Navigation property
        public ICollection<Claim> Claims { get; set; }
            = new List<Claim>();
    }
}

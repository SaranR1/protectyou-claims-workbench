using ClaimsWorkBench.Domain.Common;
using System;
using System.Collections.Generic;
using System.Security.Claims;
using System.Text;

namespace ClaimsWorkBench.Domain.Entities
{
    public class Claimant : BaseEntity
    {
        public string FirstName { get; set; } = string.Empty;

        public string LastName { get; set; } = string.Empty;

        public string Email { get; set; } = string.Empty;

        public string PhoneNumber { get; set; } = string.Empty;

        public string Address { get; set; } = string.Empty;

        public string CountryCode { get; set; } = string.Empty;

        public ICollection<Claim> Claims { get; set; }
            = new List<Claim>();
    }
}

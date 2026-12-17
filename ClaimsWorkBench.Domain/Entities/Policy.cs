using ClaimsWorkBench.Domain.Common;
using System;
using System.Collections.Generic;
using System.Security.Claims;
using System.Text;

namespace ClaimsWorkBench.Domain.Entities
{
    public class Policy : BaseEntity
    {
        public string PolicyNumber { get; set; } = string.Empty;

        public string PolicyHolderName { get; set; } = string.Empty;

        public string CoverageType { get; set; } = string.Empty;

        public decimal CoverageLimit { get; set; }

        public decimal Deductible { get; set; }

        public string CurrencyCode { get; set; } = string.Empty;

        public DateTimeOffset StartDate { get; set; }

        public DateTimeOffset EndDate { get; set; }

        public ICollection<Claim> Claims { get; set; }
            = new List<Claim>();
    }
}

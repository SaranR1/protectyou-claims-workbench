using ClaimsWorkBench.Domain.Common;
using ClaimsWorkBench.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Security.Claims;
using System.Text;

namespace ClaimsWorkBench.Domain.Entities
{
    public class Claim : BaseEntity
    {
        public string ClaimNumber { get; set; } = string.Empty;

        public ClaimType ClaimType { get; set; }

        public ClaimStatus Status { get; set; }
            = ClaimStatus.Submitted;

        public Guid ClaimantId { get; set; }

        public Claimant Claimant { get; set; } = null!;

        public Guid PolicyId { get; set; }

        public Policy Policy { get; set; } = null!;

        public Guid? AdjusterId { get; set; }

        public Adjuster? Adjuster { get; set; }

        public Guid? RepairerId { get; set; }

        public Repairer? Repairer { get; set; }

        public DateTimeOffset IncidentDate { get; set; }

        public DateTimeOffset ReportedDate { get; set; }

        public string IncidentDescription { get; set; }
            = string.Empty;

        public string IncidentLocation { get; set; }
            = string.Empty;

        public decimal EstimatedReserve { get; set; }

        public decimal AmountPaid { get; set; }

        public string CurrencyCode { get; set; }
            = string.Empty;

        public decimal OutstandingLiability =>
            Math.Max(0, EstimatedReserve - AmountPaid);

        public ICollection<ClaimEvent> Events { get; set; }
            = new List<ClaimEvent>();

        public ICollection<ClaimDocument> Documents { get; set; }
            = new List<ClaimDocument>();
    }

}

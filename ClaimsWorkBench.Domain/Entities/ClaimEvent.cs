using ClaimsWorkBench.Domain.Common;
using ClaimsWorkBench.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace ClaimsWorkBench.Domain.Entities
{
    public class ClaimEvent : BaseEntity
    {
        public Guid ClaimId { get; set; }

        public Claim Claim { get; set; } = null!;

        public ClaimEventType EventType { get; set; }

        public ClaimStatus? PreviousStatus { get; set; }

        public ClaimStatus? NewStatus { get; set; }

        public string Description { get; set; }
            = string.Empty;

        public Guid? AdjusterId { get; set; }

        public Adjuster? Adjuster { get; set; }
    }
}

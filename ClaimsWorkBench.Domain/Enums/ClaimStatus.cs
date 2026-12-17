using System;
using System.Collections.Generic;
using System.Text;

namespace ClaimsWorkBench.Domain.Enums
{
    public enum ClaimStatus
    {
        Submitted = 1,
        UnderReview = 2,
        PendingDocuments = 3,
        AssessmentInProgress = 4,
        Approved = 5,
        Rejected = 6,
        Settled = 7,
        Closed = 8
    }
}

using ClaimsWorkBench.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace ClaimsWorkBench.App.Validators
{
    public static class ClaimStatusTransitionValidator
    {
        private static readonly Dictionary<ClaimStatus, ClaimStatus[]> AllowedTransitions =
            new()
            {
                [ClaimStatus.Submitted] =
                [
                    ClaimStatus.UnderReview,
                ClaimStatus.Rejected
                ],

                [ClaimStatus.UnderReview] =
                [
                    ClaimStatus.PendingDocuments,
                ClaimStatus.AssessmentInProgress,
                ClaimStatus.Approved,
                ClaimStatus.Rejected
                ],

                [ClaimStatus.PendingDocuments] =
                [
                    ClaimStatus.UnderReview,
                ClaimStatus.Rejected
                ],

                [ClaimStatus.AssessmentInProgress] =
                [
                    ClaimStatus.PendingDocuments,
                ClaimStatus.Approved,
                ClaimStatus.Rejected
                ],

                [ClaimStatus.Approved] =
                [
                    ClaimStatus.Settled
                ],

                [ClaimStatus.Rejected] =
                [
                    ClaimStatus.Closed
                ],

                [ClaimStatus.Settled] =
                [
                    ClaimStatus.Closed
                ],

                [ClaimStatus.Closed] = []
            };

        public static bool IsValidTransition(
            ClaimStatus currentStatus,
            ClaimStatus newStatus)
        {
            return AllowedTransitions.TryGetValue(currentStatus, out var allowed)
                   && allowed.Contains(newStatus);
        }
    }
}

using ClaimsWorkBench.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace ClaimsWorkBench.App.Interfaces.Repositories
{
    public interface IClaimRepository
    {
        Task<List<Claim>> GetAllAsync();
        Task<Claim?> GetByIdAsync(Guid id);
        Task<Claim?> GetByIdForUpdateAsync(Guid id);
        Task SaveChangesAsync();
        void AddClaimEvent(ClaimEvent claimEvent);
        void AddClaimDocument(ClaimDocument document);
        Task<ClaimDocument?> GetClaimDocumentAsync(
    Guid claimId,
    Guid documentId);
    }
}

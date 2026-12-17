using ClaimsWorkBench.App.Interfaces.Repositories;
using ClaimsWorkBench.Domain.Entities;
using ClaimsWorkBench.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace ClaimsWorkBench.App.Repositories
{
    public class ClaimRepository : IClaimRepository
    {
        private readonly ClaimsDbContext _context;

        public ClaimRepository(ClaimsDbContext context)
        {
            _context = context;
        }

        public async Task<List<Claim>> GetAllAsync()
        {
            return await _context.Claims
                .AsNoTracking()
                .Include(c => c.Claimant)
                .Include(c => c.Policy)
                .Include(c => c.Adjuster)
                .Include(c => c.Repairer)
                .OrderByDescending(c => c.ReportedDate)
                .ToListAsync();
        }

        public async Task<Claim?> GetByIdAsync(Guid id)
        {
            return await _context.Claims
                .AsNoTracking()
                .Include(c => c.Claimant)
                .Include(c => c.Policy)
                .Include(c => c.Adjuster)
                .Include(c => c.Repairer)
                .Include(c => c.Events)
                .ThenInclude(e => e.Adjuster)
                .Include(c => c.Documents)
                .ThenInclude(d => d.UploadedByAdjuster)
                .FirstOrDefaultAsync(c => c.Id == id);
        }

        public async Task<Claim?> GetByIdForUpdateAsync(Guid claimId)
        {
            return await _context.Claims
                .Include(c => c.Events)
                .FirstOrDefaultAsync(c => c.Id == claimId);
        }

        public void AddClaimEvent(ClaimEvent claimEvent)
        {
            _context.ClaimEvents.Add(claimEvent);
        }

        public async Task SaveChangesAsync()
        {
            await _context.SaveChangesAsync();
        }

        public void AddClaimDocument(ClaimDocument document)
        {
            _context.ClaimDocuments.Add(document);
        }

        public async Task<ClaimDocument?> GetClaimDocumentAsync(
    Guid claimId,
    Guid documentId)
        {
            return await _context.ClaimDocuments
                .AsNoTracking()
                .FirstOrDefaultAsync(d =>
                    d.ClaimId == claimId &&
                    d.Id == documentId);
        }
    }
}

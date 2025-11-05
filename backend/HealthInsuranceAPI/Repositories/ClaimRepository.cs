using HealthInsuranceAPI.Data;
using HealthInsuranceAPI.Interface;
using HealthInsuranceAPI.Models;
using Microsoft.EntityFrameworkCore;

namespace HealthInsuranceAPI.Repositories
{
    public class ClaimRepository : IClaim
    {
        private readonly InsuranceContext _context;

        public ClaimRepository(InsuranceContext context)
        {
            _context = context;
        }
        public async Task<Claim> AddClaim(Claim claim)
        {
            await _context.Claims.AddAsync(claim);
            await _context.SaveChangesAsync();
            return claim;
        }

        public async Task<Claim> DeleteClaim(int id)
        {
            var res = await _context.Claims.FirstOrDefaultAsync(c => c.ClaimId == id && !c.IsDeleted);

            if (res == null)
                throw new KeyNotFoundException($"Claim with Id {id} not found");

            res.IsDeleted = true;
            await _context.SaveChangesAsync();
            return res;
        }

        public async Task<IEnumerable<Claim>> GetAllClaims()
        {
            return await _context.Claims.Where(c => !c.IsDeleted)
                .Include(c => c.CustomerPolicy)
                .ThenInclude(cp => cp.Customer)
                .Include(c => c.CustomerPolicy)
                .ThenInclude(cp => cp.Policy)
                .Include(c => c.ClaimOfficer)
                .Include(c => c.ClaimHospitals)
                .ThenInclude(ch => ch.Hospital)
                .ToListAsync();
        }

        public async Task<Claim> GetClaimById(int id)
        {
            var res = await _context.Claims.FirstOrDefaultAsync(c => c.ClaimId == id && !c.IsDeleted);

            if (res == null)
                throw new KeyNotFoundException($"Claim with Id {id} not found");

            return res;
        }
      

        public async Task<Claim> UpdateClaim(int id, Claim claim)
        {
            var res = await _context.Claims.FirstOrDefaultAsync(c => c.ClaimId == id && !c.IsDeleted);

            if (res == null)
                throw new KeyNotFoundException($"Claim with Id {id} not found");

            res.ClaimDate = claim.ClaimDate;
            res.SettlementDate = claim.SettlementDate;
            res.ClaimAmount = claim.ClaimAmount;
            res.Status = claim.Status;
            res.DocumentPath = claim.DocumentPath;
            res.CustomerPolicyId = claim.CustomerPolicyId;
            res.ClaimOfficerId = claim.ClaimOfficerId;

            await _context.SaveChangesAsync();
            return res;
        }

        async Task<Hospital> IClaim.GetHospitalByNameAsync(string hospitalName)
        {
            return await _context.Hospitals.FirstOrDefaultAsync(h => h.HospitalName == hospitalName);
        }

        public async Task<CustomerPolicy?> GetCustomerPolicyWithClaims(int customerPolicyId)
        {
            return await _context.CustomerPolicies
                .Include(cp => cp.Policy)
                .ThenInclude(p => p.CustomerPolicies)
                .FirstOrDefaultAsync(cp => cp.CustomerPolicyId == customerPolicyId);
        }

        public async Task<IEnumerable<Claim>> GetClaimsForCustomerPolicy(int customerPolicyId)
        {
            return await _context.Claims
                .Where(c => c.CustomerPolicyId == customerPolicyId && !c.IsDeleted)
                .ToListAsync();
        }

        public async Task<IEnumerable<Claim>> GetAllClaimsWithDetails()
        {
            return await _context.Claims
                .Include(c => c.CustomerPolicy)
                    .ThenInclude(cp => cp.Customer)
                .Include(c => c.CustomerPolicy)
                    .ThenInclude(cp => cp.Policy)
                .Include(c => c.ClaimOfficer)
                .Where(c => !c.IsDeleted)
                .OrderByDescending(c => c.ClaimDate)
                .ToListAsync();
        }

        public async Task<IEnumerable<Claim>> GetClaimsByHospital(int hospitalId)
        {
            return await _context.Claims
                .Where(c => !c.IsDeleted && c.ClaimHospitals.Any(ch => ch.HospitalId == hospitalId))
                .Include(c => c.CustomerPolicy)
                .ThenInclude(cp => cp.Customer)
                .Include(c => c.CustomerPolicy)
                .ThenInclude(cp => cp.Policy)
                .Include(c => c.ClaimOfficer)
                .Include(c => c.ClaimHospitals)
                .ThenInclude(ch => ch.Hospital)
                .ToListAsync();
        }

        public async Task<Claim> AddClaimWithHospital(Claim claim, int hospitalId)
        {
            await _context.Claims.AddAsync(claim);
            await _context.SaveChangesAsync();

            var claimHospital = new ClaimHospital
            {
                ClaimId = claim.ClaimId,
                HospitalId = hospitalId
            };

            await _context.ClaimHospitals.AddAsync(claimHospital);
            await _context.SaveChangesAsync();

            return claim;
        }

        public async Task<IEnumerable<Claim>> GetClaimsByOfficer(int claimOfficerId)
        {
            return await _context.Claims
                .Where(c => !c.IsDeleted && c.ClaimOfficerId == claimOfficerId)
                .Include(c => c.CustomerPolicy)
                .ThenInclude(cp => cp.Customer)
                .Include(c => c.CustomerPolicy)
                .ThenInclude(cp => cp.Policy)
                .Include(c => c.ClaimOfficer)
                .Include(c => c.ClaimHospitals)
                .ThenInclude(ch => ch.Hospital)
                .ToListAsync();
        }
    }
}

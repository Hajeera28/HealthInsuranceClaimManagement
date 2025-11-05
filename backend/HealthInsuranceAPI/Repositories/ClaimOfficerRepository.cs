using HealthInsuranceAPI.Data;
using HealthInsuranceAPI.Interface;
using HealthInsuranceAPI.Models;
using Microsoft.EntityFrameworkCore;

namespace HealthInsuranceAPI.Repositories
{
    public class ClaimOfficerRepository : IClaimOfficer
    {
        private readonly InsuranceContext _context;

        public ClaimOfficerRepository(InsuranceContext context)
        {
            _context = context;
        }
        public async Task<ClaimOfficer> AddOfficer(ClaimOfficer officer)
        {
            await _context.ClaimOfficers.AddAsync(officer);
            await _context.SaveChangesAsync();
            return officer;

        }

        public async Task<ClaimOfficer> DeleteOfficer(int id)
        {
            var res = await _context.ClaimOfficers.FirstOrDefaultAsync(o => o.ClaimOfficerId == id && !o.IsDeleted);

            if (res == null)
                throw new KeyNotFoundException($"Officer with Id {id} not found");

            res.IsDeleted = true;
            await _context.SaveChangesAsync();
            return res;
        }

        public async Task<IEnumerable<ClaimOfficer>> GetAllOfficers()
        {
            return await _context.ClaimOfficers.Where(o => !o.IsDeleted)
                .Include(o => o.Claims.Where(c => !c.IsDeleted))
                .ThenInclude(c => c.CustomerPolicy)
                .ThenInclude(cp => cp.Policy)
                .ToListAsync();
        }

        public async Task<ClaimOfficer> GetOfficerById(int id)
        {
            var res = await _context.ClaimOfficers.FirstOrDefaultAsync(o => o.ClaimOfficerId == id && !o.IsDeleted);

            if (res == null)
                throw new KeyNotFoundException($"Officer with Id {id} not found");

            return res;
        }

        public async Task<ClaimOfficer> UpdateOfficer(int id, ClaimOfficer officer)
        {
            var res = await _context.ClaimOfficers.FirstOrDefaultAsync(o => o.ClaimOfficerId == id && !o.IsDeleted);

            if (res == null)
                throw new KeyNotFoundException($"Officer with Id {id} not found");

            res.OfficerName = officer.OfficerName;
            res.Email = officer.Email;
            res.PhoneNumber = officer.PhoneNumber;
            res.Department = officer.Department;

            await _context.SaveChangesAsync();
            return res;
        }
    }
}

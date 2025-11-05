using HealthInsuranceAPI.Data;
using HealthInsuranceAPI.Interface;
using HealthInsuranceAPI.Models;
using Microsoft.EntityFrameworkCore;

namespace HealthInsuranceAPI.Repositories
{
    public class HospitalRepository : IHospital
    {

        private readonly InsuranceContext _context;

        public HospitalRepository(InsuranceContext context)
        {
            _context = context;
        }
        public async Task<Hospital> AddHospital(Hospital hospital)
        {
            await _context.Hospitals.AddAsync(hospital);
            await _context.SaveChangesAsync();
            return hospital;
        }

        public async Task<Hospital> DeleteHospital(int id)
        {
            var res = await _context.Hospitals.FirstOrDefaultAsync(h => h.HospitalId == id && !h.IsDeleted);

            if (res == null)
                throw new KeyNotFoundException($"Hospital with Id {id} not found");

            res.IsDeleted = true;
            await _context.SaveChangesAsync();
            return res;
        }

        public async Task<IEnumerable<Hospital>> GetAllHospitals()
        {
            return await _context.Hospitals.Where(h => !h.IsDeleted).Include(a=>a.ClaimHospitals).ThenInclude(a=>a.Claim).ToListAsync();
        }

        public async Task<Hospital> GetHospitalById(int id)
        {
            var res = await _context.Hospitals.FirstOrDefaultAsync(h => h.HospitalId == id && !h.IsDeleted);

            if (res == null)
                throw new KeyNotFoundException($"Hospital with Id {id} not found");

            return res;
        }

        public async Task<Hospital> UpdateHospital(int id, Hospital hospital)
        {
            var res = await _context.Hospitals.FirstOrDefaultAsync(h => h.HospitalId == id && !h.IsDeleted);

            if (res == null)
                throw new KeyNotFoundException($"Hospital with Id {id} not found");

            res.HospitalName = hospital.HospitalName;
            res.Address = hospital.Address;
            res.ContactNumber = hospital.ContactNumber;
            res.ImageUrl = hospital.ImageUrl;

            await _context.SaveChangesAsync();
            return res;
        }
    }
}

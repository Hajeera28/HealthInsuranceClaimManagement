using HealthInsuranceAPI.Interface;
using HealthInsuranceAPI.Models;

namespace HealthInsuranceAPI.Services
{
    public class ClaimOfficerService
    {
        private readonly IClaimOfficer _repository;

        public ClaimOfficerService(IClaimOfficer repository)
        {
            _repository = repository;
        }

        public async Task<ClaimOfficer> AddOfficerAsync(ClaimOfficer officer)
        {
            return await _repository.AddOfficer(officer);
        }

        public async Task<ClaimOfficer> DeleteOfficerAsync(int id)
        {
            return await _repository.DeleteOfficer(id);
        }

        public async Task<ClaimOfficer> GetOfficerByIdAsync(int id)
        {
            return await _repository.GetOfficerById(id);
        }

        public async Task<IEnumerable<ClaimOfficer>> GetAllOfficersAsync()
        {
            return await _repository.GetAllOfficers();
        }

        public async Task<ClaimOfficer> UpdateOfficerAsync(int id, ClaimOfficer officer)
        {
            return await _repository.UpdateOfficer(id, officer);
        }
    }
}

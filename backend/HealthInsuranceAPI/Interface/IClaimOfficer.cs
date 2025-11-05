using HealthInsuranceAPI.Models;

namespace HealthInsuranceAPI.Interface
{
    public interface IClaimOfficer
    {
        Task<IEnumerable<ClaimOfficer>> GetAllOfficers();
        Task<ClaimOfficer> GetOfficerById(int id);
        Task<ClaimOfficer> AddOfficer(ClaimOfficer officer);
        Task<ClaimOfficer> UpdateOfficer(int id, ClaimOfficer officer);
        Task<ClaimOfficer> DeleteOfficer(int id);
    }
}

using HealthInsuranceAPI.Models;

namespace HealthInsuranceAPI.Interface
{
    public interface IClaim
    {
        Task<IEnumerable<Claim>> GetAllClaims();
        Task<Claim> GetClaimById(int id);
        Task<Claim> AddClaim(Claim claim);
        Task<Claim> UpdateClaim(int id, Claim claim);
        Task<Claim> DeleteClaim(int id);
        Task<Hospital> GetHospitalByNameAsync(string hospitalName);
        Task<CustomerPolicy?> GetCustomerPolicyWithClaims(int customerPolicyId);
        Task<IEnumerable<Claim>> GetClaimsForCustomerPolicy(int customerPolicyId);
        Task<IEnumerable<Claim>> GetClaimsByHospital(int hospitalId);
        Task<Claim> AddClaimWithHospital(Claim claim, int hospitalId);
        Task<IEnumerable<Claim>> GetClaimsByOfficer(int claimOfficerId);
    }
}

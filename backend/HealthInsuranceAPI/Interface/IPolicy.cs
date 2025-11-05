using HealthInsuranceAPI.Models;

namespace HealthInsuranceAPI.Interface
{
    public interface IPolicy
    {
        Task<IEnumerable<Policy>> GetAllPolicies();
        Task<Policy> GetPolicyById(int id);
        Task<Policy> AddPolicy(Policy policy);
        Task<Policy> UpdatePolicy(int id, Policy policy);
        Task<Policy> DeletePolicy(int id);
        Task<Policy> PurchasePolicy(int policyId, int customerId);
    }
}

using HealthInsuranceAPI.Interface;
using HealthInsuranceAPI.Models;

namespace HealthInsuranceAPI.Services
{
    public class PolicyService
    {
        private readonly IPolicy _repository;

        public PolicyService(IPolicy repository)
        {
            _repository = repository;
        }

        public async Task<Policy> AddPolicyAsync(Policy policy)
        {
            return await _repository.AddPolicy(policy);
        }

        public async Task<Policy> DeletePolicyAsync(int id)
        {
            return await _repository.DeletePolicy(id);
        }

        public async Task<Policy> GetPolicyByIdAsync(int id)
        {
            return await _repository.GetPolicyById(id);
        }

        public async Task<IEnumerable<Policy>> GetAllPoliciesAsync()
        {
            return await _repository.GetAllPolicies();
        }

        public async Task<Policy> UpdatePolicyAsync(int id, Policy policy)
        {
            return await _repository.UpdatePolicy(id, policy);
        }

        public async Task<Policy> PurchasePolicyAsync(int policyId, int customerId)
        {
            return await _repository.PurchasePolicy(policyId, customerId);
        }
    }
}

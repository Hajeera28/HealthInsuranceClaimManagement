using HealthInsuranceAPI.Data;
using HealthInsuranceAPI.Interface;
using HealthInsuranceAPI.Models;
using Microsoft.EntityFrameworkCore;

namespace HealthInsuranceAPI.Repositories
{
    public class PolicyRepository : IPolicy
    {
        private readonly InsuranceContext _context;

        public PolicyRepository(InsuranceContext context)
        {
            _context = context;
        }
        public async Task<Policy> AddPolicy(Policy policy)
        {
            await _context.Policies.AddAsync(policy);
            await _context.SaveChangesAsync();
            return policy;
        }

        public async Task<Policy> DeletePolicy(int id)
        {
            var res = await _context.Policies.FirstOrDefaultAsync(p => p.PolicyId == id && !p.IsDeleted);

            if (res == null)
                throw new KeyNotFoundException($"Policy with Id {id} not found");

            res.IsDeleted = true;
            await _context.SaveChangesAsync();
            return res;
        }

        public async Task<IEnumerable<Policy>> GetAllPolicies()
        {
            return await _context.Policies.Where(p => !p.IsDeleted).ToListAsync();
        }

        public async Task<Policy> GetPolicyById(int id)
        {
            var res = await _context.Policies.FirstOrDefaultAsync(p => p.PolicyId == id && !p.IsDeleted);

            if (res == null)
                throw new KeyNotFoundException($"Policy with Id {id} not found");

            return res;
        }

        public async Task<Policy> UpdatePolicy(int id, Policy policy)
        {
            var res = await _context.Policies.FirstOrDefaultAsync(p => p.PolicyId == id && !p.IsDeleted);

            if (res == null)
                throw new KeyNotFoundException($"Policy with Id {id} not found");

            res.PolicyNumber = policy.PolicyNumber;
            res.PolicyType = policy.PolicyType;
            res.PremiumAmount = policy.PremiumAmount;
            res.CoverageAmount = policy.CoverageAmount;
            res.StartDate = policy.StartDate;
            res.EndDate = policy.EndDate;

            await _context.SaveChangesAsync();
            return res;
        }

        public async Task<Policy> PurchasePolicy(int policyId, int customerId)
        {
            var policy = await _context.Policies.FirstOrDefaultAsync(p => p.PolicyId == policyId && !p.IsDeleted);
            if (policy == null)
                throw new KeyNotFoundException($"Policy with Id {policyId} not found");

            var customer = await _context.Customers.FirstOrDefaultAsync(c => c.CustomerId == customerId && !c.IsDeleted);
            if (customer == null)
                throw new KeyNotFoundException($"Customer with Id {customerId} not found");

           
            var existingCustomerPolicy = await _context.CustomerPolicies.FirstOrDefaultAsync(cp => 
                cp.CustomerId == customerId && cp.PolicyId == policyId && cp.IsActive && !cp.IsDeleted);
            if (existingCustomerPolicy != null)
                throw new InvalidOperationException($"Customer already has this policy");

            
            var customerPolicy = new CustomerPolicy
            {
                CustomerId = customerId,
                PolicyId = policyId,
                PurchaseDate = DateTime.Now,
                ExpiryDate = DateTime.Now.AddYears(1),
                IsActive = true
            };

            await _context.CustomerPolicies.AddAsync(customerPolicy);
            await _context.SaveChangesAsync();
            return policy;
        }
    }
}

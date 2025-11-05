using HealthInsuranceAPI.DTO;
using HealthInsuranceAPI.Models;
using HealthInsuranceAPI.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace HealthInsuranceAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PolicyController : ControllerBase
    {
        private readonly PolicyService _service;

        public PolicyController(PolicyService service)
        {
            _service = service;
        }

        [HttpGet]
       [Authorize(Roles = "Admin,Customer,ClaimOfficer")]
        public async Task<IEnumerable<Policy>> GetAllPolicies()
        {
            return await _service.GetAllPoliciesAsync();
        }

        [HttpGet("{id}")]
        [Authorize(Roles = "Admin,Customer,ClaimOfficer")]
        public async Task<Policy> GetPolicyById(int id)
        {
            return await _service.GetPolicyByIdAsync(id);
        }

        [HttpPost]
        [Authorize(Roles = "Admin,Customer")]
        public async Task<IActionResult> AddPolicy(PolicyDto policy)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);
            var obj = new Policy { 
                PolicyType=policy.PolicyType,
                PolicyNumber=policy.PolicyNumber,
                CoverageAmount=policy.CoverageAmount,
                PremiumAmount=policy.PremiumAmount,
                StartDate = DateTime.Now,
                EndDate = DateTime.Now.AddYears(1)
            };
            var result = await _service.AddPolicyAsync(obj);
            return Ok(result);
        }

        [HttpPut("{id}")]
        [Authorize(Roles = "Admin")]
        public async Task<Policy> UpdatePolicy(int id, Policy policy)
        {
            return await _service.UpdatePolicyAsync(id, policy);
        }

        [HttpDelete("{id}")]
        [Authorize(Roles = "Admin")]
        public async Task<Policy> DeletePolicy(int id)
        {
            return await _service.DeletePolicyAsync(id);
        }

        [HttpPost("purchase/{policyId}/customer/{customerId}")]
        [Authorize(Roles = "Customer,Admin")]
        public async Task<IActionResult> PurchasePolicy(int policyId, int customerId)
        {
            try
            {
                var result = await _service.PurchasePolicyAsync(policyId, customerId);
                return Ok(result);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }
    }
}

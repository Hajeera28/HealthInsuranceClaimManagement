using HealthInsuranceAPI.Data;
using HealthInsuranceAPI.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace HealthInsuranceAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CustomerPolicyController : ControllerBase
    {
        private readonly InsuranceContext _context;

        public CustomerPolicyController(InsuranceContext context)
        {
            _context = context;
        }

        [HttpGet("customer/{customerId}")]
        // [Authorize(Roles = "Customer,Admin")]
        public async Task<IActionResult> GetCustomerPolicies(int customerId)
        {
           
            var allCustomerPolicies = await _context.CustomerPolicies.ToListAsync();
            Console.WriteLine($"Total CustomerPolicies in DB: {allCustomerPolicies.Count}");
            
            var customerPolicies = await _context.CustomerPolicies
                .Where(cp => cp.CustomerId == customerId && cp.IsActive && !cp.IsDeleted)
                .Include(cp => cp.Policy)
                .Select(cp => new
                {
                    CustomerPolicyId = cp.CustomerPolicyId,
                    CustomerId = cp.CustomerId,
                    PolicyId = cp.PolicyId,
                    PurchaseDate = cp.PurchaseDate,
                    ExpiryDate = cp.ExpiryDate,
                    IsActive = cp.IsActive,
                    IsDeleted = cp.IsDeleted,
                    Policy = cp.Policy
                })
                .ToListAsync();

            Console.WriteLine($"CustomerPolicies for customer {customerId}: {customerPolicies.Count}");
            return Ok(customerPolicies);
        }

        [HttpPost("{customerPolicyId}/deactivate")]
        [Authorize(Roles = "Customer,Admin")]
        public async Task<IActionResult> DeactivatePolicy(int customerPolicyId)
        {
            var customerPolicy = await _context.CustomerPolicies
                .FirstOrDefaultAsync(cp => cp.CustomerPolicyId == customerPolicyId && !cp.IsDeleted);

            if (customerPolicy == null)
                return NotFound();

            customerPolicy.IsActive = false;
            await _context.SaveChangesAsync();

            return Ok(new { message = "Policy deactivated successfully" });
        }
    }
}
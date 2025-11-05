using HealthInsuranceAPI.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace HealthInsuranceAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CustomerDashboardController : ControllerBase
    {
        private readonly InsuranceContext _context;

        public CustomerDashboardController(InsuranceContext context)
        {
            _context = context;
        }

        [HttpGet("{customerId}")]
        public async Task<IActionResult> GetCustomerDashboard(int customerId)
        {
            var customer = await _context.Customers
                .Where(c => c.CustomerId == customerId && !c.IsDeleted)
                .FirstOrDefaultAsync();

            if (customer == null)
                return NotFound();

            var customerPolicies = await _context.CustomerPolicies
                .Include(cp => cp.Policy)
                .Where(cp => cp.CustomerId == customerId && cp.IsActive && !cp.IsDeleted)
                .Select(cp => new
                {
                    cp.CustomerPolicyId,
                    cp.CustomerId,
                    cp.PolicyId,
                    cp.PurchaseDate,
                    cp.ExpiryDate,
                    cp.IsActive,
                    Policy = cp.Policy
                })
                .ToListAsync();

            var result = new
            {
                customer.CustomerId,
                customer.FullName,
                customer.Email,
                customer.PhoneNumber,
                customer.Address,
                customer.DateOfBirth,
                CustomerPolicies = customerPolicies
            };

            return Ok(result);
        }

        [HttpGet("{customerId}/claims")]
        public async Task<IActionResult> GetCustomerClaims(int customerId)
        {
            var claims = await _context.Claims
                .Include(c => c.CustomerPolicy)
                    .ThenInclude(cp => cp.Policy)
                .Include(c => c.CustomerPolicy)
                    .ThenInclude(cp => cp.Customer)
                .Where(c => c.CustomerPolicy.CustomerId == customerId && !c.IsDeleted)
                .OrderByDescending(c => c.ClaimDate)
                .ToListAsync();

            return Ok(claims);
        }
    }
}
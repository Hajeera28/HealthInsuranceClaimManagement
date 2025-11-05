using HealthInsuranceAPI.DTO;
using HealthInsuranceAPI.Models;
using HealthInsuranceAPI.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace HealthInsuranceAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ClaimController : ControllerBase
    {
        private readonly ClaimService _service;

        public ClaimController(ClaimService service)
        {
            _service = service;
        }

        
        [HttpGet]
        [Authorize(Roles = "Admin,ClaimOfficer,Hospital,Customer")]
        public async Task<IEnumerable<Claim>> GetAllClaims()
        {
            return await _service.GetAllClaimsAsync();
        }

        [HttpGet("officer/{claimOfficerId}")]
        [Authorize(Roles = "ClaimOfficer")]
        public async Task<IEnumerable<Claim>> GetClaimsByOfficer(int claimOfficerId)
        {
            return await _service.GetClaimsByOfficerAsync(claimOfficerId);
        }

        [HttpGet("{id}/document")]
        [Authorize(Roles = "ClaimOfficer,Admin")]
        public async Task<IActionResult> GetClaimDocument(int id)
        {
            var claim = await _service.GetClaimByIdAsync(id);
            if (claim?.DocumentPath == null)
                return NotFound("Document not found");

            return File(claim.DocumentPath, "application/octet-stream", $"claim_{id}_document.pdf");
        }

        
        [HttpGet("hospital/{hospitalId}")]
        [Authorize(Roles = "Hospital")]
        public async Task<IEnumerable<Claim>> GetClaimsByHospital(int hospitalId)
        {
            return await _service.GetClaimsByHospitalAsync(hospitalId);
        }

       
        [HttpGet("{id}")]
        [Authorize(Roles = "Admin,ClaimOfficer,Hospital")]
        public async Task<Claim> GetClaimById(int id)
        {
            return await _service.GetClaimByIdAsync(id);
        }

        
        [HttpPost]
        [Authorize(Roles = "Hospital")]
        public async Task<IActionResult> AddClaim([FromForm] decimal claimAmount, [FromForm] int customerPolicyId, [FromForm] int hospitalId, [FromForm] int claimOfficerId, IFormFile? documentFile)
        {
            // Validate claim amount against remaining coverage
            var remainingCoverage = await GetRemainingCoverage(customerPolicyId);
            if (claimAmount > remainingCoverage)
            {
                return BadRequest($"Claim amount ({claimAmount:C}) exceeds remaining coverage ({remainingCoverage:C})");
            }

            byte[]? documentData = null;
            if (documentFile != null && documentFile.Length > 0)
            {
                using (var memoryStream = new MemoryStream())
                {
                    await documentFile.CopyToAsync(memoryStream);
                    documentData = memoryStream.ToArray();
                }
            }

            var claim = new Claim
            {
                ClaimDate = DateTime.Now,
                SubmittedDate = DateTime.Now,
                ClaimAmount = claimAmount,
                DocumentPath = documentData,
                CustomerPolicyId = customerPolicyId,
                Status = "Submitted",
                ClaimOfficerId = claimOfficerId
            };

            var result = await _service.AddClaimWithHospitalAsync(claim, hospitalId);
            
            var notificationService = HttpContext.RequestServices.GetRequiredService<NotificationService>();
            await notificationService.CreateClaimStatusNotification(result.ClaimId, "Submitted");
            
            return Ok(result);
        }

        private async Task<decimal> GetRemainingCoverage(int customerPolicyId)
        {
            var customerPolicy = await _service.GetCustomerPolicyWithClaims(customerPolicyId);
            if (customerPolicy?.Policy == null) return 0;

            var approvedClaims = customerPolicy.Policy.CustomerPolicies
                .SelectMany(cp => _service.GetClaimsForCustomerPolicy(cp.CustomerPolicyId).Result)
                .Where(c => c.Status == "Approved")
                .Sum(c => c.ClaimAmount);

            return customerPolicy.Policy.CoverageAmount - approvedClaims;
        }

        
        [HttpPut("{id}")]
        [Authorize(Roles = "Admin,ClaimOfficer,Hospital")]
        public async Task<IActionResult> UpdateClaim(int id, [FromBody] Claim claim)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            try
            {
                var updatedClaim = await _service.UpdateClaimAsync(id, claim);
                return Ok(updatedClaim);
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(ex.Message);
            }
        }

        
        [HttpDelete("{id}")]
        [Authorize(Roles = "Admin,ClaimOfficer,Hospital")]
        public async Task<IActionResult> DeleteClaim(int id)
        {
            try
            {
                var deletedClaim = await _service.DeleteClaimAsync(id);
                return Ok(deletedClaim);
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(ex.Message);
            }
        }

        // PATCH: api/Claim/5/status
        [HttpPatch("{id}/status")]
        [Authorize(Roles = "Admin,ClaimOfficer")]
        public async Task<IActionResult> UpdateClaimStatus(int id, [FromBody] dynamic statusData)
        {
            try
            {
                string status = statusData.status;
                var claim = await _service.GetClaimByIdAsync(id);
                
                // Validate status transition
                if (!IsValidStatusTransition(claim.Status, status))
                {
                    return BadRequest($"Invalid status transition from {claim.Status} to {status}");
                }
                
                claim.Status = status;
                if (status == "Approved")
                {
                    claim.SettlementDate = DateTime.Now;
                }
                
                var updatedClaim = await _service.UpdateClaimAsync(id, claim);
                
                // Create notification
                var notificationService = HttpContext.RequestServices.GetRequiredService<NotificationService>();
                await notificationService.CreateClaimStatusNotification(id, status);
                
                return Ok(updatedClaim);
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(ex.Message);
            }
        }

        private bool IsValidStatusTransition(string currentStatus, string newStatus)
        {
            return currentStatus switch
            {
                "Submitted" => newStatus == "Under Review",
                "Under Review" => newStatus == "Approved" || newStatus == "Rejected",
                _ => false
            };
        }
    }
}

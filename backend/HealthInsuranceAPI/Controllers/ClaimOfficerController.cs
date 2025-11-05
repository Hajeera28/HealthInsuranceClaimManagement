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
    public class ClaimOfficerController : ControllerBase
    {
        private readonly ClaimOfficerService _service;

        public ClaimOfficerController(ClaimOfficerService service)
        {
            _service = service;
        }

        [HttpGet]
      //  [Authorize(Roles = "Admin")]
        public async Task<IEnumerable<ClaimOfficer>> GetAllOfficers()
        {
            return await _service.GetAllOfficersAsync();
        }

        [HttpGet("{id}")]
        [Authorize(Roles = "Admin")]
        public async Task<ClaimOfficer> GetOfficerById(int id)
        {
            return await _service.GetOfficerByIdAsync(id);
        }

        [HttpPost]
        [Authorize(Roles = "Admin")]
        public async Task<ActionResult<ClaimOfficer>> AddOfficer(ClaimOfficerDto officer)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var obj = new ClaimOfficer {
            OfficerName=officer.OfficerName,
            Email=officer.Email,
            PhoneNumber=officer.Phone,
            Department=officer.Department
            };


            var result = await _service.AddOfficerAsync(obj);
            return Ok(result);
        }

        [HttpPut("{id}")]
        [Authorize(Roles = "Admin")]
        public async Task<ClaimOfficer> UpdateOfficer(int id, ClaimOfficer officer)
        {
            return await _service.UpdateOfficerAsync(id, officer);
        }

        [HttpDelete("{id}")]
        [Authorize(Roles = "Admin")]
        public async Task<ClaimOfficer> DeleteOfficer(int id)
        {
            return await _service.DeleteOfficerAsync(id);
        }
    
}
}

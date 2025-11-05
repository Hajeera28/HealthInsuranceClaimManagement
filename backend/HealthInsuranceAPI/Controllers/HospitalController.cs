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
    public class HospitalController : ControllerBase
    {
        private readonly HospitalService _service;

        public HospitalController(HospitalService service)
        {
            _service = service;
        }

        [HttpGet]
        [Authorize(Roles = "Admin,Customer,ClaimOfficer,Hospital")]
        public async Task<IEnumerable<Hospital>> GetAllHospitals()
        {
            return await _service.GetAllHospitalsAsync();
        }

        [HttpGet("{id}")]
        [Authorize(Roles = "Admin,Customer,ClaimOfficer")]
        public async Task<Hospital> GetHospitalById(int id)
        {
            return await _service.GetHospitalByIdAsync(id);
        }

        [HttpPost]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> AddHospital([FromForm] string hospitalName, [FromForm] string address, [FromForm] string contactNumber, IFormFile? imageFile)
        {
            if (string.IsNullOrEmpty(hospitalName) || string.IsNullOrEmpty(address) || string.IsNullOrEmpty(contactNumber))
                return BadRequest("Required fields are missing");

            byte[]? imageData = null;
            if (imageFile != null && imageFile.Length > 0)
            {
                using (var memoryStream = new MemoryStream())
                {
                    await imageFile.CopyToAsync(memoryStream);
                    imageData = memoryStream.ToArray();
                }
            }

            var obj = new Hospital {
                HospitalName = hospitalName,
                Address = address,
                ContactNumber = contactNumber,
                ImageUrl = imageData
            };

            var result = await _service.AddHospitalAsync(obj);
            return Ok(result);
        }

        [HttpPut("{id}")]
        [Authorize(Roles = "Admin,Hospital")]
        public async Task<IActionResult> UpdateHospital(int id, [FromForm] string hospitalName, [FromForm] string address, [FromForm] string contactNumber, IFormFile? imageFile)
        {
            var hospital = await _service.GetHospitalByIdAsync(id);
            if (hospital == null)
                return NotFound();

            byte[]? imageData = hospital.ImageUrl; // Keep existing image
            if (imageFile != null && imageFile.Length > 0)
            {
                using (var memoryStream = new MemoryStream())
                {
                    await imageFile.CopyToAsync(memoryStream);
                    imageData = memoryStream.ToArray();
                }
            }

            hospital.HospitalName = hospitalName;
            hospital.Address = address;
            hospital.ContactNumber = contactNumber;
            hospital.ImageUrl = imageData;

            var updatedHospital = await _service.UpdateHospitalAsync(id, hospital);
            return Ok(updatedHospital);
        }

        [HttpDelete("{id}")]
        [Authorize(Roles = "Admin")]
        public async Task<Hospital> DeleteHospital(int id)
        {
            return await _service.DeleteHospitalAsync(id);
        }
    }
}

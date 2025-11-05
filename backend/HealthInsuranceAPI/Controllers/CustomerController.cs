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
    public class CustomerController : ControllerBase
    {
        private readonly CustomerService _service;

        public CustomerController(CustomerService service)
        {
            _service = service;
        }

        [HttpGet]
        // [Authorize(Roles = "Admin,ClaimOfficer")]
        public async Task<IEnumerable<Customer>> GetAllCustomers()
        {
            return await _service.GetAllCustomersAsync();
        }

        [HttpGet("{id}")]
        [Authorize(Roles = "Admin,ClaimOfficer")]
        public async Task<Customer> GetCustomerById(int id)
        {
            return await _service.GetCustomerByIdAsync(id);
        }

        [HttpGet("username/{username}")]
        public async Task<Customer?> GetCustomerByUsername(string username)
        {
            return await _service.GetCustomerByUsernameAsync(username);
        }

        [HttpPost]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> AddCustomer(CustomerDto customer)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var obj = new Customer
            {
                FullName = customer.FullName,
                Email = customer.Email,
                PhoneNumber = customer.PhoneNumber,
                DateOfBirth = customer.DateOfBirth,
                Address = customer.Address,
                ImageUrl = customer.ImageUrl
            };

            var result = await _service.AddCustomerAsync(obj);
            return Ok(result);
        }

        [HttpPut("{id}")]
        [Authorize(Roles = "Admin,Customer")]
        public async Task<IActionResult> UpdateCustomer(int id, [FromForm] string fullName, [FromForm] string email, [FromForm] string phoneNumber, [FromForm] string address, [FromForm] string dateOfBirth, IFormFile? imageFile)
        {
            var customer = await _service.GetCustomerByIdAsync(id);
            if (customer == null)
                return NotFound();

            byte[]? imageData = customer.ImageUrl; 
            if (imageFile != null && imageFile.Length > 0)
            {
                using (var memoryStream = new MemoryStream())
                {
                    await imageFile.CopyToAsync(memoryStream);
                    imageData = memoryStream.ToArray();
                }
            }

            customer.FullName = fullName;
            customer.Email = email;
            customer.PhoneNumber = phoneNumber;
            customer.Address = address;
            customer.ImageUrl = imageData;

            if (DateTime.TryParse(dateOfBirth, out DateTime parsedDate))
            {
                customer.DateOfBirth = parsedDate;
            }

            var updatedCustomer = await _service.UpdateCustomerAsync(id, customer);
            return Ok(updatedCustomer);
        }

        [HttpDelete("{id}")]
        [Authorize(Roles = "Admin")]
        public async Task<Customer> DeleteCustomer(int id)
        {
            return await _service.DeleteCustomerAsync(id);
        }
    }
}

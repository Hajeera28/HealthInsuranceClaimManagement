using HealthInsuranceAPI.Data;
using HealthInsuranceAPI.DTO;
using HealthInsuranceAPI.Interface;
using HealthInsuranceAPI.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace HealthInsuranceAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class TokenController : ControllerBase
    {
        private readonly InsuranceContext _con;
        private readonly IToken _tokenService;

        public TokenController(InsuranceContext con, IToken tokenService)
        {
            _con = con;
            _tokenService = tokenService;
        }

        
        [HttpPost("login")]
        public async Task<IActionResult> Login(UserDto userData)
        {
            if (userData != null && !string.IsNullOrEmpty(userData.Username) &&
                !string.IsNullOrEmpty(userData.PasswordHash))
            {
                var user = await GetUser(userData.Username, userData.PasswordHash);
                if (user != null)
                {
                    var token = _tokenService.GenerateToken(user);
                    return Ok(new { token, username = user.Username, role = user.Role });
                }
                else
                {
                    return BadRequest("Invalid credentials");
                }
            }
            return BadRequest("Invalid request data");
        }

      
        [HttpPost("register/customer")]
        public async Task<IActionResult> RegisterCustomer(CustomerRegistrationDto dto)
        {
            if (dto == null || string.IsNullOrEmpty(dto.Username) || string.IsNullOrEmpty(dto.PasswordHash))
                return BadRequest("Invalid request data");

            if (dto.PasswordHash != dto.ConfirmPassword)
                return BadRequest("Password and confirm password do not match");

            var existing = await _con.Users.FirstOrDefaultAsync(u => u.Username == dto.Username);
            if (existing != null)
                return BadRequest("Username already exists");

            var newUser = new User
            {
                Username = dto.Username,
                PasswordHash = dto.PasswordHash,
                Role = "Customer"
            };

            _con.Users.Add(newUser);
            await _con.SaveChangesAsync();

            var newCustomer = new Customer
            {
                FullName = dto.Username,
                Email = dto.Email,
                PhoneNumber = dto.PhoneNumber,
                Address = dto.Address ?? string.Empty,
                DateOfBirth = dto.DateOfBirth,
                ImageUrl = null,
                UserId = newUser.UserId
            };

            _con.Customers.Add(newCustomer);
            await _con.SaveChangesAsync();

            return Ok(new { message = "Customer registered successfully", user = newUser });
        }

        [HttpPost("register/hospital")]
        public async Task<IActionResult> RegisterHospital(HospitalRegistrationDto dto)
        {
            if (dto == null || string.IsNullOrEmpty(dto.Username) || string.IsNullOrEmpty(dto.PasswordHash))
                return BadRequest("Invalid request data");

            if (dto.PasswordHash != dto.ConfirmPassword)
                return BadRequest("Password and confirm password do not match");

            var existing = await _con.Users.FirstOrDefaultAsync(u => u.Username == dto.Username);
            if (existing != null)
                return BadRequest("Username already exists");

            var newUser = new User
            {
                Username = dto.Username,
                PasswordHash = dto.PasswordHash,
                Role = "Hospital"
            };

            _con.Users.Add(newUser);
            await _con.SaveChangesAsync();

            var newHospital = new Hospital
            {
                HospitalName = dto.Username,
                Address = dto.Address ?? string.Empty,
                ContactNumber = dto.ContactNumber ?? string.Empty,
                ImageUrl = null,
                UserId = newUser.UserId
            };

            _con.Hospitals.Add(newHospital);
            await _con.SaveChangesAsync();

            return Ok(new { message = "Hospital registered successfully", user = newUser });
        }

        [HttpPost("register/claimofficer")]
        public async Task<IActionResult> RegisterClaimOfficer(ClaimOfficerRegistrationDto dto)
        {
            if (dto == null || string.IsNullOrEmpty(dto.Username) || string.IsNullOrEmpty(dto.PasswordHash))
                return BadRequest("Invalid request data");

            if (dto.PasswordHash != dto.ConfirmPassword)
                return BadRequest("Password and confirm password do not match");

            var existing = await _con.Users.FirstOrDefaultAsync(u => u.Username == dto.Username);
            if (existing != null)
                return BadRequest("Username already exists");

            var newUser = new User
            {
                Username = dto.Username,
                PasswordHash = dto.PasswordHash,
                Role = "ClaimOfficer"
            };

            _con.Users.Add(newUser);
            await _con.SaveChangesAsync();

            var newOfficer = new ClaimOfficer
            {
                OfficerName = dto.Username,
                Email = dto.Email,
                PhoneNumber = dto.PhoneNumber ?? string.Empty,
                Department = "Claims",
                UserId = newUser.UserId
            };

            _con.ClaimOfficers.Add(newOfficer);
            await _con.SaveChangesAsync();

            return Ok(new { message = "Claim Officer registered successfully", user = newUser });
        }



        private async Task<User?> GetUser(string username, string password)
        {
            return await _con.Users
                .FirstOrDefaultAsync(u => u.Username == username && u.PasswordHash == password);
        }
    }
}

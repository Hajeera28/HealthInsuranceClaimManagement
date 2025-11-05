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
    public class UserController : ControllerBase
    {

        private readonly UserService _service;

        public UserController(UserService service)
        {
            _service = service;
        }

        [HttpGet]
        public async Task<IEnumerable<User>> GetAllUsers()
        {
            return await _service.GetAllUsersAsync();
        }

        [HttpGet("{id}")]
        public async Task<User> GetUserById(int id)
        {
            return await _service.GetUserByIdAsync(id);
        }

        [HttpPost]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> AddUser(UserDto user)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);
            var obj = new User {
                Username=user.Username,
                PasswordHash=user.PasswordHash,
                Role=user.Role
            };

            var result = await _service.AddUserAsync(obj);
            return Ok(result);
        }

        [HttpPut("{id}")]
        [Authorize(Roles = "Admin")]
        public async Task<User> UpdateUser(int id, User user)
        {
            return await _service.UpdateUserAsync(id, user);
        }

        [HttpDelete("{id}")]
        [Authorize(Roles = "Admin")]
        public async Task<User> DeleteUser(int id)
        {
            return await _service.DeleteUserAsync(id);
        }
    }
}

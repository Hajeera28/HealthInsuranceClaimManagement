using HealthInsuranceAPI.Interface;
using HealthInsuranceAPI.Models;

namespace HealthInsuranceAPI.Services
{
    public class UserService
    {
        private readonly IUser _repository;

        public UserService(IUser repository)
        {
            _repository = repository;
        }

        public async Task<User> AddUserAsync(User user)
        {
            return await _repository.AddUser(user);
        }

        public async Task<User> DeleteUserAsync(int id)
        {
            return await _repository.DeleteUser(id);
        }

        public async Task<User> GetUserByIdAsync(int id)
        {
            return await _repository.GetUserById(id);
        }

        public async Task<IEnumerable<User>> GetAllUsersAsync()
        {
            return await _repository.GetAllUsers();
        }

        public async Task<User> UpdateUserAsync(int id, User user)
        {
            return await _repository.UpdateUser(id, user);
        }
    
   }
}

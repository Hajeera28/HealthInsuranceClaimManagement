using HealthInsuranceAPI.Data;
using HealthInsuranceAPI.Interface;
using HealthInsuranceAPI.Models;
using Microsoft.EntityFrameworkCore;

namespace HealthInsuranceAPI.Repositories
{
    public class UserRepository : IUser
    {
        private readonly InsuranceContext _context;

        public UserRepository(InsuranceContext context)
        {
            _context = context;
        }
        public async Task<User> AddUser(User user)
        {
            await _context.Users.AddAsync(user);
            await _context.SaveChangesAsync();
            return user;
        }

        public async Task<User> DeleteUser(int id)
        {
            var res = await _context.Users.FirstOrDefaultAsync(c => c.UserId == id && !c.IsDeleted);

            if (res == null)
                throw new KeyNotFoundException($"User with Id {id} not found");

            res.IsDeleted = true;
            await _context.SaveChangesAsync();
            return res;
        }

        public async  Task<IEnumerable<User>> GetAllUsers()
        {
            return await _context.Users.Where(u => !u.IsDeleted).ToListAsync();
        }

        public async Task<User> GetUserById(int id)
        {
            var res = await _context.Users.FirstOrDefaultAsync(h => h.UserId == id && !h.IsDeleted);

            if (res == null)
                throw new KeyNotFoundException($"User with Id {id} not found");

            return res;
        }

        public async Task<User> UpdateUser(int id, User user)
        {
            var res = await _context.Users.FirstOrDefaultAsync(u => u.UserId == id && !u.IsDeleted);

            if (res == null)
                throw new KeyNotFoundException($"User with Id {id} not found");

            res.Username = user.Username;
            res.PasswordHash = user.PasswordHash;   
            res.Role = user.Role;

            await _context.SaveChangesAsync();
            return res;
        }
    }
}

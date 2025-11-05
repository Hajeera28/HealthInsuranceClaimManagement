using HealthInsuranceAPI.Data;
using HealthInsuranceAPI.Interface;
using HealthInsuranceAPI.Models;
using Microsoft.EntityFrameworkCore;

namespace HealthInsuranceAPI.Repositories
{
    public class CustomerRepository : ICustomer
    {
        private readonly InsuranceContext _context;

        public CustomerRepository(InsuranceContext context)
        {
            _context = context;
        }
        public async Task<Customer> AddCustomer(Customer customer)
        {
            await _context.Customers.AddAsync(customer);
            await _context.SaveChangesAsync();
            return customer;
        }

        public async Task<Customer> DeleteCustomer(int id)
        {
            var res = await _context.Customers.FirstOrDefaultAsync(c => c.CustomerId == id && !c.IsDeleted);

            if (res == null)
                throw new KeyNotFoundException($"Customer with Id {id} not found");

            res.IsDeleted = true;
            await _context.SaveChangesAsync();
            return res;
        }

        public async Task<IEnumerable<Customer>> GetAllCustomers()
        {
            return await _context.Customers
                .Where(c => !c.IsDeleted)
                .Include(c => c.CustomerPolicies.Where(cp => cp.IsActive && !cp.IsDeleted))
                .ThenInclude(cp => cp.Policy)
                .ToListAsync();
        }

        public async Task<Customer> GetCustomerById(int id)
        {
            var res = await _context.Customers.FirstOrDefaultAsync(c => c.CustomerId == id && !c.IsDeleted);

            if (res == null)
                throw new KeyNotFoundException($"Customer with Id {id} not found");

            return res;
        }

        public async Task<Customer> UpdateCustomer(int id, Customer customer)
        {
            var res = await _context.Customers.FirstOrDefaultAsync(c => c.CustomerId == id && !c.IsDeleted);

            if (res == null)
                throw new KeyNotFoundException($"Customer with Id {id} not found");

            res.FullName = customer.FullName;
            res.Email = customer.Email;
            res.PhoneNumber = customer.PhoneNumber;
            res.Address = customer.Address;
            res.DateOfBirth = customer.DateOfBirth;
            res.ImageUrl = customer.ImageUrl;

            await _context.SaveChangesAsync();
            return res;
        }

        public async Task<Customer?> GetCustomerByUsername(string username)
        {
            return await _context.Customers
                .Include(c => c.User)
                .Include(c => c.CustomerPolicies.Where(cp => cp.IsActive && !cp.IsDeleted))
                .ThenInclude(cp => cp.Policy)
                .FirstOrDefaultAsync(c => !c.IsDeleted && c.User != null && c.User.Username == username);
        }
    }
}

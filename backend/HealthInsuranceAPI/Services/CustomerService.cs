using HealthInsuranceAPI.Interface;
using HealthInsuranceAPI.Models;

namespace HealthInsuranceAPI.Services
{
    public class CustomerService
    {
        private readonly ICustomer _repository;

        public CustomerService(ICustomer repository)
        {
            _repository = repository;
        }

        public async Task<Customer> AddCustomerAsync(Customer customer)
        {
            return await _repository.AddCustomer(customer);
        }

        public async Task<Customer> DeleteCustomerAsync(int id)
        {
            return await _repository.DeleteCustomer(id);
        }

        public async Task<Customer> GetCustomerByIdAsync(int id)
        {
            return await _repository.GetCustomerById(id);
        }

        public async Task<IEnumerable<Customer>> GetAllCustomersAsync()
        {
            return await _repository.GetAllCustomers();
        }

        public async Task<Customer> UpdateCustomerAsync(int id, Customer customer)
        {
            return await _repository.UpdateCustomer(id, customer);
        }

        public async Task<Customer?> GetCustomerByUsernameAsync(string username)
        {
            return await _repository.GetCustomerByUsername(username);
        }
    }
}

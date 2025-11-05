using HealthInsuranceAPI.Models;

namespace HealthInsuranceAPI.Interface
{
    public interface ICustomer
    {
        Task<IEnumerable<Customer>> GetAllCustomers();
        Task<Customer> GetCustomerById(int id);
        Task<Customer> AddCustomer(Customer customer);
        Task<Customer> UpdateCustomer(int id, Customer customer);
        Task<Customer> DeleteCustomer(int id);
        Task<Customer?> GetCustomerByUsername(string username);
    }
}

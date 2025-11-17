using POS.Core.Entities;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace POS.Application.Interfaces.Services
{
    public interface ICustomerService
    {
        Task<IEnumerable<Customer>> GetAllCustomersAsync();
        Task AddCustomerAsync(Customer customer);
        void UpdateCustomer(Customer customer);
        void DeleteCustomer(Customer customer);
        Task<bool> SaveChangesAsync();
    }
}

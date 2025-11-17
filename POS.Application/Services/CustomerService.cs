using POS.Application.Interfaces;
using POS.Application.Interfaces.Services;
using POS.Core.Entities;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace POS.Application.Services
{
    public class CustomerService : ICustomerService
    {
        private readonly IUnitOfWork _unitOfWork;

        public CustomerService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<IEnumerable<Customer>> GetAllCustomersAsync()
        {
            return await _unitOfWork.Customers.GetAllAsync();
        }

        public async Task AddCustomerAsync(Customer customer)
        {
            await _unitOfWork.Customers.AddAsync(customer);
        }

        public void UpdateCustomer(Customer customer)
        {
            _unitOfWork.Customers.Update(customer);
        }

        public void DeleteCustomer(Customer customer)
        {
            _unitOfWork.Customers.Remove(customer);
        }

        public async Task<bool> SaveChangesAsync()
        {
            return await _unitOfWork.CompleteAsync() > 0;
        }
    }
}

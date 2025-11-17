using POS.Application.Interfaces;
using POS.Application.Interfaces.Services;
using POS.Core.Entities;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace POS.Application.Services
{
    public class SupplierService : ISupplierService
    {
        private readonly IUnitOfWork _unitOfWork;

        public SupplierService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<IEnumerable<Supplier>> GetAllSuppliersAsync()
        {
            return await _unitOfWork.Suppliers.GetAllAsync();
        }

        public async Task AddSupplierAsync(Supplier supplier)
        {
            await _unitOfWork.Suppliers.AddAsync(supplier);
        }

        public void UpdateSupplier(Supplier supplier)
        {
            _unitOfWork.Suppliers.Update(supplier);
        }

        public void DeleteSupplier(Supplier supplier)
        {
            _unitOfWork.Suppliers.Remove(supplier);
        }

        public async Task<bool> SaveChangesAsync()
        {
            return await _unitOfWork.CompleteAsync() > 0;
        }
    }
}

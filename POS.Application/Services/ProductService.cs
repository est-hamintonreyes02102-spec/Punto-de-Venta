using POS.Application.Interfaces;
using POS.Application.Interfaces.Services;
using POS.Core.Entities;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace POS.Application.Services
{
    public class ProductService : IProductService
    {
        private readonly IUnitOfWork _unitOfWork;

        public ProductService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<IEnumerable<Product>> GetAllProductsAsync()
        {
            return await _unitOfWork.Products.GetAllAsync();
        }

        public async Task<Product> GetProductByIdAsync(int id)
        {
            return await _unitOfWork.Products.GetByIdAsync(id);
        }

        public async Task AddProductAsync(Product product)
        {
            await _unitOfWork.Products.AddAsync(product);
        }

        public void UpdateProduct(Product product)
        {
            _unitOfWork.Products.Update(product);
        }

        public void DeleteProduct(Product product)
        {
            _unitOfWork.Products.Remove(product);
        }

        public async Task<bool> SaveChangesAsync()
        {
            return await _unitOfWork.CompleteAsync() > 0;
        }
    }
}

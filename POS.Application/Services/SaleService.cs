using POS.Application.Interfaces;
using POS.Application.Interfaces.Services;
using POS.Core.Entities;
using POS.Presentation.ViewModels; // Pragmatic exception for CartItemViewModel
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace POS.Application.Services
{
    public class SaleService : ISaleService
    {
        private readonly IUnitOfWork _unitOfWork;

        public SaleService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<Sale> CreateSaleAsync(IEnumerable<CartItemViewModel> cartItems, int userId, int? customerId)
        {
            var sale = new Sale
            {
                SaleDate = DateTime.UtcNow,
                UserId = userId,
                CustomerId = customerId,
                InvoiceNumber = $"INV-{DateTime.UtcNow:yyyyMMddHHmmss}",
                SaleDetails = new List<SaleDetail>()
            };

            decimal total = 0;
            foreach (var item in cartItems)
            {
                var saleDetail = new SaleDetail
                {
                    ProductId = item.Product.Id,
                    Quantity = item.Quantity,
                    UnitPrice = item.Product.SalePrice,
                    Discount = 0
                };
                total += item.Subtotal;
                sale.SaleDetails.Add(saleDetail);

                // Update stock
                var product = await _unitOfWork.Products.GetByIdAsync(item.Product.Id);
                if (product != null)
                {
                    product.Stock -= item.Quantity;
                    _unitOfWork.Products.Update(product);
                }
            }

            sale.Total = total;

            await _unitOfWork.Sales.AddAsync(sale);
            await _unitOfWork.CompleteAsync();

            return sale;
        }
    }
}

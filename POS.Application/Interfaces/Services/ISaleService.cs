using POS.Core.Entities;
using POS.Presentation.ViewModels; // Temporary reference to ViewModel
using System.Collections.Generic;
using System.Threading.Tasks;

namespace POS.Application.Interfaces.Services
{
    public interface ISaleService
    {
        Task<Sale> CreateSaleAsync(IEnumerable<CartItemViewModel> cartItems, int userId, int? customerId);
    }
}

using POS.Application.Interfaces.Repositories;
using System.Threading.Tasks;

namespace POS.Application.Interfaces
{
    public interface IUnitOfWork : IDisposable
    {
        IProductRepository Products { get; }
        ISaleRepository Sales { get; }
        ICustomerRepository Customers { get; }
        ISupplierRepository Suppliers { get; }
        ICategoryRepository Categories { get; }
        IUserRepository Users { get; }
        IRoleRepository Roles { get; }
        Task<int> CompleteAsync();
    }
}

using POS.Application.Interfaces;
using POS.Application.Interfaces.Repositories;
using POS.Infrastructure.Persistence.Contexts;
using System.Threading.Tasks;

namespace POS.Infrastructure.Repositories
{
    public class UnitOfWork : IUnitOfWork
    {
        private readonly ApplicationDbContext _context;
        public IProductRepository Products { get; }
        public ISaleRepository Sales { get; }
        public ICustomerRepository Customers { get; }
        public ISupplierRepository Suppliers { get; }
        public ICategoryRepository Categories { get; }
        public IUserRepository Users { get; }
        public IRoleRepository Roles { get; }

        public UnitOfWork(ApplicationDbContext context)
        {
            _context = context;
            Products = new ProductRepository(_context);
            Sales = new SaleRepository(_context);
            Customers = new CustomerRepository(_context);
            Suppliers = new SupplierRepository(_context);
            Categories = new CategoryRepository(_context);
            Users = new UserRepository(_context);
            Roles = new RoleRepository(_context);
        }

        public async Task<int> CompleteAsync()
        {
            return await _context.SaveChangesAsync();
        }

        public void Dispose()
        {
            _context.Dispose();
        }
    }
}

using POS.Application.Interfaces.Repositories;
using POS.Core.Entities;
using POS.Infrastructure.Persistence.Contexts;

namespace POS.Infrastructure.Repositories
{
    public class ProductRepository : GenericRepository<Product>, IProductRepository
    {
        public ProductRepository(ApplicationDbContext context) : base(context)
        {
        }
    }
}

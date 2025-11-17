using POS.Application.Interfaces.Repositories;
using POS.Core.Entities;
using POS.Infrastructure.Persistence.Contexts;

namespace POS.Infrastructure.Repositories
{
    public class SupplierRepository : GenericRepository<Supplier>, ISupplierRepository
    {
        public SupplierRepository(ApplicationDbContext context) : base(context)
        {
        }
    }
}

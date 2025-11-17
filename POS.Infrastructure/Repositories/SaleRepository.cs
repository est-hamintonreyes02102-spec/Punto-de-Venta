using POS.Application.Interfaces.Repositories;
using POS.Core.Entities;
using POS.Infrastructure.Persistence.Contexts;

namespace POS.Infrastructure.Repositories
{
    public class SaleRepository : GenericRepository<Sale>, ISaleRepository
    {
        public SaleRepository(ApplicationDbContext context) : base(context)
        {
        }
    }
}

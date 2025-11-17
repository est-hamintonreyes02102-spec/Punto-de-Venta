using POS.Application.Interfaces.Repositories;
using POS.Core.Entities;
using POS.Infrastructure.Persistence.Contexts;

namespace POS.Infrastructure.Repositories
{
    public class CategoryRepository : GenericRepository<Category>, ICategoryRepository
    {
        public CategoryRepository(ApplicationDbContext context) : base(context)
        {
        }
    }
}

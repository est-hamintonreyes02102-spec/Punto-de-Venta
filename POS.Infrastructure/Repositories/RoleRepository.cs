using POS.Application.Interfaces.Repositories;
using POS.Core.Entities;
using POS.Infrastructure.Persistence.Contexts;

namespace POS.Infrastructure.Repositories
{
    public class RoleRepository : GenericRepository<Role>, IRoleRepository
    {
        public RoleRepository(ApplicationDbContext context) : base(context)
        {
        }
    }
}

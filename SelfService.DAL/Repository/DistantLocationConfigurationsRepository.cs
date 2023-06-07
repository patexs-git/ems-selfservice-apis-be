using Youxel.EntityFramework;
using Microsoft.EntityFrameworkCore;
using SelfService.Domain.Abstraction;
using SelfService.Entities.Entities;
using System.Threading.Tasks;

namespace SelfService.DAL.Repository
{
    public class DistantLocationConfigurationsRepository : Repository<DistantLocationConfigurations>, IDistantLocationConfigurationsRepository
    {
        private DbContext _context;
        public DistantLocationConfigurationsRepository(DbContext context) : base(context)
        {
            _context = context;
        }
    }
}

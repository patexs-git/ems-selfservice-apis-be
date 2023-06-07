using Youxel.EntityFramework;
using Microsoft.EntityFrameworkCore;
using SelfService.Domain.Abstraction;
using SelfService.Entities.Entities;

namespace SelfService.DAL.Repository
{
    public class RelocationConfigurationsRepository : Repository<RelocationConfigurations>, IRelocationConfigurationsRepository
    {
        private DbContext _context;
        public RelocationConfigurationsRepository(DbContext context) : base(context)
        {
            _context = context;
        }
    }
}

using Youxel.EntityFramework;
using Microsoft.EntityFrameworkCore;
using SelfService.Domain.Abstraction;
using SelfService.Entities.Entities;

namespace SelfService.DAL.Repository
{
    public class K9ConfigurationsRepository : Repository<K9Configurations>, IK9ConfigurationsRepository
    {
        private DbContext _context;
        public K9ConfigurationsRepository(DbContext context) : base(context)
        {
            _context = context;
        }
    
    }
}

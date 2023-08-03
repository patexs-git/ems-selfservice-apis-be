using Youxel.EntityFramework;
using Microsoft.EntityFrameworkCore;
using SelfService.Domain.Abstraction;
using SelfService.Entities.Entities;

namespace SelfService.DAL.Repository
{
    public class CompensationConfigurationsRepository : Repository<CompensationConfigurations>, ICompensationConfigurationsRepository
    {
        private DbContext _context;
        public CompensationConfigurationsRepository(DbContext context) : base(context)
        {
            _context = context;
        }
    }
}

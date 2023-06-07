using Youxel.EntityFramework;
using Microsoft.EntityFrameworkCore;
using SelfService.Domain.Abstraction;
using SelfService.Entities.Entities;

namespace SelfService.DAL.Repository
{
    public class HousingConfigurationsRepository : Repository<HousingConfigurations>, IHousingConfigurationsRepository
    {
        private DbContext _context;
        public HousingConfigurationsRepository(DbContext context) : base(context)
        {
            _context = context;
        }
    }
}

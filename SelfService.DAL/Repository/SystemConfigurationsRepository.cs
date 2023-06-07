using Youxel.EntityFramework;
using Microsoft.EntityFrameworkCore;
using SelfService.Domain.Abstraction;
using SelfService.Entities.Entities;
using System.Threading.Tasks;

namespace SelfService.DAL.Repository
{
    public class SystemConfigurationsRepository : Repository<SystemConfigurations>, ISystemConfigurationsRepository
    {
        private DbContext _context;
        public SystemConfigurationsRepository(DbContext context) : base(context)
        {
            _context = context;
        }

        public async Task<SystemConfigurations> GetSystemConfigurationByKey(string configurationKey)
        {
            var entity = await GetAsync(x => x.Key == configurationKey);
            if (entity != null)
                return entity;
            return null;
        }
    }
}

using Youxel.EntityFramework;
using Microsoft.EntityFrameworkCore;
using SelfService.Domain.Abstraction;
using SelfService.Entities.Entities;
using SelfService.DAL.DataContext;
using Microsoft.Extensions.Configuration;

namespace SelfService.DAL.Repository
{
    public class ServiceRepository : Repository<Service>, IServiceRepository
    {

        public ServiceRepository(SelfServiceDbContext context, IConfiguration configuration, DbContext dbContext) :
            base(dbContext)
        {
        }

    }
}

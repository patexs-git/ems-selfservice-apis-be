using Youxel.EntityFramework;
using Microsoft.EntityFrameworkCore;
using SelfService.Domain.Abstraction;
using SelfService.Entities.Entities;

namespace SelfService.DAL.Repository
{
    public class ServiceVisibilityManagementRepository : EfBaseRepository<ServiceVisibilityManagement,long> , IServiceVisibilityManagementRepository
    {

        public ServiceVisibilityManagementRepository(DbContext context) : base(context)
        {
            
        }
    }
}

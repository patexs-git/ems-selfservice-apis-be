using Youxel.EntityFramework;
using SelfService.Entities.Entities;

namespace SelfService.Domain.Abstraction
{
    public interface IServiceVisibilityManagementRepository : IRepository<ServiceVisibilityManagement,long>
    {
    }
}

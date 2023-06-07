using System.Collections.Generic;
using System.Threading.Tasks;
using SelfService.Entities.Entities;
using Youxel.EntityFramework;

namespace SelfService.Domain.Abstraction
{
    public interface IVisibilityManagementRepository : IRepository<VisibilityManagement, long>
    {
    }
}
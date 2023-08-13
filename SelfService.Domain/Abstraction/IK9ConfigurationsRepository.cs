using Youxel.EntityFramework;
using SelfService.Entities.Entities;
using System.Threading.Tasks;

namespace SelfService.Domain.Abstraction
{
    public interface IK9ConfigurationsRepository : IRepository<K9Configurations>
    {
        System.Threading.Tasks.Task AddUpdate(K9Configurations conf);
    }
}

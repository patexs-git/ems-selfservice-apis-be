using Youxel.EntityFramework;
using SelfService.Entities.Entities;
using System.Threading.Tasks;

namespace SelfService.Domain.Abstraction
{
    public interface ISystemConfigurationsRepository : IRepository<SystemConfigurations>
    {
        Task<SystemConfigurations> GetSystemConfigurationByKey(string configurationKey);
    }
}

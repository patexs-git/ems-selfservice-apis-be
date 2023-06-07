using Youxel.EntityFramework;
using SelfService.Entities.Entities;

namespace SelfService.Domain.Abstraction
{
    public interface IScoringEngineConfigRepository : IRepository<Entities.Entities.ScoringEngineConfigurations>
    {
    }
}

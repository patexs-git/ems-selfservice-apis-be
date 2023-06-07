using Youxel.EntityFramework;
using SelfService.Entities.Entities;

namespace SelfService.Domain.Abstraction
{
    public interface ITieBreakCriteriaConfigRepository : IRepository<Entities.Entities.TieBreakCriteriaConfigurations>
    {
    }
}

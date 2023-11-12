using SelfService.Entities.Entities;
using System.Collections.Generic;
using System.Threading.Tasks;
using Youxel.EntityFramework;


namespace SelfService.Domain.Abstraction
{
    public interface IDelegationsRepository : IRepository<Entities.Entities.Delegations>
    {
        Task<IEnumerable<Delegations>> GetDelegatesUser(string userMail);
    }
}

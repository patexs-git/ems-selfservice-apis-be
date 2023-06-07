using Youxel.EntityFramework;
using SelfService.Entities.Entities;
using System.Threading.Tasks;
using System;

namespace SelfService.Domain.Abstraction
{
    public interface IPendingOnRepository : IRepository<RequestPendingOn>
    {
        Task<Guid> GetPendingOnIdByCode(string pendingOnCode);

    }
}

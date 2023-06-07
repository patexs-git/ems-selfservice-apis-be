using Youxel.EntityFramework;
using SelfService.Entities.Entities;
using System.Threading.Tasks;

namespace SelfService.Domain.Abstraction
{
    public interface IStatusRepository : IRepository<RequestStatus>
    {
        Task<int> GetStatusIdByCode(string statusCode);

    }
}

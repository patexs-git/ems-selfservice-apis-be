using Youxel.EntityFramework;
using SelfService.Entities.Entities;
using Microsoft.EntityFrameworkCore.Query;
using SelfService.Domain.DTO.EmsReport;

namespace SelfService.Domain.Abstraction
{
    public interface IRequestRepository : IRepository<Request>
    {
    }
}

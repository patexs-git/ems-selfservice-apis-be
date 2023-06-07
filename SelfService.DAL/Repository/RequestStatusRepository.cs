using Youxel.EntityFramework;
using Microsoft.EntityFrameworkCore;
using SelfService.Domain.Abstraction;
using SelfService.Entities.Entities;

namespace SelfService.DAL.Repository
{
    public class RequestStatusRepository : Repository<RequestStatus>, IRequestStatusRepository
    {
        public RequestStatusRepository(DbContext dbContext) : base(dbContext)
        {
        }
    }
}
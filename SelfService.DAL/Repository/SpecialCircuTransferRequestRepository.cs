using Microsoft.EntityFrameworkCore;
using SelfService.Domain.Abstraction;
using SelfService.Entities.Entities;
using Youxel.EntityFramework;

namespace SelfService.DAL.Repository
{
    public class SpecialCircuTransferRequestRepository : Repository<SpecialCircuTransferRequest>, ISpecialCircuTransferRequestRepository
    {
        public SpecialCircuTransferRequestRepository(DbContext dbContext) : base(dbContext)
        {
        }
    }
}

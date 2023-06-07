using Youxel.EntityFramework;
using Microsoft.EntityFrameworkCore;
using SelfService.Entities.Entities;
using SelfService.Domain.Abstraction;

namespace SelfService.DAL.Repository
{
    public class RfpDetailRepository : Repository<RfpDetail>, IRfpDetailRepository
    {
        public RfpDetailRepository(DbContext context) : base(context)
        {
        }

    }
}

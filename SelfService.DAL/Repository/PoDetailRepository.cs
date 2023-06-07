using Youxel.EntityFramework;
using Microsoft.EntityFrameworkCore;
using SelfService.Domain.Abstraction;
using SelfService.Entities.Entities;

namespace SelfService.DAL.Repository
{
    public class PoDetailRepository : Repository<PoDetail>, IPoDetailRepository
    { 
        public PoDetailRepository(DbContext context) : base(context)
        {
        }

    }
}

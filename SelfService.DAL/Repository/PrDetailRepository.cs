using Youxel.EntityFramework;
using Microsoft.EntityFrameworkCore;
using SelfService.Domain.Abstraction;
using SelfService.Entities.Entities;

namespace SelfService.DAL.Repository
{
    public class PrDetailRepository : Repository<PrDetail>, IPrDetailRepository
    {
        public PrDetailRepository(DbContext context) : base(context)
        {
        }

    }
}

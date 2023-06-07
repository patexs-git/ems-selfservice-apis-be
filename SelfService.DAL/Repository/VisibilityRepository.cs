using Youxel.EntityFramework;
using Microsoft.EntityFrameworkCore;
using SelfService.Domain.Abstraction;
using SelfService.Entities.Entities;

namespace SelfService.DAL.Repository
{
    public class VisibilityRepository : Repository<VisibilityManagement> , IVisibilityRepository
    {
        public VisibilityRepository(DbContext context) : base(context)
        {
        }
    }
}

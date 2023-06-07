using Youxel.EntityFramework;
using Microsoft.EntityFrameworkCore;
using SelfService.Domain.Abstraction;
using Action = SelfService.Entities.Entities.Action;

namespace SelfService.DAL.Repository
{
    public class ActionRepository : Repository<Action>, IActionRepository
    {
        public ActionRepository(DbContext context) : base(context)
        {
        }

    }
}

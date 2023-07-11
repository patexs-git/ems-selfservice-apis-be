using Youxel.EntityFramework;
using Microsoft.EntityFrameworkCore;
using SelfService.Domain.Abstraction;
using SelfService.Entities.Entities;
using System.Threading.Tasks;
using System.Collections.Generic;
using System.Linq.Dynamic.Core;
using SelfService.DAL.DataContext;
using System.Linq;
namespace SelfService.DAL.Repository
{
    public class SavingDeductionActionRepository : Repository<SavingDeductionAction>, ISavingDeductionActionsRepository
    {
        private DbContext _context;
        public SavingDeductionActionRepository(DbContext context) : base(context)
        {
            _context = context;
        }
        public void UpdateSavingDeductionAction(SavingDeductionAction entity)
        {
            //to avoid same entity tracking
            //_context.Entry(entity).State = EntityState.Detached;
            //_context.Attach(entity);
            _context.Entry(entity).State = EntityState.Detached;
            _context.Update(entity);
            _context.SaveChanges();
        }
    }
}
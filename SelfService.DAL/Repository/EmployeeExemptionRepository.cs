using Microsoft.EntityFrameworkCore;
using SelfService.DAL.DataContext;
using SelfService.Domain.Abstraction;
using SelfService.Entities.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Youxel.EntityFramework;

namespace SelfService.DAL.Repository
{
    public class EmployeeExemptionRepository : Repository<EmployeeExemption>, IEmployeeExemptionRepository
    {
        private SelfServiceDbContext _selfServiceDbContext;
        public EmployeeExemptionRepository(DbContext context, SelfServiceDbContext selfServiceDbContext) : base(context)
        {
            _selfServiceDbContext = selfServiceDbContext;
        }

        public async Task<List<EmployeeExemption>> GetEmployeeExemptions()
        {
            var query = _selfServiceDbContext.EmployeeExemptions.AsQueryable().AsNoTracking();
            query = query.Where(e => e.ExemptionEndDate > DateTime.Now && !e.IsDeleted);
            return await query.ToListAsync();
        }
    }
}

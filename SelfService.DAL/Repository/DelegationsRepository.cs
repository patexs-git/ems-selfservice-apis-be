using Microsoft.EntityFrameworkCore;
using SelfService.DAL.DataContext;
using SelfService.Domain.Abstraction;
using SelfService.Entities.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Dynamic.Core;
using System.Threading.Tasks;
using Youxel.EntityFramework;
using Youxel.Helpers.Regex;

namespace SelfService.DAL.Repository
{
    public class DelegationsRepository : Repository<Entities.Entities.Delegations>, IDelegationsRepository
    {
        private readonly SelfServiceDbContext _selfServiceDbContext;

        public DelegationsRepository(DbContext dbContext, SelfServiceDbContext selfServiceDbContext) : base(dbContext)
        {
            _selfServiceDbContext = selfServiceDbContext;
        }

        public async Task<IEnumerable<Delegations>> GetDelegatesUser(string userMail)
        {
            var query = _selfServiceDbContext.Delegations.Where(d => d.DelegateToUserName == Regex.GetUserId(userMail)
                && d.EndDate >= DateTime.Now.Date && d.IsActive == true).AsQueryable().AsNoTracking();

            return await query.ToListAsync();
        }
    }
}

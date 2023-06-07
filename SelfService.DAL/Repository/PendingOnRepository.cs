using Youxel.EntityFramework;
using Microsoft.EntityFrameworkCore;
using SelfService.Domain.Abstraction;
using SelfService.Entities.Entities;
using System;
using System.Threading.Tasks;

namespace SelfService.DAL.Repository
{
    public class PendingOnRepository : Repository<RequestPendingOn> , IPendingOnRepository
    {
        private DbContext _context;
        public PendingOnRepository(DbContext context) : base(context)
        {
            _context = context;
        }

        public async Task<Guid> GetPendingOnIdByCode(string pendingOnCode)
        {
            var entity = await GetAsync(x => x.PendingOnCode == pendingOnCode);
            if (entity != null)
                return entity.Id;
            return Guid.Empty;

        }
    }
}

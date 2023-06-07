using Youxel.EntityFramework;
using Microsoft.EntityFrameworkCore;
using SelfService.Domain.Abstraction;
using SelfService.Entities.Entities;
using System.Threading.Tasks;

namespace SelfService.DAL.Repository
{
    public class StatusRepository : Repository<RequestStatus>, IStatusRepository
    {
        private DbContext _context;
        public StatusRepository(DbContext context) : base(context)
        {
            _context = context;
        }

        public async Task<int> GetStatusIdByCode(string statusCode)
        {
            var entity = await GetAsync(x => x.StatusCode == statusCode);
            if (entity != null)
                return entity.Id;
            return 0;
        }
    }
}

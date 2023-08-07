using Microsoft.EntityFrameworkCore;
using SelfService.Domain.Abstraction;
using SelfService.Entities.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Youxel.EntityFramework;

namespace SelfService.DAL.Repository
{
    public class EMSTempAssignmentRequestsDashboardsRepository : Repository<EMSTempAssignmentRequestsDashboard>, IEMSTempAssignmentRequestsDashboardsRepository
    {
        public EMSTempAssignmentRequestsDashboardsRepository(DbContext dbContext) : base(dbContext)
        {
        }
        public async Task<IEnumerable<EMSTempAssignmentRequestsDashboard>> GetRequestsOfTemporaryAssign(DateTime? FromDate, DateTime? ToDate)
        {
            var requests = await FindAllAsync(x =>
              (FromDate == null || x.CreatedDate >= FromDate)
              && (ToDate == null || x.CreatedDate <= ToDate));

            return requests;
        }

        public async Task<List<DateTime?>> GetRequestsOfTemporaryAssignByYear(DateTime? FromDate, DateTime? ToDate)
        {
            var requests = await Query()
                .Select(x => x.CreatedDate)
                .Where(g => (String.IsNullOrEmpty(FromDate.ToString()) || g.Value.Year >= FromDate.Value.Year)
                && (String.IsNullOrEmpty(ToDate.ToString()) || g.Value.Year <= ToDate.Value.Year))
            .ToListAsync();

            return requests;
        }

    }
}

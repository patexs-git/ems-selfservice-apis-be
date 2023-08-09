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
    public class EMSExceptionalTransferRequestsDashboardsRepository : Repository<EMSExceptionTransferRequestsDashboard>, IEMSExceptionalTransferRequestsDashboardsRepository
    {
        public EMSExceptionalTransferRequestsDashboardsRepository(DbContext dbContext) : base(dbContext)
        {
        }
        public async Task<IEnumerable<EMSExceptionTransferRequestsDashboard>> GetRequestsOfExceptionalTransfer(DateTime? FromDate, DateTime? ToDate)
        {
            var requests = await FindAllAsync(x =>
              (FromDate == null || x.CreatedDate >= FromDate)
              && (ToDate == null || x.CreatedDate <= ToDate));

            return requests;
        }
        public async Task<List<DateTime?>> GetRequestsOfExceptionalTransferByYear(DateTime? FromDate, DateTime? ToDate)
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

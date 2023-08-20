using Microsoft.EntityFrameworkCore;
using SelfService.Domain.Abstraction;
using SelfService.Entities.Entities;
using SelfService.Services.Helpers.EMS.EMSReport;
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
             (FromDate == null || (FromDate.HasValue && x.CreatedDate.Value.Date >= FromDate.Value.Date))
             && (ToDate == null || (ToDate.HasValue && x.CreatedDate.Value.Date <= ToDate.Value.Date)),
             include: src => src.Include(x => x.Requests));

            return requests;
        }

        public async Task<IEnumerable<EMSExceptionTransferRequestsDashboard>> GetRequestsOfExceptionalTransferByStatus(DateTime? FromDate, DateTime? ToDate)
        {
            var requests = await FindAllAsync(x =>
             (FromDate == null || (FromDate.HasValue && x.CreatedDate.Value.Date >= FromDate.Value.Date))
             && (ToDate == null || (ToDate.HasValue && x.CreatedDate.Value.Date <= ToDate.Value.Date))
             && ServicesTypes.FilteringStatus.Contains(x.Requests.Status.StatusCode),
             include: src => src.Include(x => x.Requests).ThenInclude(x=>x.Status));

            return requests;
        }
        public async Task<List<DateTime?>> GetRequestsOfExceptionalTransferByYear(int FromDate, int ToDate)
        {
            var requests = await Query()
               .Select(x => x.CreatedDate)
               .Where(g => (String.IsNullOrEmpty(FromDate.ToString()) || g.Value.Year >= FromDate)
               && (String.IsNullOrEmpty(ToDate.ToString()) || g.Value.Year <= ToDate))
           .ToListAsync();

            return requests;
        }

        public List<int> GetYears()
        {
            var requests = Query().Select(x => x.CreatedDate.Value.Year).Distinct().ToList();
            return requests;
        }
    }
}

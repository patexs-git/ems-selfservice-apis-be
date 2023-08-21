using DocumentFormat.OpenXml.Drawing.Charts;
using DocumentFormat.OpenXml.InkML;
using Microsoft.EntityFrameworkCore;
using SelfService.DAL.DataContext;
using SelfService.Domain.Abstraction;
using SelfService.Entities.Entities;
using SelfService.Services.Helpers.EMS.EMSReport;
using ServiceStack;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Youxel.EntityFramework;

namespace SelfService.DAL.Repository
{
    public class EMSTransferProcessDashboardRepositoy : Repository<EMSTransferProcesRequestsDashboard>, IEMSTransferProcessDashboardRepositoy
    {
        public EMSTransferProcessDashboardRepositoy(DbContext dbContext) : base(dbContext)
        {
           
        }

        public async Task<IEnumerable<EMSTransferProcesRequestsDashboard>> GetRequestsOfTransferProcess(DateTime? FromDate, DateTime? ToDate)
        {
            var requests = await FindAllAsync(x =>
              (FromDate == null || (FromDate.HasValue && x.CreatedDate.Date >= FromDate.Value.Date))
              && (ToDate == null || (ToDate.HasValue && x.CreatedDate.Date <= ToDate.Value.Date))
              && ServicesTypes.FilteringStatus.Contains(x.Requests.Status.StatusCode),
              include: src => src.Include(x => x.Requests).ThenInclude(x => x.Status));

            return requests;
        }
        public async Task<IEnumerable<EMSTransferProcesRequestsDashboard>> GetRequestsOfTransferProcessByStatus(DateTime? FromDate, DateTime? ToDate)
        {
            var requests = await FindAllAsync(x =>
              (FromDate == null || (FromDate.HasValue && x.CreatedDate.Date >= FromDate.Value.Date))
              && (ToDate == null || (ToDate.HasValue && x.CreatedDate.Date <= ToDate.Value.Date))
              && ServicesTypes.FilteringStatus.Contains(x.Requests.Status.StatusCode),
              include: src => src.Include(x => x.Requests).ThenInclude(x=>x.Status));

            return requests;
        }

        public async Task<List<DateTime>> GetRequestsOfTransferProcesByYear(int FromDate, int ToDate)
        {
            var requests = await Query()
                 .Select(x => x.CreatedDate)
                 .Where(g => (String.IsNullOrEmpty(FromDate.ToString()) || g.Year >= FromDate)
                    && (String.IsNullOrEmpty(ToDate.ToString()) || g.Year <= ToDate))
                .ToListAsync();

            return requests;
        }
        public async Task<IEnumerable<EMSTransferProcesRequestsDashboard>> GetRequestsOfTransferProcessFinanicalImapct(DateTime? FromDate, DateTime? ToDate)
        {
            var requests = await FindAllAsync(x =>
             (FromDate == null || x.CreatedDate >= FromDate)
             && (ToDate == null || x.CreatedDate <= ToDate)
             && x.FinanicalImpact != null 
             && ServicesTypes.FilteringStatus.Contains(x.Requests.Status.StatusCode),
             include: src => src.Include(x=>x.Requests).ThenInclude(x=>x.Status));

            return requests;
        }

        public List<int> GetYears()
        {
            var requests = Query().Select(x=>x.CreatedDate.Year).Distinct().ToList();
            return requests;
        }

        public async Task<IEnumerable<EMSTransferProcesRequestsDashboard>> GetRequestsOfTransferProcessByLog(DateTime? FromDate, DateTime? ToDate)
        {
            var requests = await FindAllAsync(x =>
            (FromDate == null || (FromDate.HasValue && x.CreatedDate.Date >= FromDate.Value.Date))
            && (ToDate == null || (ToDate.HasValue && x.CreatedDate.Date <= ToDate.Value.Date))
            && x.RequestId != null
            && x.Requests.Tasks.All(x => x.IsCompleted != false),
            include: src => src

                           .Include(x => x.Requests)
                               .ThenInclude(x => x.Tasks)
                                   .ThenInclude(x => x.TakenAction)

                           .Include(x => x.Requests)
                               .ThenInclude(x => x.Tasks)
                                   .ThenInclude(x => x.RequestPendingOn)

                           .Include(x => x.Requests)
                               .ThenInclude(x => x.RequestPendingOn)

                           .Include(x => x.Requests)
                               .ThenInclude(x => x.Status));

            return requests;
        }
    }
}

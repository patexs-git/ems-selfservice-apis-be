using DocumentFormat.OpenXml.Drawing.Charts;
using DocumentFormat.OpenXml.InkML;
using Microsoft.EntityFrameworkCore;
using SelfService.DAL.DataContext;
using SelfService.Domain.Abstraction;
using SelfService.Domain.DTO.EmsReport;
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
            var requests = await Query().Where(x => ServicesTypes.FilteringStatus.Contains(x.Requests.Status.StatusCode))
                 .Select(x => x.CreatedDate)
                 .Where(g => (String.IsNullOrEmpty(FromDate.ToString()) || g.Year >= FromDate)
                    && (String.IsNullOrEmpty(ToDate.ToString()) || g.Year <= ToDate))
                .ToListAsync();

            return requests;
        }
        public async Task<IEnumerable<EMSTransferProcesRequestsDashboard>> GetRequestsOfTransferProcessFinanicalImapct(DateTime? FromDate, DateTime? ToDate)
        {
            var requests = await FindAllAsync(x =>
              (FromDate == null || (FromDate.HasValue && x.CreatedDate.Date >= FromDate.Value.Date))
              && (ToDate == null || (ToDate.HasValue && x.CreatedDate.Date <= ToDate.Value.Date))
              && ServicesTypes.FilteringStatus.Contains(x.Requests.Status.StatusCode)
              && x.FinanicalImpact != null,
              include: src => src.Include(x => x.Requests).ThenInclude(x => x.Status));

            return requests;
        }

        public List<int> GetYears()
        {
            var requests = Query().Select(x=>x.CreatedDate.Year).Distinct().ToList();
            return requests;
        }

        public async Task<IEnumerable<EMSTransferProcesRequestsDashboard>> GetRequestsOfTransferProcessByLog(EMSReportTransferProcessRequest dto)
        {
            var requests = await FindAllAsync(x =>
            (dto.DateFrom == null || (dto.DateFrom.HasValue && x.CreatedDate.Date >= dto.DateFrom.Value.Date))
            && (dto.DateTo == null || (dto.DateTo.HasValue && x.CreatedDate.Date <= dto.DateTo.Value.Date))
            && (String.IsNullOrEmpty(dto.RequestId) || x.Requests.RequestOrder.Equals(dto.RequestId))
            && (String.IsNullOrEmpty(dto.EmployeeEmail) || x.Requests.CreatedByEmail.Contains(dto.EmployeeEmail))
            && (dto.Status == null || (dto.Status != null && dto.Status.Contains(x.Requests.StatusId)))
            && x.RequestId != null,
            //&& x.Requests.Tasks.All(x => x.IsCompleted != false),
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

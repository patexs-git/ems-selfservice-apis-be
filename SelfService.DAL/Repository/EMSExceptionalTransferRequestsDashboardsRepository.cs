using DocumentFormat.OpenXml.InkML;
using Microsoft.EntityFrameworkCore;
using SelfService.DAL.DataContext;
using SelfService.Domain.Abstraction;
using SelfService.Domain.DTO.EmsReport;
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
        private readonly DbContext _selfServiceDbContext;
        public EMSExceptionalTransferRequestsDashboardsRepository(DbContext dbContext) : base(dbContext)
        {
            _selfServiceDbContext = dbContext;
        }
        public async Task<IEnumerable<EMSExceptionTransferRequestsDashboard>> GetRequestsOfExceptionalTransfer(DateTime? FromDate, DateTime? ToDate)
        {
            var requests = await FindAllAsync(x =>
             (FromDate == null || (FromDate.HasValue && x.CreatedDate.Value.Date >= FromDate.Value.Date))
             && (ToDate == null || (ToDate.HasValue && x.CreatedDate.Value.Date <= ToDate.Value.Date))
             && ServicesTypes.FilteringStatus.Contains(x.Requests.Status.StatusCode),
             include: src => src.Include(x => x.Requests).ThenInclude(x => x.Status));

            return requests;
        }
        public async Task<IEnumerable<EMSExceptionTransferRequestsDashboard>> GetRequestsOfExceptionalTransferByFinanicalImpact(DateTime? FromDate, DateTime? ToDate)
        {
            var requests = await FindAllAsync(x =>
             (FromDate == null || (FromDate.HasValue && x.CreatedDate.Value.Date >= FromDate.Value.Date))
             && (ToDate == null || (ToDate.HasValue && x.CreatedDate.Value.Date <= ToDate.Value.Date))
             && ServicesTypes.FilteringStatus.Contains(x.Requests.Status.StatusCode)
             && x.FinanicalImpact != null,
             include: src => src.Include(x => x.Requests).ThenInclude(x => x.Status));

            return requests;
        }

        public async Task<IEnumerable<EMSExceptionTransferRequestsDashboard>> GetRequestsOfExceptionalTransferByStatus(DateTime? FromDate, DateTime? ToDate)
        {
            var requests = await FindAllAsync(x =>
             (FromDate == null || (FromDate.HasValue && x.CreatedDate.Value.Date >= FromDate.Value.Date))
             && (ToDate == null || (ToDate.HasValue && x.CreatedDate.Value.Date <= ToDate.Value.Date))
             && ServicesTypes.FilteringStatus.Contains(x.Requests.Status.StatusCode),
             include: src => src.Include(x => x.Requests).ThenInclude(x => x.Status));

            return requests;
        }
        public async Task<List<DateTime?>> GetRequestsOfExceptionalTransferByYear(int FromDate, int ToDate)
        {
            var requests = await Query().Where(x => ServicesTypes.FilteringStatus.Contains(x.Requests.Status.StatusCode))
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
        public async Task<IEnumerable<EMSExceptionTransferRequestsDashboard>> GetRequestsOfExceptionalTransferForLog(EMSReportExceptionalTransferRequest dto)
        {
            var requests = await FindAllAsync(x =>
             (dto.DateFrom == null || (dto.DateFrom.HasValue && x.CreatedDate.Value.Date >= dto.DateFrom.Value.Date))
             && (dto.DateTo == null || (dto.DateTo.HasValue && x.CreatedDate.Value.Date <= dto.DateTo.Value.Date))
             && (String.IsNullOrEmpty(dto.RequestId) || x.Requests.RequestOrder.Equals(dto.RequestId))
             && (String.IsNullOrEmpty(dto.EmployeeEmail) || x.Requests.CreatedByEmail.Contains(dto.EmployeeEmail))
             && (dto.Status == null || (dto.Status != null && dto.Status.Contains(x.Requests.StatusId)))
             && x.RequestId != null,
             // && x.Requests.Tasks.All(x => x.IsCompleted != false),
             include: src => src

                            .Include(x => x.Requests)
                                .ThenInclude(x => x.Tasks)
                                    .ThenInclude(x => x.TakenAction)

                            .Include(x => x.Requests)
                                .ThenInclude(x => x.Tasks)
                                    .ThenInclude(x => x.RequestPendingOn)

                            .Include(x => x.Requests)
                                .ThenInclude(x => x.RequestPendingOn)
                            
                            .Include(x=>x.Requests)
                                .ThenInclude(x=>x.Status));
            
            return requests;
        }
    }
}

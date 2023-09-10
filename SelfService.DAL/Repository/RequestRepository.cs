using Youxel.EntityFramework;
using Microsoft.EntityFrameworkCore;
using SelfService.Domain.Abstraction;
using SelfService.Entities.Entities;
using SelfService.DAL.DataContext;
using System.Linq;
using System;
using SelfService.Domain.DTO;
using Youxel.Dtos;
using System.Collections.Generic;
using System.Threading.Tasks;
using Youxel.Helpers.Regex;
using Newtonsoft.Json;
using SelfService.Domain.DTO.Request;
using Microsoft.Extensions.Configuration;
using Youxel.Dtos.ChannelsGotTalentVoting;
using Youxel;
using SelfService.Domain.DTO.UserDetails;
using SelfService.Domain.DTO.Filter;
using Youxel.Dtos.UserManager;
using Microsoft.Extensions.Logging;
using Microsoft.EntityFrameworkCore.Query;
using SelfService.Domain.DTO.EmsReport;
using SelfService.Services.Helpers.EMS.EMSReport;
using Microsoft.AspNetCore.Mvc;
using DocumentFormat.OpenXml.Drawing.Diagrams;

namespace SelfService.DAL.Repository
{
    public class RequestRepository : Repository<Request>, IIRequestRepository
    {
        private DbContext _context;
        public RequestRepository(DbContext context) : base(context)
        {

            _context = context;

        }

        public IIncludableQueryable<Request, RequestStatus> GetRequestsForInternalJobPosting(InternalJobPostingDto dto)
        {
            // JVA
            var Requests = _context.Set<Request>()
                .Where(x => x.ServiceId.Equals(ServicesTypes.AllInternalJobs)
                    && x.CreatedDate > dto.DateFrom
                    && x.CreatedDate < dto.DateTo
                    && (String.IsNullOrEmpty(dto.RequestId) || x.RequestOrder.Equals(dto.RequestId))
                    && (String.IsNullOrEmpty(dto.EmployeeEmail) || x.CreatedByEmail.Contains(dto.EmployeeEmail))
                    && (dto.Status == null || (dto.Status != null && dto.Status.Contains(x.StatusId))));

            var Result = Requests
                .Include(x => x.JobApplication)
                    .ThenInclude(x => x.JobVacancy)
                        .ThenInclude(x => x.Request)
                            .ThenInclude(x => x.Tasks)
                                .ThenInclude(x => x.TakenAction)
                .Include(x => x.JobApplication)
                    .ThenInclude(x => x.JobVacancy)
                        .ThenInclude(x => x.Request)
                            .ThenInclude(x => x.Tasks)
                                .ThenInclude(x => x.RequestPendingOn)
                .Include(x => x.Status);

            return Result;
        }
    
        public async Task<IEnumerable<Request>> GetStatusOfRequests(Guid ProcessId, DateTime? FromDate, DateTime? ToDate)
        {
            var Requests = await FindAllAsync(x =>
             x.ServiceId.Equals(ServicesTypes.RotationProcess)
             && (FromDate == null || (FromDate.HasValue && x.CreatedDate.Date >= FromDate.Value.Date))
             && (ToDate == null || (ToDate.HasValue && x.CreatedDate.Date <= ToDate.Value.Date))
             && ServicesTypes.FilteringStatus.Contains(x.Status.StatusCode),

            include: src => src.Include(x => x.Status));

            return Requests;
        }

        public List<int> GetYears()
        {
            var requests = Query().Select(x => x.CreatedDate.Year).Distinct().ToList();
            return requests;
        }

        public async Task<IEnumerable<Request>> GetStatusOfRequestsForLog(EMSReportRotationRequest dto)
        {
            var reqeusts = await FindAllAsync(x =>
                x.ServiceId.Equals(ServicesTypes.RotationProcess)
                && (dto.DateFrom == null || (dto.DateFrom.HasValue && x.CreatedDate.Date >= dto.DateFrom.Value.Date))
                && (dto.DateTo == null || (dto.DateTo.HasValue && x.CreatedDate.Date <= dto.DateTo.Value.Date))
                && (String.IsNullOrEmpty(dto.RequestId) || x.RequestOrder.Equals(dto.RequestId))
                && (String.IsNullOrEmpty(dto.EmployeeEmail) || x.CreatedByEmail.Contains(dto.EmployeeEmail))
                && (dto.Status == null || (dto.Status != null && dto.Status.Contains(x.StatusId))),

                include: src => src
                .Include(x => x.Tasks)
                                   .ThenInclude(x => x.TakenAction)
                           .Include(x => x.Tasks)
                                   .ThenInclude(x => x.RequestPendingOn)
                           .Include(x => x.RequestPendingOn)
                           .Include(x => x.Status));

            return reqeusts;
        }
    }
}

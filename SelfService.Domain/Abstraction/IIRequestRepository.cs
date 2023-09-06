using Youxel.EntityFramework;
using SelfService.Entities.Entities;
using Microsoft.EntityFrameworkCore.Query;
using SelfService.Domain.DTO.EmsReport;
using System.Threading.Tasks;
using System;
using System.Collections.Generic;

namespace SelfService.Domain.Abstraction
{
    public interface IIRequestRepository : IRepository<Request>
    {
        IIncludableQueryable<Request, RequestStatus> GetRequestsForInternalJobPosting(InternalJobPostingDto dto);
        Task<IEnumerable<Request>> GetStatusOfRequests(Guid ProcessId, DateTime? FromDate, DateTime? ToDate);
        List<int> GetYears();
        Task<IEnumerable<Request>> GetStatusOfRequestsForLog(EMSReportRotationRequest dto);
    }
}

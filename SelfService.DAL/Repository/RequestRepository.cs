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
using SelfService.Services.Services.EMSReport.Enum;

namespace SelfService.DAL.Repository
{
    public class RequestRepository : Repository<Request>, IIRequestRepository
    {
        private readonly IRepository<Request> _repository;
        private DbContext _context;
        private SelfServiceDbContext _selfServiceDbContext;
        public RequestRepository(DbContext dbContext, IRepository<Request> repository, DbContext context, SelfServiceDbContext selfServiceDbContext) : base(dbContext)
        {
            _repository = repository;
            _context = context;
            _selfServiceDbContext = selfServiceDbContext;
        }

        public IIncludableQueryable<Request, RequestStatus> GetRequestsForInternalJobPosting(InternalJobPostingDto dto)
        {
            var InternalJobPostingGuid = new Guid(ServicesTypes.InternalJobPosting);
            var Query = _context.Set<Request>()
                .Where(x => x.ServiceId.Equals(InternalJobPostingGuid) && x.CreatedDate > dto.DateFrom && x.CreatedDate < dto.DateTo);
            if (!String.IsNullOrEmpty(dto.EmployeeEmail))
            {
                Query.Where(x => x.CreatedByEmail.Equals(dto.EmployeeEmail));
            }
            if (dto.Status != null)
            {
                Query.Where(x => dto.Status.Contains(x.StatusId));
            }
            var Result = Query
                .Include(x => x.JobVacancy)
                    .ThenInclude(x => x.JobApplications)
                .Include(x => x.Tasks)
                    .ThenInclude(x => x.TakenAction)
                .Include(x => x.Tasks)
                    .ThenInclude(x => x.RequestPendingOn)
                .Include(x => x.Status);
            return Result;
        }
    }
}

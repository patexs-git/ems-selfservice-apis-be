using Microsoft.EntityFrameworkCore;
using RestSharp.Extensions;
using SelfService.DAL.DataContext;
using SelfService.Domain.Abstraction;
using SelfService.Domain.DTO.EmsReport;
using SelfService.Domain.Helpers;
using SelfService.Entities.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Youxel.EntityFramework;

namespace SelfService.DAL.Repository
{
    public class EMSRotationRequestRepository : Repository<EMSRotationRequest>, IEMSRotationRequestRepository
    {
        private readonly DbContext _dbContext;
        private SelfServiceDbContext _selfServiceDbContext;
        public EMSRotationRequestRepository(DbContext dbContext, SelfServiceDbContext selfServiceDbContext) : base(dbContext)
        {
            _dbContext = dbContext;
            _selfServiceDbContext = selfServiceDbContext;
        }
        public async Task<IEnumerable<EMSRotationRequest>> GetRequestsOfFRotationProcessForLog(EMSReportRotationRequest dto)
        {
            var reqeusts = await FindAllAsync(x =>
                (dto.DateFrom == null || (dto.DateFrom.HasValue && x.Request.CreatedDate.Date >= dto.DateFrom.Value.Date))
                && (dto.DateTo == null || (dto.DateTo.HasValue && x.Request.CreatedDate.Date <= dto.DateTo.Value.Date))
                && (String.IsNullOrEmpty(dto.RequestId) || x.RequestOrder.Equals(dto.RequestId))
                && (String.IsNullOrEmpty(dto.EmployeeEmail) || x.Request.CreatedByEmail.Contains(dto.EmployeeEmail))
                && (dto.Status == null || (dto.Status != null && dto.Status.Contains(x.Request.StatusId))),

                include: src => src
                .Include(x => x.Request).ThenInclude(x => x.RequestPendingOn)
                .Include(x => x.Request).ThenInclude(x => x.Tasks).ThenInclude(x => x.TakenAction)
                .Include(x => x.Request).ThenInclude(x => x.Tasks).ThenInclude(x => x.RequestPendingOn)
                .Include(x => x.Request).ThenInclude(x => x.Status)
                .Include(x => x.EMSRotationCandidates).ThenInclude(x => x.EMSRotationCandidateDestination));

            return reqeusts;
        }

        public async Task<(int, IEnumerable<EMSRotationRequest>)> GetRequestsOfFGridRotationProcessForLog(EMSReportGridRotationRequest dto)
        {
            var reqeusts = await FindAllAsync(x =>
                (dto.DateFrom == null || (dto.DateFrom.HasValue && x.Request.CreatedDate.Date >= dto.DateFrom.Value.Date))
                && (dto.DateTo == null || (dto.DateTo.HasValue && x.Request.CreatedDate.Date <= dto.DateTo.Value.Date))
                && (String.IsNullOrEmpty(dto.RotaionPeriod) || (!String.IsNullOrEmpty(dto.RotaionPeriod) && x.RotationPeriodType == dto.RotaionPeriod))
                && (dto.Sectors == null || (dto.Sectors != null && dto.Sectors.Equals(x.SectorEn)))
                && (dto.Status == null || (dto.Status != null && dto.Status.Contains(x.Request.StatusId))),

                include: src => src
                    .Include(x => x.Request).ThenInclude(x => x.Status)
                    .Include(x => x.EMSRotationCandidates)
                    .ThenInclude(x => x.EMSRotationCandidateDestination));

            return (reqeusts.Count(), reqeusts.Take(dto.Take).Skip(dto.Skip));
        }

        public async System.Threading.Tasks.Task UpdateRequestFromBPM(Request request)
        {
            if (request == null)
                return;

            var rotationRequest = await _dbContext.Set<EMSRotationRequest>().FirstOrDefaultAsync(c => c.RequestId == request.Id);
            if (rotationRequest == null)
                return;

            // Update Status & RequestPendingOn
            rotationRequest.RequestStatusId = request.StatusId;
            rotationRequest.RequestPendingOnId = request.RequestPendingOnId;

            _dbContext.Set<EMSRotationRequest>().Update(rotationRequest);
        }

        public async System.Threading.Tasks.Task UpdateRequestStatusFromBPM(Request request)
        {
            if (request == null)
                return;

            var rotationRequest = await _dbContext.Set<EMSRotationRequest>().FirstOrDefaultAsync(c => c.RequestId == request.Id);
            if (rotationRequest == null)
                return;

            // Update Status
            rotationRequest.RequestStatusId = request.StatusId;

            _dbContext.Set<EMSRotationRequest>().Update(rotationRequest);
        }
    }
}

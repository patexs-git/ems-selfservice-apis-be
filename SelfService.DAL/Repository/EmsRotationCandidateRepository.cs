using Microsoft.EntityFrameworkCore;
using SelfService.DAL.DataContext;
using SelfService.Domain.Abstraction;
using SelfService.Domain.DTO.RotationRequest;
using SelfService.Domain.Enum;
using SelfService.Domain.Helpers;
using SelfService.Entities.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Youxel.EntityFramework;

namespace SelfService.DAL.Repository
{
    public class EMSRotationCandidateRepository : Repository<EMSRotationCandidate>, IEMSRotationCandidateRepository
    {
        private readonly DbContext _dbContext;
        private SelfServiceDbContext _selfServiceDbContext;
        public EMSRotationCandidateRepository(DbContext dbContext, SelfServiceDbContext selfServiceDbContext) : base(dbContext)
        {
            _dbContext = dbContext;
            _selfServiceDbContext = selfServiceDbContext;
        }
        public async Task<IEnumerable<EMSRotationCandidate>> GetEmployeesOfFRotationProcess(DateTime? FromDate, DateTime? ToDate)
        {
            var records = await FindAllAsync(x =>
             (FromDate == null || (FromDate.HasValue && x.EMSRotationRequest.CreatedDate.Date >= FromDate.Value.Date))
             && (ToDate == null || (ToDate.HasValue && x.EMSRotationRequest.CreatedDate.Date <= ToDate.Value.Date))
             && ServicesTypes.FilteringStatus.Contains(x.EMSRotationRequest.RequestStatus.StatusCode),
             include: src => src.Include(x => x.EMSRotationRequest).ThenInclude(x => x.RequestStatus));

            return records;
        }

        public async Task<IEnumerable<EMSRotationCandidate>> GetRequestsOfFRotationProcessForGrade(DateTime? FromDate, DateTime? ToDate)
        {
            var requests = await FindAllAsync(x =>
                (FromDate == null || (FromDate.HasValue && x.EMSRotationRequest.CreatedDate.Date >= FromDate.Value.Date))
                && (ToDate == null || (ToDate.HasValue && x.EMSRotationRequest.CreatedDate.Date <= ToDate.Value.Date))
                && ServicesTypes.FilteringStatus.Contains(x.EMSRotationRequest.RequestStatus.StatusCode),

                include: src => src.Include(x => x.EMSRotationRequest).ThenInclude(x => x.RequestStatus));

            return requests;
        }

        public async Task<IEnumerable<EMSRotationCandidate>> GetRequestsOfRotationProcessByFinanicalImpact(DateTime? FromDate, DateTime? ToDate)
        {
            var requests = await FindAllAsync(x =>
               x.EMSRotationRequest.Request.ServiceId.Equals(ServicesTypes.RotationProcess)
               && (FromDate == null || (FromDate.HasValue && x.EMSRotationRequest.Request.CreatedDate.Date >= FromDate.Value.Date))
               && (ToDate == null || (ToDate.HasValue && x.EMSRotationRequest.Request.CreatedDate.Date <= ToDate.Value.Date))
               //&& x.EMSRotationRequest.HasFinanicalImpact != null
               && ServicesTypes.FilteringStatus.Contains(x.EMSRotationRequest.Request.Status.StatusCode),

               include: src => src.Include(x => x.EMSRotationRequest).ThenInclude(x => x.Request).ThenInclude(x => x.Status));

            return requests;
        }
        public async Task<List<DateTime>> GetRequestsOfRotationProcessByYear(int FromDate, int ToDate)
        {
            var requests = await Query().Where(x => ServicesTypes.FilteringStatus.Contains(x.EMSRotationRequest.RequestStatus.StatusCode))
                           .Select(x => x.EMSRotationRequest.CreatedDate)
                           .Where(g => (String.IsNullOrEmpty(FromDate.ToString()) || g.Year >= FromDate)
                              && (String.IsNullOrEmpty(ToDate.ToString()) || g.Year <= ToDate))
                          .ToListAsync();

            return requests;
        }

        public async Task<(int, IEnumerable<EMSRotationCandidate>)> GetAllRotationRequestCandidatesPaged(RotationCandidateFilterDto filter, string userId, List<string> usersDelegate)
        {
            var query = _selfServiceDbContext.EMSRotationCandidates.Where(c => c.EMSRotationRequest.RequestId == filter.RequestId).AsQueryable().AsNoTracking();
            query = query.Include(c => c.EMSRotationRequest).ThenInclude(c => c.RequestPendingOn)
                .Include(c => c.EMSRotationCandidateDestination);

            if (!string.IsNullOrWhiteSpace(filter.EmployeeId))
                query = query.Where(c => c.EmployeeId == filter.EmployeeId);

            if (!string.IsNullOrWhiteSpace(filter.SectorId))
                query = query.Where(c => c.SectorId == filter.SectorId);

            if (!string.IsNullOrWhiteSpace(filter.CurrentLocationId))
                query = query.Where(c => c.LocationId == filter.CurrentLocationId);

            if (!string.IsNullOrWhiteSpace(filter.NewLocationId))
                query = query.Where(c => c.EMSRotationCandidateDestination.LocationId == filter.NewLocationId);

            if (!string.IsNullOrWhiteSpace(filter.JobCode))
                query = query.Where(c => c.JobCode == filter.JobCode || c.EMSRotationCandidateDestination.JobCode == filter.JobCode);

            if (query.Any(c => c.EMSRotationRequest.RequestPendingOn.PendingOnCode == PendingOn.EMSHRBusinessPartner))
            {
                if (query.Any(c => c.HRBPFocalPoint == userId))
                    query = query.Where(c => c.HRBPFocalPoint == userId);
                else
                    query = query.Where(c => usersDelegate.Contains(c.HRBPFocalPoint));
            }

            if (query.Any(c => c.EMSRotationRequest.RequestPendingOn.PendingOnCode == PendingOn.EMSCompensation) && usersDelegate.Any())
            {
                if (query.Any(c => c.HRBPFocalPoint == userId))
                    query = query.Where(c => c.CompensationFocalPoint == userId && c.EMSRotationCandidateDestination.DidCompensationDirectorSendBack != false);
                else
                    query = query.Where(c => usersDelegate.Contains(c.CompensationFocalPoint) && c.EMSRotationCandidateDestination.DidCompensationDirectorSendBack != false);
            }

            return (query.Count(), await query.Skip(filter.Skip).Take(filter.Take).ToListAsync());
        }
    }
}

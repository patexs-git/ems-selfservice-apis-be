using Microsoft.EntityFrameworkCore;
using SelfService.Domain.Abstraction;
using SelfService.Domain.Helpers;
using SelfService.Entities.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Dynamic.Core;
using System.Threading.Tasks;
using Youxel.EntityFramework;

namespace SelfService.DAL.Repository
{
    public class EMSRotationCandidateDestinationRepository : Repository<EMSRotationCandidateDestination>, IEMSRotationCandidateDestinationRepository
    {
        public EMSRotationCandidateDestinationRepository(DbContext dbContext) : base(dbContext)
        {
        }

        public async Task<IEnumerable<EMSRotationCandidateDestination>> GetEmployeesOfFRotationProcess(DateTime? FromDate, DateTime? ToDate)
        {
            var records = await FindAllAsync(x =>
             (FromDate == null || (FromDate.HasValue && x.EMSRotationCandidate.EMSRotationRequest.CreatedDate.Date >= FromDate.Value.Date))
             && (ToDate == null || (ToDate.HasValue && x.EMSRotationCandidate.EMSRotationRequest.CreatedDate.Date <= ToDate.Value.Date))
             && ServicesTypes.FilteringStatus.Contains(x.EMSRotationCandidate.EMSRotationRequest.RequestStatus.StatusCode),
             include: src => src.Include(x => x.EMSRotationCandidate).ThenInclude(x => x.EMSRotationRequest).ThenInclude(x => x.RequestStatus));

            return records;
        }

        public async Task<List<EMSRotationCandidateDestination>> GetEmployeesRotatedExempted()
        {
            //var query = Query().AsQueryable().Where(x => x.IsExempt != null).ToList();
            var query = Query().AsQueryable().ToList();
            return query;
        }

        public async Task<IEnumerable<EMSRotationCandidateDestination>> GetEmployeesOfFRotationProcessFinanicalImpact(DateTime? FromDate, DateTime? ToDate)
        {
            var requests = await FindAllAsync(x =>
              (FromDate == null || (FromDate.HasValue && x.EMSRotationCandidate.EMSRotationRequest.CreatedDate.Date >= FromDate.Value.Date))
              && (ToDate == null || (ToDate.HasValue && x.EMSRotationCandidate.EMSRotationRequest.CreatedDate.Date <= ToDate.Value.Date))
              && x.HasFinancialImpact != null && x.LocationId != null
              && ServicesTypes.FilteringStatus.Contains(x.EMSRotationCandidate.EMSRotationRequest.RequestStatus.StatusCode),

              include: src => src.Include(x => x.EMSRotationCandidate).ThenInclude(x => x.EMSRotationRequest).ThenInclude(x => x.RequestStatus));

            return requests;
        }
    }
}

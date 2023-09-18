using Microsoft.EntityFrameworkCore;
using SelfService.Domain.Abstraction;
using SelfService.Domain.Helpers;
using SelfService.Entities.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Youxel.EntityFramework;

namespace SelfService.DAL.Repository
{
    public class EMSRotationCandidateRepository : Repository<EMSRotationCandidate>, IEMSRotationCandidateRepository
    {
        public EMSRotationCandidateRepository(DbContext dbContext) : base(dbContext)
        {
        }
        public async Task<IEnumerable<EMSRotationCandidate>> GetEmployeesOfFRotationProcess(DateTime? FromDate, DateTime? ToDate)
        {
            var records = await FindAllAsync(x =>
             (FromDate == null || (FromDate.HasValue && x.EMSRotationRequest.Request.CreatedDate.Date >= FromDate.Value.Date))
             && (ToDate == null || (ToDate.HasValue && x.EMSRotationRequest.Request.CreatedDate.Date <= ToDate.Value.Date))
             && ServicesTypes.FilteringStatus.Contains(x.EMSRotationRequest.Request.Status.StatusCode),
             include: src => src.Include(x => x.EMSRotationRequest).ThenInclude(x => x.Request).ThenInclude(x=>x.Status));

            return records;
        }

        public async Task<IEnumerable<EMSRotationCandidate>> GetRequestsOfFRotationProcessForGrade(DateTime? FromDate, DateTime? ToDate)
        {
            var requests = await FindAllAsync(x =>
                x.EMSRotationRequest.Request.ServiceId.Equals(ServicesTypes.RotationProcess)
                && (FromDate == null || (FromDate.HasValue && x.EMSRotationRequest.Request.CreatedDate.Date >= FromDate.Value.Date))
                && (ToDate == null || (ToDate.HasValue && x.EMSRotationRequest.Request.CreatedDate.Date <= ToDate.Value.Date))
                && ServicesTypes.FilteringStatus.Contains(x.EMSRotationRequest.Request.Status.StatusCode),

                include: src => src.Include(x => x.EMSRotationRequest).ThenInclude(x=>x.Request).ThenInclude(x => x.Status));
                                  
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
    }
}

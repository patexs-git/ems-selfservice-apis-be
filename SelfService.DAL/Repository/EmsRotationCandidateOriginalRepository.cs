using Microsoft.EntityFrameworkCore;
using SelfService.Domain.Abstraction;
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
    public class EmsRotationCandidateOriginalRepository : Repository<EmsRotationCandidateOriginal>, IEmsRotationCandidateOriginalRepository
    {
        public EmsRotationCandidateOriginalRepository(DbContext dbContext) : base(dbContext)
        {
        }
        public async Task<IEnumerable<EmsRotationCandidateOriginal>> GetEmployeesOfFRotationProcess(DateTime? FromDate, DateTime? ToDate)
        {
            var records = await FindAllAsync(x =>
             (FromDate == null || (FromDate.HasValue && x.EMSRotationFlow.Request.CreatedDate.Date >= FromDate.Value.Date))
             && (ToDate == null || (ToDate.HasValue && x.EMSRotationFlow.Request.CreatedDate.Date <= ToDate.Value.Date))
             && ServicesTypes.FilteringStatus.Contains(x.EMSRotationFlow.Request.Status.StatusCode),
             include: src => src.Include(x => x.EMSRotationFlow).ThenInclude(x => x.Request).ThenInclude(x=>x.Status));

            return records;
        }

        public async Task<IEnumerable<EmsRotationCandidateOriginal>> GetRequestsOfFRotationProcessForGrade(DateTime? FromDate, DateTime? ToDate)
        {
            var requests = await FindAllAsync(x =>
                x.EMSRotationFlow.Request.ServiceId.Equals(ServicesTypes.RotationProcess)
                && (FromDate == null || (FromDate.HasValue && x.EMSRotationFlow.Request.CreatedDate.Date >= FromDate.Value.Date))
                && (ToDate == null || (ToDate.HasValue && x.EMSRotationFlow.Request.CreatedDate.Date <= ToDate.Value.Date))
                && ServicesTypes.FilteringStatus.Contains(x.EMSRotationFlow.Request.Status.StatusCode),

                include: src => src.Include(x => x.EMSRotationFlow).ThenInclude(x=>x.Request).ThenInclude(x => x.Status));
                                  
            return requests;
        }

        public async Task<IEnumerable<EmsRotationCandidateOriginal>> GetRequestsOfRotationProcessByFinanicalImpact(DateTime? FromDate, DateTime? ToDate)
        {
            var requests = await FindAllAsync(x =>
               x.EMSRotationFlow.Request.ServiceId.Equals(ServicesTypes.RotationProcess)
               && (FromDate == null || (FromDate.HasValue && x.EMSRotationFlow.Request.CreatedDate.Date >= FromDate.Value.Date))
               && (ToDate == null || (ToDate.HasValue && x.EMSRotationFlow.Request.CreatedDate.Date <= ToDate.Value.Date))
               && x.EMSRotationFlow.HasFinanicalImpact != null
               && ServicesTypes.FilteringStatus.Contains(x.EMSRotationFlow.Request.Status.StatusCode),

               include: src => src.Include(x => x.EMSRotationFlow).ThenInclude(x => x.Request).ThenInclude(x => x.Status));

            return requests;
        }
    }
}

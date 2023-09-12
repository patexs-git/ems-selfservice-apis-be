using Microsoft.EntityFrameworkCore;
using SelfService.Domain.Abstraction;
using SelfService.Domain.Helpers;
using SelfService.Entities.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Dynamic.Core;
using System.Text;
using System.Threading.Tasks;
using Youxel.EntityFramework;

namespace SelfService.DAL.Repository
{
    public class EmsRotationCandidateRepository : Repository<EmsRotationCandidateDestination>, IEmsRotationCandidateRepository
    {
        public EmsRotationCandidateRepository(DbContext dbContext) : base(dbContext)
        {
        }

        public async Task<IEnumerable<EmsRotationCandidateDestination>> GetEmployeesOfFRotationProcess(DateTime? FromDate, DateTime? ToDate)
        {
            var records = await FindAllAsync(x =>
             (FromDate == null || (FromDate.HasValue && x.EMSRotationFlow.Request.CreatedDate.Date >= FromDate.Value.Date))
             && (ToDate == null || (ToDate.HasValue && x.EMSRotationFlow.Request.CreatedDate.Date <= ToDate.Value.Date))
             && ServicesTypes.FilteringStatus.Contains(x.EMSRotationFlow.Request.Status.StatusCode),
             include: src => src.Include(x => x.EMSRotationFlow).ThenInclude(x => x.Request).ThenInclude(x => x.Status));

            return records;
        }
        
        public async Task<List<EmsRotationCandidateDestination>> GetEmployeesRotatedExempted()
        {
            var query = Query().AsQueryable().Where(x => x.IsExempt != null).ToList();
            return query;
        }
    }
}

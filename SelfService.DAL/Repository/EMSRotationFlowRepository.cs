using Microsoft.EntityFrameworkCore;
using SelfService.Domain.Abstraction;
using SelfService.Domain.DTO.EmsReport;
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
    public class EMSRotationFlowRepository : Repository<EMSRotationFlow>, IEMSRotationFlowRepository
    {
        public EMSRotationFlowRepository(DbContext dbContext) : base(dbContext)
        {
        }
        public async Task<IEnumerable<EMSRotationFlow>> GetRequestsOfFRotationProcessForLog(EMSReportRotationRequest dto)
        {
            var reqeusts = await FindAllAsync(x =>
                x.Request.ServiceId.Equals(ServicesTypes.RotationProcess)
                && (dto.DateFrom == null || (dto.DateFrom.HasValue && x.Request.CreatedDate.Date >= dto.DateFrom.Value.Date))
                && (dto.DateTo == null || (dto.DateTo.HasValue && x.Request.CreatedDate.Date <= dto.DateTo.Value.Date))
                && (String.IsNullOrEmpty(dto.RequestId) || x.RequestOrder.Equals(dto.RequestId))
                && (String.IsNullOrEmpty(dto.EmployeeEmail) || x.Request.CreatedByEmail.Contains(dto.EmployeeEmail))
                && (dto.Status == null || (dto.Status != null && dto.Status.Contains(x.Request.StatusId))),

                include: src => src
                .Include(x => x.Request).ThenInclude(x => x.RequestPendingOn)
                .Include(x => x.Request).ThenInclude(x=>x.Tasks).ThenInclude(x => x.TakenAction)
                .Include(x => x.Request).ThenInclude(x => x.Tasks).ThenInclude(x => x.RequestPendingOn)
                .Include(x => x.Request).ThenInclude(x => x.Status));

            return reqeusts;
        }

        public async Task<(int, List<EMSRotationFlow>)> GetRequestsOfFGridRotationProcessForLog(EMSReportGridRotationRequest dto)
        {
            var reqeusts = await FindAllAsync(x =>
                x.Request.ServiceId.Equals(ServicesTypes.RotationProcess)
                && (dto.DateFrom == null || (dto.DateFrom.HasValue && x.Request.CreatedDate.Date >= dto.DateFrom.Value.Date))
                && (dto.DateTo == null || (dto.DateTo.HasValue && x.Request.CreatedDate.Date <= dto.DateTo.Value.Date))
                && (dto.Status == null || (dto.Status != null && dto.Status.Contains(x.Request.StatusId))),

                include: src => src
                    .Include(x => x.Request).ThenInclude(x => x.Status)
                    .Include(x=>x.EmsRotationCandidateOriginals)
                    .Include(x=>x.EmsRotationCandidateDestinations));
            
            return (reqeusts.Count(), reqeusts.Take(dto.Take).Skip(dto.Skip).ToList());
        }
    }
}

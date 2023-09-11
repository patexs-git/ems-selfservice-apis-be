using DocumentFormat.OpenXml.InkML;
using Microsoft.EntityFrameworkCore;
using SelfService.DAL.DataContext;
using SelfService.Domain.Abstraction;
using SelfService.Entities.Entities;
using System.Collections.Generic;
using System.Linq.Dynamic.Core;
using Youxel.EntityFramework;
using System.Linq;
using SelfService.Domain.DTO.EmsReport;
using System;
using System.Threading.Tasks;

namespace SelfService.DAL.Repository
{
    public class EMSMobilityFillVacancyCandidateRepository : Repository<EMSMobilityFillVacancyCandidate>, IEMSMobilityFillVacancyCandidateRepository
    {
        private DbContext _context;
        private SelfServiceDbContext _selfServiceDbContext;
        public EMSMobilityFillVacancyCandidateRepository(DbContext context, SelfServiceDbContext selfServiceDbContext) : base(context)
        {
            _context = context;
            _selfServiceDbContext = selfServiceDbContext;
        }

        public void UpdateListItmes(List<EMSMobilityFillVacancyCandidate> model)
        {
            _context.UpdateRange(model);
            var eMSMobilityFillVacancies = _context.Set<EMSMobilityFillVacancy>().FirstOrDefault(c => c.RequestOrder == model[0].RequestOrder);
            eMSMobilityFillVacancies.CandidateStatusCode = 4;
            _context.Set<EMSMobilityFillVacancy>().Update(eMSMobilityFillVacancies);
            _context.SaveChanges();
        }
        
        public void DeleteBulk(List<EMSMobilityFillVacancyCandidate> model)
        {
            _context.RemoveRange(model);
            
            _context.SaveChanges();
        }

        public async Task<IEnumerable<EMSMobilityFillVacancyCandidate>> GetRequestsOfFillVacancyCandidateForLog(EMSReportFillVacancyRequest dto)
        {
            var requests = await FindAllAsync(x =>
            (dto.DateFrom == null || (dto.DateFrom.HasValue && x.EMSMobilityFillVacancies.Requests.CreatedDate.Date >= dto.DateFrom.Value.Date))
            && (dto.DateTo == null || (dto.DateTo.HasValue && x.EMSMobilityFillVacancies.Requests.CreatedDate.Date <= dto.DateTo.Value.Date))
            && (String.IsNullOrEmpty(dto.RequestId) || x.EMSMobilityFillVacancies.Requests.RequestOrder.Equals(dto.RequestId))
            && (String.IsNullOrEmpty(dto.EmployeeEmail) || x.EMSMobilityFillVacancies.Requests.CreatedByEmail.Contains(dto.EmployeeEmail))
            && (dto.Status == null || (dto.Status != null && dto.Status.Contains(x.EMSMobilityFillVacancies.Requests.StatusId)))
            && x.EMSMobilityFillVacancies.RequestId != null,
            include: src => src.
                            Include(x => x.EMSMobilityFillVacancies).ThenInclude(x => x.Requests).ThenInclude(x => x.Tasks).ThenInclude(x => x.TakenAction)
                           .Include(x => x.EMSMobilityFillVacancies).ThenInclude(x => x.Requests).ThenInclude(x => x.Tasks).ThenInclude(x => x.RequestPendingOn)
                           .Include(x => x.EMSMobilityFillVacancies).ThenInclude(x => x.Requests).ThenInclude(x => x.RequestPendingOn)
                           .Include(x => x.EMSMobilityFillVacancies).ThenInclude(x => x.Requests).ThenInclude(x => x.Status));

            return requests;
        }
    }
}

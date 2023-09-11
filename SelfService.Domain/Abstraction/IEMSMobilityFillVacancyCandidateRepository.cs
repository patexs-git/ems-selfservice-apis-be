using SelfService.Domain.DTO.EmsReport;
using SelfService.Entities.Entities;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using Youxel.EntityFramework;

namespace SelfService.Domain.Abstraction
{
    public interface IEMSMobilityFillVacancyCandidateRepository : IRepository<EMSMobilityFillVacancyCandidate>
    {
        void UpdateListItmes(List<EMSMobilityFillVacancyCandidate> model);
        void DeleteBulk(List<EMSMobilityFillVacancyCandidate> model);
        Task<IEnumerable<EMSMobilityFillVacancyCandidate>> GetRequestsOfFillVacancyCandidateForLog(EMSReportFillVacancyRequest dto);
    }
}

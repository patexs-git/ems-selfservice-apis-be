using SelfService.Domain.DTO.EMSFillVacancy;
using SelfService.Domain.DTO.EmsReport;
using SelfService.Entities.Entities;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using Youxel.EntityFramework;

namespace SelfService.Domain.Abstraction
{
    public interface IEMSMobilityFillVacancyRepository : IRepository<EMSMobilityFillVacancy>
    {
        Task<IEnumerable<EMSMobilityFillVacancy>> GetRequestsOfFillVacancy(DateTime? FromDate, DateTime? ToDate);
        Task<List<DateTime?>> GetRequestsOfFillVacancyByYear(int FromDate, int ToDate);
        List<int> GetYears();
        Task<IEnumerable<EMSMobilityFillVacancy>> GetRequestsOfFillVacancyForLog(EMSReportFillVacancyRequest dto);
        Task<IEnumerable<EMSMobilityFillVacancy>> GetRequestsOfFillVacancyByFinanicalImpact(DateTime? FromDate, DateTime? ToDate);
        void DeattacheEntity(EMSMobilityFillVacancy enti);
        List<FillVacancyListDto> GetFillVacancies(FillVacancyListFilterDto filter);
        Task<IEnumerable<EMSMobilityFillVacancy>> GetRequestsOfFillVacancyBySourceDestination(DateTime? FromDate, DateTime? ToDate);
        List<FillVacancyExportDto> GetFillVacanciesForExport(FillVacancyListFilterDto filter);
    }
}

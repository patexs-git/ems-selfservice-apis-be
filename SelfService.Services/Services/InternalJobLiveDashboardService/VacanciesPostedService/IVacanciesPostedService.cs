using SelfService.Domain.DTO.LiveDashboardDto;
using SelfService.Services.Services.InternalJobLiveDashboardService.VacanciesPostedService.Dto;
using SelfService.Services.Services.InternalJobLiveDashboardService.VacanciesRequestedForHiringService.Dto;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using Youxel.BaseServices.Models;

namespace SelfService.Services.Services.InternalJobLiveDashboardService.VacanciesPostedService
{
    public interface IVacanciesPostedService
    {

        Task<ServiceOutput> GetFilterVacanciesPostedList(GetFilterVacanciesPostedRequest model);
        Task<ServiceOutput> ExportAllVacanciesPostedList(ExcelReportVacanciesPostedRequest model);
        Task<ServiceOutput> CustomExportVacanciesPosted(CustomExportVacanciesPostedRequest model);
    }
}

using SelfService.Services.Services.InternalJobLiveDashboardService.OpenedVacanciesService.Dto;
using SelfService.Services.Services.InternalJobLiveDashboardService.VacanciesRequestedForHiringService.Dto;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using Youxel.BaseServices.Models;
using SelfService.Domain.DTO.LiveDashboardDto;

namespace SelfService.Services.Services.InternalJobLiveDashboardService.VacanciesRequestedForHiringService
{
    public interface IVacanciesRequestedForHiringService
    {
        Task<ServiceOutput> GetAllVacanciesRequestedForHiringList(GetFilterVacanciesReqForHiringRequest model);
        Task<ServiceOutput> ExportAllVacanciesRequestedForHiringList(ExcelReportVacanciesReqForHiringRequest model);
        Task<ServiceOutput> CustomExportVacanciesRequestedForHiring(CustomExportVacanciesRequestedForHiringRequest model);

    }
}

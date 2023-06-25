using SelfService.Domain.DTO.LiveDashboardDto;
using SelfService.Services.Services.InternalJobLiveDashboardService.OpenedVacanciesService.Dto;
using System;
using System.Threading.Tasks;
using Youxel.BaseServices.Models;

namespace SelfService.Services.Services.InternalJobLiveDashboardService.OpenedVacanciesService
{
    public interface IOpenedVacanciesService
    {
        Task<ServiceOutput> GetFilterOpenedVacanciesList(GetFilterOpenedVacanciesRequest model);
        Task<ServiceOutput> ExportAllOpenedVacanciesList(ExcelReportOpenedVacanciesRequest model);
        Task<ServiceOutput> CustomExportAllOpenedVacanciesList(CustomExportAllOpenedVacanciesRequest model);
    }
}

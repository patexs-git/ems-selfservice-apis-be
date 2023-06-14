using SelfService.Domain.DTO.LiveDashboardDto;
using SelfService.Services.Services.InternalJobLiveDashboardService.AppsInRecruiterScreeningStageService.Dto;
using SelfService.Services.Services.InternalJobLiveDashboardService.OpenedVacanciesService.Dto;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using Youxel.BaseServices.Models;

namespace SelfService.Services.Services.InternalJobLiveDashboardService.AppsInRecruiterScreeningStageService
{
    public interface IAppsInRecruiterScreeningStageService
    {
        Task<ServiceOutput> GetFilterAppsInRecruiterScreeningStageList(GetFilterAppsInRecruiterScreeningStgRequest model);
        Task<ServiceOutput> ExportAllAppsInRecruiterScreeningStageList(ExcelReportAppsInRecruiterScreeningStgRequest model);
        Task<ServiceOutput> CustomExportAppsInRecruiterScreeningStage(CustomExportAppsInRecruiterScreeningStageRequest model);
    }
}

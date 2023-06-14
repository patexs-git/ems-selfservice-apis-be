using SelfService.Domain.DTO.LiveDashboardDto;
using SelfService.Services.Services.InternalJobLiveDashboardService.AppsInAssessmentStageService.Dto;
using System.Threading.Tasks;
using Youxel.BaseServices.Models;

namespace SelfService.Services.Services.InternalJobLiveDashboardService.AppsInAssessmentStageService
{
    public interface IAppsInAssessmentStageService
    {
        Task<ServiceOutput> GetFilterAppsInAssessmentStageList(GetFilterAppsInAssessmentStageRequest model);
        Task<ServiceOutput> ExportAllAppsInAssessmentStageList(ExcelReportAppsInAssessmentStageRequest model);
        Task<ServiceOutput> CustomExportAppsInAssessmentStage(CustomExportAppsInAssessmentStageRequest model);
    }
}

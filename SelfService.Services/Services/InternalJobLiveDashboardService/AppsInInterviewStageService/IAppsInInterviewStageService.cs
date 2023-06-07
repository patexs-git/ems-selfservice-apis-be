using SelfService.Services.Services.InternalJobLiveDashboardService.AppsInInterviewStageService.Dto;
using System.Threading.Tasks;
using Youxel.BaseServices.Models;

namespace SelfService.Services.Services.InternalJobLiveDashboardService.AppsInInterviewStageService
{
    public interface IAppsInInterviewStageService
    {
        Task<ServiceOutput> GetFilterAppsInInterviewStageList(GetFilterAppsInInterviewStageRequest model);
        Task<ServiceOutput> GetAllRecruitersNameAppsInInterviewStageList();
        Task<ServiceOutput> ExportAllAppsInInterviewStageList(ExcelReportAppsInInterviewStageRequest model);
    }
}

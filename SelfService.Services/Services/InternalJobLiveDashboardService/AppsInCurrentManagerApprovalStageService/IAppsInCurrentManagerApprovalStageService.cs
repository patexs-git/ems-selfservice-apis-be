using SelfService.Domain.DTO.LiveDashboardDto;
using SelfService.Services.Services.InternalJobLiveDashboardService.AppsInCurrentManagerApprovalStageService.Dto;
using SelfService.Services.Services.InternalJobLiveDashboardService.OpenedVacanciesService.Dto;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using Youxel.BaseServices.Models;

namespace SelfService.Services.Services.InternalJobLiveDashboardService.AppsInCurrentManagerApprovalStageService
{
    public interface IAppsInCurrentManagerApprovalStageService
    {
        Task<ServiceOutput> GetFilterAppsInCurrentManagerApprovalStageList(GetFilterAppsInCurrentManagerRequest model);
        // needed in filter to be abla to use response as a BaseModel
        Task<ServiceOutput> GetAllManagersNameAppsInCurrentManagerApprovalStageList();
        Task<ServiceOutput> GetAllEmployeesNameAppsInCurrentManagerApprovalStageList();
        Task<ServiceOutput> ExportAllAppsInCurrentManagerApprovalStageList(ExcelReportAppsInCurrentManagerRequest model);
        Task<ServiceOutput> CustomExportAppsInCurrentManagerApprovalStageList(CustomExportAppsInCurrentManagerApprovalStageRequest model);
    }
}

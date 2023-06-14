using SelfService.Domain.DTO.LiveDashboardDto;
using SelfService.Services.Services.InternalJobLiveDashboardService.AppsInBusinessLineApprovalStageService.Dto;
using SelfService.Services.Services.InternalJobLiveDashboardService.AppsInSecurityClearanceStageService.Dto;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using Youxel.BaseServices.Models;

namespace SelfService.Services.Services.InternalJobLiveDashboardService.AppsInSecurityClearanceStageService
{
    public interface IAppsInSecurityClearanceStageService
    {
        Task<ServiceOutput> GetFilterAppsInSecurityClearanceStageList(GetFilterAppsInSecurityClearanceStageRequest model);
        Task<ServiceOutput> ExportAllAppsInSecurityClearanceStageList(ExcelReportAppsInSecurityClearanceStageRequest model);
        Task<ServiceOutput> CustomExportAppsInSecurityClearanceStage(CustomExportAppsInSecurityClearanceStageRequest model);
    }
}

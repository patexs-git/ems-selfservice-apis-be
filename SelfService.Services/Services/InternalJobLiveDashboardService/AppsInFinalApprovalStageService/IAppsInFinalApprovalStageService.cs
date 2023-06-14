using SelfService.Domain.DTO.LiveDashboardDto;
using SelfService.Services.Services.InternalJobLiveDashboardService.AppsInFinalApprovalStageService.Dto;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using Youxel.BaseServices.Models;

namespace SelfService.Services.Services.InternalJobLiveDashboardService.AppsInFinalApprovalStageService
{
    public interface IAppsInFinalApprovalStageService
    {
        Task<ServiceOutput> GetFilterAppsInFinalApprovalStageList(GetFilterAppsInFinalApprovalStageRequest model);
        Task<ServiceOutput> ExportAllAppsInFinalApprovalStageList(ExcelReportAppsInFinalApprovalStageRequest model);
        Task<ServiceOutput> GetAllApproversNameAppsInFinalApprovalStageList();
        Task<ServiceOutput> CustomExportApproversNameAppsInFinalApprovalStage(CustomExportApproversNameAppsInFinalApprovalStageRequest model);
    }
}

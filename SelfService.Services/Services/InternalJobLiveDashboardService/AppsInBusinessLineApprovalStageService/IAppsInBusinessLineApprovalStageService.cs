using SelfService.Domain.DTO.LiveDashboardDto;
using SelfService.Services.Services.InternalJobLiveDashboardService.AppsInBusinessLineApprovalStageService.Dto;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using Youxel.BaseServices.Models;

namespace SelfService.Services.Services.InternalJobLiveDashboardService.AppsInBusinessLineApprovalStageService
{
    public interface IAppsInBusinessLineApprovalStageService
    {
        Task<ServiceOutput> GetFilterAppsInBusinessLineApprovalStgList(GetFilterAppsInBusinessLineApprovalStgRequest model);
        Task<ServiceOutput> ExportAllAppsInBusinessLineApprovalStgList(ExcelReportAppsInBusinessLineApprovalStgRequest model);
        Task<ServiceOutput> CustomExportAppsInBusinessLineApprovalStage(CustomExportAppsInBusinessLineApprovalStageRequest model);

    }
}

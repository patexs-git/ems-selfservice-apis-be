using SelfService.Domain.DTO.LiveDashboardDto;
using SelfService.Services.Services.InternalJobLiveDashboardService.AppsInCompensationStageService.Dto;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using Youxel.BaseServices.Models;

namespace SelfService.Services.Services.InternalJobLiveDashboardService.AppsInCompensationStageService
{
    public interface IAppsInCompensationStageService
    {
        Task<ServiceOutput> GetFilterAppsInCompensationStageList(GetFilterAppsInCompensationStageRequest model);
        Task<ServiceOutput> ExportAllAppsInCompensationStageList(ExcelReportAppsInCompensationStageRequest model);
        Task<ServiceOutput> CustomExportAppsInCompensationStage(CustomExportAppsInCompensationStageRequest model);
    }
}

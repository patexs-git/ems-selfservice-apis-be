using SelfService.Domain.DTO.AppsInHandoverRequestDto;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using Youxel.BaseServices.Models;

namespace SelfService.Services.Services.InternalJobLiveDashboardService.AppsInHandoverRequestService
{
   public interface IAppsInHandoverRequestService
    {
        Task<ServiceOutput> GetFilterAppsInHandoverRequestList(AppsInHandoverRequest model);
        Task<ServiceOutput> ExportAllAppsInHandoverRequestList(ExcelReportAppsInHandoverRequest model);
        Task<ServiceOutput> CustomExportAllAppsInHandoverRequestList(CustomExcelReportAppsInHandoverRequest model);
    }
}

using SelfService.Domain.DTO.OverviewDashboardDto;
using SelfService.Services.Services.InternalJobOverviewDashboardService.TotalNumOfAppRejectedByCurrentManagerService.Dto;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using Youxel.BaseServices.Models;

namespace SelfService.Services.Services.InternalJobOverviewDashboardService.TotalNumOfAppRejectedByCurrentManagerService
{
    public interface ITotalNumOfAppRejectedByCurrentManagerService
    {
        Task<ServiceOutput> GetTotalNumOfAppRejectedByCurrentManager(GetFilterTotalNumOfRejectedAppByCurrentManagerRequest filter);
        Task<ServiceOutput> ExportTotalNumOfAppRejectedByCurrentManager(ExcelTotalNumOfRejectedAppByCurrentManagerRequest filter);
        Task<ServiceOutput> CustumExportNumOfAppRejectedByCurrentManagerService(CustomExcelNumOfAppRejectedByCurrentManagerRequest model);
    }
}

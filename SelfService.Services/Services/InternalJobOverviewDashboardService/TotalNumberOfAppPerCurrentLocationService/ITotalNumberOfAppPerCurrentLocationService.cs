using SelfService.Domain.DTO.OverviewDashboardDto;
using SelfService.Services.Services.InternalJobOverviewDashboardService.TotalNumberOfAppPerCurrentLocationService.Dto;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using Youxel.BaseServices.Models;

namespace SelfService.Services.Services.InternalJobOverviewDashboardService.TotalNumberOfAppPerCurrentLocationService
{
    public interface ITotalNumberOfAppPerCurrentLocationService
    {
        Task<ServiceOutput> GetAllTotalNumberOfApplicationsPerCurrentLocation(GetFilterNumOfAppPerCurrentLocationRequest filter);
        Task<ServiceOutput> ExportAllTotalNumberOfApplicationsPerCurrentLocation(ExcelNumOfAppPerCurrentLocationRequest filter);
        Task<ServiceOutput> CustumExportAllTotalNumberOfAppPerCurrentLocation(CustomExcelNumOfApplPerCurrentLocationRequest model);
    }
}

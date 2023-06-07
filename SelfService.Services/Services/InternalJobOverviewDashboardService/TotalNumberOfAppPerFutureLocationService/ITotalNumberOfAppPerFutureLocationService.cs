using SelfService.Domain.DTO.OverviewDashboardDto;
using SelfService.Services.Services.InternalJobOverviewDashboardService.TotalNumberOfAppPerFutureLocationService.Dto;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using Youxel.BaseServices.Models;

namespace SelfService.Services.Services.InternalJobOverviewDashboardService.TotalNumberOfAppPerFutureLocationService
{
    public interface ITotalNumberOfAppPerFutureLocationService
    {
        Task<ServiceOutput> GetAllTotalNumberOfApplicationsPerFutureLocation(GetFilterNumOfAppPerFutureLocationRequest filter);
        Task<ServiceOutput> ExportAllTotalNumberOfApplicationsPerFutureLocation(ExcelNumOfAppPerFutureLocationRequest filter);
        Task<ServiceOutput> CustumExportAllTotalNumberOfAppPerFutureLocation(CustomExcelNumOfApplPerFutureLocationRequest model);
    }
}

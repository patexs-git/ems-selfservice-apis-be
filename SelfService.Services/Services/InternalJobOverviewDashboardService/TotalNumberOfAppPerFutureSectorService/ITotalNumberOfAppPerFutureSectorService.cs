using SelfService.Domain.DTO.OverviewDashboardDto;
using SelfService.Services.Services.InternalJobOverviewDashboardService.TotalNumberOfApplPerCurrentSectorService.Dto;
using SelfService.Services.Services.InternalJobOverviewDashboardService.TotalNumberOfAppPerFutureSectorService.Dto;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using Youxel.BaseServices.Models;

namespace SelfService.Services.Services.InternalJobOverviewDashboardService.TotalNumberOfAppPerFutureSectorService
{
    public interface ITotalNumberOfAppPerFutureSectorService
    {
        Task<ServiceOutput> GetAllTotalNumberOfAppPerFutureSector(GetFilterNumOfAppPerFutureSectorRequest filter);
        Task<ServiceOutput> ExportAllTotalNumberOfAppPerFutureSector(ExcelNumOfAppPerFutureSectorRequest filter);
        Task<ServiceOutput> CustumExportAllTotalNumberOfAppPerFutureSector(CustomExcelNumOfApplPerFutureSectorRequest model);
    }
}

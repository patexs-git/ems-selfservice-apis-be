using SelfService.Domain.DTO.OverviewDashboardDto;
using SelfService.Services.Services.InternalJobOverviewDashboardService.TotalNumberOfApplPerCurrentSectorService.Dto;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using Youxel.BaseServices.Models;

namespace SelfService.Services.Services.InternalJobOverviewDashboardService.TotalNumberOfApplPerCurrentSectorService
{
    public interface ITotalNumberOfApplPerCurrentSectorService
    {
        Task<ServiceOutput> GetAllTotalNumberOfAppPerCurrentSector(GetFilterNumOfApplPerCurrentSectorRequest filter);
        Task<ServiceOutput> ExportAllTotalNumberOfAppPerCurrentSector(ExcelNumOfApplPerCurrentSectorRequest filter);
        Task<ServiceOutput> CustumExportAllTotalNumberOfAppPerCurrentSector(CustomExcelNumOfApplPerCurrentSectorRequest model);
    }
}

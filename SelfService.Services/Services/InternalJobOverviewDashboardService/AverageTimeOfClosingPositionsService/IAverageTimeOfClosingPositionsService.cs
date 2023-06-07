using SelfService.Domain.DTO.OverviewDashboardDto;
using SelfService.Services.Services.InternalJobOverviewDashboardService.AverageTimeOfClosingPositionsService.Dto;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using Youxel.BaseServices.Models;

namespace SelfService.Services.Services.InternalJobOverviewDashboardService.AverageTimeOfClosingPositionsService
{
    public interface IAverageTimeOfClosingPositionsService
    {
        Task<ServiceOutput> GetAverageTimeOfClosingPositions(GetFilterAverageTimeOfClosingPositionsRequest filter);
        Task<ServiceOutput> ExportAllAverageTimeOfClosingPositions(ExcelAverageTimeOfClosingPositionsRequest filter);
        Task<ServiceOutput> CustomExportAverageTimeOfClosingPositions(CustomExcelAverageTimeOfClosingPositionsRequest model);
    }
}

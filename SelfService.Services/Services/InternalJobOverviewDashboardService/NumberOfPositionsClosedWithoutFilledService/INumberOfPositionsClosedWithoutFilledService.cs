using SelfService.Domain.DTO.OverviewDashboardDto;
using SelfService.Services.Services.InternalJobOverviewDashboardService.NumberOfPositionsClosedWithoutFilledService.Dto;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using Youxel.BaseServices.Models;

namespace SelfService.Services.Services.InternalJobOverviewDashboardService.NumberOfPositionsClosedWithoutFilledService
{
    public interface INumberOfPositionsClosedWithoutFilledService
    {
        Task<ServiceOutput> GetNumberOfPositionsClosed(GetFilterNumberOfPositionsClosedRequest filter);
        Task<ServiceOutput> ExportAllNumberOfPositionsClosed(ExcelNumberOfPositionsClosedRequest filter);
        Task<ServiceOutput> CustomExportAllNumberOfPositionsClosed(CustomNumberOfPositionsClosedRequest model);
    }
}

using SelfService.Domain.DTO.OverviewDashboardDto;
using SelfService.Services.Services.InternalJobOverviewDashboardService.NumberOfApplicationsService.Dto;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using Youxel.BaseServices.Models;

namespace SelfService.Services.Services.InternalJobOverviewDashboardService.NumberOfApplicationsService
{
    public interface INumberOfApplicationsService
    {
        Task<ServiceOutput> GetNumberOfApplications(GetFilterNumberOfApplicationsRequest filter);
        Task<ServiceOutput> ExportAllNumberOfApplications(ExcelNumberOfApplicationsRequest filter);
        Task<ServiceOutput> CustomExportAllNumberOfApplications(CustomExcelNumberOfApplicationsRequest model);

    }
}

using SelfService.Domain.DTO.LiveDashboardDto;
using SelfService.Services.Services.InternalJobLiveDashboardService.JobAppsService.Dto;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using Youxel.BaseServices.Models;

namespace SelfService.Services.Services.InternalJobLiveDashboardService.JobAppsService
{
    public interface IJobAppsService
    {
        Task<ServiceOutput> GetFilterJobApplicationsList(GetFilterJobApplicationsRequest model);
        Task<ServiceOutput> ExportAllJobApplicationsList(ExcelReportJobApplicationsRequest model);
        Task<ServiceOutput> CustomExportJobApplications(CustomExportJobApplicationsRequest model);
    }
}

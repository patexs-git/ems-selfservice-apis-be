using SelfService.Domain.DTO.OverviewDashboardDto;
using SelfService.Services.Services.InternalJobOverviewDashboardService.NumberOfApplicationsService.Dto;
using SelfService.Services.Services.InternalJobOverviewDashboardService.NumberOfJobsPostedService.Dto;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using Youxel.BaseServices.Models;

namespace SelfService.Services.Services.InternalJobOverviewDashboardService.NumberOfJobsPostedService
{
    public interface INumberOfJobsPostedService
    {
        Task<ServiceOutput> GetNumberOfPostedJobs(GetFilterNumberOfJobsPostedRequest filter);
        Task<ServiceOutput> ExportAllNumberOfPostedJobs(ExcelNumberOfJobsPostedRequest filter);
        Task<ServiceOutput> CustomExportAllNumberOfPostedJobs(CustomExcelNumberOfPostedJobsRequest model);
    }
}

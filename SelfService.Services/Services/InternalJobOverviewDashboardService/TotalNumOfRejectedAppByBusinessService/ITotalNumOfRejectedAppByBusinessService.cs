using SelfService.Domain.DTO.OverviewDashboardDto;
using SelfService.Services.Services.InternalJobOverviewDashboardService.ApplicantsAverageTimeOfServiceInZatcaService.Dto;
using SelfService.Services.Services.InternalJobOverviewDashboardService.TotalNumOfRejectedAppByBusinessService.Dto;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using Youxel.BaseServices.Models;

namespace SelfService.Services.Services.InternalJobOverviewDashboardService.ApplicantsAverageTimeOfServiceInZatcaService
{
    public interface ITotalNumOfRejectedAppByBusinessService
    {
        Task<ServiceOutput> GetTotalNumOfRejectedAppByBusiness(GetFilterTotalNumOfRejectedAppByBusinessRequest filter);
        Task<ServiceOutput> ExportTotalNumOfRejectedAppByBusiness(ExcelTotalNumOfRejectedAppByBusinessRequest filter);
        Task<ServiceOutput> CustumExportNumOfRejectedAppByBusiness(CustomExcelNumOfRejectedAppByBusinessRequest model);
    }
}

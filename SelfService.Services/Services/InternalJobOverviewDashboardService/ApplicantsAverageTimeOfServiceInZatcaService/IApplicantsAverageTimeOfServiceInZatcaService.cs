using SelfService.Services.Services.InternalJobOverviewDashboardService.ApplicantsAverageTimeOfServiceInZatcaService.Dto;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using Youxel.BaseServices.Models;

namespace SelfService.Services.Services.InternalJobOverviewDashboardService.ApplicantsAverageTimeOfServiceInZatcaService
{
    public interface IApplicantsAverageTimeOfServiceInZatcaService
    {
        Task<ServiceOutput> GetAllApplicantsAverageTimeOfServiceInZatca(GetFilterApplicantsAvgTimeOfServiceInZatcaRequest filter);
        Task<ServiceOutput> ExportAllApplicantsAverageTimeOfServiceInZatca(ExcelApplicantsAvgTimeOfServiceInZatcaRequest filter);
    }
}

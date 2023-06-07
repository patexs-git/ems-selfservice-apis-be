using SelfService.Domain.DTO.OverviewDashboardDto;
using SelfService.Services.Services.InternalJobOverviewDashboardService.ApplicantsAverageYearsOfExperienceService.Dto;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using Youxel.BaseServices.Models;

namespace SelfService.Services.Services.InternalJobOverviewDashboardService.ApplicantsAverageYearsOfExperienceService
{
    public interface IApplicantsAverageYearsOfExperienceService
    {
        Task<ServiceOutput> GetAllApplicantsAverageYearsOfExperience(GetFilterApplicantsAvgYearsOfExpRequest filter);
        Task<ServiceOutput> ExportAllApplicantsAverageYearsOfExperience(ExcelApplicantsAvgYearsOfExpRequest filter);
        Task<ServiceOutput> CustomExportApplicantsAverageYearsOfExperience(CustomExcelAppAvgYearsOfExperienceRequest model);
    }
}

using SelfService.Domain.DTO.OverviewDashboardDto;
using SelfService.Services.Services.InternalJobOverviewDashboardService.NumberOfPositionsFilledUsingJobPostingService.Dto;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using Youxel.BaseServices.Models;

namespace SelfService.Services.Services.InternalJobOverviewDashboardService.NumberOfPositionsFilledUsingJobPostingService
{
    public interface INumberOfPositionsFilledUsingJobPostingService
    {
        Task<ServiceOutput> GetNumberOfPositionsFilledUsingJobPosting(GetFilterPositionsFilledUsingJobPostingRequest filter);
        Task<ServiceOutput> ExportAllNumberOfPositionsFilledUsingJobPosting(ExcelPositionsFilledUsingJobPostingRequest filter);
        Task<ServiceOutput> CustomExportAllNumberOfPositionsFilledUsingJobPosting(CustomExcelNumberOfPositionsFilledUsingJobPostingRequest model);
    }
}

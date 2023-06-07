using SelfService.Domain.DTO.Report;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using Youxel.BaseServices.Models;

namespace SelfService.Services.Services.Report
{
    public interface IReportService
    {
        Task<ServiceOutput> GetReport(string serviceName);
        Task<ExportReportResponseDto> ExportReportToExcel(object serviceObject);
        Task<ServiceOutput> GetTrainingBudgetsReport(TrainingBudgetRequestDto trainingBudgetRequestDto);
        Task<ExportReportResponseDto> ExportTrainingBudgetsReportToExcel(object serviceObject);
    }
}

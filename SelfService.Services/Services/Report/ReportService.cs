using ClosedXML.Excel;
using DocumentFormat.OpenXml.Office.CustomUI;
using Microsoft.EntityFrameworkCore;
using MoreLinq;
using Newtonsoft.Json;
using SelfService.Domain.Abstraction;
using SelfService.Domain.DTO.Report;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using Youxel.BaseServices;
using Youxel.BaseServices.Models;

namespace SelfService.Services.Services.Report
{
    public class ReportService : ServiceResponse, IReportService
    {
        private readonly IReportRepository _reportRepository;
        private readonly ITrainingBudgetRepository _trainingBudgetRepository;
        public ReportService(IReportRepository reportRepository, ITrainingBudgetRepository trainingBudgetRepository)
        {
            _reportRepository = reportRepository;
            _trainingBudgetRepository = trainingBudgetRepository;
        }

        public async Task<ExportReportResponseDto> ExportReportToExcel(object serviceObject)
        {

            var report = JsonConvert.DeserializeObject<ReportDto>(serviceObject.ToString());
            var reportContent = ExportReport(report);
            var base64 = Convert.ToBase64String(reportContent);
            if (Thread.CurrentThread.CurrentCulture.TwoLetterISOLanguageName == "en")
                return new ExportReportResponseDto { Content = base64, FileName = "Inquiries.xlsx" };

            return new ExportReportResponseDto { Content = base64, FileName = "استفسارات.xlsx" };
        }


        private static Byte[] ExportReport(ReportDto report)
        {
            var isEnglish = Thread.CurrentThread.CurrentCulture.TwoLetterISOLanguageName == "en";

            using (var workbook = new XLWorkbook())
            {
                var worksheet = workbook.Worksheets.Add("BatchesDetails");
                var currentRow = 1;
                worksheet.Cell(currentRow, 1).Value = isEnglish ? "Opened Tickets for each inquiry" : "التذاكر مفتوحة لكل استفسار";
                worksheet.Cell(currentRow, 2).Value = isEnglish ? "Daily Completed Tickets" : "التذاكر اليومية المكتملة";
                worksheet.Cell(currentRow, 3).Value = isEnglish ? "Completed Tickets for each inquiry" : " التذاكر المكتملة لكل استفسار";
                worksheet.Cell(currentRow, 4).Value = isEnglish ? "Completed Tickets in 30 Days" : "التذاكر المكتملة في  30 يوماً";
                worksheet.Cell(currentRow, 5).Value = isEnglish ? "Completed Tickets in This Calendar Month" : "التذاكر المكتملة في هذا الشهر التقويمي";
                worksheet.Cell(currentRow, 6).Value = isEnglish ? "Average HR Tickets" : "متوسط تذاكر الموارد البشرية";
                worksheet.Cell(currentRow, 7).Value = isEnglish ? "HR User Satisfaction Evaluation" : "تقييم رضا مستخدم الموارد البشرية";

                if (report != null)
                {
                    currentRow++;
                    worksheet.Cell(currentRow, 1).Value = report.OpenRequests;
                    worksheet.Cell(currentRow, 2).Value = report.DailyComplatedRequests;
                    worksheet.Cell(currentRow, 3).Value = report.ComplatedRequests;
                    worksheet.Cell(currentRow, 4).Value = report.ComplatedRequestsInMonth;
                    worksheet.Cell(currentRow, 5).Value = report.ComplatedRequestsInCalenderMonth;
                    worksheet.Cell(currentRow, 6).Value = report.AverageHrRequests;
                    worksheet.Cell(currentRow, 7).Value = report.AverageSurveyRate;
                }
                using (var stream = new MemoryStream())
                {
                    workbook.SaveAs(stream);
                    return stream.ToArray();
                }
            }
        }


        public async Task<ServiceOutput> GetReport(string serviceName)
        {
            // var service = await _reportRepository.GetAsync(c => c.BusinessServiceName == serviceName, includes: c=> c.Requests);
            var service = await _reportRepository.FirstOrDefaultAsync(x => x.BusinessServiceName == serviceName,
                include: a => a.Include(a => a.Requests).ThenInclude(s => s.Surveys));

            if (service == null)
                return GetResponse("Service Not Found");


            var startOfMonth = new DateTime(DateTime.Now.Year, DateTime.Now.Month, 1);
            var compaltedRequestsCount = service.Requests.Where(c => c.StatusId == 4).Count();
            var noOfDaysCount = service.Requests.Where(l => l.StatusId == 4).Sum(c => (c.RequestCompletedDate.Value.Date - c.CreatedDate.Date).Days);

            var surveys = service.Requests.Where(c => c.StatusId == 4).SelectMany(c => c.Surveys.Where(a => a.IsSubmitted)).ToList();
            var totalSurveyRate = surveys.Sum(c => c.GaztSurveyValue);


            var reportDto = new ReportDto();
            reportDto.ComplatedRequests = service.Requests.Where(c => c.StatusId == 4).Count();
            reportDto.OpenRequests = service.Requests.Where(c => c.StatusId != 4).Count();
            reportDto.ComplatedRequestsInMonth = service.Requests.Where(c => c.StatusId == 4 && (c.RequestCompletedDate.Value.Date >= DateTime.Now.Date.AddDays(-30) && c.RequestCompletedDate.Value.Date <= DateTime.Now.Date)).Count();
            reportDto.DailyComplatedRequests = service.Requests.Where(c => c.StatusId == 4 && c.RequestCompletedDate.Value.Date == DateTime.Now.Date).Count();
            reportDto.ComplatedRequestsInCalenderMonth = service.Requests.Where(c => c.StatusId == 4 && (c.RequestCompletedDate.Value.Date >= startOfMonth.Date && c.RequestCompletedDate.Value.Date <= DateTime.Now.Date)).Count();

            if (noOfDaysCount > 0)
                reportDto.AverageHrRequests = compaltedRequestsCount / noOfDaysCount;

            if (surveys.Count() > 0)
                reportDto.AverageSurveyRate = totalSurveyRate / surveys.Count();

            return GetResponse(reportDto);
        }

        public async Task<ServiceOutput> GetTrainingBudgetsReport(TrainingBudgetRequestDto trainingBudgetRequestDto)
        {
            var reportDto = await _trainingBudgetRepository.GetAllTrainingBudget(trainingBudgetRequestDto);
            return GetResponse(reportDto);
        }

        public async Task<ExportReportResponseDto> ExportTrainingBudgetsReportToExcel(object serviceObject)
        {

            var report = JsonConvert.DeserializeObject<List<TrainingBudgetsReportDto>>(serviceObject.ToString());
            var reportContent = ExportTrainingBudgetsReport(report);
            var base64 = Convert.ToBase64String(reportContent);
            if (Thread.CurrentThread.CurrentCulture.TwoLetterISOLanguageName == "en")
                return new ExportReportResponseDto { Content = base64, FileName = "Training Budgets.xlsx" };

            return new ExportReportResponseDto { Content = base64, FileName = "ميزانيات التدريب.xlsx" };
        }
        private static Byte[] ExportTrainingBudgetsReport(List<TrainingBudgetsReportDto> trainingBudgetsReportDto)
        {
            var isEnglish = Thread.CurrentThread.CurrentCulture.TwoLetterISOLanguageName == "en";

            using (var workbook = new XLWorkbook())
            {
                var worksheet = workbook.Worksheets.Add("BatchesDetails");
                var currentRow = 1;
                worksheet.Cell(currentRow, 1).Value = isEnglish ? "Employee Name" : "أسم الموظف";
                worksheet.Cell(currentRow, 2).Value = isEnglish ? "Employee ID" : "رقم الموظف";
                worksheet.Cell(currentRow, 3).Value = isEnglish ? "Business Unit" : " الوكالة";
                worksheet.Cell(currentRow, 4).Value = isEnglish ? "Remaining Budget" : "الرصيد المتبقى";
                worksheet.Cell(currentRow, 5).Value = isEnglish ? "Grade" : "الدرجة";
                worksheet.Cell(currentRow, 6).Value = isEnglish ? "Job Title" : "المسمى الوظيفي";
                worksheet.Cell(currentRow, 7).Value = isEnglish ? "Last Modified" : "أخر تعديل";

                foreach(var item in trainingBudgetsReportDto)
                {
                    currentRow++;
                    worksheet.Cell(currentRow, 1).Value = item.EmployeeName;
                    worksheet.Cell(currentRow, 2).Value = item.EmployeeID;
                    worksheet.Cell(currentRow, 3).Value = item.BusinessUnit;
                    worksheet.Cell(currentRow, 4).Value = item.RemainingBudget;
                    worksheet.Cell(currentRow, 5).Value = item.Grade;
                    worksheet.Cell(currentRow, 6).Value = item.JobTitle;
                    worksheet.Cell(currentRow, 7).Value = item.UpdatedDate;
                }
                using (var stream = new MemoryStream())
                {
                    workbook.SaveAs(stream);
                    return stream.ToArray();
                }
            }
        }
    }
}

using System;
using System.Collections.Generic;
using System.Text;

namespace SelfService.Domain.DTO.Report
{
    public class ReportDto
    {
        public int ComplatedRequests { get; set; }
        public int OpenRequests { get; set; }
        public int ComplatedRequestsInMonth { get; set; }
        public int DailyComplatedRequests { get; set; }
        public int ComplatedRequestsInCalenderMonth { get; set; }
        public double AverageHrRequests { get; set; }
        public double AverageSurveyRate { get; set; }
    }
}

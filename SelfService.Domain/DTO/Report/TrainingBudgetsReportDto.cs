using System;
using System.Collections.Generic;
using System.Text;

namespace SelfService.Domain.DTO.Report
{
    public class TrainingBudgetsReportDto
    {
        public string EmployeeName { get; set; }
        public string EmployeeID { get; set; }
        public string BusinessUnit { get; set; }
        public string RemainingBudget { get; set; }
        public string Grade { get; set; }
        public string JobTitle { get; set; }
        public DateTime UpdatedDate { get; set; }
    }
}

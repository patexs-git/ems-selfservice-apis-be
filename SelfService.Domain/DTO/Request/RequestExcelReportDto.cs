using System;

namespace SelfService.Domain.DTO.Request
{
    public class RequestExcelReportDto
    {
        public string ServiceName { get; set; }
        public string ServiceNameAr { get; set; }
        public string DisplayServiceName { get; set; }
        public string DisplayServiceNameAr { get; set; }
        public string RequestId { get; set; }
        public string Status { get; set; }
        public string StatusAr { get; set; }
        public string PendingWith { get; set; }
        public string PendingWithAr { get; set; }
        public string EmployeeTitle { get; set; }
        public string EmployeeTitleAr { get; set; }
        public string EmployeeNumber { get; set; }
        public string PersonId { get; set; }
        public string EmployeeEmail { get; set; }
        public string EmployeeName { get; set; }
        public string EmployeeNameAr { get; set; }
        public string EmployeeDepartmentName { get; set; }
        public string EmployeeDepartmentNameAr { get; set; }
        public string SubmittedData { get; set; }
        public DateTime CreationDate { get; set; }
    }
}

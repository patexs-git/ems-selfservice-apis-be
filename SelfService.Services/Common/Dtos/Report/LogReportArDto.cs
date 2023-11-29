using System;
using System.Collections.Generic;
using SelfService.Integration.Repositories.FormRepository.Dtos.FormView;
using SelfService.Services.Services.TasksService.Dto;
using ServiceStack;

namespace SelfService.Services.Common.Dtos
{
    public class LogReportArDto
    {
        public Guid Id { get; set; }
        public string RequestId { get; set; } 
        public string RequesterName { get; set; } 
        public string TaskOnEmployeeName { get; set; }
        public string TaskOnUserName { get; set; }
        public string TaskOnUserEmployeeNumber { get; set; }
        public string NationalId { get; set; }
        public string TaskOnUserDepartmentName { get; set; }
        public string TaskOnUserEmail { get; set; }
        public string TaskOnUserJobTitle { get; set; }
        public string TaskOnUserDomain { get; set; }
        public string Comment { get; set; }
        public string RequestStatusEn { get; set; }
        public string RequestStatusAr { get; set; }
        public DateTime CreatedDate { get; set; }
        public DateTime? CompletionDate { get; set; }
        public ActionDto TakenAction { get; set; }
    }
}

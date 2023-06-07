using System;
using System.Collections.Generic;

namespace SelfService.Services.Services.TasksService.Dto
{
    public class EmployeeTasksFilter : TaskFilter
    {
        public new Guid ServiceId { get; set; }
        public string RequestTypeCode { get; set; }
        public string GroupCode { get; set; }
        public List<string> UserEmails { get; set; } = new List<string>();
    }
}

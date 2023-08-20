using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace SelfService.Services.Services.TasksService.Dto.EMSTasks
{
    public class EmployeeEMSTasksFilter
    {
        [Required]
        public new Guid ServiceId { get; set; }
        [Required]
        public string GroupCode { get; set; }
        public List<string> UserEmails { get; set; } = new List<string>();
        public string RequestId { get; set; }
        public DateTime? FromDate { get; set; }
        public DateTime? ToDate { get; set; }
    }
}

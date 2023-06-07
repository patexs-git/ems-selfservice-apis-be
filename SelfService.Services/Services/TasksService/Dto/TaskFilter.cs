using System;
using System.Collections.Generic;
using Youxel.BaseServices.Models;

namespace SelfService.Services.Services.TasksService.Dto
{
    public class TaskFilter : MainFilter
    {
        public string RequestId { get; set; }
        public Guid? ServiceId { get; set; }
        public DateTime? From { get; set; }
        public DateTime? To { get; set; }
        public string EmployeeName { get; set; }
        public int? StatusId { get; set; }
        public List<int?> StatusIds { get; set; } = new List<int?>();
        public string TIN { get; set; }
        public string Taxpayer { get; set; }
        public string TaxRegNumber { get; set; }
    }
}

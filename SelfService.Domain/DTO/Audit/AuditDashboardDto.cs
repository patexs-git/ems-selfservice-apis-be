using System;
using System.Collections.Generic;
using System.Text;

namespace SelfService.Domain.DTO.Audit
{
    public class AuditDashboardDto
    {
    }
    public class DashboardCountDto
    {
        public int SuccessQueries { get; set; }
        public int FailedQueries { get; set; }
    }
    public class TopEventDto
    {
        public string EventType { get; set; }
        public int Count { get; set; }
    }
    public class ExportAuditDto
    {
        public string Content { get; set; }
        public string FileName { get; set; } 
    }
}

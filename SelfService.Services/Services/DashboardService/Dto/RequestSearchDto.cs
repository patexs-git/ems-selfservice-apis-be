using System;
using System.Collections.Generic;
using System.Text;

namespace SelfService.Services.Services.DashboardService.Dto
{
    public class RequestSearchDto
    {
        public string RequestId { get; set; }
        public Guid? SubCategoryId { get; set; }
        public Guid? MainCategoryId { get; set; }
        public Guid? ServiceId { get; set; }
        public int? PendingDays { get; set; }
        public string PendingOnId { get; set; }
        public string EmployeeId { get; set; }
        public int? StatusId { get; set; }
        public DateTime FromDate { get; set; }
        public DateTime ToDate { get; set; }

    }
}

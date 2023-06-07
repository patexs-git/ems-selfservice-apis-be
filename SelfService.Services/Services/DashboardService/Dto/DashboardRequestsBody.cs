using System;

namespace SelfService.Services.Services.DashboardService.Dto
{
    public class DashboardRequestsBody
    {
        public DateTime? fromDate { get; set; }
        public DateTime? toDate { get; set; }
    }
}

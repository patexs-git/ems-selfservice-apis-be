using System;
using System.Collections.Generic;
using System.Text;

namespace SelfService.Services.Services.EMSTempAssignmentDashboardService.DTO
{
    public class TempAssignmentDashboardRequest
    {
        public DateTime? FromDate { get; set; }
        public DateTime? ToDate { get; set; }

    }
}

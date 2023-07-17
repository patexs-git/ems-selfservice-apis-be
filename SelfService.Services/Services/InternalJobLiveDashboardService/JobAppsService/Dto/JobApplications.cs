using System;
using System.Collections.Generic;
using System.Text;

namespace SelfService.Services.Services.InternalJobLiveDashboardService.JobAppsService.Dto
{
   public class JobApplications
    {
        public int Count { get; set; }
        public List<GetFilterJobApplicationsResponse> Data { get; set; }
    }
}

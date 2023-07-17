using System;
using System.Collections.Generic;
using System.Text;

namespace SelfService.Services.Services.InternalJobLiveDashboardService.AppsInSecurityClearanceStageService.Dto
{
   public class AppsInSecurityClearanceStage
    {
        public int Count { get; set; }
        public List<GetFilterAppsInSecurityClearanceStageResponse> Data { get; set; }
    }
}

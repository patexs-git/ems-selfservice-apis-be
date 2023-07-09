using System;
using System.Collections.Generic;
using System.Text;

namespace SelfService.Services.Services.InternalJobLiveDashboardService.AppsInRecruiterScreeningStageService.Dto
{
   public class AppsInRecruiterScreeningStage
    {
        public int Count { get; set; }
        public List<GetFilterAppsInRecruiterScreeningStgResponse> Data { get; set; }
    }
}

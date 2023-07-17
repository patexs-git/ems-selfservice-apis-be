using System;
using System.Collections.Generic;
using System.Text;

namespace SelfService.Services.Services.InternalJobLiveDashboardService.AppsInCompensationStageService.Dto
{
   public class AppsInCompensationStage
    {
        public int Count { get; set; }
        public List<GetFilterAppsInCompensationStageResponse> Data { get; set; }
    }
}

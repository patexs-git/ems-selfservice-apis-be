using System;
using System.Collections.Generic;
using System.Text;

namespace SelfService.Services.Services.InternalJobLiveDashboardService.AppsInInterviewStageService.Dto
{
  public  class AppsInInterviewStage
    {
        public int Count { get; set; }
        public List<GetFilterAppsInInterviewStageResponse> Data { get; set; }
        
    }
}

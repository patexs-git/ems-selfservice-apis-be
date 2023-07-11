using System;
using System.Collections.Generic;
using System.Text;

namespace SelfService.Services.Services.InternalJobLiveDashboardService.AppsInFinalApprovalStageService.Dto
{
   public class AppsInFinalApprovalStage
    {
        public int Count { get; set; }
        public List<GetFilterAppsInFinalApprovalStageResponse> Data { get; set; }
    }
}

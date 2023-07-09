using System;
using System.Collections.Generic;
using System.Text;

namespace SelfService.Services.Services.InternalJobLiveDashboardService.AppsInCurrentManagerApprovalStageService.Dto
{
   public class AppsInCurrentManager
    {
        public int Count { get; set; }
        public List<GetFilterAppsInCurrentManagerResponse> Data { get; set; }
    }
}

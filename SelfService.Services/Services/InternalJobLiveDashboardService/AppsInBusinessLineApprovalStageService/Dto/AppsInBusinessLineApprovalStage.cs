using System;
using System.Collections.Generic;
using System.Text;

namespace SelfService.Services.Services.InternalJobLiveDashboardService.AppsInBusinessLineApprovalStageService.Dto
{
   public class AppsInBusinessLineApprovalStage
    {
        public int Count { get; set; }
        public List<GetFilterAppsInBusinessLineApprovalStgResponse> Data { get; set; }
    }
}

using SelfService.Services.Services.InternalJobLiveDashboardService.AppsInAssessmentStageService.Dto;
using System;
using System.Collections.Generic;
using System.Text;

namespace SelfService.Services.Services.InternalJobLiveDashboardService.AppsInAssesmentStageService.Dto
{
   public class AppsInAssesmentStage
    {
        public int Count { get; set; }
        public List<GetFilterAppsInAssessmentStageResponse> Data { get; set; }
    }
}

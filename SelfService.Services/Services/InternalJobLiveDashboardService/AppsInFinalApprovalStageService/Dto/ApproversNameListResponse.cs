using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Text;

namespace SelfService.Services.Services.InternalJobLiveDashboardService.AppsInFinalApprovalStageService.Dto
{
    public class ApproversNameListResponse
    {
        [JsonProperty("nameAr")]
        public string ApproverNameAr { get; set; }

        [JsonProperty("nameEn")]
        public string ApproverNameEn { get; set; }

        [JsonProperty("id")]
        public string ApproverEmail { get; set; }
    }
}

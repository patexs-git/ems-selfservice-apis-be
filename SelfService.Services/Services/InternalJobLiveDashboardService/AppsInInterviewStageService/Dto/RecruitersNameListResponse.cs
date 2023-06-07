using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Text;

namespace SelfService.Services.Services.InternalJobLiveDashboardService.AppsInInterviewStageService.Dto
{
    public class RecruitersNameListResponse
    {
        [JsonProperty("nameAr")]
        public string RecruiterNameAr { get; set; }

        [JsonProperty("nameEn")]
        public string RecruiterNameEn { get; set; }

        [JsonProperty("id")]
        public string RecruiterId { get; set; }
    }
}

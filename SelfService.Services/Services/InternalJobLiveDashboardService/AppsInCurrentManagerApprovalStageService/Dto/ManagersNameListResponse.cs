using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Text;

namespace SelfService.Services.Services.InternalJobLiveDashboardService.AppsInCurrentManagerApprovalStageService.Dto
{
    public class ManagersNameListResponse
    {
        [JsonProperty("nameAr")]
        public string ManagerNameAr { get; set; }

        [JsonProperty("nameEn")]
        public string ManagerNameEn { get; set; }

        [JsonProperty("id")]
        public string ManagerEmail { get; set; }
    }
}

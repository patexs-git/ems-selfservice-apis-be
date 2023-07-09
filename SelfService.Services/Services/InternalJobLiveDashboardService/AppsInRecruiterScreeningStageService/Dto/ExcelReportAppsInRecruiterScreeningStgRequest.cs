using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Text;

namespace SelfService.Services.Services.InternalJobLiveDashboardService.AppsInRecruiterScreeningStageService.Dto
{
    public class ExcelReportAppsInRecruiterScreeningStgRequest
    {
        [JsonProperty("position")]
        public string Position { get; set; }

        [JsonProperty("location")]
        public string Location { get; set; }

        [JsonProperty("screeningStartDateFrom")]
        public DateTime? ScreeningStartDateFrom { get; set; }

        [JsonProperty("screeningStartDateTo")]
        public DateTime? ScreeningStartDateTo { get; set; }
        [JsonProperty("role")]
        public string RoleCode { get; set; }
        [JsonIgnore]
        public string UserEmail { get; set; }
    }
}

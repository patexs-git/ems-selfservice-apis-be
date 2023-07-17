using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Text;

namespace SelfService.Services.Services.InternalJobLiveDashboardService.JobAppsService.Dto
{
    public class ExcelReportJobApplicationsRequest
    {
        [JsonProperty("position")]
        public string Position { get; set; }

        [JsonProperty("location")]
        public string Location { get; set; }

        [JsonProperty("dateOfAppFrom")]
        public DateTime? DateOfApplicationFrom { get; set; }

        [JsonProperty("dateOfAppTo")]
        public DateTime? DateOfApplicationTo { get; set; }
        [JsonProperty("role")]
        public string RoleCode { get; set; }
        [JsonIgnore]
        public string UserEmail { get; set; }
    }
}

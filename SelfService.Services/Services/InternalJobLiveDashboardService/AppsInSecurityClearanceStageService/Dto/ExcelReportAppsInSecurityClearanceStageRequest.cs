using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Text;

namespace SelfService.Services.Services.InternalJobLiveDashboardService.AppsInSecurityClearanceStageService.Dto
{
    public class ExcelReportAppsInSecurityClearanceStageRequest
    {
        [JsonProperty("position")]
        public string Position { get; set; }

        [JsonProperty("location")]
        public string Location { get; set; }

        [JsonProperty("sector")]
        public string SectorDeputyShip { get; set; }

        [JsonProperty("dateOfInitaitingProcessFrom")]
        public DateTime? DateOfInitaitingProcessFrom { get; set; }

        [JsonProperty("dateOfInitaitingProcessTo")]
        public DateTime? DateOfInitaitingProcessTo { get; set; }
        [JsonProperty("role")]
        public string RoleCode { get; set; }
        [JsonIgnore]
        public string UserEmail { get; set; }

    }
}

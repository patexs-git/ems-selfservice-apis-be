using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Text;

namespace SelfService.Domain.DTO.LiveDashboardDto
{
    public class CustomExportAppsInRecruiterScreeningStageRequest
    {
        [JsonProperty("position")]
        public string Position { get; set; }

        [JsonProperty("location")]
        public string Location { get; set; }

        [JsonProperty("screeningStartDateFrom")]
        public DateTime? ScreeningStartDateFrom { get; set; }

        [JsonProperty("screeningStartDateTo")]
        public DateTime? ScreeningStartDateTo { get; set; }

        [JsonProperty("numColom")]
        public List<int> NumColom { get; set; }

        [JsonIgnore]
        public List<string> dataCustomeLst { get; set; }
        [JsonProperty("role")]
        public string RoleCode { get; set; }
        [JsonIgnore]
        public string UserEmail { get; set; }
    }
}

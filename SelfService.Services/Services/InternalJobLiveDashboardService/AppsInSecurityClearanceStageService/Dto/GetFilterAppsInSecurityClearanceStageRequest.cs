using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Text;

namespace SelfService.Services.Services.InternalJobLiveDashboardService.AppsInSecurityClearanceStageService.Dto
{
    public class GetFilterAppsInSecurityClearanceStageRequest
    {
        public int Skip { get; set; }
        public int Take { get; set; }

        [JsonProperty("position")]
        public List<string> Position { get; set; }

        [JsonProperty("location")]
        public List<string> Location { get; set; }

        [JsonProperty("dateOfInitaitingProcessFrom")]
        public DateTime? DateOfInitaitingProcessFrom { get; set; }

        [JsonProperty("dateOfInitaitingProcessTo")]
        public DateTime? DateOfInitaitingProcessTo { get; set; }

        [JsonProperty("sector")]
        public List<string> SectorDeputyShip { get; set; }

        //[JsonProperty("approverNm")]
        //public List<string> ApproverName { get; set; } in figma only not found in data dictiinary

        [JsonProperty("slaStatus")]
        public string SLAStatus { get; set; }

        // search fileds 
        [JsonProperty("search")]
        public string Search { get; set; }
        [JsonProperty("role")]
        public string RoleCode { get; set; }
        [JsonIgnore]
        public string UserEmail { get; set; }
    }
}

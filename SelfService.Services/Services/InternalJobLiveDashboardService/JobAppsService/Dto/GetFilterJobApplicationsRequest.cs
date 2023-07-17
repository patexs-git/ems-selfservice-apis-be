using Newtonsoft.Json;
using SelfService.Entities.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace SelfService.Services.Services.InternalJobLiveDashboardService.JobAppsService.Dto
{
    public class GetFilterJobApplicationsRequest
    {
        public int Skip { get; set; }
        public int Take { get; set; }

        [JsonProperty("position")]
        public List<string> Position { get; set; }

        [JsonProperty("sector")]
        public List<string> Sector { get; set; }

        [JsonProperty("dateOfAppFrom")]
        public DateTime? DateOfApplicationFrom { get; set; }

        [JsonProperty("dateOfAppTo")]
        public DateTime? DateOfApplicationTo { get; set; }

        [JsonProperty("endingPostingDateFrom")]
        public DateTime? EndingPostingDateFrom { get; set; }

        [JsonProperty("endingPostingDateTo")]
        public DateTime? EndingPostingDateTo { get; set; }

        // search fileds 
        [JsonProperty("search")]
        public string Search { get; set; }
        [JsonProperty("role")]
        public string RoleCode { get; set; }
        [JsonIgnore]
        public string UserEmail { get; set; }
    }
}

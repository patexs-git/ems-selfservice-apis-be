using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Text;

namespace SelfService.Services.Services.InternalJobLiveDashboardService.AppsInRecruiterScreeningStageService.Dto
{
    public class GetFilterAppsInRecruiterScreeningStgRequest
    {
        public int Skip { get; set; }
        public int Take { get; set; }

        [JsonProperty("position")]
        public List<string> Position { get; set; }

        [JsonProperty("sector")]
        public List<string> SectorDeputyShip { get; set; }

        [JsonProperty("screeningStartDateFrom")]
        public DateTime? ScreeningStartDateFrom { get; set; }

        [JsonProperty("screeningStartDateTo")]
        public DateTime? ScreeningStartDateTo { get; set; }

        // search fileds 
        [JsonProperty("search")]
        public string Search { get; set; }
        [JsonProperty("role")]
        public string RoleCode { get; set; }
        [JsonIgnore]
        public string UserEmail { get; set; }
    }
}

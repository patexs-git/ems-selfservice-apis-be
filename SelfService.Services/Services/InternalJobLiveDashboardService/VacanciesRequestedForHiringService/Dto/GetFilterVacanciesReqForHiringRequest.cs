using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Text;

namespace SelfService.Services.Services.InternalJobLiveDashboardService.VacanciesRequestedForHiringService.Dto
{
    public class GetFilterVacanciesReqForHiringRequest
    {
        public int Skip { get; set; }
        public int Take { get; set; }

        [JsonProperty("position")]
        public List<string> Position { get; set; }
        [JsonProperty("sector")]
        public List<string> Sector { get; set; }
        [JsonProperty("location")]
        public List<int?> Location { get; set; }
        [JsonProperty("RequestFrom")]
        public DateTime? DateRequestFrom { get; set; }
        [JsonProperty("RequestTo")]
        public DateTime? DateRequestTo { get; set; }
        // search fileds 
        [JsonProperty("search")]
        public string Search { get; set; }
        [JsonProperty("role")]
        public string RoleCode { get; set; }
        [JsonIgnore]
        public string UserEmail { get; set; }
    }
}

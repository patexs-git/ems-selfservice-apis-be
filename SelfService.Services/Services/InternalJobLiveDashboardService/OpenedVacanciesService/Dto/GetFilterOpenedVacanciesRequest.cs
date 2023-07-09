using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Text;

namespace SelfService.Services.Services.InternalJobLiveDashboardService.OpenedVacanciesService.Dto
{
    public class GetFilterOpenedVacanciesRequest
    {
        public int Skip { get; set; }
        public int Take { get; set; }

        [JsonProperty("position")]
        public List<string> Position { get; set; }
        [JsonProperty("location")]
        public List<string> Location { get; set; }
        [JsonProperty("sector")]
        public List<string> Sector { get; set; }
        [JsonProperty("createdDateFrom")]
        public DateTime? CreatedDateFrom { get; set; }
        [JsonProperty("createdDateTo")]
        public DateTime? CreatedDateTo { get; set; }
        // search fileds 
        [JsonProperty("search")]
        public string Search { get; set; }
        [JsonProperty("role")]
        public  string RoleCode { get; set; }
        [JsonIgnore]
        public string UserEmail { get; set; }

    }
}

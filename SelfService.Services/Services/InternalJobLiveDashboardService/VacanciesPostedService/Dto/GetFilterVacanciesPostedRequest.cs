using Newtonsoft.Json;
using SelfService.Domain.Enum;
using System;
using System.Collections.Generic;
using System.Text;

namespace SelfService.Services.Services.InternalJobLiveDashboardService.VacanciesPostedService.Dto
{
    public class GetFilterVacanciesPostedRequest
    {
        public int Skip { get; set; }
        public int Take { get; set; }

        [JsonProperty("position")]
        public List<string> Position { get; set; }

        [JsonProperty("sector")]
        public List<string> Sector { get; set; }
        [JsonProperty("dateOfPostingFrom")]
        public DateTime? DateOfPostingFrom { get; set; }
        [JsonProperty("dateOfPostingTo")]
        public DateTime? DateOfPostingTo { get; set; }

        [JsonProperty("dateOfCloseFrom")]
        public DateTime? DateOfCloseFrom { get; set; }
        [JsonProperty("dateOfCloseTo")]
        public DateTime? DateOfCloseTo { get; set; }
        [JsonProperty("postingStatus")]
        public string PostingStatus { get; set; }
        // search fileds 
        [JsonProperty("search")]
        public string Search { get; set; }
        [JsonProperty("role")]
        public string RoleCode { get; set; }
        [JsonIgnore]
        public string UserEmail { get; set; }
    }
    //public enum VacancyPostingStatus
    //{
    //    FirstTime = 1,
    //    Repeated = 2
    //}
}

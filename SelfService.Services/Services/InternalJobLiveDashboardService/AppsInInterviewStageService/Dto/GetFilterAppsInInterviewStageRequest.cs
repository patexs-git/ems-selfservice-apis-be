using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Text;

namespace SelfService.Services.Services.InternalJobLiveDashboardService.AppsInInterviewStageService.Dto
{
    public class GetFilterAppsInInterviewStageRequest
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
        public List<string> Sector { get; set; }

        [JsonProperty("recruiterNm")]
        public List<string> RecruiterName { get; set; }

        [JsonProperty("slaStatus")]
        public string SLAStatus { get; set; }

        [JsonProperty("interviewStatus")]
        public string InterviewStatus { get; set; }

        // search fileds 
        [JsonProperty("search")]
        public string Search { get; set; }
        [JsonProperty("role")]
        public string RoleCode { get; set; }
        [JsonIgnore]
        public string UserEmail { get; set; }
    }
}

using Newtonsoft.Json;
using System;

namespace SelfService.Services.Services.JobApplication.Dto
{
   public class EmployeeApplicationJobVacanciesForRecruiterResponse
    {
        [JsonProperty("empNameEn")]
        public string EmployeeNameEn { get; set; }
        [JsonProperty("empNameAr")]
        public string EmployeeNameAr { get; set; }
        [JsonProperty("interJobScore")]
        public double InternalJobScoring { get; set; }
        [JsonProperty("spicialCaseScore")]
        public double SpecialCaseScoring { get; set; }
        [JsonProperty("tieBreakScore")]
        public double TieBreakScoring { get; set; }
        [JsonProperty("totalScore")]
        public double TotalScore { get; set; }
        [JsonProperty("isMatch")]
        public bool? IsMatch { get; set; }
        public Guid RequestId { get; set; }
        public string BpmTaskId { get; set; }
        public bool? IsOwner { get; set; }
    }
}

using Newtonsoft.Json;
using System;

namespace SelfService.Services.Services.JobApplication.Dto
{
   public class EmployeeApplicationJobVacanciesForRecruiterRequest
    {
        [JsonProperty("jobVacReqOrder")]
        public string JobVacancyRequestOrder { get; set; }
        [JsonProperty("locatId")]
        public string LocationId { get; set; }
        [JsonProperty("score")]
        public Score Score { get; set; }
        [JsonProperty("empEmail")]
        public string EmployeeEmail { get; set; }
        [JsonProperty("jobTitelId")]
        public string JobTitelId { get; set; }
        public int? Skip { get; set; }
        public int? Take { get; set; }
    }
    public class Score
    {
        public double? From{ get; set; }
        public double? To { get; set; }
        public string Name { get; set; }
    }

}

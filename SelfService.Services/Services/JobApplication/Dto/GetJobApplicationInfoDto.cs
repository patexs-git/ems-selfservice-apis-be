using Newtonsoft.Json;
using System;

namespace SelfService.Services.Services.JobApplication.Dto
{
    public class GetJobApplicationInfoDto
    {
        [JsonProperty("id")]
        public Guid Id { get; set; }
        [JsonProperty("reqOrder")]
        public string RequestOrder { get; set; }
        [JsonProperty("jobTitleEn")]
        public string JobTitleEn { get; set; }
        [JsonProperty("jobTitleAr")]
        public string JobTitleAr { get; set; }
        [JsonProperty("empNameEn")]
        public string EmployeeNameEn { get; set; }
        [JsonProperty("empNameAr")]
        public string EmployeeNameAr { get; set; }
        [JsonProperty("jobCode")]
        public string JobCode { get; set; }
        [JsonProperty("sectorEn")]
        public string SectorEn { get; set; }
        [JsonProperty("sectorAr")]
        public string SectorAr { get; set; }
        [JsonProperty("locationEn")]
        public string LocationEn { get; set; }
        [JsonProperty("locationAr")]
        public string LocationAr { get; set; }
        [JsonProperty("webexLink")]
        public string WebexLink { get; set; }
        [JsonProperty("interviewTime")]
        public DateTime? InterviewTime { get; set; }
        [JsonProperty("interviewDay")]
        public string InterviewDay { get; set; }
    }
}

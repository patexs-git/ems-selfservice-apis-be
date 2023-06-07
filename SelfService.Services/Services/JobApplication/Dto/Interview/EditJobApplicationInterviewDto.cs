using Newtonsoft.Json;
using System;

namespace SelfService.Services.Services.JobApplication.Dto.Interview
{
    public class EditJobApplicationInterviewDto
    {
        [JsonProperty("appId")]
        public Guid JobApplicationId { get; set; }
        [JsonProperty("date")]
        public DateTime Date { get; set; }
        [JsonProperty("fromTime")]
        public TimeSpan FromTime { get; set; }
        [JsonProperty("toTime")]
        public TimeSpan ToTime { get; set; }
        [JsonProperty("webexLink")]
        public string WebexLink { get; set; }
        [JsonProperty("notes")]
        public string Description { get; set; }
    }
}

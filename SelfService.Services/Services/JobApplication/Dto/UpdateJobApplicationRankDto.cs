using Newtonsoft.Json;
using System;

namespace SelfService.Services.Services.JobApplication.Dto
{
    public class UpdateJobApplicationRankDto
    {
        [JsonProperty("id")]
        public Guid Id { get; set; }
        [JsonProperty("newRank")]
        public int NewRank { get; set; }
        [JsonProperty("reasonForChangingRank")]
        public string ReasonForChangingRank { get; set; }
    }
}

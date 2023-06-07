using Newtonsoft.Json;
using System.Collections.Generic;

namespace SelfService.Services.Services.JobInternal.DTO
{
    public class GetInterviewPanelDto
    {
        public List<string> CommitteeUsernames { get; set; }
        [JsonProperty("hrUsername")]
        public string HRUsername { get; set; }
    }
}

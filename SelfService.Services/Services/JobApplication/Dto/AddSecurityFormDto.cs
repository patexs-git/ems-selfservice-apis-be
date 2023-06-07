using Newtonsoft.Json;

namespace SelfService.Services.Services.JobApplication.Dto
{
    public class AddSecurityFormDto
    {
        [JsonProperty("jobVacReqOrder")]
        public string JobVacancyRequestOrder { get; set; }
        [JsonProperty("securityForm")]
        public string SecurityForm { get; set; }
    }
}

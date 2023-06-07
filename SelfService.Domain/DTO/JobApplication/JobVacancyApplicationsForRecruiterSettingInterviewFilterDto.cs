using Newtonsoft.Json;

namespace SelfService.Domain.DTO.JobApplication
{
    public class JobVacancyApplicationsForRecruiterSettingInterviewFilterDto
    {
        [JsonProperty("jobVacReqOrder")]
        public string JobVacancyRequestOrder { get; set; }
        public int Skip { get; set; }
        public int Take { get; set; }
    }
}

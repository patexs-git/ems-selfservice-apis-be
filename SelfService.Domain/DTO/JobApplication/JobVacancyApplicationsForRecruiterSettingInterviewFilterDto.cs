using Newtonsoft.Json;
using SelfService.Domain.Enum;

namespace SelfService.Domain.DTO.JobApplication
{
    public class JobVacancyApplicationsForRecruiterSettingInterviewFilterDto
    {
        [JsonProperty("jobVacReqOrder")]
        public string JobVacancyRequestOrder { get; set; }
        [JsonProperty("totalScoresSortType")]
        public SortType TotalScoresSortType { get; set; } = SortType.DESC; public int Skip { get; set; }
        public int Take { get; set; }
    }
}

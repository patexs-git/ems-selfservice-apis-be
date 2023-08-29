using Newtonsoft.Json;


namespace SelfService.Domain.DTO.MobilityCandidatesFillingVacancyDto
{
    public class GetUnSelectedCandidatesReq
    {
        [JsonRequired]
        [JsonProperty("requestId")]
        public string RequestId { get; set; }

        [JsonProperty("selectedEmployeeRank")]
        public int? SelectedEmployeeRank { get; set; }
        
        [JsonProperty("selectedEmployeeId")]
        public string SelectedEmployeeId { get; set; }

    }
}

using Newtonsoft.Json;


namespace SelfService.Domain.DTO.MobilityCandidatesFillingVacancyDto
{
    public class GetCandidatesVacancyReq
    {
        [JsonRequired]
        [JsonProperty("requestId")]
        public string RequestId { get; set; }
        [JsonProperty("empCode")]
        public string EmployeeId { get; set; }
        [JsonProperty("jobCode")]
        public string JobCode { get; set; }
        [JsonProperty("locationCode")]
        public string LocationCode { get; set; }
        [JsonProperty("sectoreCode")]
        public string SectoreCode { get; set; }
        [JsonProperty("isSelected")]
        public bool? isSelected { get; set; }
        public int Skip { get; set; }
        public int Take { get; set; }
    }
}

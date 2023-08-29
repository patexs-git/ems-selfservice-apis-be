using Newtonsoft.Json;

namespace SelfService.Integration.Repositories.EMSRepository.Dtos.Body
{
    public class EmployeeFilter
    {
        [JsonProperty("sector")]
        public string SectorCode { get; set; }
        [JsonProperty("location")]
        public string LocationCode { get; set; }
        [JsonProperty("jobTitle")]
        public string JobTitleCode { get; set; }
        public string Name { get; set; }
    }
}

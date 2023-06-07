using Newtonsoft.Json;

namespace SelfService.Integration.Repositories.EMSRepository.Dtos.Responses
{
    public class SectionInfoResponse
    {
        [JsonProperty("section")]
        public SectionInfo SectionInfo { get; set; }
    }

    public class SectionInfo
    {
        [JsonProperty("departmentName")]
        public string DepartmentNameEn { get; set; }
        [JsonProperty("departmentName_AR")]
        public string DepartmentNameAr { get; set; }
        [JsonProperty("distanceLocationAllowance")]
        public string DistanceLocationAllowance { get; set; }
        [JsonProperty("distanceLocationAllowanceMax")]
        public string DistanceLocationAllowanceMax { get; set; }
        [JsonProperty("domesticAllowance")]
        public string DomesticAllowance { get; set; }
        [JsonProperty("domesticAllowanceMax")]
        public string DomesticAllowanceMax { get; set; }
        [JsonProperty("domesticAllowanceMin")]
        public string DomesticAllowanceMin { get; set; }
        [JsonProperty("fieldPortAllowance")]
        public string FieldPortAllowance { get; set; }
        [JsonProperty("fieldPortAllowanceMax")]
        public string FieldPortAllowanceMax { get; set; }
        [JsonProperty("housingAllowance")]
        public string HousingAllowance { get; set; }
        [JsonProperty("housingAllowanceMax")]
        public string HousingAllowanceMax { get; set; }
        [JsonProperty("housingAllowanceMin")]
        public string HousingAllowanceMin { get; set; }
        [JsonProperty("id")]
        public string Id { get; set; }
        [JsonProperty("k9")]
        public string K9 { get; set; }
        [JsonProperty("k9Max")]
        public string K9Max { get; set; }
        [JsonProperty("k9Min")]
        public string K9Min { get; set; }
        [JsonProperty("name")]
        public string NameEn { get; set; }
        [JsonProperty("name_AR")]
        public string NameAr { get; set; }
    }
}

using Newtonsoft.Json;

namespace SelfService.Integration.Repositories.EMSRepository.Dtos.Body
{
    public class UpdateCompensationBody
    {
        [JsonProperty("compensationDetails")]
        public UpdateCompensationDto UpdateCompensationDto { get; set; }
    }
    public class UpdateCompensationDto
    {
        [JsonProperty("basicSalary")]
        public string BasicSalary { get; set; }
        [JsonProperty("distantLocationAllowance")]
        public string DistantLocationAllowance { get; set; }
        [JsonProperty("domesticAllowance")]
        public string DomesticAllowance { get; set; }
        [JsonProperty("effectiveDate")]
        public string EffectiveDate { get; set; }
        [JsonProperty("employeeID")]
        public string EmployeeId { get; set; }
        [JsonProperty("fieldPortAllowance")]
        public string FieldPortAllowance { get; set; }
        [JsonProperty("grade")]
        public string Grade { get; set; }
        [JsonProperty("housingAllowance")]
        public string HousingAllowance { get; set; }
        [JsonProperty("k-9")]
        public string k_9 { get; set; }
        [JsonProperty("requestId")]
        public string RequestId { get; set; }
        [JsonProperty("totalSalary")]
        public string TotalSalary { get; set; }
        [JsonProperty("transportationAllowance")]
        public string TransportationAllowance { get; set; }
    }
}

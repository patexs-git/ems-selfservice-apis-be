using Newtonsoft.Json;

namespace SelfService.Integration.Repositories.EMSRepository.Dtos.Responses
{
    public class CompensationInfoResponse
    {
        [JsonProperty("compensationInfo")]
        public CompensationInfo CompensationInfo { get; set; }
    }
    public class CompensationInfo
    {
        [JsonProperty("basicSalary")]
        public string BasicSalary { get; set; } = "0";
        [JsonProperty("transportationAllowance")]
        public string TransportationAllowance { get; set; } = "0";
        [JsonProperty("housingAllowance")]
        public string HousingAllowance { get; set; } = "0";
        [JsonProperty("k-9")]
        public string K_9 { get; set; } = "0";
        [JsonProperty("fieldPortAllowance")]
        public string FieldPortAllowance { get; set; } = "0";
        [JsonProperty("distantLocationAllowance")]
        public string DistantLocationAllowance { get; set; } = "0";
        [JsonProperty("totalSalary")]
        public string TotalSalary { get; set; } = "0";
        [JsonProperty("grade")]
        public string Grade { get; set; } = "";


        [JsonProperty("domesticAllowance")]
        public string DomesticAllowance { get; set; } = "0";
        [JsonProperty("employeeID")]
        public string EmployeeId { get; set; }
        [JsonProperty("requestId")]
        public string RequestId { get; set; }
    }
}

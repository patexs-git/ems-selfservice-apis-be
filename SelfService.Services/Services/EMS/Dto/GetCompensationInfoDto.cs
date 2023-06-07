using Newtonsoft.Json;

namespace SelfService.Services.Services.EMS.Dto
{
    public class GetCompensationInfoDto
    {
        public string BasicSalary { get; set; } = "0";
        public string TransportationAllowance { get; set; } = "0";
        public string HousingAllowance { get; set; } = "0";
        [JsonProperty("k-9")]
        public string K_9 { get; set; } = "0";
        public string FieldPortAllowance { get; set; } = "0";
        public string DistantLocationAllowance { get; set; } = "0";
        public string TotalSalary { get; set; } = "0";
        public string Grade { get; set; } = "";
        public string DomesticAllowance { get; set; } = "0";
        public string EmployeeId { get; set; }
        public string RequestId { get; set; }
    }
}

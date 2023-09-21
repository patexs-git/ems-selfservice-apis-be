using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Text;

namespace SelfService.Services.Services.EMSRotationSpecialDashboardService.DTO
{
    public class EmployeesDemandSupplyResponse
    {
        [JsonProperty("portId")]
        public string PortId { get; set; }
        [JsonProperty("portNameAr")]
        public string portNameAr { get; set; }
        [JsonProperty("portNameEn")]
        public string portNameEn { get; set; }
        [JsonProperty("demand")]
        public string demand { get; set; }
        [JsonProperty("supply")]
        public string supply { get; set; }
    }
}

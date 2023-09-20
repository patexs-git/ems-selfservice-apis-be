using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Text;

namespace SelfService.Services.Services.EMSRotationSpecialDashboardService.DTO
{
    public class Top5PortPerferenceResponse
    {
        [JsonProperty("portId")]
        public string PortId { get; set; }
        [JsonProperty("portNameAr")]
        public string PortNameAr { get; set; }
        [JsonProperty("portNameEn")]
        public string PortNameEn { get; set; }
        [JsonProperty("satisfied")]
        public string Satisfied { get; set; }
        [JsonProperty("notSatisfied")]
        public string NotSatisfied { get; set; }
        [JsonProperty("portTotalNumOfEmployees")]
        public string PortTotalNumOfEmployees { get; set; }
    }
}

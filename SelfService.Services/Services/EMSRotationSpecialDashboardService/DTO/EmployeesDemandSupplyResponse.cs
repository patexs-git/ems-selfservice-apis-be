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
        [JsonProperty("portVariation")]
        public string PortVariation { get; set; }
    }
}

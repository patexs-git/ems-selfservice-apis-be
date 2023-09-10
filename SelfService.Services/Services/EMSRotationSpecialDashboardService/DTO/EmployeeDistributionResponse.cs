using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Text;

namespace SelfService.Services.Services.EMSRotationSpecialDashboardService.DTO
{
    public class EmployeeDistributionResponse
    {
        [JsonProperty("portId")]
        public string PortId { get; set; }
        [JsonProperty("noOfEmployees")]
        public string NoOfEmployees { get; set; }
    }
}

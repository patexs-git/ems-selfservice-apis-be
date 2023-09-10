using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Text;

namespace SelfService.Services.Services.EMSRotationSpecialDashboardService.DTO
{
    public class NotSatisfactionScorePerPortResponse
    {
        [JsonProperty("portId")]
        public string PortId { get; set; }
        [JsonProperty("noNotSatisfactionScore")]
        public string NoNotSatisfactionScore { get; set; }
        [JsonProperty("noSatisfactionScore")]
        public int NoSatisfactionScore { get; set; }
        [JsonProperty("totalNoOfEmployeePerPort")]
        public string TotalNoOfEmployeePerPort { get; set; }
    }
}

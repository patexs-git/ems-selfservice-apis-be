using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Text;

namespace SelfService.Services.Services.EMSRotationSpecialDashboardService.DTO
{
    public class SatisfactionScoreResponse
    {
        [JsonProperty("noSatisfactionEmployee")]
        public decimal NoSatisfactionEmployee { get; set; }
        [JsonProperty("noNotSatisfactionEmployee")]
        public decimal NoNotSatisfactionEmployee { get; set; }
        [JsonProperty("totalNoOfEmployees")]
        public decimal TotalNoOfEmployees { get; set; }
    }
}

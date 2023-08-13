using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Text;

namespace SelfService.Services.Services.EMSFlowsDashboardService.DTO
{
    public class FlowsBasedLocationResponse
    {
        [JsonProperty("LocEn")]
        public string LocationEn { get; set; }
        [JsonProperty("LocAr")]
        public string LocationAr { get; set; }
        [JsonProperty("countReqs")]
        public int? CountOfReuqests { get; set; }
    }
}

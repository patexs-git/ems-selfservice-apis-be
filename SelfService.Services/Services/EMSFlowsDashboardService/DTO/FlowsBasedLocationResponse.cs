using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Text;

namespace SelfService.Services.Services.EMSFlowsDashboardService.DTO
{
    public class FlowsBasedLocationResponse
    {
        [JsonProperty("LocNameEn")]
        public string LocationEn { get; set; }
        [JsonProperty("LocNameAr")]
        public string LocationAr { get; set; }
        [JsonProperty("countReqs")]
        public int? CountOfReuqests { get; set; }
    }
}

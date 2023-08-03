using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Text;

namespace SelfService.Services.Services.EMSFlowsDashboardService.DTO
{
    public class FlowsBasedSectorResponse
    {
        [JsonProperty("sectorAr")]
        public string SectorAR { get; set; }
        [JsonProperty("sectorEn")]
        public string SectorEN { get; set; }
        [JsonProperty("countReqs")]
        public int? CountOfReuqests { get; set; }
    }
}

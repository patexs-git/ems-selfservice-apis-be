using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Text;

namespace SelfService.Services.Services.EMSFlowsDashboardService.DTO
{
    public class FlowsBasedYearResponse
    {
        [JsonProperty("year")]
        public int? Year { get; set; }
        [JsonProperty("countsOfRqs")]
        public int? CountOfRqs { get; set; }
    }
}

using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Text;

namespace SelfService.Services.Services.EMSFlowsDashboardService.DTO
{
    public class FlowsBasedYearRequest
    {
        [JsonProperty("processType")]
        public Guid ProcessType { get; set; }
        [JsonProperty("fromY")]
        public int FromYear { get; set; }
        [JsonProperty("toY")]
        public int ToYear { get; set; }
    }
}

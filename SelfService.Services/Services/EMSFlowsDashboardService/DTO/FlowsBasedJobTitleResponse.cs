using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Text;

namespace SelfService.Services.Services.EMSFlowsDashboardService.DTO
{
    public class FlowsBasedJobTitleResponse
    {
        [JsonProperty("jobName")]
        public string JobTitle { get; set; }
        [JsonProperty("countReqs")]
        public int? CountOfReuqests { get; set; }
    }
}

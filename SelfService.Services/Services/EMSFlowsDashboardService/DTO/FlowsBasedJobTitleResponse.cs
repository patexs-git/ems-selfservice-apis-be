using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Text;

namespace SelfService.Services.Services.EMSFlowsDashboardService.DTO
{
    public class FlowsBasedJobTitleResponse
    {

        [JsonProperty("jobNameEn")]
        public string JobTitleEn { get; set; }
        [JsonProperty("jobNameAr")]
        public string JobTitleAr { get; set; }
        [JsonProperty("countReqs")]
        public int? CountOfReuqests { get; set; }
    }
}

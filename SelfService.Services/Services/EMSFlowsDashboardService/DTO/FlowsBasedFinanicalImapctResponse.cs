using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Text;

namespace SelfService.Services.Services.EMSFlowsDashboardService.DTO
{
    public class FlowsBasedFinanicalImapctResponse
    {
        [JsonProperty("finPortEn")]
        public string FurturePortEn { get; set; }
        [JsonProperty("finPortAr")]
        public string FurturePortAr { get; set; }
        [JsonProperty("countReqsWithFinanicalImapct")]
        public int? CountOfReuqestsWithFinanicalImapct { get; set; }
        [JsonProperty("countReqsWithoutFinanicalImapct")]
        public int? CountOfReuqestsWithoutFinanicalImapct { get; set; }
    }
}

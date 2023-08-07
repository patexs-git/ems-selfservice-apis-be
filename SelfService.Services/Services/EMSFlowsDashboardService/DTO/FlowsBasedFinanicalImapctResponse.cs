using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Text;

namespace SelfService.Services.Services.EMSFlowsDashboardService.DTO
{
    public class FlowsBasedFinanicalImapctResponse
    {
        [JsonProperty("FururePortEn")]
        public string FururePortEn { get; set; }
        [JsonProperty("FururePortAr")]
        public string FururePortAr { get; set; }
        [JsonProperty("countReqsWithFinanicalImapct")]
        public int? CountOfReuqestsWithFinanicalImapct { get; set; }
        [JsonProperty("countReqsWithoutFinanicalImapct")]
        public int? CountOfReuqestsWithoutFinanicalImapct { get; set; }
    }
}

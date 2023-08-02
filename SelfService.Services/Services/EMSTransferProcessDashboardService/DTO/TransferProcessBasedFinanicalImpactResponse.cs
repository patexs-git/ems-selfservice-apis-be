using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Text;

namespace SelfService.Services.Services.EMSTransferProcessDashboardService.DTO
{
    public class TransferProcessBasedFinanicalImpactResponse
    {
        [JsonProperty("PortAr")]
        public string DestinationPortAR { get; set; }
        [JsonProperty("PortEn")]
        public string DestinationPortEN { get; set; }
        [JsonProperty("countReqsTrueFinanical")]
        public int? CountOfReuqestsTrue { get; set; } 
        [JsonProperty("countReqsFalseFinanical")]
        public int? CountOfReuqestsFalse { get; set; }
    }
}

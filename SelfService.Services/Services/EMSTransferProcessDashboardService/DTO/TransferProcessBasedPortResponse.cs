using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Text;

namespace SelfService.Services.Services.EMSTransferProcessDashboardService.DTO
{
    public class TransferProcessBasedPortResponse
    {
        [JsonProperty("PortId")]
        public string PortId { get; set; }
        [JsonProperty("PortAr")]
        public string PortAR { get; set; }
        [JsonProperty("PortEn")]
        public string PortEN { get; set; }
        [JsonProperty("sourceCountReqs")]
        public int? SourceCountOfReuqests { get; set; }
        [JsonProperty("destinationCountReqs")]
        public int? DestinationCountOfReuqests { get; set; }
    }
}

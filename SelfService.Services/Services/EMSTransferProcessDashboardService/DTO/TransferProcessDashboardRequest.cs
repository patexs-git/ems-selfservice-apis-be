using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Text;

namespace SelfService.Services.Services.EMSTransferProcessDashboardService.DTO
{
    public class TransferProcessDashboardRequest
    {
        [JsonProperty("fromD")]
        public DateTime? FromDate { get; set; }
        [JsonProperty("toD")]
        public DateTime? ToDate { get; set; }
    }
}

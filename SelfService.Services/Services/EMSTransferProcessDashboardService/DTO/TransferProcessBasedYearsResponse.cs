using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Text;
using System.Text.Json.Serialization;

namespace SelfService.Services.Services.EMSTransferProcessDashboardService.DTO
{
    public class TransferProcessBasedYearsResponse
    {
        [JsonProperty("year")]
        public int? Year { get; set; }
        [JsonProperty("countsOfRqs")]
        public int? CountOfRqs { get; set; }
    }
}

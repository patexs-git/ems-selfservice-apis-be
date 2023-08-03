using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Text;

namespace SelfService.Services.Services.EMSFlowsDashboardService.DTO
{
    public class FlowsDashboardRequest
    {

        [JsonProperty("processType")]
        public Guid ProcessType { get; set; }
        [JsonProperty("fromD")]
        public DateTime? FromDate { get; set; }
        [JsonProperty("toD")]
        public DateTime? ToDate { get; set; }
    }
}

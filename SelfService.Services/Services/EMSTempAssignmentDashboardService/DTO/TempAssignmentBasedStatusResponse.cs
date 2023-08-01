using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Text;

namespace SelfService.Services.Services.EMSTempAssignmentDashboardService.DTO
{
    public class TempAssignmentBasedStatusResponse
    {
        [JsonProperty("stsKey")]
        public int? StatusId { get; set; }
        [JsonProperty("stsAr")]
        public string StatusAR { get; set; }
        [JsonProperty("stsEn")]
        public string StatusEN { get; set; }
        [JsonProperty("countReqs")]
        public int? CountOfReuqests { get; set; }
    }
}

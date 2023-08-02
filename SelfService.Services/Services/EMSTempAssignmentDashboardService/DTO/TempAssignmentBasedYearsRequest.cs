using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Text;

namespace SelfService.Services.Services.EMSTempAssignmentDashboardService.DTO
{
    public class TempAssignmentBasedYearsRequest
    {
        [JsonProperty("fromYear")]
        public int? fromYear { get; set; }
        [JsonProperty("toYear")]
        public int? toYear { get; set; }
    }
}

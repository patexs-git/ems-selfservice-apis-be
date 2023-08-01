using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Text;

namespace SelfService.Services.Services.EMSTempAssignmentDashboardService.DTO
{
    public class TempAssignmentBasedYearsResponse
    {
        [JsonProperty("year")]
        public int? Year { get; set; }
        [JsonProperty("countsOfRqs")]
        public int? CountOfRqs { get; set; }
    }
}

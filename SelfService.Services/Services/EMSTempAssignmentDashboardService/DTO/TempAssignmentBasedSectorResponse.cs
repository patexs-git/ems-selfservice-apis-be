using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Text;

namespace SelfService.Services.Services.EMSTempAssignmentDashboardService.DTO
{
    public class TempAssignmentBasedSectorResponse
    {
        [JsonProperty("sectorAr")]
        public string SectorAR { get; set; }
        [JsonProperty("sectorEn")]
        public string SectorEN { get; set; }
        [JsonProperty("countReqs")]
        public int? CountOfReuqests { get; set; }
    }
}

using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Text;

namespace SelfService.Services.Services.EMSRotationPlanPreparationService.Dto
{
    public class GetGridPlanPreparationResponse
    {
        [JsonProperty("id")]
        public Guid Id { get; set; }
        [JsonProperty("rotationType")]
        public string RotationType { get; set; }
        [JsonProperty("sectorNameEn")]
        public string SectorNameEn { get; set; }
        [JsonProperty("sectorNameAr")]
        public string SectorNameAr { get; set; }
        [JsonProperty("planFileName")]
        public string PlanFileName { get; set; }
        public string FileId { get; set; }
        public DateTime? CreatedDate { get; set; }
    }
}

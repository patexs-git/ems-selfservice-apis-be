using Newtonsoft.Json;
using SelfService.Services.Services.EMS.Dto;
using System;
using System.Collections.Generic;
using System.Text;

namespace SelfService.Services.Services.InternalJobOverviewDashboardService.NumberOfPositionsFilledUsingJobPostingService.Dto
{
    public class GetFilterPositionsFilledUsingJobPostingRequest
    {
        [JsonProperty("positnLst")]
        public List<PositionDto> PositionList { get; set; }

        [JsonProperty("sctrLst")]
        public List<SectorDto> SectorList { get; set; }

        [JsonProperty("efctivDateToDate ")]
        public DateTime? EffectiveDateTo { get; set; }

        [JsonProperty("efctivDateFromDate")]
        public DateTime? EffectiveDateFrom { get; set; }

        [JsonProperty("strtDtePstToDate")]
        public DateTime? StartDatePostingTo { get; set; }

        [JsonProperty("strtDtePstFromDate")]
        public DateTime? StartDatePostingFrom { get; set; }

        [JsonProperty("status")]
        public string Status { get; set; }

        // search fileds 
        [JsonProperty("search")]
        public string Search { get; set; }
        public int Skip { get; set; }
        public int Take { get; set; }

    }
}

using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Text;

namespace SelfService.Services.Services.InternalJobOverviewDashboardService.NumberOfPositionsFilledUsingJobPostingService.Dto
{
    public class ExcelPositionsFilledUsingJobPostingRequest
    {
        [JsonProperty("positnLst")]
        public List<string> PositionList { get; set; }

        [JsonProperty("locationLst")]
        public List<string> LocationList { get; set; }

        [JsonProperty("efctivDateToDate ")]
        public DateTime? EffectiveDateTo { get; set; }

        [JsonProperty("efctivDateFromDate")]
        public DateTime? EffectiveDateFrom { get; set; }
    }
}

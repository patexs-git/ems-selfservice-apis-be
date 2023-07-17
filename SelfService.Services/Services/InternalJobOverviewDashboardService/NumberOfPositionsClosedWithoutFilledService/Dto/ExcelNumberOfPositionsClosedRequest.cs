using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Text;

namespace SelfService.Services.Services.InternalJobOverviewDashboardService.NumberOfPositionsClosedWithoutFilledService.Dto
{
    public class ExcelNumberOfPositionsClosedRequest
    {
        [JsonProperty("positnLst")]
        public List<string> PositionList { get; set; }

        [JsonProperty("locationLst")]
        public List<string> LocationList { get; set; }

        [JsonProperty("closDateToDate")]
        public DateTime? ClosingDateTo { get; set; }

        [JsonProperty("closDateFromDate")]
        public DateTime? ClosingDateFrom { get; set; }
    }
}

using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Text;

namespace SelfService.Services.Services.InternalJobOverviewDashboardService.NumberOfPositionsClosedWithoutFilledService.Dto
{
    public class ExcelNumberOfPositionsClosedRequest
    {
        [JsonProperty("positnLst")]
        public List<int> PositionList { get; set; }

        [JsonProperty("locationLst")]
        public List<int> LocationList { get; set; }

        [JsonProperty("closDateToDate")]
        public DateTime? ClosingDateTo { get; set; }

        [JsonProperty("closDateFromDate")]
        public DateTime? ClosingDateFrom { get; set; }
    }
}

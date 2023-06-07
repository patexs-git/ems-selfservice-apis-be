using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Text;

namespace SelfService.Services.Services.InternalJobOverviewDashboardService.TotalNumberOfAppPerFutureLocationService.Dto
{
    public class ExcelNumOfAppPerFutureLocationRequest
    {
        [JsonProperty("positnLst")]
        public List<string> PositionList { get; set; }

        [JsonProperty("locationLst")]
        public List<string> LocationList { get; set; }

        [JsonProperty("appDateToDate")]
        public DateTime? ApplicationDateTo { get; set; }

        [JsonProperty("appDateFromDate")]
        public DateTime? ApplicationDateFrom { get; set; }
    }
}

using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Text;

namespace SelfService.Services.Services.InternalJobOverviewDashboardService.TotalNumOfAppRejectedByCurrentManagerService.Dto
{
    public class ExcelTotalNumOfRejectedAppByCurrentManagerRequest
    {
        [JsonProperty("positnLst")]
        public List<int> PositionList { get; set; }

        [JsonProperty("locationLst")]
        public List<int> LocationList { get; set; }

        [JsonProperty("appDateToDate")]
        public DateTime? ApplicationDateTo { get; set; }

        [JsonProperty("appDateFromDate")]
        public DateTime? ApplicationDateFrom { get; set; }
    }
}

using Newtonsoft.Json;
using SelfService.Services.Services.EMS.Dto;
using System;
using System.Collections.Generic;
using System.Text;

namespace SelfService.Services.Services.InternalJobOverviewDashboardService.NumberOfApplicationsService.Dto
{
    public class ExcelNumberOfApplicationsRequest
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

using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Text;

namespace SelfService.Domain.DTO.OverviewDashboardDto
{
    public class CustomExcelAverageTimeOfClosingPositionsRequest
    {
        [JsonProperty("positnLst")]
        public List<string> PositionList { get; set; }

        [JsonProperty("locationLst")]
        public List<string> LocationList { get; set; }

        [JsonProperty("closDateToDate")]
        public DateTime? ClosingDateTo { get; set; }

        [JsonProperty("closDateFromDate")]
        public DateTime? ClosingDateFrom { get; set; }

        [JsonProperty("numColom")]
        public List<int> NumColom { get; set; }

        [JsonIgnore]
        public List<string> dataCustomeLst { get; set; }
    }
}

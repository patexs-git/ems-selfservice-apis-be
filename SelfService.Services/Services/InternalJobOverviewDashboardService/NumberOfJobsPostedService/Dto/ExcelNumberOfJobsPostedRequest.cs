using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Text;

namespace SelfService.Services.Services.InternalJobOverviewDashboardService.NumberOfJobsPostedService.Dto
{
    public class ExcelNumberOfJobsPostedRequest
    {
        [JsonProperty("positnLst")]
        public List<string> PositionList { get; set; }

        [JsonProperty("locationLst")]
        public List<string> LocationList { get; set; }


        [JsonProperty("strtDtePstToDate")]
        public DateTime? StartDatePostingTo { get; set; }

        [JsonProperty("strtDtePstFromDate")]
        public DateTime? StartDatePostingFrom { get; set; }


        [JsonProperty("endDtPstingToDate")]
        public DateTime? EndDatePostingTo { get; set; }

        [JsonProperty("endDtPstFromDate")]
        public DateTime? EndDatePostingFrom { get; set; }
    }
}

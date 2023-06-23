using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Text;

namespace SelfService.Services.Services.InternalJobOverviewDashboardService.InternalJobOverviewDashboardDto
{
    public class InternalJobOverviewDashboardRequest
    {

        [JsonProperty("strtDtePstToDate")]
        public DateTime? StartDatePostingTo { get; set; }

        [JsonProperty("strtDtePstFromDate")]
        public DateTime? StartDatePostingFrom { get; set; }

        [JsonProperty("status")]
        public string Status { get; set; }
    }
}

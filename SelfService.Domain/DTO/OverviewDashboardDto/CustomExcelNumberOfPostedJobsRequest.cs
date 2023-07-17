using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Text;

namespace SelfService.Domain.DTO.OverviewDashboardDto
{
    public class CustomExcelNumberOfPostedJobsRequest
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

        [JsonProperty("numColom")]
        public List<int> NumColom { get; set; }

        [JsonIgnore]
        public List<string> dataCustomeLst { get; set; }
    }
}

using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Text;

namespace SelfService.Domain.DTO.OverviewDashboardDto
{
    public class CustomExcelNumberOfPositionsFilledUsingJobPostingRequest
    {
        [JsonProperty("positnLst")]
        public List<int> PositionList { get; set; }

        [JsonProperty("locationLst")]
        public List<int> LocationList { get; set; }

        [JsonProperty("efctivDateToDate ")]
        public DateTime? EffectiveDateTo { get; set; }

        [JsonProperty("efctivDateFromDate")]
        public DateTime? EffectiveDateFrom { get; set; }

        [JsonProperty("numColom")]
        public List<int> NumColom { get; set; }

        [JsonIgnore]
        public List<string> dataCustomeLst { get; set; }
    }
}

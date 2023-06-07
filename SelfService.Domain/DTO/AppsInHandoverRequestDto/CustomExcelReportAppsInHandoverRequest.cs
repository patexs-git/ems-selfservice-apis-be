using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Text;

namespace SelfService.Domain.DTO.AppsInHandoverRequestDto
{
    public class CustomExcelReportAppsInHandoverRequest
    {
        [JsonProperty("position")]
        public string Position { get; set; }

        [JsonProperty("location")]
        public string Location { get; set; }

        [JsonProperty("sector")]
        public string SectorDeputyShip { get; set; }

        [JsonProperty("dateOfHandoverFrom")]
        public DateTime? DateOfHandoverFrom { get; set; }

        [JsonProperty("dateOfHandoverTo")]
        public DateTime? DateOfHandoverTo { get; set; }
        [JsonProperty("numColom")]
        public List<int> NumColom { get; set; }
        [JsonIgnore]
        public List<string> dataCustomeLst { get; set; }
    }
}

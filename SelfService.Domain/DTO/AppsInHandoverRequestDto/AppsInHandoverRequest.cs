using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Text;

namespace SelfService.Domain.DTO.AppsInHandoverRequestDto
{
  public class AppsInHandoverRequest
    {
        [JsonProperty("position")]
        public List<int?> Position { get; set; }
        [JsonProperty("sector")]
        public List<int?> SectorDeputyShip { get; set; }
        [JsonProperty("location")]
        public List<int?> Location { get; set; }
        [JsonProperty("approverNm")]
        public List<string> ApproverName { get; set; }
        [JsonProperty("dateOfHandoverFrom")]
        public DateTime? DateOfHandoverFrom { get; set; }

        [JsonProperty("dateOfHandoverTo")]
        public DateTime? DateOfHandoverTo { get; set; }
        [JsonProperty("search")]
        public string Search { get; set; }
        [JsonProperty("skip")]
        public int Skip { get; set; }
        [JsonProperty("take")]
        public int Take { get; set; }
    }
}

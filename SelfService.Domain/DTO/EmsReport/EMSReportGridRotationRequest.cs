using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Text;

namespace SelfService.Domain.DTO.EmsReport
{
    public class EMSReportGridRotationRequest
    {
        [JsonProperty("dateFrom")]
        public DateTime? DateFrom { get; set; }
        [JsonProperty("dateTo")]
        public DateTime? DateTo { get; set; }
        [JsonProperty("rotationPeriod")]
        public string RotaionPeriod { get; set; }
        [JsonProperty("sector")]
        public List<string> Sectors { get; set; }
        [JsonProperty("reqStatus")]
        public List<int?> Status { get; set; }
        public int Take { get; set; }
        public int Skip { get; set; }
    }
}

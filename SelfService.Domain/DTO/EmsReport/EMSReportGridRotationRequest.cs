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
        public int RotaionPeriod { get; set; }
        [JsonProperty("sector")]
        public string Sector { get; set; }
        [JsonProperty("status")]
        public List<int?> Status { get; set; }
    }
}

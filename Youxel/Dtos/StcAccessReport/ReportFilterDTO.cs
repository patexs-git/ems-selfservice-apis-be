using Newtonsoft.Json;
using System;

namespace Youxel.Dtos.StcAccessReport
{
    public class ReportFilterDTO
    {
        [JsonProperty("from")]
        public DateTime From { get; set; } 

        [JsonProperty("to")]
        public DateTime To { get; set; }
    }
}

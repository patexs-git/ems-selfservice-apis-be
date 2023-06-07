using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Text;

namespace SelfService.Domain.Lookup.EMS
{
    public class Certificate
    {
        [JsonProperty("institution")]
        public string Institution { get; set; }
        [JsonProperty("description")]
        public string Description { get; set; }
        [JsonProperty("title")]
        public string Title { get; set; }
        [JsonProperty("effectiveDate")]
        public DateTime EffectiveDate { get; set; }
        [JsonProperty("expirationDate")]
        public DateTime ExpirationDate { get; set; }


    }
}

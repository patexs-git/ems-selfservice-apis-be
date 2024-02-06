using System.Collections.Generic;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

namespace ListOfValues.Integration.DynamicMenuRepository.Dtos
{
    public class DynamicMenuResponseDto
    {
        [JsonProperty("header")]
        public Header Header { get; set; }
        [JsonProperty("data")]
        public Data Data { get; set; }
    }


    public class Header
    {
        [JsonProperty("requestID")]
        public string RequestId { get; set; }
        [JsonProperty("status")]
        public Status Status { get; set; }
        
    }

    public class Status
    {
        [JsonProperty("code")]
        public string Code { get; set; }
        [JsonProperty("description")]
        public string Description { get; set; }
    }

    public class Data
    {
        [JsonProperty("entries")]
        public List<Entry> Entries { get; set; } = new List<Entry>();
    }

    public class Entry
    {
        //[JsonProperty(PropertyName = "Service Categorization Tier 2")]
        //public string Text_AR { get; set; }

        //[JsonProperty(PropertyName = "Tier 2_En")]
        //public string Text_EN { get; set; }

        //[JsonProperty(PropertyName = "Service Categorization ID")]
        //public string Id { get; set; }

        [JsonProperty("values")]
        public JObject Values { get; set; }
        //public List<Value> Values { get; set; } = new List<Value>();
    }
}

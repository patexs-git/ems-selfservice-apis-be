using Newtonsoft.Json;
using System.Collections.Generic;

namespace Youxel.Dtos.ChannelsGotTalentVoting
{
    public class ChannelsGottalentRequestSubmittedRowMappingDTO
    {
        [JsonProperty("name")]
        public string Name { get; set; }

        [JsonProperty("value")]
        public List<object> Value { get; set; }

        [JsonProperty("type")]
        public string Type { get; set; }

        [JsonProperty("label")]
        public string Label { get; set; }
    }
}

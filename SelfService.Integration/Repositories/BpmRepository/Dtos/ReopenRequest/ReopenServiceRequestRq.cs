using Newtonsoft.Json;
using SelfService.Integration.Dto;

namespace SelfService.Integration.Repositories.BpmRepository.Dtos.ReopenRequest
{
    public class ReopenServiceRequestRqRq
    {
        [JsonProperty("header")]
        public BpmCommonHeader Header { get; set; }

        [JsonProperty("body")]
        public ReopenRequestBody Body { get; set; }
    }
}

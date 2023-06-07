using Newtonsoft.Json;

namespace SelfService.Integration.Repositories.BpmRepository.Dtos.ReopenRequest
{
    public class ReopenRequestBody
    {
        [JsonProperty("itRequestId")]
        public string ItRequestId { get; set; }

        [JsonProperty("bpmProcessId")]
        public string BpmProcessId { get; set; }
        [JsonProperty("newRemedy")]
        public bool NewRemedy { get; set; }

        [JsonProperty("comment")]
        public string Comment { get; set; }

    }
}

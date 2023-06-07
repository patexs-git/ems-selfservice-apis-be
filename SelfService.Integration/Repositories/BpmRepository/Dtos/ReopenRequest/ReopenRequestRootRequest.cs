using Newtonsoft.Json;

namespace SelfService.Integration.Repositories.BpmRepository.Dtos.ReopenRequest
{
    public class ReopenRequestRootRequest
    {
        [JsonProperty("reopenServiceRequestRq")]
        public ReopenServiceRequestRqRq ReopenServiceRequestRqRq { get; set; }
    }
}

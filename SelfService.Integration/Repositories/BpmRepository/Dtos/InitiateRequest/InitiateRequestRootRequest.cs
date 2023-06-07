using Newtonsoft.Json;

namespace SelfService.Integration.Repositories.BpmRepository.Dtos.InitiateRequest
{
    public class InitiateRequestRootRequest
    {
        [JsonProperty("provisionServiceRq")]
        public ProvisionServiceRq ProvisionServiceRq { get; set; }
    }
}

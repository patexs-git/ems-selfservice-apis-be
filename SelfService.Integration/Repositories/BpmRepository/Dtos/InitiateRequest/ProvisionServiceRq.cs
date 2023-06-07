using Newtonsoft.Json;
using SelfService.Integration.Dto;

namespace SelfService.Integration.Repositories.BpmRepository.Dtos.InitiateRequest
{
    public class ProvisionServiceRq
    {
        [JsonProperty("header")]
        public BpmCommonHeader Header { get; set; }


        [JsonProperty("body")]
        public ProvisionServiceBody Body { get; set; }
    }
}

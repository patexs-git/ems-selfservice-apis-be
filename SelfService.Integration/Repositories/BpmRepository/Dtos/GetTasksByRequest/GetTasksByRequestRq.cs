using Newtonsoft.Json;
using SelfService.Integration.Dto;

namespace SelfService.Integration.Repositories.BpmRepository.Dtos.GetTasksByRequest
{
    public class GetTasksByRequestRq
    {
        [JsonProperty("header")]
        public BpmCommonHeader Header { get; set; }

        [JsonProperty("body")]
        public GetTasksByRequestBody Body { get; set; }
    }
}
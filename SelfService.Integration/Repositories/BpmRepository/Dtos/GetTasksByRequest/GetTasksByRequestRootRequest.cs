using Newtonsoft.Json;

namespace SelfService.Integration.Repositories.BpmRepository.Dtos.GetTasksByRequest
{
    public class GetTasksByRequestRootRequest
    {
        [JsonProperty("getMyInboxRq")]
        public GetTasksByRequestRq GetMyInboxRq { get; set; }
    }
}

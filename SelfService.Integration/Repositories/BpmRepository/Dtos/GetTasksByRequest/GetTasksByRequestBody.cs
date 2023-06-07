using Newtonsoft.Json;

namespace SelfService.Integration.Repositories.BpmRepository.Dtos.GetTasksByRequest
{
    public class GetTasksByRequestBody
    {
        [JsonProperty("userName")]
        public string UserName { get; set; }
    }
}

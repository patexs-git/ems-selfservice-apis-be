using Newtonsoft.Json;
using SelfService.Integration.Dto;


namespace SelfService.Integration.Repositories.BpmRepository.Dtos.CompleteTask
{
    public class CompleteTaskRq
    {
        [JsonProperty("header")]
        public BpmCommonHeader Header { get; set; }

        [JsonProperty("body")]
        public CompleteTaskBody Body { get; set; }
    }
}

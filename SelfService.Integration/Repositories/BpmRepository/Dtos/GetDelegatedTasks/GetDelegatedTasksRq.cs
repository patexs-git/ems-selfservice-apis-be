using Newtonsoft.Json;
using SelfService.Integration.Dto;

namespace SelfService.Integration.Repositories.BpmRepository.Dtos.GetDelegatedTasks
{
    public class GetDelegatedTasksRq
    {
        [JsonProperty("header")]
        public BpmCommonHeader Header { get; set; }

        [JsonProperty("body")]
        public GetDelegatedTasksBody Body { get; set; }
    }

    
}
using Newtonsoft.Json;
using SelfService.Integration.Dto;

namespace SelfService.Integration.Repositories.BpmRepository.Dtos.TaskAssignee
{
    public class GetTaskAssigneeRq
    {
        [JsonProperty("header")]
        public BpmCommonHeader Header { get; set; }

        [JsonProperty("body")]
        public GetTaskAssigneeBody Body { get; set; }
    } 
    public class GetTaskListAssigneeRq
    {
        [JsonProperty("header")]
        public BpmCommonHeader Header { get; set; }

        [JsonProperty("body")]
        public GetTaskListAssigneeBody Body { get; set; }
    }
}

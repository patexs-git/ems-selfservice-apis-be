using Newtonsoft.Json;

namespace SelfService.Integration.Repositories.BpmRepository.Dtos.TaskAssignee
{
    public class GetTaskAssigneeRootRequest
    {
        [JsonProperty("getTaskAssigneeRq")]
        public GetTaskAssigneeRq GetTaskAssigneeRq { get; set; }
    }
    public class GetTaskListAssigneeRootRequest
    {
        [JsonProperty("getTaskListAssigneeRq")]
        public GetTaskListAssigneeRq GetTaskListAssigneeRq { get; set; }
    }
}

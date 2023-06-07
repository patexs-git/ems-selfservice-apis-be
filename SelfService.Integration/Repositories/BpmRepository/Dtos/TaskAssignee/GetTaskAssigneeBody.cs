using Newtonsoft.Json;
using System.Collections.Generic;

namespace SelfService.Integration.Repositories.BpmRepository.Dtos.TaskAssignee
{
    public class GetTaskAssigneeBody
    {
        [JsonProperty("taskId")]
        public string TaskId { get; set; }

        [JsonProperty("requester")]
        public string Requester { get; set; }

    }
    public class GetTaskListAssigneeBody
    {
        [JsonProperty("tasksIdList")]
        public List<string> TasksIdList { get; set; }

        [JsonProperty("requester")]
        public string Requester { get; set; }

    }
}

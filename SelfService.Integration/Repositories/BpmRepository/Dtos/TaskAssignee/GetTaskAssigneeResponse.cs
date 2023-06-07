using System.Collections.Generic;
using Newtonsoft.Json;
using SelfService.Integration.Dto;

namespace SelfService.Integration.Repositories.BpmRepository.Dtos.TaskAssignee
{
    public class GetTaskAssigneeResponse : BpmCommonResponse
    {
        [JsonProperty("assigneeList")]
        public List<string> Emails { get; set; } = new List<string>();

        [JsonProperty("isSupervisor")]
        public string IsSupervisor { get; set; } 
    }
}

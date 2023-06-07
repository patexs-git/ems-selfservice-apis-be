using System.Collections.Generic;
using Newtonsoft.Json;
using SelfService.Integration.Dto;
using SelfService.Integration.Repositories.BpmRepository.Dtos.GetMyTasks;

namespace SelfService.Integration.Repositories.BpmRepository.Dtos.GetDelegatedTasks
{
    public class GetDelegatedTasksRs
    {
        [JsonProperty("tasksList")]
        public List<TaskListRs> TasksList { get; set; }
        [JsonProperty("totalTasksCount")]
        public string TotalTasksCount { get; set; }
        [JsonProperty("statusDoc")]
        public StatusDoc StatusDoc { get; set; }
    }
}
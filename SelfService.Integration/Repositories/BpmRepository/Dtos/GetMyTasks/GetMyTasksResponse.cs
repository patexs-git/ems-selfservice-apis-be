using System.Collections.Generic;
using SelfService.Integration.Dto;

namespace SelfService.Integration.Repositories.BpmRepository.Dtos.GetMyTasks
{
    public class GetMyTasksResponse : BpmCommonResponse
    {
        public List<TaskListRs> TasksList { get; set; } = new List<TaskListRs>();
        public string TotalTasksCount { get; set; }
    }
}

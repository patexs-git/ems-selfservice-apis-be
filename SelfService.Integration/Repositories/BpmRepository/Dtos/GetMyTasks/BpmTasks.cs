using System.Collections.Generic;

namespace SelfService.Integration.Repositories.BpmRepository.Dtos.GetMyTasks
{
    public class BpmTasks
    {
        public List<TaskListRs> Tasks { get; set; } = new List<TaskListRs>();

        public string TotalTasksCount { get; set; }

    }
}

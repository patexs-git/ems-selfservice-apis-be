using System;

namespace SelfService.Integration.Repositories.BpmRepository.Dtos.GetMyTasks
{
    public class TaskListRs
    {
        public string TaskId { get; set; }
        public string ProcessId { get; set; }
        public string TaskStatus { get; set; }
        public string IsOwner { get; set; }
        public DateTime? Date { get; set; }
        
    }
}

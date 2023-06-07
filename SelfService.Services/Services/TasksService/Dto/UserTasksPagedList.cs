using System.Collections.Generic;

namespace SelfService.Services.Services.TasksService.Dto
{
    public class UserTasksDto 
    {
        public IEnumerable<UserTasksPagedList> UserTasks { get; set; }
        public GetRequestLabelsDto GetRequestLabels { get; set; }
    }
    public class UserTasksPagedList : TaskPagedList
    {
        public string RequestTypeName { get; set; }
    }

}

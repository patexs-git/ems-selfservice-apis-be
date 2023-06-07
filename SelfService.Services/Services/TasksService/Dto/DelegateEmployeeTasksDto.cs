using System.Collections.Generic;

namespace SelfService.Services.Services.TasksService.Dto
{
    public class DelegateEmployeeTasksDto
    {
        public string ActionType { get; set; }
        public string AssignTo { get; set; }
        public string AssignToNameEn { get; set; }
        public string AssignToNameAr { get; set; }
        public bool? ChangeReassignFlag { get; set; }
        public List<DelegateEmployeeTaskDetail> DelegateEmployeeTaskDetails { get; set; }
    }

    public class DelegateEmployeeTaskDetail
    {
        public string TaskId { get; set; }
        public string RequestId { get; set; }
    }
}

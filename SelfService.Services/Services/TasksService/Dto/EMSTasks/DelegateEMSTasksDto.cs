using System.Collections.Generic;

namespace SelfService.Services.Services.TasksService.Dto
{
    public class DelegateEMSTasksDto
    {
        public List<DelegateEmployeeEMSTaskDetail> DelegateEmployeeEMSTaskDetails { get; set; }
        public string ActionType { get; set; }
        public string AssignTo { get; set; }
        public string AssignToNameEn { get; set; }
        public string AssignToNameAr { get; set; }
        public bool? ChangeReassignFlag { get; set; }
    }

    public class DelegateEmployeeEMSTaskDetail
    {
        public string TaskId { get; set; }
        public string RequestId { get; set; }
    }
}

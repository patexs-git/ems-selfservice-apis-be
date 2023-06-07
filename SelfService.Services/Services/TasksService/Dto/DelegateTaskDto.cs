namespace SelfService.Services.Services.TasksService.Dto
{
    public class DelegateTaskDto
    {
        public string TaskId { get; set; }
        public string RequestId { get; set; }
        public string ActionType { get; set; }
        public string AssignTo { get; set; }
        public string AssignToNameEn { get; set; }
        public string AssignToNameAr { get; set; }
        public bool? ChangeReassignFlag { get; set; }

        //public string AssignFrom { get; set; }
        //public string AssignFromNameEn { get; set; }
        //public string AssignFromNameAr { get; set; }
    }
}

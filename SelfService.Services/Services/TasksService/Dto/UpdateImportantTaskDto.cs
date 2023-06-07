namespace SelfService.Services.Services.TasksService.Dto
{
    public class UpdateTaskImportanceDto
    {
        public string bpmTaskId { get; set; }
        public bool IsImportant { get; set; }
    }
}

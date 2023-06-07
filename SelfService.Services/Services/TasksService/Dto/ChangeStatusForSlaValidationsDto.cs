using System; 

namespace SelfService.Services.Services.TasksService.Dto
{
    public class ChangeStatusForSlaValidationsDto
    {
        public Guid Requestid { get; set; }
        public string TaskId { get; set; }
    }
 }

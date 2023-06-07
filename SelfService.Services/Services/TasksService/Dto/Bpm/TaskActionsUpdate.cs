using System;
using System.Collections.Generic;

namespace SelfService.Services.Services.TasksService.Dto.Bpm
{
    public class TaskActionsUpdate
    {
        public string BpmTaskId { get; set; }
        public List<string> ActionCodes { get; set; }
    }
}

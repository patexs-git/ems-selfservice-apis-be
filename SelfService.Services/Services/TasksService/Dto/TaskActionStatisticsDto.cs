using System;
using System.Collections.Generic;
using System.Text;

namespace SelfService.Services.Services.TasksService.Dto
{
    public class TaskActionStatisticsDto
    {
        public List<string> ActionDone { get; set; }
        public List<string> HasAdditionalForm { get; set; }

        public TaskActionStatisticsDto()
        {
            ActionDone = new List<string>();
            HasAdditionalForm = new List<string>();
        }
    }
}

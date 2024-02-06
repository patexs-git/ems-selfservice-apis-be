using SelfService.Domain.DTO;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Text;

namespace SelfService.Services.Services.TasksService.Dto
{
    public class ExecuteMultipleTasksWithCommentDto
    {
        public Guid ActionId { get; set; }
        public List<string> BpmTaskIds { get; set; }
        public List<RequestsWithComment> Comments { get; set; }
        public bool? IsOwner { get; set; }
      
        public string UserMail { get; set; }
        
    }
}

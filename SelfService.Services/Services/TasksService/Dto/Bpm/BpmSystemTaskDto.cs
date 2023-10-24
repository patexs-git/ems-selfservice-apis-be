using System;
using System.Collections.Generic;

namespace SelfService.Services.Services.TasksService.Dto.Bpm
{
    public class BpmAddSystemTaskDto
    {
        public string PendingOn { get; set; }
        public string RequestId { get; set; }
        public string Action { get; set; }
        public string RequestStatus { get; set; }
        public string IsTaskDataAvailableNextTasks { get; set; }
        public string Comment { get; set; }
        public string  IsRequestCompleted { get; set; }
        public Guid? BpmProcessId { get; set; }
        public string IsEditable { get; set; }
        public string IsMobileEditable { get; set; }
        public string IsAssignUser { get; set; }
        public string IsWithdrawal { get; set; }
        public string IsAdditionalDataEditable { get; set; } 
        public Guid? MessageId { get; set; } // will be used in logs
        public string IsReopenAllowed { get; set; }
        public string System { get; set; }
        public string CurrentApprover { get; set; }
        public List<AddBpmTaskAttachmentDto> Attachments { get; set; } = new List<AddBpmTaskAttachmentDto>();
    }
}

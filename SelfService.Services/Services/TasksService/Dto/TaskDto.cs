using System;
using System.Collections.Generic;
using SelfService.Services.Common.Dtos;

namespace SelfService.Services.Services.TasksService.Dto
{
    public class TaskDto
    {
        public string RequestId { get; set; }
        public string BpmTaskId { get; set; }
        public Employee Employee { get; set; }
        public string ServiceName { get; set; }
        public string ServiceIconUrl { get; set; }
        public string Status { get; set; }
        public DateTime? CreatedDate { get; set; }
        public DateTime? ModifiedDate { get; set; }
        public bool IsQuickAction { get; set; }
        public List<Guid> Actions { get; set; }
        public Guid FormId { get; set; }
        public Guid RequestPendingOnId { get; set; }
        public bool? IsTaskDataAvailableNextTasks { get; set; }
        public string  Comment { get; set; }
        public bool? IsCompleted { get; set; }
        public string IsParallel { get; set; }
        public string CompletedBy { get; set; }
        public Guid? TakenActionId { get; set; }
        public bool? IsRequestCompleted { get; set; }
        public bool? IsReassignRequired { get; set; }

        public bool? ActionMobileVisibility { get; set; }
        public string AdditionalDataEditableLevel { get; set; }

        public DateTime? DueDate { get; set; }
        public int? NumberOfDays { get; set; }
        public string Action { get; set; }
        public DateTime? EscalationDueDate { get; set; }
        public int? EscalationNumberOfDays { get; set; }
        public string EscelationAction { get; set; }
        public bool? IsPrintable { get; set; }

    }

}

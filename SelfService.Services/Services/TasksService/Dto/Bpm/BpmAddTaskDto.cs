using System;
using System.Collections.Generic;

namespace SelfService.Services.Services.TasksService.Dto.Bpm
{
    public class BpmAddTaskDto
    {
        public string FormCode { get; set; }
        public string PendingOn { get; set; }
        public string RequestId { get; set; }
        public string TaskId { get; set; }
        public IEnumerable<string> Actions { get; set; } = new List<string>();
        public string QuickAction { get; set; }
        public string RequestStatus { get; set; }
        public string IsTaskDataAvailableNextTasks { get; set; } // not used for now
        public string Comment { get; set; }
        public string ActionMobileVisibility { get; set; }
        public Guid? BpmProcessId { get; set; }
        public string IsEditable { get; set; }
        public string IsParallel { get; set; }
        public string IsMobileEditable { get; set; }
        public string IsAssignUser { get; set; }
        public bool? IsReassignRequired { get; set; }
        public string IsWithdrawal { get; set; }
        public string IsAdditionalDataEditable { get; set; }
        public Guid? MessageId { get; set; } // will be used in logs
        public string IsReopenAllowed { get; set; }
        public string HiddenControlName { get; set; }
        public string AdditionalDataEditableLevel { get; set; }
        public string ApproverLevelName { get; set; }
        public string WorkflowStatusEn { get; set; }
        public string WorkflowStatusAr { get; set; }
        public string HintEn { get; set; }
        public string HintAr { get; set; }
        public string NextApprover { get; set; }
        public string CurrentApprover { get; set; }
        public string CustomAction { get; set; }
        public string? previousApprover {get; set;}
        public string? previousPendingOn { get; set; }
        public DateTime? DueDate { get; set; }
        public int? NumberOfDays { get; set; }
        public string Action { get; set; }
        public DateTime? EscalationDueDate { get; set; }
        public int? EscalationNumberOfDays { get; set; }
        public string EscelationAction { get; set; }
        public bool? IsPrintable { get; set; }


        public string IsHidden { get; set; }
    }
}
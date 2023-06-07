using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using Youxel.Entities;

namespace SelfService.Entities.Entities
{
    public class Task : Entity , IAudited
    {
        public string BpmTaskId { get; set; }
        public string TaskFormCode { get; set; }
        public Guid? BpmProcessId { get; set; }
        public Guid? TaskPendingOnId { get; set; }
        public string Comment { get; set; }
        public bool IsCommentPrivate { get; set; }
        public bool IsCompleted { get; set; }
        public DateTime CompletionDate { get; set; }
        public string TaskSubmittedRowDataJson{ get; set; }
        public string TaskOnUserJobTitleAr { get; set; }
        public string TaskOnUserJobTitleEn { get; set; }
        public string TaskOnUserPersonId { get; set; }
        public string TaskOnUserEmail { get; set; }
        public string TaskOnUserId { get; set; }
        public string TaskOnUserDepartmentNameEn { get; set; }
        public string TaskOnUserDepartmentNameAr { get; set; }
        public string HintEn { get; set; }
        public string HintAr { get; set; }
        public string TaskOnUserEmpId { get; set; }
        public string TaskOnUserEmployeeNumber { get; set; }
        public string TaskOnUserNameEn { get; set; }
        public string TaskOnUserNameAr { get; set; }
        public string TaskOnUserDomain { get; set; }
        public string TaskOnUserMobileNumber { get; set; }
        public bool? IsOwner { get; set; }
        public bool? IsQuickAction { get; set; }
        public bool? HasAttachment { get; set; }
        public bool? IsCompletedByUser { get; set; }
        public bool? IsTaskDataAvailableNextTasks { get; set; }
        public bool? ActionsMobileVisibility { get; set; }
        public bool? IsAttachmentRequired { get; set; }
        public bool? IsReassignRequired { get; set; }
        public bool IsRead { get; set; }
        public Guid RequestId { get; set; }
        public virtual Request Request { get; set; }
        public Guid? TakenActionId { get; set; }
        public virtual Action TakenAction { get; set; }
        public virtual RequestPendingOn RequestPendingOn { get; set; }
        public virtual ICollection<TaskAction> TaskActions { get; set; } = new Collection<TaskAction>();
        public virtual ICollection<TaskAttachment> Attachments { get; set; } = new Collection<TaskAttachment>();
        public string ModifiedByName { get; set; }
        public string CreatedByName { get; set; }
        public DateTime? CreatedDate { get; set; }
        public string CreatedById { get; set; }
        public DateTime? ModifiedDate { get; set; }
        public string ModifiedById { get; set; }
        public Enum.System? System { get; set; }
        public string HiddenControlName { get; set; }
        public string AdditionalDataEditableLevel { get; set; }
        public string CustomAction { get; set; }
        public bool IsImportant { get; set; }
        public bool IsParallel { get; set; } = false;

        public DateTime? DueDate { get; set; }
        public int? NumberOfDays { get; set; }
        public string Action { get; set; }
        public DateTime? EscalationDueDate { get; set; }
        public int? EscalationNumberOfDays { get; set; }
        public string EscelationAction { get; set; }
        public bool? IsPrintable { get; set; }


        public bool IsHidden { get; set; }
    }
}

using SelfService.Entities.Enum;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using Youxel.Entities;

namespace SelfService.Entities.Entities
{
    public  class Request : Entity
    {
        public Guid ServiceId { get; set; }
        public DateTime CreatedDate { get; set; } = DateTime.UtcNow;
        public DateTime? RequestCompletedDate { get; set; }
        public DateTime ModifiedDate { get; set; } = DateTime.UtcNow;
        public DateTime? BPM_Resubmission_Date { get; set; }
        public int? StatusId { get; set; }
        public string SubmittedRowDataJson { get; set; }
        public string SubmittedProvisionServiceJson { get; set; }
        //public long? RequestNumber { get; set; }
        public bool? IsReceived { get; set; }
        public bool? IsArchived { get; set; }
        public bool? IsCompleted { get; set; }
        public Guid? RequestPendingOnId { get; set; }
        public bool? IsEditable { get; set; }
        public bool? IsMobileEditable { get; set; }
        public bool? IsAssignUser { get; set; }
        public bool? IsAdditionalDataEditable { get; set; }
        public bool? IsAdditionalDataView { get; set; }
        public string ApproverLevelName { get; set; }
        public string FormCode { get; set; }
        public int? FormVersion { get; set; }
        public string AdditionalFormCode { get; set; }
        public int? AdditionalFormVersion { get; set; }
        public bool? IsWithdrawal { get; set; }
        public bool? IsReopenAllowed { get; set; }
        //public bool? OnBehalf { get; set; }
        public string CreatedByJobTitleAr { get; set; }
        public string CreatedByJobTitleEn { get; set; }
        public string CreatedByPersonId { get; set; }
        public string CreatedByEmail { get; set; }
        public string CreatedByNameEn { get; set; }
        public string CreatedByNameAr { get; set; }
        public string CreatedByDepartmentNameEn { get; set; }
        public string CreatedByDepartmentNameAr { get; set; }
        public string CreatedByEmpId { get; set; }
        public string CreatedByEmpDomain { get; set; }
        public string CreatedByEmployeeNumber { get; set; }
        public string CreatedForJobTitleAr { get; set; }
        public string CreatedForJobTitleEn { get; set; }
        public string CreatedForPersonId { get; set; }
        public string CreatedForEmail { get; set; }
        public string CreatedForUserId { get; set; }
        public string CreatedForNameEn { get; set; }
        public string CreatedForNameAr { get; set; }
        public string CreatedForDepartmentNameEn { get; set; }
        public string CreatedForDepartmentNameAr { get; set; }
        public string CreatedForEmpId { get; set; }
        public string CreatedForEmpDomain { get; set; }
        public string CreatedForEmployeeNumber { get; set; }
        public string RequestOrder { get; set; }
        public string ItRequestId { get; set; }
        public int? ServiceVersionNumber { get; set; }
        public string UserId { get; set; }
        public Guid? BpmProcessId { get; set; }
        public string LeaveRequestId { get; set; }
        public string Platform { get; set; }
        public bool? IsPrintable { get; set; }
        public string AdditionalDataEditableLevel { get; set; }
        public string RequestedBy { get; set; }
        public virtual RequestPendingOn RequestPendingOn { get; set; }
        public virtual ICollection<RequestActivity> Activities { get; set; } = new Collection<RequestActivity>();
        public virtual ICollection<RequestAttachment> Attachments { get; set; } = new Collection<RequestAttachment>();
        public virtual RequestSubmittedForms SubmittedForm { get; set; }
        public virtual ICollection<Task> Tasks { get; set; } = new Collection<Task>();
        public virtual Service Service { get; set; }
        public virtual RequestStatus Status { get; set; }
        public virtual ICollection<RequestComment> Comments { get; set; } = new Collection<RequestComment>();
        public virtual ICollection<Surveys> Surveys { get; set; } = new Collection<Surveys>();
        public bool IsImportant { get; set; }
        public virtual SavingDeduction SavingDeduction { get; set; }
        public virtual SavingDeductionAction SavingDeductionAction { get; set; }

        public virtual AdminDashboardRequestList AdminDashboardRequestList { get; set; }

        public virtual JobVacancy JobVacancy { get; set; }
        public virtual JobApplication JobApplication { get; set; }
        public virtual EMSRotationRequest EMSRotationRequest { get; set; }

        public virtual ICollection<Consultation> Consultations { get; set; }

        public OnBehalfType? OnBehalfType { get; set; }
    }
}

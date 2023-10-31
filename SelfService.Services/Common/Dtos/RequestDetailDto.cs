using System;
using System.Collections.Generic;
using System.Linq;
using SelfService.Services.Services.RequestServices.Dto;
using MoreLinq;

namespace SelfService.Services.Common.Dtos
{
    public class RequestDetailDto
    {
        public Guid RequestId { get; set; }
        public Guid ServiceId { get; set; }
        public string RequestOrder { get; set; }
        public string BpmTaskId { get; set; }
        public string FormCode { get; set; }
        public int? FormVersion { get; set; }
        public string AdditionalFormCode { get; set; }
        public string TaskFormCode { get; set; }
        public string TaskHint { get; set; }
        public int? AdditionalFormVersion { get; set; }
        public object ViewForm { get; set; }
        public string HiddenControlName { get; set; }
        public object ViewAdditionalForm { get; set; }
        public List<object> PreviousTasksForms { get; set; }
        public bool? IsCompleted { get; set; }
        public bool? IsReassignRequired { get; set; }

        public bool HasComments { get; set; }
        public bool ViewFromMobile { get; set; }
        public string ItRequestId { get; set; }
        public bool? IsEditable { get; set; }
        public bool? IsMobileEditable { get; set; }
        public bool? IsAssignUser { get; set; }
        public bool? IsWithdrawal { get; set; }
        public bool? IsAdditionalDataEditable { get; set; }
        public string ApproverLevelName { get; set; }
        public bool? IsAdditionalDataView { get; set; } = true;
        public bool? IsReopenAllowed { get; set; }
        public DateTime CreatedDate { get; set; }
        public DateTime ModifiedDate { get; set; }
        public DateTime? RequestCompletedDate { get; set; }
        public Employee Employee { get; set; }
        public StatusDto Status { get; set; }
        public string ServiceName { get; set; }
        public string ServiceNameAr { get; set; }
        public string ServiceNameEn { get; set; }
        public bool? IsRequestAgain { get; set; }
        public string DisplayServiceName { get; set; }
        public string DisplayServiceNameAr { get; set; }
        public string DisplayServiceNameEn { get; set; }

        public string RequestPendingOnNameAr { get; set; }
        public string RequestPendingOnNameEn { get; set; }
        public bool? RequestSubmissionMobileVisibilityAndroid { get; set; }
        public bool? RequestSubmissionMobileVisibilityIos { get; set; }
        public bool? ActionsMobileVisibility { get; set; }
        public string CreatedByEmail { get; set; }
        public string CreatedByNameEn { get; set; }
        public string CreatedByNameAr { get; set; }
        public bool IsPrintable { get; set; }
        public string AdditionalDataEditableLevel { get; set; }
        public string CustomAction { get; set; }
        public List<ActionDto> Actions { get; set; }
        public List<RequestAttachmentDto> Attachments { get; set; } = new List<RequestAttachmentDto>();
        public List<TaskDetailDto> PreviousActions { get; set; } = new List<TaskDetailDto>();
        public string CreatedByEmpId { get; set; }
        public string CreatedByEmpDomain { get; set; }
        public string CreatedByDepartmentNameEn { get; set; }
        public string CreatedByDepartmentNameAr { get; set; }
        public string CreatedByJobTitleEn { get; set; }
        public string CreatedByJobTitleAr { get; set; }
        public long? StatusId { get; set; }
        public string StatusNameEn { get; set; }
        public string StatusNameAr { get; set; }
        public string StatusCode { get; set; }
        public string StatusColor { get; set; }

        public void ManipulatePreviousActions()
        {
            //Hide Employee Name in Rejection actions taken by HR-Employee (Overtime Service) 
            if (this.ServiceId == Guid.Parse("a9abe0a6-a019-4802-a68a-f16babc97a81"))
            {
                this.PreviousActions.Where(x => x?.TakenAction?.Id == Guid.Parse("77737bda-6f80-4b06-94fe-303963e6655e")
                && (x?.TaskOnUserDepartmentName == "HR – Employee" || x?.TaskOnUserDepartmentName == "موظف الخدمات البشرية")).ForEach(x =>
                {
                    x.TaskOnUserName = String.Empty;
                    x.TaskOnUserJobTitle = String.Empty;
                    x.TaskOnUserEmail = String.Empty;
                    x.TaskOnUserPhoto = null;
                    x.TaskOnUserDomain = String.Empty;
                });
                // exculde HR-Employee from request if status not complete...
                if (StatusId != 4)
                {
                    var updatedHR_Employee = this.PreviousActions.Where(x => x?.TakenAction?.Id == Guid.Parse("a585c16d-5d98-4da0-a57d-842958ffb7d3")
                    && (x?.TaskOnUserDepartmentName == "HR – Employee" || x?.TaskOnUserDepartmentName == "موظف الخدمات البشرية")).Select(x => x.Id).ToList();
                    this.PreviousActions = this.PreviousActions.Where(x => !updatedHR_Employee.Contains(x.Id)).ToList();
                }
                else
                {
                    var updatedHR_Employee = this.PreviousActions.Where(x => x?.TakenAction?.Id == Guid.Parse("a585c16d-5d98-4da0-a57d-842958ffb7d3")
                    && (x?.TaskOnUserDepartmentName == "HR – Employee" || x?.TaskOnUserDepartmentName == "موظف الخدمات البشرية")).OrderByDescending(x => x.CreatedDate).Skip(1)
                    .Select(x => x.Id).ToList();
                    this.PreviousActions = this.PreviousActions.Where(x => !updatedHR_Employee.Contains(x.Id)).ToList();
                }
            }
        }
    }
}

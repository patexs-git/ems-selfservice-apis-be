using System;
using System.Collections.Generic;
using SelfService.Services.Common.Dtos;

namespace SelfService.Services.Services.RequestServices.Dto
{
    public class RequestTemplateDto
    {
        public string RequestNumberAr { get; set; }
        public string RequestNumberEn { get; set; }
        public string ServiceNameEn { get; set; }
        public string ServiceNameAr { get; set; }
        public string DisplayServiceNameEn { get; set; }
        public string DisplayServiceNameAr { get; set; }
        public string FirstNameAr { get; set; }
        public string FirstNameEn { get; set; }
        public string FullNameAr { get; set; }
        public string ProjectName { get; set; }
        public string FullNameEn { get; set; }
        public string BusinessUnitEn { get; set; }
        public string BusinessUnitAr { get; set; }
        public long StatusId { get; set; }
        public string StatusCode { get; set; }
        public string StatusColor { get; set; }
        public string StatusAr { get; set; }
        public string StatusEn { get; set; }
        public string RequestDateAr { get; set; }
        public string RequestDateEn { get; set; }
        public string PendingOnEn { get; set; }
        public string PendingOnAr { get; set; }
        public string Email { get; set; }
        public string RequestUrl { get; set; }
        public string OrganizationName { get; set; }
        public Guid RequestId { get; set; }
        public Guid ServiceId { get; set; }
        public string RequestOrder { get; set; }
        public string BpmTaskId { get; set; }
        public string FormCode { get; set; }
        public int? FormVersion { get; set; }
        public string AdditionalFormCode { get; set; }
        public string TaskFormCode { get; set; }
        public int? AdditionalFormVersion { get; set; }
        public object ViewForm { get; set; }
        public object ViewAdditionalForm { get; set; }
        public List<object> PreviousTasksForms { get; set; }
        public bool? IsCompleted { get; set; }
        public bool HasComments { get; set; }
        public bool ViewFromMobile { get; set; }
        public string ItRequestId { get; set; }
        public bool? IsEditable { get; set; }
        public bool? IsAssignUser { get; set; }
        public bool? IsWithdrawal { get; set; }
        public bool? IsAdditionalDataEditable { get; set; }
        public bool? IsAdditionalDataView { get; set; } = true;
        public bool? IsReopenAllowed { get; set; }
        public DateTime CreatedDate { get; set; }
        public DateTime ModifiedDate { get; set; }
        public Employee Employee { get; set; }
        public StatusDto Status { get; set; }
        public string ServiceName { get; set; }
        public bool? IsRequestAgain { get; set; }
        public string DisplayServiceName { get; set; }
        public string RequestPendingOnNameAr { get; set; }
        public string RequestPendingOnNameEn { get; set; }
        public bool? RequestSubmissionMobileVisibilityAndroid { get; set; }
        public bool? RequestSubmissionMobileVisibilityIos { get; set; }
        public bool? ActionsMobileVisibility { get; set; }
        public string CreatedByEmail { get; set; }
        public string CreatedByNameEn { get; set; }
        public string CreatedByNameAr { get; set; }
        public List<ActionDto> Actions { get; set; }
        public List<RequestAttachmentDto> Attachments { get; set; } = new List<RequestAttachmentDto>();
        public List<TaskDetailDto> PreviousActions { get; set; } = new List<TaskDetailDto>();
    }
}

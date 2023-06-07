using System;
using System.Collections.Generic;

namespace SelfService.Services.Services.SelfServicesService.Dto
{
    public class AdminServiceDto
    {
        public Guid? Id { get; set; }
        public string DisplayName { get; set; }
        public string Name { get; set; }
        public string DisplayNameEn { get; set; }
        public string DisplayNameAr { get; set; }
        public string ListNameAr { get; set; }
        public string ListNameEn { get; set; }
        public string NameEn { get; set; }
        public string FormCode { get; set; }
        public bool IsActive { get; set; }
        public string NameAr { get; set; }
        public Guid? CategoryId { get; set; }
        public string BusinessServiceName { get; set; }
        public string ImageUrl { get; set; }
        public string ActiveImageUrl { get; set; }
        public string DescriptionAr { get; set; }
        public string DescriptionEn { get; set; }
        public int VariedSurveyCount { get; set; }
        public int TriggeredSurveyCount { get; set; }
        public bool AllowSurvey { get; set; }
        public int? VersionNumber { get; set; }
        public string TermsAndConditionsAr { get; set; }
        public string TermsAndConditionsEn { get; set; }
        public bool HasSubService { get; set; }
        public bool HasPage { get; set; }
        public string PageCode { get; set; }
        public bool AdditionalFormMobileView { get; set; }
        public string AdditionalFormCode { get; set; }
        public string ImageUrlPng { get; set; }
        public string ParentName { get; set; }
        public string ParentDisplayName { get; set; }
        public string MainParentName { get; set; }
        public string MainParentDisplayName { get; set; }
        public Guid? ParentId { get; set; }
        public Guid? MainParentId { get; set; }
        public string ServiceRequestPrefix { get; set; }
        public bool AllowConcurrentRequests { get; set; }
        public bool SubmittedFromMobileIos { get; set; }
        public bool SubmittedFromMobileAndroid { get; set; }
        public bool RequestSubmissionMobileVisibilityIos { get; set; }
        public bool RequestSubmissionMobileVisibilityAndroid { get; set; }
        public bool ViewFromMobile { get; set; }
        public bool HasMetaData { get; set; }
        public bool ShowOrder { get; set; }
        public Guid ServiceTypeId { get; set; }
        public bool? IsDeleted { get; set; }
        public bool? IsListed { get; set; }
        public bool? IsMobileView { get; set; }
        public bool IsBpmAttachmentRequired { get; set; }
        public Guid? ParentCategoryId { get; set; }
        public bool IsAllowEditVisibility { get; set; }
        public IEnumerable<ServiceRequestStatusDto> ServiceRequestStatuses { get; set; }
    }
}
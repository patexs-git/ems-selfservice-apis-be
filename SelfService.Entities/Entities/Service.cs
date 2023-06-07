using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using Youxel.Entities;

namespace SelfService.Entities.Entities
{
    public class Service : Entity, IAudited, IHasSoftDelete
    {
        public string DisplayNameEn { get; set; }
        public string DisplayNameAr { get; set; }
        public string NameEn { get; set; }
        public string NameAr { get; set; }
        public string ListNameAr { get; set; }
        public string ListNameEn { get; set; }
        public string FormCode { get; set; }
        public string ServiceCode { get; set; }

        public string AdditionalFormCode { get; set; }
        public bool AdditionalFormMobileView { get; set; }
        public bool IsActive { get; set; }
        public bool IsEditActive { get; set; }
        public int? Order { get; set; }
        public Guid? CategoryId { get; set; }
        public string BusinessServiceName { get; set; }
        public string ImageUrl { get; set; }
        public string ActiveImageUrl { get; set; }
        public string DescriptionAr { get; set; }
        public string DescriptionEn { get; set; }
        //public string OwnerJobTitleAr { get; set; }
        //public string OwnerJobTitleEn { get; set; }
        //public string OwnerPersonId { get; set; }
        //public string OwnerEmail { get; set; }
        public int VariedSurveyCount { get; set; }
        public int TriggeredSurveyCount { get; set; }
        public bool AllowSurvey { get; set; }
        //public string OwnerNameEn { get; set; }
        //public string OwnerNameAr { get; set; }
        //public string OwnerDepartmentNameEn { get; set; }
        //public string OwnerDepartmentNameAr { get; set; }
        //public string OwnerEmpId { get; set; }
        public int? VersionNumber { get; set; }
        //public string TermsAndConditionsAr { get; set; }
        //public string TermsAndConditionsEn { get; set; }
        public bool HasSubService { get; set; }
        public bool HasPage { get; set; }
        public string PageCode { get; set; }
        public string ImageUrlPng { get; set; }
        public Guid? ParentId { get; set; }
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
        public virtual ServiceType ServiceType { get; set; }
        public virtual Category Category { get; set; }
        public string ModifiedByName { get; set; }
        public string CreatedByName { get; set; }
        public DateTime? CreatedDate { get; set; }
        public string CreatedById { get; set; }
        public DateTime? ModifiedDate { get; set; }
        public string ModifiedById { get; set; }
        public bool? IsDeleted { get; set; }
        public bool? IsListed { get; set; }
        public bool? IsMobileView { get; set; }
        public bool? IsRequestAgain { get; set; }
        public bool IsBpmAttachmentRequired { get; set; }
        public bool IsAllowEditVisibility { get; set; }
        public string VisibilityCode { get; set; }
        public virtual Service ParentService { get; set; }
        public virtual ICollection<Service> SubServices { get; set; } = new Collection<Service>();
        public virtual ICollection<ServiceVisibilityManagement> VisibilityManagements { get; set; } = new Collection<ServiceVisibilityManagement>();
        public virtual ICollection<UserFavoriteService> UserFavoriteServices { get; set; } = new Collection<UserFavoriteService>();
        public virtual ICollection<Request> Requests { get; set; } = new Collection<Request>();


    }
}

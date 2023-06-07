using System;
using SelfService.Services.Common.Dtos;
using Youxel.Entities;

namespace SelfService.Services.Services.SelfServicesService.Dto
{
    public class ServiceDto : IEntityDto<Guid?>
    {

        public Guid? Id { get; set; }
        public string Name { get; set; }
        public string DisplayName { get; set; }
        public string ListName { get; set; }
        public string BusinessServiceName { get; set; }
        public string FormCode { get; set; }
        public string Description { get; set; }
        public OwnerDto Owner { get; set; }
        public string CategoryName { get; set; }
        public string ParentCategoryName { get; set; }
        public Guid? CategoryId { get; set; }
        public string ServiceCode { get; set; }
        public Guid? ParentCategoryId { get; set; }
        public string TermsAndConditionsAr { get; set; }
        public string TermsAndConditionsEn { get; set; }
        public string ImageUrl { get; set; }
        public string ImageUrlPng { get; set; }
        public string ActiveImageUrl { get; set; }
        public bool? IsActive { get; set; }
        public bool? IsListed { get; set; }
        public bool? IsMobileView { get; set; }
        public string ServiceRequestPrefix { get; set; }
        public bool RequestSubmissionMobileVisibilityAndroid { get; set; }
        public bool RequestSubmissionMobileVisibilityIos { get; set; }
        public bool SubmittedFromMobileIos { get; set; }
        public bool SubmittedFromMobileAndroid { get; set; }
        public bool HasSubService { get; set; }
        public bool HasPage { get; set; }
        public string PageCode { get; set; }
        public bool AdditionalFormMobileView { get; set; }
        public string AdditionalFormCode { get; set; }
        public bool ViewFromMobile { get; set; }
        public bool IsFavorite { get; set; }
        public DateTime? FavoriteDate { get; set; }
        public string ParentName { get; set; }
        public string ParentDisplayName { get; set; }
        public string MainParentName { get; set; }
        public string MainParentDisplayName { get; set; }
        public Guid? ParentId { get; set; }
        public Guid? MainParentId { get; set; }

        public ServiceDto ParentService { get; set; }
    }
}

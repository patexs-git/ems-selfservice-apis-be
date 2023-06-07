using System;
using System.Threading;
using SelfService.Domain.DTO;
using SelfService.Entities.Entities;
using SelfService.Services.Common.Dtos;
using SelfService.Services.Services.SelfServicesService.Dto;
using Youxel.Dtos;

namespace SelfService.Services.Profiler.MappingProfiles
{
    public partial class AutoMapperConfig
    {
        public void MapService()
        {
            CreateMap<Service, ServiceDto>()
                .ForMember(dest => dest.Name , opt=>opt.MapFrom(src => Thread.CurrentThread.CurrentCulture.TwoLetterISOLanguageName == Language.En.ToString().ToLower() ? src.NameEn : src.NameAr))
                .ForMember(dest => dest.DisplayName, opt => opt.MapFrom(src => Thread.CurrentThread.CurrentCulture.TwoLetterISOLanguageName == Language.En.ToString().ToLower() ? src.DisplayNameEn : src.DisplayNameAr))
                .ForMember(dest => dest.ListName, opt => opt.MapFrom(src => Thread.CurrentThread.CurrentCulture.TwoLetterISOLanguageName == Language.En.ToString().ToLower() ? src.ListNameEn : src.ListNameAr))
                .ForMember(dest => dest.Description, opt => opt.MapFrom(src => Thread.CurrentThread.CurrentCulture.TwoLetterISOLanguageName == Language.En.ToString().ToLower() ? src.DescriptionEn : src.DescriptionAr))
                .ForPath(dest => dest.CategoryId , opt => opt.MapFrom(src => src.Category.Id))
               .ForPath(dest => dest.ParentCategoryId, opt => opt.MapFrom(src =>  src.Category.Parent.Id))
                .ForPath(dest => dest.MainParentId, opt => opt.MapFrom(src => src.ParentService.ParentService.Id))
                .ForPath(dest => dest.MainParentDisplayName, opt => opt.MapFrom(src => Thread.CurrentThread.CurrentCulture.TwoLetterISOLanguageName == Language.En.ToString().ToLower() ? src.ParentService.ParentService.DisplayNameEn : src.ParentService.ParentService.DisplayNameAr))
                .ForPath(dest => dest.MainParentName, opt => opt.MapFrom(src => Thread.CurrentThread.CurrentCulture.TwoLetterISOLanguageName == Language.En.ToString().ToLower() ? src.ParentService.ParentService.NameEn : src.ParentService.ParentService.NameAr))
                .ForPath(dest => dest.ParentDisplayName, opt => opt.MapFrom(src => Thread.CurrentThread.CurrentCulture.TwoLetterISOLanguageName == Language.En.ToString().ToLower() ? src.ParentService.DisplayNameEn : src.ParentService.DisplayNameAr))
                .ForPath(dest => dest.ParentName, opt => opt.MapFrom(src => Thread.CurrentThread.CurrentCulture.TwoLetterISOLanguageName == Language.En.ToString().ToLower() ? src.ParentService.NameEn : src.ParentService.NameAr))
                .ForPath(dest => dest.CategoryName, opt => opt.MapFrom(src => Thread.CurrentThread.CurrentCulture.TwoLetterISOLanguageName == Language.En.ToString().ToLower() ? src.Category.NameEn : src.Category.NameAr))
               .ForPath(dest => dest.ParentCategoryName, opt => opt.MapFrom(src => Thread.CurrentThread.CurrentCulture.TwoLetterISOLanguageName == Language.En.ToString().ToLower() ? src.Category.Parent.NameEn : src.Category.Parent.NameAr))
                //.ForPath(dest => dest.Owner.OwnerNameAr , opt => opt.MapFrom(src => src.OwnerNameAr))
                //.ForPath(dest => dest.Owner.OwnerNameEn, opt => opt.MapFrom(src => src.OwnerNameEn))
                //.ForPath(dest => dest.Owner.OwnerDepartmentNameAr, opt => opt.MapFrom(src => src.OwnerDepartmentNameAr))
                //.ForPath(dest => dest.Owner.OwnerDepartmentNameEn, opt => opt.MapFrom(src => src.OwnerDepartmentNameEn))
                //.ForPath(dest => dest.Owner.OwnerEmail, opt => opt.MapFrom(src => src.OwnerEmail))
                //.ForPath(dest => dest.Owner.OwnerJobTitleAr, opt => opt.MapFrom(src => src.OwnerJobTitleAr))
                //.ForPath(dest => dest.Owner.OwnerJobTitleEn, opt => opt.MapFrom(src => src.OwnerNameEn))
                .ReverseMap();

            CreateMap<Service, ParentServiceDto>()
                .ForMember(dest => dest.DisplayName, opt => opt.MapFrom(src => Thread.CurrentThread.CurrentCulture.TwoLetterISOLanguageName == Language.En.ToString().ToLower() ? src.NameEn : src.NameAr))
               .ForMember(dest => dest.ListName, opt => opt.MapFrom(src => Thread.CurrentThread.CurrentCulture.TwoLetterISOLanguageName == Language.En.ToString().ToLower() ? src.ListNameEn : src.ListNameAr))
               .ForMember(dest => dest.HasSubServices, opt => opt.MapFrom(src => src.HasSubService))
               .ReverseMap();

            CreateMap<Service, AddServiceDto>()
                 .ReverseMap();

            CreateMap<Service, AdminServiceDto>()
                .ForPath(dest => dest.ParentCategoryId, opt => opt.MapFrom(src =>  src.Category.Parent.Id))
              
                .ForPath(dest => dest.DisplayName, opt => opt.MapFrom(src => Thread.CurrentThread.CurrentCulture.TwoLetterISOLanguageName == Language.En.ToString().ToLower() ? src.DisplayNameEn : src.DisplayNameAr))
                .ForPath(dest => dest.Name, opt => opt.MapFrom(src => Thread.CurrentThread.CurrentCulture.TwoLetterISOLanguageName == Language.En.ToString().ToLower() ? src.NameEn : src.NameAr))

                .ForPath(dest => dest.MainParentId, opt => opt.MapFrom(src => src.ParentService.ParentService.Id))
                .ForPath(dest => dest.MainParentDisplayName, opt => opt.MapFrom(src => Thread.CurrentThread.CurrentCulture.TwoLetterISOLanguageName == Language.En.ToString().ToLower() ? src.ParentService.ParentService.DisplayNameEn: src.ParentService.ParentService.DisplayNameAr))
                .ForPath(dest => dest.MainParentName, opt => opt.MapFrom(src => Thread.CurrentThread.CurrentCulture.TwoLetterISOLanguageName == Language.En.ToString().ToLower() ? src.ParentService.ParentService.NameEn : src.ParentService.ParentService.NameAr))
                .ForPath(dest => dest.ParentDisplayName, opt => opt.MapFrom(src => Thread.CurrentThread.CurrentCulture.TwoLetterISOLanguageName == Language.En.ToString().ToLower() ? src.ParentService.DisplayNameEn : src.ParentService.DisplayNameAr))
                .ForPath(dest => dest.FormCode, opt => opt.MapFrom(src =>  src.FormCode))
                .ForPath(dest => dest.ParentName, opt => opt.MapFrom(src => Thread.CurrentThread.CurrentCulture.TwoLetterISOLanguageName == Language.En.ToString().ToLower() ? src.ParentService.NameEn : src.ParentService.NameAr))


                .ReverseMap();


            CreateMap<Service, DropDownDto>()
                .ForMember(dest => dest.Name, opt => opt.MapFrom(src => Thread.CurrentThread.CurrentCulture.TwoLetterISOLanguageName == Language.En.ToString().ToLower() ? src.NameEn : src.NameAr))
                .ReverseMap();

        }
    }
}

using System;
using SelfService.Domain.DTO.Request;
using SelfService.Entities.Entities;

namespace SelfService.Services.Profiler.MappingProfiles
{
    public partial class AutoMapperConfig
    {
        public void MapRequestActivity()
        {
            CreateMap<AddRequestActivityDto, RequestActivity>()
                .ForPath(dest => dest.ActivityUserDepartmentNameAr,
                    opt => opt.MapFrom(src => src.CacheEmployeeDto.CreatedByDepartmentNameAr))
                .ForPath(dest => dest.ActivityUserDepartmentNameEn,
                    opt => opt.MapFrom(src => src.CacheEmployeeDto.CreatedByDepartmentNameEn))
                .ForPath(dest => dest.ActivityUserJobTitleEn,
                    opt => opt.MapFrom(src => src.CacheEmployeeDto.CreatedByJobTitleEn))
                .ForPath(dest => dest.ActivityUserJobTitleAr,
                    opt => opt.MapFrom(src => src.CacheEmployeeDto.CreatedByJobTitleAr))
                .ForPath(dest => dest.ActivityUserNameAr,
                    opt => opt.MapFrom(src => src.CacheEmployeeDto.CreatedByNameAr))
                .ForPath(dest => dest.ActivityUserNameEn,
                    opt => opt.MapFrom(src => src.CacheEmployeeDto.CreatedByNameEn))
                .ForPath(dest => dest.ActivityUserEmail, opt => opt.MapFrom(src => src.CacheEmployeeDto.CreatedByEmail))
                .ForPath(dest => dest.ActivityUserEmpId, opt => opt.MapFrom(src => src.CacheEmployeeDto.CreatedByEmpId))
                .ForPath(dest => dest.ActivityEmployeeNumber, opt => opt.MapFrom(src => src.CacheEmployeeDto.CreatedByEmployeeNumber))
                .ForPath(dest => dest.ActivityUserPersonId,
                    opt => opt.MapFrom(src => src.CacheEmployeeDto.CreatedByPersonId))
                .ForMember(dest => dest.ActivityTextAr, opt => opt.MapFrom(src => src.ActivityTextAr))
                .ForMember(dest => dest.ActivityTextEn, opt => opt.MapFrom(src => src.ActivityTextEn))
                .ForMember(dest => dest.CreationDate, opt => opt.MapFrom(src => DateTime.UtcNow))
                .ForMember(dest => dest.RequestActivityTypeId, opt => opt.MapFrom(src => src.RequestActivityTypeId))
                .ForMember(dest => dest.RequestId, opt => opt.MapFrom(src => src.RequestId))
                .ForMember(dest => dest.Id, opt => opt.MapFrom(src => Guid.NewGuid()))
                .ForMember(dest => dest.RequestActivityType , opt => opt.Ignore())
                .ReverseMap();
        }
    }
}

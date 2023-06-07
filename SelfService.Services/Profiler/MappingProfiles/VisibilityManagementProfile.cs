using System;
using System.Threading;
using SelfService.Domain.DTOS.VisibilityManagement;
using SelfService.Entities.Entities;
using SelfService.Entities.Enum;
using SelfService.Services.Helpers;
using SelfService.Services.Services.VisibilityManagement;
using Youxel.Dtos;

namespace SelfService.Services.Profiler.MappingProfiles
{
    public partial class AutoMapperConfig
    {
        public void MapVisibilityManagement()
        {
            CreateMap<VisibilityValueDto, ServiceVisibilityManagement>();

            CreateMap<ServiceVisibilityManagement, VisibilityCategoryDto>()
                .ForMember(des => des.VisibilityCode,
                    opt => opt.MapFrom(src => Enum.Parse<VisibilityManagementEnum>(src.VisibilityCode)))
                .ForPath(des => des.VisibilityName,
                    opt => opt.MapFrom(src =>
                        Thread.CurrentThread.CurrentCulture.TwoLetterISOLanguageName == Language.En.ToString().ToLower()
                            ? src.VisibilityManagement.NameEn
                            : src.VisibilityManagement.NameAr))
                ;

            CreateMap<VisibilityManagement, VisibilityCategoryDto>().ForMember(des => des.VisibilityCode,
                    opt => opt.MapFrom(src => Enum.Parse<VisibilityManagementEnum>(src.Id)))
                .ForPath(des => des.VisibilityName,
                    opt => opt.MapFrom(src =>
                        Thread.CurrentThread.CurrentCulture.TwoLetterISOLanguageName == Language.En.ToString().ToLower()
                            ? src.NameEn
                            : src.NameAr))
                .AfterMap((src, dto) => dto.VisibilityValue = VisibilityStaticValues.VisibilityDefaultValue);
        }


    }
}

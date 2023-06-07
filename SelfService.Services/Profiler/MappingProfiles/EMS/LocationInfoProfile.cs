using SelfService.Integration.Repositories.EMSRepository.Dtos.Responses;
using SelfService.Services.Services.EMS.Dto;
using System.Threading;
using Youxel.Dtos;

namespace SelfService.Services.Profiler.MappingProfiles
{
    public partial class AutoMapperConfig
    {
        public void MapLocationInfo()
        {
            CreateMap<LocationInfo, GetLocationInfoDto>()
                .ForMember(dest => dest.Class, opt => opt.MapFrom(src => Thread.CurrentThread.CurrentCulture.TwoLetterISOLanguageName == Language.En.ToString().ToLower() ? src.ClassEn : src.ClassAr))
                .ForMember(dest => dest.Location, opt => opt.MapFrom(src => Thread.CurrentThread.CurrentCulture.TwoLetterISOLanguageName == Language.En.ToString().ToLower() ? src.LocationEn : src.LocationAr))
                .ForMember(dest => dest.Province, opt => opt.MapFrom(src => Thread.CurrentThread.CurrentCulture.TwoLetterISOLanguageName == Language.En.ToString().ToLower() ? src.ProvinceEn : src.ProvinceAr))
                .ForMember(dest => dest.Region, opt => opt.MapFrom(src => Thread.CurrentThread.CurrentCulture.TwoLetterISOLanguageName == Language.En.ToString().ToLower() ? src.RegionEn : src.RegionAr))
                .ReverseMap();

        }
    }
}

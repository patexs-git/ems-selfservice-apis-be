using System.Threading;
using SelfService.Entities.Entities;
using SelfService.Services.Common.Dtos;
using Youxel.Dtos;

namespace SelfService.Services.Profiler.MappingProfiles
{
    public partial class AutoMapperConfig
    {
        public void MapStatus()
        {
            CreateMap<RequestStatus, StatusDto>()
                .ForMember(dest => dest.Name , opt => opt.MapFrom(src => Thread.CurrentThread.CurrentCulture.TwoLetterISOLanguageName == Language.En.ToString().ToLower() ? src.NameEn : src.NameAr))
                .ReverseMap();

            CreateMap<RequestStatus, DropDownDto>()
                .ForMember(dest => dest.Name, opt => opt.MapFrom(src => Thread.CurrentThread.CurrentCulture.TwoLetterISOLanguageName == Language.En.ToString().ToLower() ? src.NameEn : src.NameAr))
                .ReverseMap();
        }
    }
}

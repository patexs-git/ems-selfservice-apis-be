using SelfService.Entities.Entities;
using SelfService.Services.Services.SelfServicesService.Dto;
using System.Threading;
using Youxel.Dtos;

namespace SelfService.Services.Profiler.MappingProfiles
{
    public partial class AutoMapperConfig
    {
        public void MapCommonService()
        {
            CreateMap<CommonService, CommonServiceDto>()
                .ForMember(dest => dest.Name, opt => opt.MapFrom(src => Thread.CurrentThread.CurrentCulture.TwoLetterISOLanguageName == Language.En.ToString().ToLower() ? src.NameEn : src.NameAr))
                .ReverseMap();

        }
    }
}

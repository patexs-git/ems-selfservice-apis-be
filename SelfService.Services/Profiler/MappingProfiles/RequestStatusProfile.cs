using System.Threading;
using SelfService.Entities.Entities;
using SelfService.Services.Services.RequestServices.Dto;
using Youxel.Dtos;

namespace SelfService.Services.Profiler.MappingProfiles
{
    public partial class AutoMapperConfig
    {
        public void MapRequestStatus()
        {
            CreateMap<RequestStatus, RequestStatusDto>()
                .ForPath(t=>t.Name,opt=> opt.MapFrom(src => Thread.CurrentThread.CurrentCulture.TwoLetterISOLanguageName == Language.En.ToString().ToLower() ? src.NameEn : src.NameAr))
                .ReverseMap();
        }
    }
}
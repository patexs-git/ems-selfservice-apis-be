using System.Threading;
using SelfService.Services.Common.Dtos;
using Youxel.Dtos;
using Action = SelfService.Entities.Entities.Action;

namespace SelfService.Services.Profiler.MappingProfiles
{
    public partial class AutoMapperConfig
    {
        public void MapAction()
        {
            CreateMap<Action, ActionDto>()
                .ForMember(dest => dest.Label, opt => opt.MapFrom(src => Thread.CurrentThread.CurrentCulture.TwoLetterISOLanguageName == Language.En.ToString().ToLower() ? src.LabelEn : src.LabelAr))
                .ForMember(dest => dest.ActionTakenLabel, opt => opt.MapFrom(src => Thread.CurrentThread.CurrentCulture.TwoLetterISOLanguageName == Language.En.ToString().ToLower() ? src.ActionTakenLabelEn : src.ActionTakenLabelAr))
                .ReverseMap();

        }
    }
}

using SelfService.Domain.Lookup;
using SelfService.Services.Services.TasksService.Dto;
using System.Linq;
using System.Threading;
using Youxel.Dtos;

namespace SelfService.Services.Profiler.MappingProfiles
{
    public partial class AutoMapperConfig
    {
        public void MapConsoleService()
        {
            CreateMap<ConsoleService, ConsoleServiceDto>()
                .ForMember(dest => dest.Name, opt => opt.MapFrom(src => Thread.CurrentThread.CurrentCulture.TwoLetterISOLanguageName == Language.En.ToString().ToLower() ? src.NameEn : src.NameAr))
                .ForMember(dest => dest.ConsoleRequestDtos, opt => opt.MapFrom(src => src.ConsoleRequests.Select(r => new ConsoleRequestDto
                {
                    Code = r.Code,
                    Name = Thread.CurrentThread.CurrentCulture.TwoLetterISOLanguageName == Language.En.ToString().ToLower() ? r.NameEn : r.NameAr
                })))
                .ForMember(dest => dest.ConsoleGroupDtos, opt => opt.MapFrom(src => src.ConsoleGroups.Select(g => new ConsoleGroupDto
                {
                    Code = g.Code,
                    Name = Thread.CurrentThread.CurrentCulture.TwoLetterISOLanguageName == Language.En.ToString().ToLower() ? g.NameEn : g.NameAr
                }))).ReverseMap();
        }
    }
}

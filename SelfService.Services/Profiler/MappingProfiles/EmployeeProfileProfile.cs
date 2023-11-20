using SelfService.Domain.DTO.EmployeeProfile;
using SelfService.Entities.Entities;
using SelfService.Services.Services.EmployeeProfileService.Dto;
using System.Threading;
using Youxel.Dtos;

namespace SelfService.Services.Profiler.MappingProfiles
{
    
    public partial class AutoMapperConfig
    {
        public void MapEmployeeProfile()
        {
            CreateMap<EmployeeProfile, GetEmployeeProfileDto>()
                .ForPath(dest => dest.JobGrade,
                     opt => opt.MapFrom(src =>
                        Thread.CurrentThread.CurrentCulture.TwoLetterISOLanguageName == Language.En.ToString().ToLower()
                        ? src.PayGradeEn
                        : src.PayGradeAr))
                .ForMember(dest => dest.JobCode, opt => opt.MapFrom(src => src.PositionCode))
                .ReverseMap();
            CreateMap<EmployeeProfile, EmployeeProfileAddOrEditDto>()
               .ReverseMap();
        }
    }
}

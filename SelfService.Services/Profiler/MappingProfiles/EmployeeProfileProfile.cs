using Newtonsoft.Json;
using SelfService.Domain.DTO.EmployeeProfile;
using SelfService.Domain.Lookup.EMS;
using SelfService.Entities.Entities;
using SelfService.Services.Services.EmployeeProfileService.Dto;
using System.Collections.Generic;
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
                .ForMember(dest => dest.Competency, opt => opt.MapFrom(src => src.Competency == null ? null : JsonConvert.DeserializeObject<List<CompetencyDto>>(src.Competency)))
                .ForMember(dest => dest.Education, opt => opt.MapFrom(src => src.Educations == null ? null : JsonConvert.DeserializeObject<Educations>(src.Educations)))
                .ForMember(dest => dest.Certificate, opt => opt.MapFrom(src => src.Certificate == null ? null : JsonConvert.DeserializeObject<List<Certificate>>(src.Certificate)))
                .ReverseMap();
            CreateMap<EmployeeProfile, EmployeeProfileAddOrEditDto>()
               .ReverseMap();
        }
    }
}

using Newtonsoft.Json;
using SelfService.Domain.DTO.EMSFillVacancy;
using SelfService.Domain.Lookup.EMS;
using SelfService.Entities.Entities;
using SelfService.Services.InternalServices.TemporaryAssignmentService.DTO;
using SelfService.Services.Services.JobInternal.DTO;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading;
using Youxel.Dtos;

namespace SelfService.Services.Profiler.MappingProfiles
{
    public partial class AutoMapperConfig
    {
        public void MapFillVacancy()
        {
            CreateMap<EMSMobilityFillVacancy, FillVacancyRequestDto>().ReverseMap();
            CreateMap<EMSMobilityFillVacancy, FillVacancyListDto>().ReverseMap();
            CreateMap<EMSMobilityFillVacancyCandidate, FillVacancyDetailsDto>().ReverseMap();
            CreateMap<JobVacancy, FillVacancyListDto>()
                 .ForMember(dest => dest.Title, opt => opt.MapFrom(src => Thread.CurrentThread.CurrentCulture.TwoLetterISOLanguageName == Language.En.ToString().ToLower() ? src.JobTitleEN : src.JobTitleAR))
                .ReverseMap();

            CreateMap<JobVacancy, FillVacancyDetailsDto>()
              .ForMember(dest => dest.jobfamily, opt => opt.MapFrom(src => Thread.CurrentThread.CurrentCulture.TwoLetterISOLanguageName == Language.En.ToString().ToLower() ? src.JobfamilyEN : src.JobfamilyAR))
              .ForMember(dest => dest.JobTitle, opt => opt.MapFrom(src => Thread.CurrentThread.CurrentCulture.TwoLetterISOLanguageName == Language.En.ToString().ToLower() ? src.JobTitleEN : src.JobTitleAR))
               .ForMember(dest => dest.Sector, opt => opt.MapFrom(src => Thread.CurrentThread.CurrentCulture.TwoLetterISOLanguageName == Language.En.ToString().ToLower() ? src.SectorEN : src.SectorAR))
               .ForMember(dest => dest.GeneralDepartment, opt => opt.MapFrom(src => Thread.CurrentThread.CurrentCulture.TwoLetterISOLanguageName == Language.En.ToString().ToLower() ? src.GeneralDepartmentEN : src.GeneralDepartmentAR))
               .ForMember(dest => dest.Department, opt => opt.MapFrom(src => Thread.CurrentThread.CurrentCulture.TwoLetterISOLanguageName == Language.En.ToString().ToLower() ? src.DepartmentEN : src.DepartmentAR))
                .ForMember(dest => dest.Devision, opt => opt.MapFrom(src => Thread.CurrentThread.CurrentCulture.TwoLetterISOLanguageName == Language.En.ToString().ToLower() ? src.DevisionEN : src.DevisionAR))
                            .ForMember(dest => dest.Section, opt => opt.MapFrom(src => Thread.CurrentThread.CurrentCulture.TwoLetterISOLanguageName == Language.En.ToString().ToLower() ? src.SectionEN : src.SectionAR))
                .ForMember(dest => dest.Unit, opt => opt.MapFrom(src => Thread.CurrentThread.CurrentCulture.TwoLetterISOLanguageName == Language.En.ToString().ToLower() ? src.UnitEN : src.UnitAR))
                  .ForMember(dest => dest.Status, opt => opt.MapFrom(src => Thread.CurrentThread.CurrentCulture.TwoLetterISOLanguageName == Language.En.ToString().ToLower() ? src.RequestStatus.NameEn : src.RequestStatus.NameAr))
                  .ForMember(dest => dest.Competency, opt => opt.MapFrom(src => JsonConvert.DeserializeObject<List<CompetencyDto>>(src.Competency)))
                  .ForMember(dest => dest.Educations, opt => opt.MapFrom(src => JsonConvert.DeserializeObject<List<EducationAndExperience>>(src.Educations)))


                .ReverseMap();
            CreateMap<JobVacancy, FillVacancyExportDto>()
                .ForMember(dest => dest.TitleAr, opt => opt.MapFrom(src => src.JobTitleAR))
                .ForMember(dest => dest.TitleEn, opt => opt.MapFrom(src =>  src.JobTitleEN ))
                .ForMember(dest => dest.StatusAr, opt => opt.MapFrom(src => src.RequestStatus.NameAr))
                .ForMember(dest => dest.StatusEn, opt => opt.MapFrom(src => src.RequestStatus.NameEn ))

               .ReverseMap();
            CreateMap<EMSMobilityFillVacancyCandidate, FillVacancyCandidateExportDto>().ReverseMap();

        }
    }
}

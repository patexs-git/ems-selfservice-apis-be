using Newtonsoft.Json;
using SelfService.Domain.DTO.JobVacancy;
using SelfService.Domain.Lookup.EMS;
using SelfService.Entities.Entities;
using SelfService.Services.Services.EMS.Dto;
using SelfService.Services.Services.JobInternal.DTO;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using Youxel.Dtos;

namespace SelfService.Services.Profiler.MappingProfiles
{
    public partial class AutoMapperConfig

    {
        public void JobInternalProfile()
        {
            CreateMap<JobVacancy, JobVacancyDto>()
            .ForMember(dest => dest.jobfamily, opt => opt.MapFrom(src => Thread.CurrentThread.CurrentCulture.TwoLetterISOLanguageName == Language.En.ToString().ToLower() ? src.JobfamilyEN : src.JobfamilyAR))
            .ForMember(dest => dest.JobTitle, opt => opt.MapFrom(src => Thread.CurrentThread.CurrentCulture.TwoLetterISOLanguageName == Language.En.ToString().ToLower() ? src.JobTitleEN : src.JobTitleAR))
            .ForMember(dest => dest.Sector, opt => opt.MapFrom(src => Thread.CurrentThread.CurrentCulture.TwoLetterISOLanguageName == Language.En.ToString().ToLower() ? src.SectionEN : src.SectionAR))
            .ForMember(dest => dest.GeneralDepartment, opt => opt.MapFrom(src => Thread.CurrentThread.CurrentCulture.TwoLetterISOLanguageName == Language.En.ToString().ToLower() ? src.GeneralDepartmentEN : src.GeneralDepartmentAR))
            .ForMember(dest => dest.Department, opt => opt.MapFrom(src => Thread.CurrentThread.CurrentCulture.TwoLetterISOLanguageName == Language.En.ToString().ToLower() ? src.DepartmentEN : src.DepartmentAR))
            .ForMember(dest => dest.Devision, opt => opt.MapFrom(src => Thread.CurrentThread.CurrentCulture.TwoLetterISOLanguageName == Language.En.ToString().ToLower() ? src.DevisionEN : src.DevisionAR))
            .ForMember(dest => dest.Section, opt => opt.MapFrom(src => Thread.CurrentThread.CurrentCulture.TwoLetterISOLanguageName == Language.En.ToString().ToLower() ? src.SectionEN : src.SectionAR))
            .ForMember(dest => dest.Unit, opt => opt.MapFrom(src => Thread.CurrentThread.CurrentCulture.TwoLetterISOLanguageName == Language.En.ToString().ToLower() ? src.UnitEN : src.UnitAR))
            .ForMember(dest => dest.Status, opt => opt.MapFrom(src => Thread.CurrentThread.CurrentCulture.TwoLetterISOLanguageName == Language.En.ToString().ToLower() ? src.RequestStatus.NameEn : src.RequestStatus.NameAr))
            //.ForMember(dest => dest.yearsofexperience, opt => opt.MapFrom(src => Thread.CurrentThread.CurrentCulture.TwoLetterISOLanguageName == Language.En.ToString() ? src.TotalYearsOfExperience : src.TotalYearsOfExperience))
            .ForMember(dest => dest.Competency, opt => opt.MapFrom(src => src.Competency == null ? null : JsonConvert.DeserializeObject<List<CompetencyDto>>(src.Competency).ToList()))
             .ForMember(dest => dest.education, opt => opt.MapFrom(src => src.Educations == null ? null : JsonConvert.DeserializeObject<List<EducationAndExperience>>(src.Educations).ToList()))
            .ReverseMap();

            CreateMap<JobVacancy, JobVacancyListDto>()
                        .ForMember(dest => dest.Title, opt => opt.MapFrom(src => Thread.CurrentThread.CurrentCulture.TwoLetterISOLanguageName == Language.En.ToString().ToLower() ? src.JobTitleEN : src.JobTitleAR))
                      .ForMember(dest => dest.CreatedDate, opt => opt.MapFrom(src => src.Request.CreatedDate))
                       .ForMember(dest => dest.statusAr, opt => opt.MapFrom(src => src.JobStatus.NameAr))
                       .ForMember(dest => dest.statusEn, opt => opt.MapFrom(src => src.JobStatus.NameEn))
                        //.ForMember(dest => dest.EducationNameEn, opt => opt.MapFrom(src => src.EducationNameEN))
                        // .ForMember(dest => dest.EducationNameAr, opt => opt.MapFrom(src => src.EducationNameAR))
                         .ForMember(dest => dest.statusCode, opt => opt.MapFrom(src => src.JobStatus.StatusCode));

            CreateMap<JobVacancy, EmployeeJobVacancyListDto>()
                       .ForMember(dest => dest.id, opt => opt.MapFrom(src => src.Id))
                       .ForMember(dest => dest.dateRelase, opt => opt.MapFrom(src => src.Request.CreatedDate))
                       .ForMember(dest => dest.sectorAr, opt => opt.MapFrom(src => src.SectorAR))
                       .ForMember(dest => dest.sectorEn, opt => opt.MapFrom(src => src.SectorEN))
                       .ForMember(dest => dest.jobTitleAr, opt => opt.MapFrom(src => src.JobTitleAR))
                       .ForMember(dest => dest.jobTitleEn, opt => opt.MapFrom(src => src.JobTitleEN))
                       .ForMember(dest => dest.DepartmentAR, opt => opt.MapFrom(src => src.DepartmentAR))
                       .ForMember(dest => dest.DepartmentEN, opt => opt.MapFrom(src => src.DepartmentEN))
                       .ForMember(dest => dest.Yearsofexperience, opt => opt.MapFrom(src => src.TotalYearsOfExperience))
                       .ForMember(dest => dest.RequestStatus, opt => opt.MapFrom(src => Thread.CurrentThread.CurrentCulture.TwoLetterISOLanguageName == Language.En.ToString().ToLower() ? src.RequestStatus.NameEn : src.RequestStatus.NameAr))
                       .ForMember(dest => dest.StatusCode, opt => opt.MapFrom(src => src.RequestStatus.StatusCode));

            CreateMap<JobVacancy, DepartmentDto>()
                .ForMember(dest => dest.Id, opt => opt.MapFrom(src => src.DepartmentCode))
                       .ForMember(dest => dest.NameAr, opt => opt.MapFrom(src => src.DepartmentAR))
                       .ForMember(dest => dest.NameEn, opt => opt.MapFrom(src => src.DepartmentEN))
                .ReverseMap();

            CreateMap<JobVacancy, JobTitleDto>()
               .ForMember(dest => dest.Id, opt => opt.MapFrom(src => src.Code))
                      .ForMember(dest => dest.NameAr, opt => opt.MapFrom(src => src.JobTitleAR))
                      .ForMember(dest => dest.NameEn, opt => opt.MapFrom(src => src.JobTitleEN))
               .ReverseMap();

            CreateMap<JobVacancy, PositionDto>()
              .ForMember(dest => dest.Id, opt => opt.MapFrom(src => src.Code))
                     .ForMember(dest => dest.NameAr, opt => opt.MapFrom(src => src.JobTitleAR))
                     .ForMember(dest => dest.NameEn, opt => opt.MapFrom(src => src.JobTitleEN))
              .ReverseMap();

            CreateMap<JobVacancy, LocationDto>()
              .ForMember(dest => dest.Id, opt => opt.MapFrom(src => src.LocationCode))
                     .ForMember(dest => dest.NameAr, opt => opt.MapFrom(src => src.LocationAR))
                     .ForMember(dest => dest.NameEn, opt => opt.MapFrom(src => src.LocationEN))
              .ReverseMap();

            CreateMap<JobVacancy, SectorDto>()
             .ForMember(dest => dest.Id, opt => opt.MapFrom(src => src.SectorCode))
                    .ForMember(dest => dest.NameAr, opt => opt.MapFrom(src => src.SectorAR))
                    .ForMember(dest => dest.NameEn, opt => opt.MapFrom(src => src.SectorEN))
             .ReverseMap();
            //CreateMap<ITReceiveRequestConfiguration, AddITReceiveChecklistConfigurationDto>()
            //    .ReverseMap();

            CreateMap<JobVacancy, GetJobVacancyDto>()
              .ForMember(dest => dest.JobStatusAr, opt => opt.MapFrom(src => src.JobStatus.NameAr))
              .ForMember(dest => dest.JobStatusEn, opt => opt.MapFrom(src => src.JobStatus.NameEn))
              .ForMember(dest => dest.StatusCode, opt => opt.MapFrom(src => src.Request.Status.StatusCode))
              .ForMember(dest => dest.StatusEn, opt => opt.MapFrom(src => src  .Request.Status.NameEn))
              .ForMember(dest => dest.StatusAr, opt => opt.MapFrom(src => src  .Request.Status.NameAr))
              .ForMember(dest => dest.Competency, opt => opt.MapFrom(src => src.Competency == null ? null : JsonConvert.DeserializeObject<List<CompetencyDto>>(src.Competency).ToList()))
              .ForMember(dest => dest.Education, opt => opt.MapFrom(src => src.Educations == null ? null : JsonConvert.DeserializeObject<List<EducationAndExperience>>(src.Educations).ToList()))
              .ReverseMap();
            CreateMap<JobVacancy, JobVacancyAddOrUpdateDto>()
            .ReverseMap();

            CreateMap<JobVacancy, GetJobVacancyDetailsDto>()
             .ForMember(dest => dest.JobStatusAr, opt => opt.MapFrom(src => src.JobStatus == null ? null : src.JobStatus.NameAr))
             .ForMember(dest => dest.JobStatusEn, opt => opt.MapFrom(src => src.JobStatus == null ? null : src.JobStatus.NameEn))
             .ForMember(dest => dest.PendingOnCode, opt => opt.MapFrom(src => src.RequestPendingOn == null ? null : src.RequestPendingOn.PendingOnCode))
             //.ForMember(dest => dest.NumberOfDays, opt => opt.MapFrom(src => (src.ClosingDate.Value - src.StartDate.Value).TotalDays))
             .ForMember(dest => dest.NumberOfDays, opt => opt.MapFrom(src => src.ClosingDate.HasValue && src.StartDate.HasValue ? (src.ClosingDate.Value - src.StartDate.Value).TotalDays : 0 ))
             .ReverseMap();

        }
    }
}

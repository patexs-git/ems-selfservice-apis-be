using Newtonsoft.Json;
using SelfService.Domain.DTO;
using SelfService.Domain.DTOS.JobApplication;
using SelfService.Domain.Lookup.EMS;
using SelfService.Entities.Entities;
using SelfService.Services.Services.JobApplication.Dto;
using SelfService.Services.Services.JobApplication.Dto.Interview;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using Youxel.Dtos;

namespace SelfService.Services.Profiler.MappingProfiles
{
    public partial class AutoMapperConfig
    {
        public void JobApplicationProfile()
        {
            CreateMap<JobApplication, AddJobApplicationDto>()
                    .ReverseMap();

            CreateMap<JobApplication, EmployeeProfile>()
                    .ReverseMap();

            CreateMap<RelativesDeclaration, AddRelativesDeclarationDto>()
                   .ReverseMap();

            CreateMap<JobApplication, EmployeeAppJobVacancyListDto>()
                       .ForMember(dest => dest.id, opt => opt.MapFrom(src => src.Id))
                         .ForMember(dest => dest.Code, opt => opt.MapFrom(src => src.JobVacancy.Code))
                       .ForMember(dest => dest.jobTitleAr, opt => opt.MapFrom(src => src.JobVacancy.JobTitleAR))
                       .ForMember(dest => dest.jobTitleEn, opt => opt.MapFrom(src => src.JobVacancy.JobTitleEN))
                       .ForMember(dest => dest.DepartmentAR, opt => opt.MapFrom(src => src.JobVacancy.DepartmentAR))
                       .ForMember(dest => dest.DepartmentEN, opt => opt.MapFrom(src => src.JobVacancy.DepartmentEN))
                       .ForMember(dest => dest.CreatedDate, opt => opt.MapFrom(src => src.CreatedDate))
                       .ForMember(dest => dest.RequestStatus, opt => opt.MapFrom(src => Thread.CurrentThread.CurrentCulture.TwoLetterISOLanguageName == Language.En.ToString().ToLower() ? src.RequestStatus.NameEn : src.RequestStatus.NameAr))
                       .ForMember(dest => dest.StatusCode, opt => opt.MapFrom(src => src.RequestStatus.StatusCode))
                       .ForMember(dest => dest.RequestOrder, opt => opt.MapFrom(src => src.RequestOrder))
                       .ForMember(dest => dest.Comment, opt => opt.MapFrom(src => src.JobVacancy.Comment));
            //CreateMap<JobApplication, EmployeeApplicationJobVacanciesForRecruiterResponse>()
            //          .ForMember(dest => dest.EmployeeName, opt => opt.MapFrom(src => Thread.CurrentThread.CurrentCulture.TwoLetterISOLanguageName == Language.En.ToString().ToLower() ? src.EmployeeNameEn : src.EmployeeNameAr))
            //          .ForMember(dest => dest.TieBreakScoring, opt => opt.MapFrom(src => src.TieBreakScoring))
            //          .ForMember(dest => dest.InternalJobScoring, opt => opt.MapFrom(src => src.InternalJobScoring))
            //          .ForMember(dest => dest.SpecialCaseScoring, opt => opt.MapFrom(src => src.SpecialCaseScoring));

            CreateMap<JobApplication, GetUnselectedTheHighestScoreApplicationsFromRecruiterDto>()
                .ReverseMap();

            CreateMap<JobApplication, GetJobApplicationDto>()
               .ForMember(dest => dest.Phone, opt => opt.MapFrom(src => src.EmployeeProfile.Phone))
               .ForMember(dest => dest.Email, opt => opt.MapFrom(src => src.EmployeeProfile.EmployeeEmail))
               .ForMember(dest => dest.Attachments, opt => opt.MapFrom(src => JsonConvert.DeserializeObject<List<AttachmentDto>>(src.Attachments)))
               .ForMember(dest => dest.Competency, opt => opt.MapFrom(src => src.Competency == null ? null : JsonConvert.DeserializeObject<List<CompetencyDto>>(src.Competency)))
               .ReverseMap();

            CreateMap<RelativesDeclaration, GetRelativesDeclarationDto>()
               .ReverseMap();

            CreateMap<JobApplication, JobVacancyApplicationsForRecruiterScreeningResponse>()
                .ForMember(dest => dest.InternalJobScoring, opt => opt.MapFrom(src => src.InternalJobScoring == null ? null : (double?)Math.Round((double)src.InternalJobScoring, 3)))
                .ForMember(dest => dest.SpecialCaseScoring, opt => opt.MapFrom(src => src.SpecialCaseScoring == null ? null : (double?)Math.Round((double)src.SpecialCaseScoring, 3)))
                .ForMember(dest => dest.TieBreakScoring, opt => opt.MapFrom(src => src.TieBreakScoring == null ? null : (double?)Math.Round((double)src.TieBreakScoring, 3)))
                .ReverseMap();

            CreateMap<JobApplication, JobVacancyApplicationsForRecruiterSettingInterview>()
                .ForMember(dest => dest.InternalJobScoring, opt => opt.MapFrom(src => src.InternalJobScoring == null ? null : (double?)Math.Round((double)src.InternalJobScoring, 3)))
                .ForMember(dest => dest.SpecialCaseScoring, opt => opt.MapFrom(src => src.SpecialCaseScoring == null ? null : (double?)Math.Round((double)src.SpecialCaseScoring, 3)))
                .ForMember(dest => dest.TieBreakScoring, opt => opt.MapFrom(src => src.TieBreakScoring == null ? null : (double?)Math.Round((double)src.TieBreakScoring, 3)))
                .ForMember(dest => dest.IsInterviewsDone, opt => opt.MapFrom(src => src.InterviewResult != null))
                .ForMember(dest => dest.IsAssessmentDone, opt => opt.MapFrom(src => src.AssessmentResult != null))
                .ReverseMap();

            CreateMap<JobApplicationInterview, AddJobApplicationInterviewDto>()
              .ReverseMap();

            CreateMap<JobApplicationInterview, EditJobApplicationInterviewDto>()
             .ReverseMap();

            CreateMap<JobApplicationInterview, GetJobApplicationInterviewDto>()
             .ReverseMap();

            CreateMap<JobApplicationInterviewQuestionsResult, AddJobApplicationInterviewQuestionsResultDto>()
             .ReverseMap();

            CreateMap<JobApplicationAssessmentResult, AddAssessmentResultDto>()
             .ReverseMap();

            CreateMap<JobApplication, GetJobApplicationInterviewAndAssessmentResultDto>()
              .ForMember(dest => dest.IsAssessmentDone, opt => opt.MapFrom(src => src.AssessmentResult != null))
              .ReverseMap();

            CreateMap<JobApplication, GetJobApplicationForHiringManager>()
                .ForMember(dest => dest.InternalJobScoring, opt => opt.MapFrom(src => src.InternalJobScoring == null ? null : (double?)Math.Round((double)src.InternalJobScoring, 3)))
                .ForMember(dest => dest.SpecialCaseScoring, opt => opt.MapFrom(src => src.SpecialCaseScoring == null ? null : (double?)Math.Round((double)src.SpecialCaseScoring, 3)))
                .ForMember(dest => dest.TieBreakScoring, opt => opt.MapFrom(src => src.TieBreakScoring == null ? null : (double?)Math.Round((double)src.TieBreakScoring, 3)))
                .ForMember(dest => dest.InterviewResult, opt => opt.MapFrom(src => src.InterviewResult == null ? null : (double?)Math.Round((double)src.InterviewResult, 3)))
                .ForMember(dest => dest.AssessmentResult, opt => opt.MapFrom(src => src.AssessmentResult == null ? null : (double?)Math.Round((double)src.AssessmentResult, 3)))
                .ReverseMap();

            CreateMap<JobApplication, GetJobApplicationInfoDto>()
               .ForMember(dest => dest.WebexLink, opt => opt.MapFrom(src =>
                    src.JobApplicationInterview != null ? src.JobApplicationInterview.WebexLink : null))
               .ForMember(dest => dest.InterviewTime, opt => opt.MapFrom(src =>
                    src.JobApplicationInterview != null ? (DateTime?)src.JobApplicationInterview.Date.Date + src.JobApplicationInterview.FromTime : null))
                .ForMember(dest => dest.InterviewDay, opt => opt.MapFrom(src =>
                    src.JobApplicationInterview != null ? src.JobApplicationInterview.Date.ToString("dddd") : null))
               .ReverseMap();

            CreateMap<JobApplication, GetFirstJobApplicationDto>()
                .ForMember(dest => dest.InternalJobScoring, opt => opt.MapFrom(src => src.InternalJobScoring == null ? null : (double?)Math.Round((double)src.InternalJobScoring, 3)))
                .ForMember(dest => dest.SpecialCaseScoring, opt => opt.MapFrom(src => src.SpecialCaseScoring == null ? null : (double?)Math.Round((double)src.SpecialCaseScoring, 3)))
                .ForMember(dest => dest.TieBreakScoring, opt => opt.MapFrom(src => src.TieBreakScoring == null ? null : (double?)Math.Round((double)src.TieBreakScoring, 3)))
                .ForMember(dest => dest.InterviewResult, opt => opt.MapFrom(src => src.InterviewResult == null ? null : (double?)Math.Round((double)src.InterviewResult, 3)))
                .ForMember(dest => dest.AssessmentResult, opt => opt.MapFrom(src => src.AssessmentResult == null ? null : (double?)Math.Round((double)src.AssessmentResult, 3)))
               .ReverseMap();

            CreateMap<JobApplication, GetOtherJobApplicationsDto>()
                .ForMember(dest => dest.InternalJobScoring, opt => opt.MapFrom(src => src.InternalJobScoring == null ? null : (double?)Math.Round((double)src.InternalJobScoring, 3)))
                .ForMember(dest => dest.SpecialCaseScoring, opt => opt.MapFrom(src => src.SpecialCaseScoring == null ? null : (double?)Math.Round((double)src.SpecialCaseScoring, 3)))
                .ForMember(dest => dest.TieBreakScoring, opt => opt.MapFrom(src => src.TieBreakScoring == null ? null : (double?)Math.Round((double)src.TieBreakScoring, 3)))
                .ForMember(dest => dest.InterviewResult, opt => opt.MapFrom(src => src.InterviewResult == null ? null : (double?)Math.Round((double)src.InterviewResult, 3)))
                .ForMember(dest => dest.AssessmentResult, opt => opt.MapFrom(src => src.AssessmentResult == null ? null : (double?)Math.Round((double)src.AssessmentResult, 3)))
               .ReverseMap();

            CreateMap<JobApplication, GetJobApplicationForExportationDto>()
                .ForMember(dest => dest.Phone, opt => opt.MapFrom(src => src.EmployeeProfile == null ? null : src.EmployeeProfile.Phone))
                .ForMember(dest => dest.EmployeeEmail, opt => opt.MapFrom(src => src.EmployeeProfile == null ? null : src.EmployeeProfile.EmployeeEmail))
                .ForMember(dest => dest.Yearsofexperience, opt => opt.MapFrom(src => src.EmployeeProfile == null ? null : (int?)src.EmployeeProfile.TotalYearsOfExperience))
                .ForMember(dest => dest.IsMatch, opt => opt.MapFrom(src => (src.EmployeeProfile == null || src.EmployeeProfile.EmployeesJobVacancies == null || src.EmployeeProfile.EmployeesJobVacancies.Count == 0 ||
                    src.EmployeeProfile.EmployeesJobVacancies.FirstOrDefault(ev => ev.JobVacancyId == src.JobVacancyId) == null) ? null : src.EmployeeProfile.EmployeesJobVacancies.FirstOrDefault(ev => ev.JobVacancyId == src.JobVacancyId).IsMatching))
                .ForMember(dest => dest.HasRelatives, opt => opt.MapFrom(src => src.HasRelatives ? (Thread.CurrentThread.CurrentCulture.TwoLetterISOLanguageName == Language.En.ToString().ToLower() ? "Yes" : "نعم") : (Thread.CurrentThread.CurrentCulture.TwoLetterISOLanguageName == Language.En.ToString().ToLower() ? "No" : "لا")))
              .ReverseMap();
        }
    }
}

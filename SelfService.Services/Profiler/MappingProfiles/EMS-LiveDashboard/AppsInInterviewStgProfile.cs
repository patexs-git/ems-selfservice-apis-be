using SelfService.Entities.Entities;
using SelfService.Services.Services.InternalJobLiveDashboardService.AppsInCurrentManagerApprovalStageService.Dto;
using SelfService.Services.Services.InternalJobLiveDashboardService.AppsInInterviewStageService.Dto;
using System;
using System.Collections.Generic;
using System.Text;

namespace SelfService.Services.Profiler.MappingProfiles
{
    public partial class AutoMapperConfig
    {
        public void  MapAppsInInterviewStgProfile ()
        {

            CreateMap<JobApplication, GetFilterAppsInInterviewStageRequest>()
                .ForMember(dest => dest.Position, opt => opt.MapFrom(src => src.JobVacancy.JobTitleCode))
                .ForMember(dest => dest.Location, opt => opt.MapFrom(src => src.JobVacancy.LocationCode))
                //.ForMember(dest => dest.DateOfInitaitingProcessFrom, opt => opt.MapFrom(src => src.Request.Tasks.CreatedDate))
                //.ForMember(dest => dest.DateOfInitaitingProcessTo, opt => opt.MapFrom(src => src.Request.Tasks.CreatedDate))
                .ForMember(dest => dest.Sector, opt => opt.MapFrom(src => src.JobVacancy.SectorCode))
                //.ForMember(dest => dest.RecruiterName, opt => opt.MapFrom(src => src.RecruiterNameEn))
                //.ForMember(dest => dest.RecruiterName, opt => opt.MapFrom(src => src.RecruiterNameAr))??
                //.ForMember(dest => dest.InterviewStatus, opt => opt.MapFrom(src => src.InterviewStatusId))??
                .ForMember(dest => dest.SLAStatus, opt => opt.MapFrom(src => src.SlaStatusId))
                .ReverseMap();

            CreateMap<JobApplication, ExcelReportAppsInInterviewStageRequest>()
                .ForMember(dest => dest.Position, opt => opt.MapFrom(src => src.JobVacancy.JobTitleCode))
                .ForMember(dest => dest.SectorDeputyShip, opt => opt.MapFrom(src => Convert.ToInt32(src.JobVacancy.SectorCode)))
                .ForMember(dest => dest.Location, opt => opt.MapFrom(src => src.JobVacancy.LocationCode))
                //.ForMember(dest => dest.DateOfInitaitingProcessFrom, opt => opt.MapFrom(src => src.Request.Tasks.CreatedDate))
                //.ForMember(dest => dest.DateOfInitaitingProcessTo, opt => opt.MapFrom(src => src.Request.Tasks.CreatedDate))
                .ReverseMap();
        }
    }
}

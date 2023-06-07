using SelfService.Entities.Entities;
using SelfService.Services.Services.InternalJobLiveDashboardService.AppsInRecruiterScreeningStageService.Dto;
using SelfService.Services.Services.InternalJobLiveDashboardService.JobAppsService.Dto;
using System;
using System.Collections.Generic;
using System.Text;

namespace SelfService.Services.Profiler.MappingProfiles
{
    public partial class AutoMapperConfig
    {
        public void MapAppsInRecruiterScreeningStgProfile()
        {
            CreateMap<JobApplication, ExcelReportAppsInRecruiterScreeningStgRequest>()
                .ForMember(dest => dest.Position, opt => opt.MapFrom(src => src.JobTitleEn))
                .ForMember(dest => dest.Position, opt => opt.MapFrom(src => src.JobTitleAr))
                .ForMember(dest => dest.Location, opt => opt.MapFrom(src => src.LocationId))
                .ForMember(dest => dest.ScreeningStartDateFrom, opt => opt.MapFrom(src => src.JobVacancy.EndDatePosting))
                .ForMember(dest => dest.ScreeningStartDateTo, opt => opt.MapFrom(src => src.JobVacancy.EndDatePosting))
                .ReverseMap();

            CreateMap<JobApplication, GetFilterAppsInRecruiterScreeningStgRequest>()

                  .ReverseMap();
        }
    }
}

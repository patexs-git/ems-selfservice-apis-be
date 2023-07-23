using SelfService.Entities.Entities;
using SelfService.Services.Services.InternalJobLiveDashboardService.JobAppsService.Dto;
using SelfService.Services.Services.InternalJobLiveDashboardService.OpenedVacanciesService.Dto;
using SelfService.Services.Services.InternalJobLiveDashboardService.VacanciesPostedService.Dto;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading;
using Youxel.Dtos;

namespace SelfService.Services.Profiler.MappingProfiles
{
    public partial class AutoMapperConfig
    {
        public void MapJobApplicationsProfile()
        {
            CreateMap<JobApplication, ExcelReportJobApplicationsRequest>()
                  .ForMember(dest => dest.Position, opt => opt.MapFrom(src => src.JobVacancy.Code))
                  .ForMember(dest => dest.Location, opt => opt.MapFrom(src => src.JobVacancy.LocationCode))
                  .ForMember(dest => dest.DateOfApplicationFrom, opt => opt.MapFrom(src => src.JobVacancy.EndDatePosting))
                  .ForMember(dest => dest.DateOfApplicationTo, opt => opt.MapFrom(src => src.JobVacancy.EndDatePosting))
                  .ReverseMap();

            CreateMap<JobApplication, GetFilterJobApplicationsRequest>()
                  .ForMember(dest => dest.Position, opt => opt.MapFrom(src => src.JobVacancy.Code))
                  .ForMember(dest => dest.DateOfApplicationFrom, opt => opt.MapFrom(src => src.CreatedDate))
                  .ForMember(dest => dest.DateOfApplicationTo, opt => opt.MapFrom(src => src.CreatedDate))
                  .ReverseMap();
        }
    }
}

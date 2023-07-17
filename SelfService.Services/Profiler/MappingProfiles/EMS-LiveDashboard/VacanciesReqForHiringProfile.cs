using AutoMapper;
using SelfService.Entities.Entities;
using SelfService.Services.Services.InternalJobLiveDashboardService.VacanciesRequestedForHiringService.Dto;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading;
using Youxel.Dtos;

namespace SelfService.Services.Profiler.MappingProfiles
{
    public partial class AutoMapperConfig 
    {
        public void MapVacanciesReqForHiringProfile()
        {
            CreateMap<JobVacancy, GetFilterVacanciesReqForHiringRequest>()
                .ForMember(dest => dest.Position, opt => opt.MapFrom(src => src.JobTitleCode))
                .ForMember(dest => dest.Location, opt => opt.MapFrom(src => src.LocationCode))
                .ForMember(dest => dest.Sector, opt => opt.MapFrom(src => src.SectorCode))
                .ForMember(dest => dest.DateRequestFrom, opt => opt.MapFrom(src => src.Request.CreatedDate))
                .ForMember(dest => dest.DateRequestTo, opt => opt.MapFrom(src => src.Request.CreatedDate))
                .ReverseMap();

            CreateMap<JobVacancy, ExcelReportVacanciesReqForHiringRequest>()
                .ForMember(dest => dest.Position, opt => opt.MapFrom(src => Thread.CurrentThread.CurrentCulture.TwoLetterISOLanguageName == Language.En.ToString().ToLower() ? src.JobTitleEN : src.JobTitleAR))
                .ForMember(dest => dest.Location, opt => opt.MapFrom(src => src.LocationCode))
                .ForMember(dest => dest.DateRequestFrom, opt => opt.MapFrom(src => src.Request.CreatedDate))
                .ForMember(dest => dest.DateRequestTo, opt => opt.MapFrom(src => src.Request.CreatedDate))
                .ReverseMap();
        }
    }
}

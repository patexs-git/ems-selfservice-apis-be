using AutoMapper;
using SelfService.Entities.Entities;
using SelfService.Services.Services.InternalJobLiveDashboardService.VacanciesRequestedForHiringService.Dto;
using System;
using System.Collections.Generic;
using System.Text;

namespace SelfService.Services.Profiler.MappingProfiles
{
    public partial class AutoMapperConfig 
    {
        public void MapVacanciesReqForHiringProfile()
        {
            CreateMap<JobVacancy, GetFilterVacanciesReqForHiringRequest>()
                .ForMember(dest => dest.Position, opt => opt.MapFrom(src => src.JobTitleId))
                .ForMember(dest => dest.Location, opt => opt.MapFrom(src => src.LocationId))
                .ForMember(dest => dest.Sector, opt => opt.MapFrom(src => src.SectorId))
                .ForMember(dest => dest.DateRequestFrom, opt => opt.MapFrom(src => src.Request.CreatedDate))
                .ForMember(dest => dest.DateRequestTo, opt => opt.MapFrom(src => src.Request.CreatedDate))
                .ReverseMap();

            CreateMap<JobVacancy, ExcelReportVacanciesReqForHiringRequest>()
                .ForMember(dest => dest.Position, opt => opt.MapFrom(src => src.Title))
                .ForMember(dest => dest.Location, opt => opt.MapFrom(src => src.LocationId))
                .ForMember(dest => dest.DateRequestFrom, opt => opt.MapFrom(src => src.Request.CreatedDate))
                .ForMember(dest => dest.DateRequestTo, opt => opt.MapFrom(src => src.Request.CreatedDate))
                .ReverseMap();
        }
    }
}

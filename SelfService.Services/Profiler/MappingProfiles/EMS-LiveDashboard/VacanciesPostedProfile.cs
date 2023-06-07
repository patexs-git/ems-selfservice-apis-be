using SelfService.Entities.Entities;
using SelfService.Services.Services.InternalJobLiveDashboardService.VacanciesPostedService.Dto;
using SelfService.Services.Services.InternalJobLiveDashboardService.VacanciesRequestedForHiringService.Dto;
using System;
using System.Collections.Generic;
using System.Text;

namespace SelfService.Services.Profiler.MappingProfiles
{
    public partial class AutoMapperConfig
    {
        public void MapVacanciesPostedProfile()
        {
            CreateMap<JobVacancy, GetFilterVacanciesPostedRequest>()
                .ForMember(dest => dest.Position, opt => opt.MapFrom(src => src.JobTitleId))
                .ForMember(dest => dest.Sector, opt => opt.MapFrom(src => src.SectorId))
                .ForMember(dest => dest.DateOfPostingFrom, opt => opt.MapFrom(src => src.StartDatePosting))
                .ForMember(dest => dest.DateOfPostingTo, opt => opt.MapFrom(src => src.StartDatePosting))
                .ForMember(dest => dest.DateOfCloseFrom, opt => opt.MapFrom(src => src.EndDatePosting))
                .ForMember(dest => dest.DateOfCloseTo, opt => opt.MapFrom(src => src.EndDatePosting))
                .ForMember(dest => dest.PostingStatus, opt => opt.MapFrom(src => src.JobStatusId))
                .ReverseMap();

            CreateMap<JobVacancy, ExcelReportVacanciesPostedRequest>()
                .ForMember(dest => dest.Position, opt => opt.MapFrom(src => src.Title))
                .ForMember(dest => dest.Location, opt => opt.MapFrom(src => src.LocationId))
                .ForMember(dest => dest.DateOfPostingFrom, opt => opt.MapFrom(src => src.StartDatePosting))
                .ForMember(dest => dest.DateOfPostingTo, opt => opt.MapFrom(src => src.StartDatePosting))
                .ForMember(dest => dest.DateOfCloseFrom, opt => opt.MapFrom(src => src.EndDatePosting))
                .ForMember(dest => dest.DateOfCloseTo, opt => opt.MapFrom(src => src.EndDatePosting))
                .ReverseMap();
        }
    }
}

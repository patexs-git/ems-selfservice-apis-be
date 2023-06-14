using SelfService.Entities.Entities;
using SelfService.Services.Services.AdminDashboard.Dto;
using SelfService.Services.Services.EntrancePermissionService.Dto;
using SelfService.Services.Services.InternalJobLiveDashboardService.OpenedVacanciesService.Dto;
using SelfService.Services.Services.InternalJobLiveDashboardService.VacanciesRequestedForHiringService.Dto;
using SelfService.Services.Services.ITReceiveRequestConfigurationService.Dto;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading;
using Youxel.Dtos;

namespace SelfService.Services.Profiler.MappingProfiles
{
    public partial class AutoMapperConfig
    {
        public void MapOpenedVacanciesProfile()
        {
            CreateMap<JobVacancy, GetFilterOpenedVacanciesRequest>()
                // in case send list of int 
                .ForMember(dest => dest.Position, opt => opt.MapFrom(src => src.JobTitleCode))
                .ForMember(dest => dest.Location, opt => opt.MapFrom(src => src.LocationCode))
                .ForMember(dest => dest.Sector, opt => opt.MapFrom(src => src.SectorCode))
                .ForMember(dest => dest.CreatedDateFrom, opt => opt.MapFrom(src => src.Request.CreatedDate))
                .ForMember(dest => dest.CreatedDateTo, opt => opt.MapFrom(src => src.Request.CreatedDate))
                .ReverseMap();

            #region in case send list of string 
            //    .ForMember(dest => dest.JobVacancy, opt =>
            //    opt.MapFrom(src => Thread.CurrentThread.CurrentCulture.TwoLetterISOLanguageName == Language.En.ToString().ToLower()
            //    ? src.JobfamilyEN : src.JobfamilyAR))

            //.ForMember(dest => dest.Location, opt =>
            //    opt.MapFrom(src => Thread.CurrentThread.CurrentCulture.TwoLetterISOLanguageName == Language.En.ToString().ToLower()
            //    ? src.LocationEN : src.LocationAR))

            //.ForMember(dest => dest.Sector, opt =>
            //    opt.MapFrom(src => Thread.CurrentThread.CurrentCulture.TwoLetterISOLanguageName == Language.En.ToString().ToLower()
            //    ? src.SectorEN : src.SectorAR))
            //    .ReverseMap();
            #endregion
            CreateMap<JobVacancy, ExcelReportOpenedVacanciesRequest>()
                .ForMember(dest => dest.Position, opt => opt.MapFrom(src => src.JobTitleCode))
                .ForMember(dest => dest.Location, opt => opt.MapFrom(src => src.LocationCode))
                .ForMember(dest => dest.CreatedDateFrom, opt => opt.MapFrom(src => src.Request.CreatedDate))
                .ForMember(dest => dest.CreatedDateTo, opt => opt.MapFrom(src => src.Request.CreatedDate))
                    .ReverseMap();

            //.ForMember(dest => dest.Requester, opt => opt.MapFrom(src => 
            //Thread.CurrentThread.CurrentCulture.TwoLetterISOLanguageName == Language.En.ToString().ToLower() 
            //? src.Request.CreatedByNameEn : src.Request.CreatedByNameAr))

            //.ForMember(dest => dest.Requester, opt => opt.MapFrom(src => src.Request.CreatedByEmail))
            //.ForMember(dest => dest.RequestId, opt => opt.MapFrom(src => src.Request.RequestOrder))

            //.ForMember(dest => dest.RequestStatus, opt => opt.MapFrom(src =>
            //Thread.CurrentThread.CurrentCulture.TwoLetterISOLanguageName == Language.En.ToString().ToLower()
            //? src.Request.Status.NameEn : src.Request.Status.NameAr))

            //.ForMember(dest => dest.RequestStatus, opt => opt.MapFrom(src => src.Request.Status.StatusCode))
            //.ForMember(dest => dest.Level1, opt => opt.MapFrom(src => src.Level1))
            //.ForMember(dest => dest.Level2, opt => opt.MapFrom(src => src.Level2))
            //.ForMember(dest => dest.Level3, opt => opt.MapFrom(src => src.Level3))
            //.ReverseMap();
        }
    }
}

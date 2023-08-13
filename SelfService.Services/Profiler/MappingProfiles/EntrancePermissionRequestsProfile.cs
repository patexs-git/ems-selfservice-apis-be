using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using MoreLinq;
using SelfService.Entities.Entities;
using SelfService.Services.Services.EntrancePermissionRequestCheckTimesService.Dto;
using SelfService.Services.Services.EntrancePermissionService.Dto;
using Youxel.Dtos;

namespace SelfService.Services.Profiler.MappingProfiles
{
    public partial class AutoMapperConfig
    {
        public void MapEntrancePermissionRequests()
        {
            CreateMap<EntrancePermissionRequests, PermissionRequestDto>()
                .ForPath(dest => dest.StatusName, opt => opt.MapFrom(src => Thread.CurrentThread.CurrentCulture.TwoLetterISOLanguageName == Language.En.ToString().ToLower() ? src.Status.NameEn : src.Status.NameAr))
                .ForPath(dest => dest.RequestCheckingTimes, opt => opt.MapFrom(src => src.RequestCheckingTimes.OrderByDescending(t => t.CheckInTime)))

                .ReverseMap();
            CreateMap<EntrancePermissionRequests, PermissionRequestExportExcelDto>()
                .ForPath(dest => dest.RequestId, opt => opt.MapFrom(src => src.RequestOrder))
                .ForPath(dest => dest.From, opt => opt.MapFrom(src => src.VisitDateTimeFrom))
                .ForPath(dest => dest.To, opt => opt.MapFrom(src => src.VisitDateTimeTo))
                .ForPath(dest => dest.Status, opt => opt.MapFrom(src => Thread.CurrentThread.CurrentCulture.TwoLetterISOLanguageName == Language.En.ToString().ToLower() ? src.Status.NameEn : src.Status.NameAr))
                .ReverseMap();

            CreateMap<EntrancePermissionRequestCheckTimes, RequestCheckTimesExportExcelDto>()
                .ForPath(dest => dest.RequestId, opt => opt.MapFrom(src => src.Request.RequestOrder))
                .ForPath(dest => dest.CheckInTime, opt => opt.MapFrom(src => src.CheckInTime))
                .ForPath(dest => dest.CheckOutTime, opt => opt.MapFrom(src => src.CheckOutTime))
                .ForPath(dest => dest.BuildingNumber, opt => opt.MapFrom(src => src.Request.BuildingNumber))
                .ForPath(dest => dest.CompanyName, opt => opt.MapFrom(src => src.Request.CompanyName))
                .ForPath(dest => dest.EmployeeName, opt => opt.MapFrom(src => src.Request.EmployeeName))
                .ForPath(dest => dest.FloorNumber, opt => opt.MapFrom(src => src.Request.FloorNumber))
                .ForPath(dest => dest.MobileNumber, opt => opt.MapFrom(src => src.Request.MobileNumber))
                .ForPath(dest => dest.NationalIdIqamaId, opt => opt.MapFrom(src => src.Request.NationalIdIqamaId))
                .ForPath(dest => dest.VisitorName, opt => opt.MapFrom(src => src.Request.VisitorName))
                .ForPath(dest => dest.CardNumber, opt => opt.MapFrom(src => src.CardNumber))
                .ForPath(dest => dest.Location, opt => opt.MapFrom(src => src.Request.Location))
                .ReverseMap();


            CreateMap<EntrancePermissionRequests, AddPermissionRequestDto>()
                .ReverseMap();
        }
    }
}

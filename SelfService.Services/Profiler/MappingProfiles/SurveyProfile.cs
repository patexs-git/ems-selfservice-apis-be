using System;
using System.Collections.Generic;
using System.Text;
using System.Threading;
using SelfService.Entities.Entities;
using SelfService.Services.Services.SurveysService.Dto;
using Youxel.Dtos;

namespace SelfService.Services.Profiler.MappingProfiles
{
    public partial class AutoMapperConfig
    {
        public void SurveyProfile()
        {
            CreateMap<Request, Surveys>()
                .ForMember(dest => dest.CreatedDate, opt => opt.MapFrom(src => DateTime.UtcNow))
                .ForPath(dest => dest.IsSent, opt => opt.MapFrom(src =>true))
                .ForPath(dest => dest.RequestId, opt => opt.MapFrom(src => src.Id))
                .ForPath(dest => dest.RequestOrder, opt => opt.MapFrom(src => src.RequestOrder))
                .ForPath(dest => dest.SendToEmail, opt => opt.MapFrom(src => src.CreatedByEmail))
                .ForPath(dest => dest.SendToNameAr, opt => opt.MapFrom(src => src.CreatedByNameAr))
                .ForPath(dest => dest.SendToNameEn, opt => opt.MapFrom(src => src.CreatedByNameEn))
                .ForPath(dest => dest.ServiceNameAr, opt => opt.MapFrom(src => src.Service.NameAr))
                .ForPath(dest => dest.ServiceNameEn, opt => opt.MapFrom(src => src.Service.NameEn))
                .ForPath(dest => dest.DisplayServiceNameAr, opt => opt.MapFrom(src => src.Service.DisplayNameAr))
                .ForPath(dest => dest.DisplayServiceNameEn, opt => opt.MapFrom(src => src.Service.DisplayNameEn))
                .ForPath(dest => dest.ModifiedDate, opt => opt.Ignore())
                .ReverseMap();

            CreateMap<Surveys, SurveyDto>()
                .ForMember(dest => dest.ServiceName, opt => opt.MapFrom(src => Thread.CurrentThread.CurrentCulture.TwoLetterISOLanguageName == Language.En.ToString().ToLower() ? src.ServiceNameEn : src.ServiceNameAr))
                .ForMember(dest => dest.SendToName, opt => opt.MapFrom(src => Thread.CurrentThread.CurrentCulture.TwoLetterISOLanguageName == Language.En.ToString().ToLower() ? src.SendToNameEn : src.SendToNameAr))
                .ForMember(dest => dest.StatusName, opt => opt.MapFrom(src => Thread.CurrentThread.CurrentCulture.TwoLetterISOLanguageName == Language.En.ToString().ToLower() ? src.Status.NameEn : src.Status.NameAr))
                .ForMember(dest => dest.TicketId, opt => opt.MapFrom(src =>  src.Request.ItRequestId))
                .ReverseMap();
        }
    }
  
}

using SelfService.Domain.Enum.EMS;
using SelfService.Domain.Lookup.EMS;
using SelfService.Entities.Entities;
using SelfService.Services.InternalServices.CompensationInternalService.Dto;
using SelfService.Services.InternalServices.EMSRotationRequestInternalService.Dto;
using SelfService.Services.Services.EMSRotationRequestService.Dto;
using ServiceStack;
using System;
using System.Collections.Generic;

namespace SelfService.Services.Profiler.MappingProfiles
{
    public partial class AutoMapperConfig
    {
        public void MapEMSRotationRequest()
        {
            CreateMap<EMSRotationRequest, GetRotationRequestDetailsDto>()
                .ForMember(dest => dest.RequestTypeEn, opt => opt.MapFrom(src => Enum.Parse<PlanType>(src.RequestType) == PlanType.Rotation ?
                 PlanType.Rotation.ToString() : PlanType.Swapping.ToString()))
                .ForMember(dest => dest.RequestTypeAr, opt => opt.MapFrom(src => Enum.Parse<PlanType>(src.RequestType) == PlanType.Rotation ?
                 "تدوير" : "مبادلة"))
                .ForMember(dest => dest.RotationPeriodEn, opt => opt.MapFrom(src => Enum.Parse<RotationPeriodType>(src.RotationPeriodType) == RotationPeriodType.Short ?
                 RotationPeriodType.Short.ToString() : RotationPeriodType.Long.ToString()))
                .ForMember(dest => dest.RotationPeriodAr, opt => opt.MapFrom(src => Enum.Parse<RotationPeriodType>(src.RotationPeriodType) == RotationPeriodType.Short ?
                 "قصيرة" : "طويلة"))
                .ForMember(dest => dest.Errors, opt => opt.MapFrom(src => src.Errors.FromJson<List<string>>()))
                .ReverseMap();

            CreateMap<EMSRotationCandidate, GetRotationRequestCandidateDto>()
                .ForMember(dest => dest.CurrentPositionCode, opt => opt.MapFrom(src => src.PositionCode))
                .ForMember(dest => dest.CurrentPositionTitleAr, opt => opt.MapFrom(src => src.PositionTitleAr))
                .ForMember(dest => dest.CurrentPositionTitleEn, opt => opt.MapFrom(src => src.PositionTitleEn))
                .ForMember(dest => dest.FuturePositionCode, opt => opt.MapFrom(src => src.EMSRotationCandidateDestination.PositionCode))
                .ForMember(dest => dest.FuturePositionTitleAr, opt => opt.MapFrom(src => src.EMSRotationCandidateDestination.PositionTitleAr))
                .ForMember(dest => dest.FuturePositionTitleEn, opt => opt.MapFrom(src => src.EMSRotationCandidateDestination.PositionTitleEn))
                .ForMember(dest => dest.CurrentLocationId, opt => opt.MapFrom(src => src.LocationId))
                .ForMember(dest => dest.CurrentLocationAr, opt => opt.MapFrom(src => src.LocationAr))
                .ForMember(dest => dest.CurrentLocationEn, opt => opt.MapFrom(src => src.LocationEn))
                .ForMember(dest => dest.FutureLocationId, opt => opt.MapFrom(src => src.EMSRotationCandidateDestination.LocationId))
                .ForMember(dest => dest.FutureLocationAr, opt => opt.MapFrom(src => src.EMSRotationCandidateDestination.LocationAr))
                .ForMember(dest => dest.FutureLocationEn, opt => opt.MapFrom(src => src.EMSRotationCandidateDestination.LocationEn))
                .ForMember(dest => dest.EffectiveDayAr, opt => opt.MapFrom(src => WeekDay.GetByDayOfWeek(src.EMSRotationCandidateDestination.HRBPData.FromJson<HRFutureInfoDto>().EffectiveDate.DayOfWeek).NameAr))
                .ForMember(dest => dest.EffectiveDayEn, opt => opt.MapFrom(src => WeekDay.GetByDayOfWeek(src.EMSRotationCandidateDestination.HRBPData.FromJson<HRFutureInfoDto>().EffectiveDate.DayOfWeek).NameEn))
                .ForMember(dest => dest.EffectiveDate, opt => opt.MapFrom(src => src.EMSRotationCandidateDestination.HRBPData.FromJson<HRFutureInfoDto>().EffectiveDate))
                .ForMember(dest => dest.FutureManagerId, opt => opt.MapFrom(src => src.EMSRotationCandidateDestination.HRBPData.FromJson<HRFutureInfoDto>().FutureManagerId))
                .ForMember(dest => dest.FutureManagerNameAr, opt => opt.MapFrom(src => src.EMSRotationCandidateDestination.HRBPData.FromJson<HRFutureInfoDto>().FutureManagerAr))
                .ForMember(dest => dest.FutureManagerNameEn, opt => opt.MapFrom(src => src.EMSRotationCandidateDestination.HRBPData.FromJson<HRFutureInfoDto>().FutureManagerEn))
                .ForMember(dest => dest.FutureTotalSalary, opt => opt.MapFrom(src => src.EMSRotationCandidateDestination.FutureTotalSalary))
                .ForMember(dest => dest.DidCompensationDirectorSendBack, opt => opt.MapFrom(src => src.EMSRotationCandidateDestination.DidCompensationDirectorSendBack))
                .ForMember(dest => dest.CompensationDirectorSendBackComment, opt => opt.MapFrom(src => src.EMSRotationCandidateDestination.CompensationDirectorSendBackComment))
                .ReverseMap();

            CreateMap<EMSRotationCandidate, GetHRFutureInfoDto>()
                .ForMember(dest => dest.EffectiveDate, opt => opt.MapFrom(src => src.EMSRotationCandidateDestination.HRBPData.FromJson<HRFutureInfoDto>().EffectiveDate))
                .ForMember(dest => dest.LocationId, opt => opt.MapFrom(src => src.EMSRotationCandidateDestination.HRBPData.FromJson<HRFutureInfoDto>().LocationId))
                .ForMember(dest => dest.LocationAr, opt => opt.MapFrom(src => src.EMSRotationCandidateDestination.HRBPData.FromJson<HRFutureInfoDto>().LocationAr))
                .ForMember(dest => dest.LocationEn, opt => opt.MapFrom(src => src.EMSRotationCandidateDestination.HRBPData.FromJson<HRFutureInfoDto>().LocationEn))
                .ForMember(dest => dest.FutureManagerId, opt => opt.MapFrom(src => src.EMSRotationCandidateDestination.HRBPData.FromJson<HRFutureInfoDto>().FutureManagerId))
                .ForMember(dest => dest.ReasonOfChange, opt => opt.MapFrom(src => src.EMSRotationCandidateDestination.HRBPData.FromJson<HRFutureInfoDto>().ReasonOfChange))
                .ReverseMap();

            CreateMap<EMSRotationCandidate, GetRotationCandidateDetatilsDto>()
                .ForMember(dest => dest.CurrentLocationAr, opt => opt.MapFrom(src => src.LocationAr))
                .ForMember(dest => dest.CurrentLocationEn, opt => opt.MapFrom(src => src.LocationEn))
                .ForMember(dest => dest.CurrentPositionCode, opt => opt.MapFrom(src => src.PositionCode))
                .ForMember(dest => dest.CurrentPositionTitleAr, opt => opt.MapFrom(src => src.PositionTitleAr))
                .ForMember(dest => dest.CurrentPositionTitleEn, opt => opt.MapFrom(src => src.PositionTitleEn))
                .ForMember(dest => dest.FuturePositionCode, opt => opt.MapFrom(src => src.EMSRotationCandidateDestination.PositionCode))
                .ForMember(dest => dest.FuturePositionTitleAr, opt => opt.MapFrom(src => src.EMSRotationCandidateDestination.PositionTitleAr))
                .ForMember(dest => dest.FuturePositionTitleEn, opt => opt.MapFrom(src => src.EMSRotationCandidateDestination.PositionTitleEn))
                .ForMember(dest => dest.FurureLocationAr, opt => opt.MapFrom(src => src.EMSRotationCandidateDestination.HRBPData.FromJson<HRFutureInfoDto>().LocationAr))
                .ForMember(dest => dest.FutureLocationEn, opt => opt.MapFrom(src => src.EMSRotationCandidateDestination.HRBPData.FromJson<HRFutureInfoDto>().LocationEn))
                .ForMember(dest => dest.CurrentEmployeeCompensation, opt => opt.MapFrom(src => src.CurrentCompensationData.FromJson<CurrentEmployeeCompensationDto>()))
                .ForMember(dest => dest.OldFutureEmployeeCompensation, opt => opt.MapFrom(src => src.EMSRotationCandidateDestination.OldCompensationData == null ? null : src.EMSRotationCandidateDestination.OldCompensationData.FromJson<FutureEmployeeCompensationDto>()))
                .ForMember(dest => dest.LastFutureEmployeeCompensation, opt => opt.MapFrom(src => src.EMSRotationCandidateDestination.LastCompensationData == null ? src.EMSRotationCandidateDestination.AutoCompensationData.FromJson<FutureEmployeeCompensationDto>() : src.EMSRotationCandidateDestination.LastCompensationData.FromJson<FutureEmployeeCompensationDto>()))
                .ForMember(dest => dest.DidCompensationDirectorSendBack, opt => opt.MapFrom(src => src.EMSRotationCandidateDestination.DidCompensationDirectorSendBack))
                .ForMember(dest => dest.CompensationDirectorSendBackComment, opt => opt.MapFrom(src => src.EMSRotationCandidateDestination.CompensationDirectorSendBackComment))
                .ReverseMap();

            CreateMap<EMSRotationCandidate, GetRotationCandidateCompensationDto>()
                .ForMember(dest => dest.CurrentEmployeeCompensation, opt => opt.MapFrom(src => src.CurrentCompensationData.FromJson<CurrentEmployeeCompensationDto>()))
                .ForMember(dest => dest.AutoFutureEmployeeCompensation, opt => opt.MapFrom(src => src.EMSRotationCandidateDestination.AutoCompensationData.FromJson<AutoFutureEmployeeCompensationDto>()))
                .ForMember(dest => dest.FutureEmployeeCompensation, opt => opt.MapFrom(src => src.EMSRotationCandidateDestination.LastCompensationData == null ? src.EMSRotationCandidateDestination.AutoCompensationData.FromJson<FutureEmployeeCompensationDto>() : src.EMSRotationCandidateDestination.LastCompensationData.FromJson<FutureEmployeeCompensationDto>()))
                .ReverseMap();
        }
    }
}

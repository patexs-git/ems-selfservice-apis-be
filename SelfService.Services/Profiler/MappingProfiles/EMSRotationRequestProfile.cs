using SelfService.Domain.Enum.EMS;
using SelfService.Entities.Entities;
using SelfService.Services.Services.EMSRotationRequestService.Dto;
using System;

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
                .ForMember(dest => dest.RequestTypeAr, opt => opt.MapFrom(src => Enum.Parse<RotationPeriodType>(src.RotationPeriodType) == RotationPeriodType.Short ?
                 "قصيرة" : "طويلة"))
                .ReverseMap();

        }
    }
}

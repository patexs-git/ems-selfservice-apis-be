using SelfService.Entities.Consts;
using SelfService.Entities.Entities;
using SelfService.Services.Services.SavingDeductionService.Dto;
using System;

namespace SelfService.Services.Profiler.MappingProfiles
{
    public partial class AutoMapperConfig
    {
        public void MapSavingDeduction()
        {
            CreateMap<SavingDeduction, SavingDeductionsFormDto>();
            CreateMap<SavingDeductionsFormDto, SavingDeduction>()
                .ForMember(dest => dest.EffectiveDate,
                opt => opt.MapFrom(src => DateTime.ParseExact(src.EffectiveDate, Constants.DateFormat, null)))
                .ForMember(dest => dest.SubmitionDate,
                opt => opt.MapFrom(src => DateTime.ParseExact(src.EffectiveDate, Constants.DateFormat, null)))
                .ForMember(dest => dest.InvestType, opt => opt.MapFrom(src => src.InvestType.text))
                .ForMember(dest => dest.InvestTypeId, opt => opt.MapFrom(src => src.InvestType.key))
                .ForMember(dest => dest.RatioPercentage, opt => opt.MapFrom(src => src.RatioPercentage.text));

            CreateMap<SavingDeductionDto, SavingDeduction>();
            CreateMap<SavingDeduction, SavingDeductionDto>();
        }
    }
}

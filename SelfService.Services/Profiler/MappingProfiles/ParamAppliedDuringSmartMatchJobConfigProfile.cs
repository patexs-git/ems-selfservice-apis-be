using SelfService.Entities.Entities;
using SelfService.Services.Services.ParamAppliedDuringSmartMatchJobConfigService.Dto;
using SelfService.Services.Services.SpecialCaseScoringConfigurationService.Dto;
using System;
using System.Collections.Generic;
using System.Text;

namespace SelfService.Services.Profiler.MappingProfiles
{
    public partial class AutoMapperConfig
    {
        public void MapParamAppliedDuringSmartMatchJobConfig()
        {
            CreateMap<ParamAppliedDuringSmartMatchJobConfigurations, ParamAppliedDuringSmartMatchJobConfigDto>()
                .ReverseMap();
            CreateMap<ParamAppliedDuringSmartMatchJobConfigurations, EditParamAppliedDuringSmartMatchJobConfigDto>()
                .ReverseMap();
        }
    } 
}

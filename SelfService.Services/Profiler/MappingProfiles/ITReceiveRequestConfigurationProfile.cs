using SelfService.Entities.Entities;
using SelfService.Services.Services.ITReceiveRequestConfigurationService.Dto;
using SelfService.Services.Services.SpecialCaseScoringConfigurationService.Dto;
using System;
using System.Collections.Generic;
using System.Text;

namespace SelfService.Services.Profiler.MappingProfiles
{
    public partial class AutoMapperConfig

    {
        public void ITReceiveRequestConfigurationProfile()
        {
            CreateMap<ITReceiveRequestConfiguration, ITReceiveChecklistConfigurationDto>()
                .ReverseMap();
            CreateMap<ITReceiveRequestConfiguration, AddITReceiveChecklistConfigurationDto>()
                .ReverseMap();
        }
    }
}

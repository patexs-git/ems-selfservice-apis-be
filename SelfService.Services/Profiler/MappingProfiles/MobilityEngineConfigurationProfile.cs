using SelfService.Entities.Entities;
using SelfService.Services.Services.MobilityEngineConfigurationService.DTO;
using System;
using System.Collections.Generic;
using System.Text;

namespace SelfService.Services.Profiler.MappingProfiles
{
    public partial class AutoMapperConfig
    {
        public void MapMobilityEngineConfiguration()
        {
            CreateMap<EMSMobilityEngineConfiguration, MobilityEngineConfigResponse>().ReverseMap();
            CreateMap<EMSMobilityEngineConfiguration, MobilityEngineConfigRequest>().ReverseMap();
            CreateMap<EMSMobilityEngineViolations, MobilityEngineConfigViolationsDto>().ReverseMap();
        }
    }
}

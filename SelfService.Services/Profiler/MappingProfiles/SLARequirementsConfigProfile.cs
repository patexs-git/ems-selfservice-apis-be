using SelfService.Entities.Entities;
using SelfService.Services.Services.SLARequirementsConfigService.Dto;
using System;
using System.Collections.Generic;
using System.Text;

namespace SelfService.Services.Profiler.MappingProfiles
{
    public partial class AutoMapperConfig
    {
        public void MapSLARequirementsConfig()
        {
            CreateMap<SLARequirementsConfigurations, SLARequirementsConfigDto>()
                .ReverseMap();
            CreateMap<SLARequirementsConfigurations, EditSLARequirementsConfigDto>()
                .ReverseMap();
        }

    }
  
}

using SelfService.Entities.Entities;
 using SelfService.Services.Services.TieBreakCriteriaConfig.Dto;
using System;
using System.Collections.Generic;
using System.Text;

namespace SelfService.Services.Profiler.MappingProfiles
{
    public partial class AutoMapperConfig
    {
        public void MapTieBreakCriteriaConfig()
        {
            CreateMap<TieBreakCriteriaConfigurations, TieBreakCriteriaConfigDto>()
             .ReverseMap();
            CreateMap<TieBreakCriteriaConfigurations, EditTieBreakCriteriaConfigDto>()
                .ReverseMap();

        }
    }
}

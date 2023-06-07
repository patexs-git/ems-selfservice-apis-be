using SelfService.Entities.Entities;
using SelfService.Services.Services.HandoverChecklistConfigurationService.Dto;
using System;
using System.Collections.Generic;
using System.Text;

namespace SelfService.Services.Profiler.MappingProfiles
{
    public partial class AutoMapperConfig
    {
        public void HandoverChecklistConfigurationProfile()
        {
            CreateMap<HandoverChecklistConfiguration, HandoverChecklistConfigurationDto>()
                .ReverseMap();
            CreateMap<HandoverChecklistConfiguration, AddHandoverChecklistConfigurationDto>()
                .ReverseMap();
        }
    }
}

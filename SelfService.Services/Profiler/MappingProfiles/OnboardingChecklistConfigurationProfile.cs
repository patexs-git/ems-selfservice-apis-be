using SelfService.Entities.Entities;
using SelfService.Services.Services.OnboardingChecklistConfigurationService.Dto;
using System;
using System.Collections.Generic;
using System.Text;

namespace SelfService.Services.Profiler.MappingProfiles
{
    public partial class AutoMapperConfig
    {
        public void OnboardingChecklistConfigurationProfile()
        {
            CreateMap<OnboardingChecklistConfiguration, OnboardingChecklistConfigurationDto>()
                .ReverseMap();
            CreateMap<OnboardingChecklistConfiguration, AddOnboardingChecklistConfigurationDto>()
                .ReverseMap();
        }
    }
}

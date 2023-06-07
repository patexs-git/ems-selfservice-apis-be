using SelfService.Entities.Entities;
using SelfService.Services.Services.ParamAppliedDuringSmartMatchJobConfigService.Dto;
using SelfService.Services.Services.SmartJobMatchNotificationsConfigService.Dto;
using System;
using System.Collections.Generic;
using System.Text;

namespace SelfService.Services.Profiler.MappingProfiles
{
    public partial class AutoMapperConfig
    {
        public void MapSmartJobMatchNotificationsConfigConfig()
        {
            CreateMap<SmartJobMatchingNotificationsConfigurations, SmartJobMatchNotificationsConfigDto>()
                .ReverseMap();
            CreateMap<SmartJobMatchingNotificationsConfigurations, EditSmartJobMatchNotificationsConfigDto>()
                .ReverseMap();
        }
    }
}

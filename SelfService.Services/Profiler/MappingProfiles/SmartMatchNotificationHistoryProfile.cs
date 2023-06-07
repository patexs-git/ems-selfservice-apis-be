using SelfService.Domain.DTO.SmartMatchDailyNotificationsDto;
using SelfService.Entities.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace SelfService.Services.Profiler.MappingProfiles
{
    public partial class AutoMapperConfig
    {
        public void MapSmartMatchNotificationHistory()
        {
            CreateMap<SmartMatchNotificationHistory, SmartMatchNotificationDto>()
                .ReverseMap();

        }
    }
}

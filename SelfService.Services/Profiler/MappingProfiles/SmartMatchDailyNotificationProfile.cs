using SelfService.Domain.DTO.SmartMatchDailyNotificationsDto;
using SelfService.Entities.Entities;

namespace SelfService.Services.Profiler.MappingProfiles
{
    public partial class AutoMapperConfig
    {
        public void MapSmartMatchDailyNotification()
        {
            CreateMap<SmartMatchDailyNotification, SmartMatchNotificationDto>()
                .ReverseMap();
            
        }
    }
}

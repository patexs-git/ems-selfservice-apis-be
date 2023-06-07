using System;
using System.Collections.Generic;
using System.Text;
using SelfService.Entities.Entities;
using SelfService.Services.Services.EntrancePermissionRequestCheckTimesService.Dto;

namespace SelfService.Services.Profiler.MappingProfiles
{
    public partial class AutoMapperConfig
    {
        public void MapEntrancePermissionRequestCheckTimes()
        {
            CreateMap<EntrancePermissionRequestCheckTimes, RequestCheckTimesDto>()
                .ReverseMap();
            CreateMap<EntrancePermissionRequestCheckTimes, AddRequestCheckTimesDto>()
                .ReverseMap();
        }
    }
}

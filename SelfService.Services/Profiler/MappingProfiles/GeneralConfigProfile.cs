using SelfService.Entities.Entities;
using SelfService.Services.Services.GeneralConfigService.DTO;
using System;
using System.Collections.Generic;
using System.Text;

namespace SelfService.Services.Profiler.MappingProfiles
{
    public partial class AutoMapperConfig
    {
        public void MapGeneralConfiguration()
        {
            CreateMap<GeneralConfiguration, GeneralConfigDTO>().ReverseMap();
        }
    }
}

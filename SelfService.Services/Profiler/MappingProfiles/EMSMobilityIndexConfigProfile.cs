using SelfService.Entities.Entities;
using SelfService.Services.Services.EMSMobIndexConfigService.DTO;
using System;
using System.Collections.Generic;
using System.Text;

namespace SelfService.Services.Profiler.MappingProfiles
{
    public partial class AutoMapperConfig
    {
        public void MapEMSMobilityIndexConfigProfile()
        {
            CreateMap<EMSMobilityIndexConfiguration, EMSMobIndexConfigRequest>().ReverseMap();
            CreateMap<EMSMobilityIndexConfiguration, EMSMobIndexConfigResponse>().ReverseMap();
        }
    }
}

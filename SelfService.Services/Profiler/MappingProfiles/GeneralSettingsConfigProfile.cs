using SelfService.Entities.Entities;
using SelfService.Services.Services.GeneralSettingsConfigService.Dto;
 

namespace SelfService.Services.Profiler.MappingProfiles
{
    public partial class AutoMapperConfig
    {
        public void MapGeneralSettingsConfig ()
        {
            CreateMap<GeneralSettingsConfigurations, GeneralSettingsConfigDto>()
               .ReverseMap();
            CreateMap<GeneralSettingsConfigurations, EditGeneralSettingsConfigDto>()
                .ReverseMap();
        }
    }
}


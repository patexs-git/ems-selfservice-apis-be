using SelfService.Entities.Entities;
using SelfService.Services.Services.ScoringEngineConfig.Dto;


namespace SelfService.Services.Profiler.MappingProfiles
{
    public partial class AutoMapperConfig
    {
        public void MapScoringEngineConfig()
        {
            CreateMap<ScoringEngineConfigurations, ScoringEngineConfigDto>()
               .ReverseMap();
            CreateMap<ScoringEngineConfigurations, AddScoringEngineConfigDto>()
                .ReverseMap();
            
        }
    }
}

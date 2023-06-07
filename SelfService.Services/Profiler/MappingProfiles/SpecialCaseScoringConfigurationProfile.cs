using SelfService.Entities.Entities;
using SelfService.Services.Services.SpecialCaseScoringConfigurationService.Dto;

namespace SelfService.Services.Profiler.MappingProfiles
{
    public partial class AutoMapperConfig
    {
        public void MapSpecialCaseScoringConfiguration()
        {
            CreateMap<SpecialCaseScoringConfiguration, SpecialCaseScoringConfigurationDto>()
                .ReverseMap();
            CreateMap<SpecialCaseScoringConfiguration, AddSpecialCaseScoringConfigurationDto>()
                .ReverseMap();
        }
    }
}

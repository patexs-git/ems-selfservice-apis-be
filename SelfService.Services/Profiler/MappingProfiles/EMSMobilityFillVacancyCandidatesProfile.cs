using SelfService.Entities.Entities;
using SelfService.Services.Services.EMSScoreCriteriaConfigurationService.DTO;

namespace SelfService.Services.Profiler.MappingProfiles
{
    public partial class AutoMapperConfig
    {
        public void MapEMSScoreCriteriaConfigurationProfile()
        {
            CreateMap<EMSScoreCriteriaConfiguration, AddEditCriteriaRequest>().ReverseMap();
            CreateMap<EMSScoreCriteriaConfiguration, CriteriaList>().ReverseMap();
        }
    }
}

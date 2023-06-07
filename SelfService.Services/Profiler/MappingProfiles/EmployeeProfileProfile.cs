using SelfService.Entities.Entities;
using SelfService.Services.Services.EmployeeProfileService.Dto;

namespace SelfService.Services.Profiler.MappingProfiles
{
    public partial class AutoMapperConfig
    {
        public void MapEmployeeProfile()
        {
            CreateMap<EmployeeProfile, GetEmployeeProfileDto>()
                .ReverseMap();
        }
    }
}

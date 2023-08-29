using SelfService.Integration.Repositories.EMSRepository.Dtos.Responses;
using SelfService.Services.Services.EMSRotation;

namespace SelfService.Services.Profiler.MappingProfiles
{
    public partial class AutoMapperConfig
    {
        public void MapEmployeesJobTitle()
        {
            CreateMap<EmployeesJobTitle, EmployeeJobTitleDto>()
                .ReverseMap();

        }
    }
}

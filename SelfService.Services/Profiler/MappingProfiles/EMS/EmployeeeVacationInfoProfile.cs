using SelfService.Integration.Repositories.EMSRepository.Dtos.Responses;
using SelfService.Services.Services.EMS.Dto;

namespace SelfService.Services.Profiler.MappingProfiles
{
    public partial class AutoMapperConfig
    {
        public void MapEmployeeeVacationInfo()
        {
            CreateMap<EmployeeVacationInfo, GetEmployeeeVacationInfoDto>()
                .ReverseMap();

        }
    }
}

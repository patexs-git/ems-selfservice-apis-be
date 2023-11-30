using SelfService.Entities.Entities;
using SelfService.Services.Services.EmployeeExemptionService.Dto;
using System.Threading;
using Youxel.Dtos;

namespace SelfService.Services.Profiler.MappingProfiles
{
    public partial class AutoMapperConfig
    {
        public void MapEmployeeExemptionProfile()
        {
            CreateMap<EmployeeExemption, GetEmployeeExemptionDto>()
                .ReverseMap();

            CreateMap<EmployeeExemption, GetEmployeeExemptionDetailsDto>()

                .ReverseMap();
        }
    }
}

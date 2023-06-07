using SelfService.Entities.Entities;
using SelfService.Services.Services.SpecialCircuTransferRequestService.Dto;

namespace SelfService.Services.Profiler.MappingProfiles
{
    public partial class AutoMapperConfig
    {
        public void MapSpecialCircuTransferRequest()
        {
            CreateMap<SpecialCircuTransferRequest, SpecialCircuTransferRequestDto>()
                .ReverseMap();
            CreateMap<SpecialCircuTransferRequest, AddSpecialCircuTransferRequestDto>()
                .ReverseMap();
        }//EmployeeProfileProfile
    }
}

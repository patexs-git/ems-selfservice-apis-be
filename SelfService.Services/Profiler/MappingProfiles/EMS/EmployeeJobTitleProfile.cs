using SelfService.Integration.Repositories.EMSRepository.Dtos.Responses;
using SelfService.Services.Services.EMS.Dto;

namespace SelfService.Services.Profiler.MappingProfiles
{
    public partial class AutoMapperConfig
    {
        public void MapEmployeesJobTitle()
        {
            CreateMap<EmployeesJobTitle, GetLookupDto>()
               .ForMember(dest => dest.Id, opt => opt.MapFrom(src => src.Jobcode))
               .ForMember(dest => dest.NameAr, opt => opt.MapFrom(src => src.JobTitleAr))
               .ForMember(dest => dest.NameEn, opt => opt.MapFrom(src => src.JobTitleEn))
               .ForMember(dest => dest.CostCenterId, opt => opt.Ignore())
               .ReverseMap();

        }
    }
}

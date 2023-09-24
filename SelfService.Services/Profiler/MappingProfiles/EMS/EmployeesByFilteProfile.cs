using SelfService.Integration.Repositories.EMSRepository.Dtos.Responses;
using SelfService.Services.Services.EMS.Dto;

namespace SelfService.Services.Profiler.MappingProfiles
{
    public partial class AutoMapperConfig
    {
        public void MaptEmployeeByFilter()
        {
            CreateMap<EmployeeEmployeesByFilte, GetEmployeeByFilterResponseDto>()
                .ForMember(dest => dest.FullNameAr, opt => opt.MapFrom(src => src.FirstNameAr + " " + src.MiddleNameAr + " " + src.ThirdNameAr + " " + src.LastNameAr))
                .ForMember(dest => dest.FullNameEn, opt => opt.MapFrom(src => src.FirstNameEn + " " + src.MiddleNameEn + " " + src.ThirdNameEn + " " + src.LastNameEn))
                .ReverseMap();

        }
    }
}

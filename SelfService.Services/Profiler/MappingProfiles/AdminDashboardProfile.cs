using SelfService.Entities.Entities;
using SelfService.Integration.Repositories.OracleRepository.Dtos.SpecialCircumstancesTransferRequest;
using SelfService.Services.Services.AdminDashboard.Dto;
using System.Threading;
using Youxel.Dtos;

namespace SelfService.Services.Profiler.MappingProfiles
{
    public partial class AutoMapperConfig
    {
        public void MapAdminDashboardProfile()
        {
            CreateMap<AdminDashboardRequestList, GetAdminDashboardDtoRequestListDto>()
                    .ReverseMap();

            CreateMap<AdminDashboardRequestList, AddSpecialCircumstancesTransferRequestDto>()
                    .ReverseMap();

            CreateMap<AdminDashboardRequestList, EditAdminDashboardRequestListOraDto>()
                   .ReverseMap();

            CreateMap<AdminDashboardRequestList, AddAdminDashboardRequestListDto>()
                    .ReverseMap();
            CreateMap<AdminDashboardRequestList, EditAdminDashboardRequestListDto>()
                  .ReverseMap();
            CreateMap<AdminDashboardRequestList, ExcelAdminDashboardDto>()
                  .ForMember(dest => dest.LivingWithFamily, opt => opt.MapFrom(src =>
                  src.IsLivingWithFamilyInCurrentLocation ? (Thread.CurrentThread.CurrentCulture.TwoLetterISOLanguageName == Language.En.ToString().ToLower() ? "Yes" : "نعم") :
                    (Thread.CurrentThread.CurrentCulture.TwoLetterISOLanguageName == Language.En.ToString().ToLower() ? "No" : "لا")))
                  .ReverseMap();
            CreateMap<AdminDashboardRequestList, GovExcelExportDto>()
                  .ForMember(dest => dest.LivingWithFamily, opt => opt.MapFrom(src =>
                  src.IsLivingWithFamilyInCurrentLocation ? (Thread.CurrentThread.CurrentCulture.TwoLetterISOLanguageName == Language.En.ToString().ToLower() ? "Yes" : "نعم") :
                    (Thread.CurrentThread.CurrentCulture.TwoLetterISOLanguageName == Language.En.ToString().ToLower() ? "No" : "لا")))
                  .ReverseMap();

        }
    }
}

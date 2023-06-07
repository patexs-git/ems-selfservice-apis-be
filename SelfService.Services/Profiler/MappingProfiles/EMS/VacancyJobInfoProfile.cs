using SelfService.Integration.Repositories.EMSRepository.Dtos.Responses;
using SelfService.Services.Services.EMS.Dto;
using System.Threading;
using Youxel.Dtos;

namespace SelfService.Services.Profiler.MappingProfiles
{
    public partial class AutoMapperConfig
    {
        public void MapVacancyJobInfo()
        {
            CreateMap<VacancyJobInfo, GetVacancyJobInfoDto>()
                .ForMember(dest => dest.Location, opt => opt.MapFrom(src => GetName(src.LocationAr, src.LocationEn)))
                .ForMember(dest => dest.Sector, opt => opt.MapFrom(src => GetName(src.SectorAr, src.SectorEn)))
                .ForMember(dest => dest.GeneralDepartment, opt => opt.MapFrom(src => GetName(src.GeneralDepartmentAr, src.GeneralDepartmentEn)))
                .ForMember(dest => dest.Department, opt => opt.MapFrom(src => GetName(src.DepartmentAr, src.DepartmentEn)))
                .ForMember(dest => dest.Division, opt => opt.MapFrom(src => GetName(src.DivisionAr, src.DivisionEn)))
                .ForMember(dest => dest.Section, opt => opt.MapFrom(src => GetName(src.SectionAr, src.SectionEn)))
                .ForMember(dest => dest.Unit, opt => opt.MapFrom(src => GetName(src.UnitAr, src.UnitEn)))
                .ForMember(dest => dest.Grade, opt => opt.MapFrom(src => GetName(src.GradeAr, src.GradeEn)))
                .ForMember(dest => dest.JobTitle, opt => opt.MapFrom(src => GetName(src.JobTitleAr, src.JobTitleEn)))
                .ForMember(dest => dest.ManagerName, opt => opt.MapFrom(src => GetName(src.ManagerNameAr, src.ManagerNameEn)))
                .ForMember(dest => dest.PositionName, opt => opt.MapFrom(src => GetName(src.PositionNameAr, src.PositionNameEn)))
                .ReverseMap();


        }

    }
}

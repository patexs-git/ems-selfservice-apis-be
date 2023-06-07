using SelfService.Integration.Repositories.EMSRepository.Dtos.Responses;
using SelfService.Services.Services.EMS.Dto;
using System.Threading;
using Youxel.Dtos;

namespace SelfService.Services.Profiler.MappingProfiles
{
    public partial class AutoMapperConfig
    {
        public void MapEmployeeInfo()
        {
            CreateMap<EmployeeInfo, GetEmployeeInfoDto>()
                .ForMember(dest => dest.Location, opt => opt.MapFrom(src => GetName(src.LocationAr, src.LocationEn)))
                .ForMember(dest => dest.Sector, opt => opt.MapFrom(src => GetName(src.SectorAr, src.SectorEn)))
                .ForMember(dest => dest.GeneralDepartment, opt => opt.MapFrom(src => GetName(src.GeneralDepartmentAr, src.GeneralDepartmentEn)))
                .ForMember(dest => dest.Department, opt => opt.MapFrom(src => GetName(src.DepartmentAr, src.DepartmentEn)))
                .ForMember(dest => dest.Division, opt => opt.MapFrom(src => GetName(src.DivisionAr, src.DivisionEn)))
                .ForMember(dest => dest.Section, opt => opt.MapFrom(src => GetName(src.SectionAr, src.SectionEn)))
                .ForMember(dest => dest.Unit, opt => opt.MapFrom(src => GetName(src.UnitAr, src.UnitEn)))
                .ForMember(dest => dest.Category, opt => opt.MapFrom(src => GetName(src.CategoryAr, src.CategoryEn)))
                .ForMember(dest => dest.Name, opt => opt.MapFrom(src => GetName(src.NameAr, src.NameEn)))
                .ForMember(dest => dest.Grade, opt => opt.MapFrom(src => GetName(src.GradeAr, src.GradeEn)))
                .ForMember(dest => dest.JobTitle, opt => opt.MapFrom(src => GetName(src.JobTitleAr, src.JobTitleEn)))
                .ForMember(dest => dest.LivingStatus, opt => opt.MapFrom(src => GetName(src.LivingStatusAr, src.LivingStatusEn)))
                .ForMember(dest => dest.MaritalStatus, opt => opt.MapFrom(
                    src => string.IsNullOrEmpty(src.MaritalStatusEn) ? null :
                    src.MaritalStatusEn.ToLower() == "s" ? Thread.CurrentThread.CurrentCulture.TwoLetterISOLanguageName == Language.En.ToString().ToLower() ? "Single" : "أعزب" :
                    src.MaritalStatusEn.ToLower() == "m" ? Thread.CurrentThread.CurrentCulture.TwoLetterISOLanguageName == Language.En.ToString().ToLower() ? "Married" : "متزوج" :
                    src.MaritalStatusEn.ToLower() == "d" ? Thread.CurrentThread.CurrentCulture.TwoLetterISOLanguageName == Language.En.ToString().ToLower() ? "Divorced" : "مُطلّق" :
                    src.MaritalStatusEn.ToLower() == "w" ? Thread.CurrentThread.CurrentCulture.TwoLetterISOLanguageName == Language.En.ToString().ToLower() ? "Widow" : "أرمل" :
                    string.Empty)).ReverseMap();

        }
        private string GetName (string nameAr,string nameEn){
           if( Thread.CurrentThread.CurrentCulture.TwoLetterISOLanguageName == Language.En.ToString().ToLower()) {
                return !string.IsNullOrEmpty(nameEn)?nameEn: nameAr; 
            }
            if (Thread.CurrentThread.CurrentCulture.TwoLetterISOLanguageName == Language.Ar.ToString().ToLower())
            {
                return !string.IsNullOrEmpty(nameAr) ? nameAr : nameEn;
            }
          else  return nameEn;
        }
    }
}

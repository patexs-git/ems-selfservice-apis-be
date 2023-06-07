using System.Threading;
using SelfService.Entities.Entities;
using SelfService.Services.Services.CategoryService.Dto;
using Youxel.Dtos;

namespace SelfService.Services.Profiler.MappingProfiles
{
    public partial class AutoMapperConfig
    {
        public void MapCategory()
        {
            CreateMap<Category, CategoryDto>()
                .ForMember(dest => dest.Name , opt => opt.MapFrom(src => Thread.CurrentThread.CurrentCulture.TwoLetterISOLanguageName == Language.En.ToString().ToLower() ? src.NameEn : src.NameAr))
                .ForPath(dest => dest.ParentCategory, opt => opt.MapFrom(src =>  src.Parent))
                .ReverseMap();
            CreateMap<Category, AddCategoryDto>()
                .ReverseMap();

            CreateMap<Category, SubCategoryDto>()
                .ForMember(dest => dest.Name, opt => opt.MapFrom(src => Thread.CurrentThread.CurrentCulture.TwoLetterISOLanguageName == Language.En.ToString().ToLower() ? src.NameEn : src.NameAr))
                .ForPath(dest => dest.ParentCategoryName , opt => opt.MapFrom(src => Thread.CurrentThread.CurrentCulture.TwoLetterISOLanguageName == Language.En.ToString().ToLower() ? src.Parent.NameEn : src.Parent.NameAr))
                .ReverseMap();
        }
    }
}

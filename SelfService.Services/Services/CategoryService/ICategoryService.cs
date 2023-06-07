using System;
using System.Threading.Tasks;
using SelfService.Entities.Entities;
using SelfService.Services.Services.CategoryService.Dto;
using SelfService.Services.Services.CategoryService.Dto.Parameters;
using Youxel.BaseServices;
using Youxel.BaseServices.Models;

namespace SelfService.Services.Services.CategoryService
{
    public interface  ICategoryService : ICrudService<Category , AddCategoryDto , CategoryDto>
    {
        Task<ServiceOutput> GetAllPagedAsync(BaseParam<CategoryFilter> filter);
        Task<ServiceOutput> GetAllSubCategoryPagedAsync(BaseParam<CategoryFilter> filter);
        Task<ServiceOutput> GetBySubCategoryAsync(Guid? parentCategoryId, string userEmail);
        Task<ServiceOutput> GetSubCategoriesAsync(Guid? parentCategoryId);
        Task<ServiceOutput> GetAllParentCategoriesForAdmin(bool disableTracking = false);


    }
}

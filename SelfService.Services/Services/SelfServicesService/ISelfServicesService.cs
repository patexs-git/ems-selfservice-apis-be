using System;
using System.Threading.Tasks;
using Youxel.Dtos;
using Youxel.BaseServices.Models;
using SelfService.Services.Services.SelfServicesService.Dto;
using Youxel.BaseServices;
using SelfService.Entities.Entities;
using Youxel.Pagination;

namespace SelfService.Services.Services.SelfServicesService
{
    public interface ISelfServicesService: ICrudService<Service, AddServiceDto, ServiceDto>
    {
        Task<ServiceOutput> GetServiceForm(string userEmail, Guid serviceId,bool isEditMode);
        Task<ServiceOutput> GetServiceAdditionalForm(string userEmail, Guid serviceId);
        Task<ServiceOutput> GetAllByCategoryIdAsync(string userId ,  PlatformCode platform, Guid categoryId, string userEmail);
         
        Task<ServiceOutput> GetVisibleServicesAsync(string userEmail);
        Task<ServiceOutput> IsServiceVisibleAsync(Guid id, string userEmail);
        Task<ServiceOutput> GetAllByCategoryIdInAdminAsync(string userId, PlatformCode platform, Guid categoryId);
        Task<ServiceOutput> GetAllAsync(  PlatformCode platform);
        Task<ServiceOutput> GetAllPagedAsync(  BaseParam<ServiceFilter> filter);
        Task<ServiceOutput> GetUserFavoriteServicesAsync(string userId, string userEmail);

        Task<ServiceOutput> GetSubServicesByServiceIdAsync(Guid parentServiceId, string userId,

            PlatformCode platform);

        Task<ServiceOutput> GetAllSubServicesByServiceIdAsync(Guid parentServiceId,
            PlatformCode platform);
        Task<ServiceOutput> Search(string keyword, PaginationObject paginationObject , string platform, string userEmail);
        Task<ServiceOutput> ValidateService(Guid id, PlatformCode Platform);
        Task<ServiceOutput> GetServiceStatistics(ServiceStatisticsDto dto);
        Task<ServiceOutput> ChangeServiceStatusAsync(ChangeStatusDto model);
        Task<ServiceOutput> GetParentServicesForAdmin(PlatformCode platform);
        Task<ServiceOutput> GetServiceWithRequestsCount(ServicesWithRequestCountFilterDto filter, string sortOrder);

        Task<ServiceOutput> GetServiceWithRequestsCountPaged(ServicesWithRequestCountFilterDto filter,
            int pageSize, int pageNum, string sortOrder);

        Task<ServiceOutput> ServiceSearch(string keyword, string userEmail);
        Task<ServiceOutput> GetCommonServicesAsync();
        Task<ServiceOutput> GetRoleMembers(string roleName);
        Task<ServiceOutput> CheckServiceAvailabilityAsync(Guid serviceId);
    }
}

using SelfService.Domain.DTO.AdminDashboard;
using SelfService.Entities.Entities;
using System.Collections.Generic;
using System.Threading.Tasks;
using Youxel.EntityFramework;

namespace SelfService.Domain.Abstraction
{
    public interface IAdminDashboardRequestRepository : IRepository<Entities.Entities.AdminDashboardRequestList>
    {
        Task<(int, List<AdminDashboardRequestList>)> GetAllPagedAsync(AdminDashboardRequestPaginationFilterDto filter);
        Task<(int, List<AdminDashboardRequestList>)> GetAllPagedAsyncForGovernor(AdminDashboardGovernorRequestPaginationFilterDto filter);
        Task<List<AdminDashboardRequestList>> GetAllAsyncWithFilter(AdminDashboardRequestFilterDto filter);
        Task<List<AdminDashboardRequestList>> GetAllAsyncWithFilterForGovernor(AdminDashboardGovernorRequestFilterDto filter);
        new Task<List<AdminDashboardRequestList>> GetAllAsync();
        new Task<List<AdminDashboardRequestList>> GetAllAsyncForGovernor();
        System.Threading.Tasks.Task UpdateRequestFromBPM(Request request);
        System.Threading.Tasks.Task UpdateRequestStatusFromBPM(Request request);
    }
}

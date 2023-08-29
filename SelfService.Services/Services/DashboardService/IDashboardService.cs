using System;
using System.Threading.Tasks;
using Youxel.BaseServices.Models;
using SelfService.Services.Services.DashboardService.Dto;

namespace SelfService.Services.Services.DashboardService
{
    public interface IDashboardService
    {
        Task<ServiceOutput> teamCategorizedRequests(DashboardRequestsBody DatesFromTo, string userName);
        Task<ServiceOutput> GetRequestsStatusesCounts(DashboardRequestsBody DatesFromTo, string userName);
        Task<ServiceOutput> GetMyTeamRequestsWithStatus(DashboardRequestsBody DatesFromTo, string userName);
        Task<ServiceOutput> GetMainDashboardStatistics(SelfService.Integration.Repositories.BpmRepository.Dtos.Dashboard.MainServiceSummaryDto input);
        Task<ServiceOutput> GetServicesByCatId(Guid CategoryId);
        Task<ServiceOutput> GetSubCategories(Guid CategoryId);
        Task<ServiceOutput> RequestSearch(BaseParam<RequestSearchDto> input);
        //Task<ServiceOutput> GetSubCategoryChart(MainServiceSummaryDto input);
        Task<ServiceOutput> GetMainCategoryServicesList(string userName);
        Task<ServiceOutput> GetApprovalGroups(Guid serviceId);
        Task<ServiceOutput> GetDepartmentGroupsFromKey(string key);
        Task<ServiceOutput> requestPerStatus(SelfService.Integration.Repositories.BpmRepository.Dtos.Dashboard.RequestSearchChartDto input);
        Task<ServiceOutput> GetsubCategoryChart(SelfService.Integration.Repositories.BpmRepository.Dtos.Dashboard.RequestSearchChartDto input);
        Task<ServiceOutput> GetUserAssets(string userName);
    }
}

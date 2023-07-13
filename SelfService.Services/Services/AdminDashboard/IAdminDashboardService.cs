using SelfService.Domain.DTO.AdminDashboard;
using SelfService.Integration.Repositories.OracleRepository.Dtos.SpecialCircumstancesTransferRequest;
using SelfService.Services.Services.AdminDashboard.Dto;
using System.Threading.Tasks;
using Youxel.BaseServices.Models;
using Youxel.Dtos;

namespace SelfService.Services.Services.AdminDashboard
{
    public interface IAdminDashboardService
    {
        //Task<ServiceOutput> GetAsync(string bpmTaskId, string userEmail);
        //Task<ServiceOutput> GetAllPagedAsync(BaseParam<TaskFilter> filter, string userEmail);
        //Task<ServiceOutput> ExecuteAction(ExecuteActionDto dto, string userEmail, Language languageCode);
        //Task<ServiceOutput> GetTaskAssignee(string bpmTaskId, string userEmail);
        //Task<ServiceOutput> GetTaskAssigneePortal(string bpmTaskId, bool isAssignUser, string userEmail);
        //Task<ServiceOutput> GetUserTasksAsync(string userEmail);
        Task<ServiceOutput> AddAdminDashboardRequestAsync(AddAdminDashboardRequestListDto model, string userEmail, Language languageCode);
        Task<ServiceOutput> EditAdminDashboardRequestAsync(EditAdminDashboardRequestListDto model);
        Task<ServiceOutput> GetAllRequestItems(AdminDashboardRequestPaginationFilterDto model);
        Task<ServiceOutput> GetAllRequestItemsGoverner(AdminDashboardGovernorRequestPaginationFilterDto model);
        /// <summary>
        /// Export Excel Sheet Requests For Admin
        /// </summary>
        /// <param name="filter"></param>
        /// <returns></returns>
        Task<ServiceOutput> ExportRequestsForAdminDashboard(AdminDashboardRequestFilterDto filter);
        Task<ServiceOutput> GetStatistics();
        Task<ServiceOutput> GetStatisticsForGovernor();
        Task<ServiceOutput> GovExcelExportWithFilter(AdminDashboardGovernorRequestFilterDto filter);
        Task<ServiceOutput> UpdateScoreForAdminDashboardRequestAsync(UpdateScoreForSpecialCircumstancesTransferRequestDto dto);
    }
}

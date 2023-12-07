using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using SelfService.Domain.DTO;
using SelfService.Domain.DTO.UserDetails;
using SelfService.Integration.Repositories.BpmCandidatesFillingVacancy;
using SelfService.Integration.Repositories.BpmRepository.Dtos.AddComment;
using SelfService.Integration.Repositories.BpmRepository.Dtos.CompleteTask;
using SelfService.Integration.Repositories.BpmRepository.Dtos.Dashboard;
using SelfService.Integration.Repositories.BpmRepository.Dtos.DelegateTask;
using SelfService.Integration.Repositories.BpmRepository.Dtos.GetDelegatedTasks;
using SelfService.Integration.Repositories.BpmRepository.Dtos.GetMyTasks;
using SelfService.Integration.Repositories.BpmRepository.Dtos.GetTasksByRequest;
using SelfService.Integration.Repositories.BpmRepository.Dtos.InitiateRequest;
using SelfService.Integration.Repositories.BpmRepository.Dtos.ReopenRequest;
using SelfService.Integration.Repositories.BpmRepository.Dtos.RoleMembers;
using SelfService.Integration.Repositories.BpmRepository.Dtos.TaskAssignee;
using SelfService.Integration.Repositories.BpmRepository.Dtos.TerminateProcess;
using SelfService.Integration.Repositories.BpmRepository.Dtos.ValidateTaskOwner;
using Youxel.Dtos;

namespace SelfService.Integration.Repositories.BpmRepository
{
    public interface IBpmRepository
    {
        Task<bool> InitiateBpmRequest(Entities.Entities.Service service,
            UserProfileDto userDetails, Language lang, InitiateRequestPayload payload , string requestOrder,bool isResubmit,string requestedBy, OnBehalf onGstcBehalf = null);

        Task<bool> InitiateEmsBpmRequest(Entities.Entities.Service service,
            UserProfileDto userDetails, Language lang, InitiateRequestPayload payload, string requestOrder, bool isResubmit, string requestedBy);

        Task<int> GetTotalBpmTasks(List<string> userEmails, Language lang);
        Task<(BpmTasks , int)> GetBpmTasks(List<string> userEmails, Language lang, int? startIndex, int? endIndex);
        Task<GetDelegatedTasksRs> GetDelegatedTasks(GetDelegatedTasksBody dto);
        Task<GetTaskAssigneeResponse> GetTaskAssignee(string taskId, Language lang, string userEmail);
        Task<BpmRequestTasks> GetTasksCountByRequestId(string userEmail , string requestId);
        Task<bool> DelegateTask(DelegateTaskBody body);

        Task<bool> CompleteTask(CompleteTaskBody completeTaskBody, string requestId, InitiateRequestPayload payload);

        Task<bool> TerminateProcess(TerminateProcessBody terminateProcessBody, string requestOrder);
        Task<bool> ReopenRequest(ReopenRequestBody reopenRequestBody, string requestId);
        Task<bool> AddCommentToRemdySystem(AddBpmRequestCommentBody dto , string requestId);

        ProvisionServiceRq PrepareInitiateBpmRequestDto(InitiateRequestPayload payload, Entities.Entities.Service service,
            UserProfileDto userDetails, Language lang, string requestOrder, bool isResubmit, string requestedBy, OnBehalf onGstcBehalf = null);

        Task<(BpmTasks, int)> GetBpmTasks(List<string> userEmails);
        Task<GetRoleMembersResponse> GetRoleMembers(string roleName);
        Task<bool> GetPrivateCommentsaAailabilityPerUser(string userName);
        Task<DashboardCategoriesPerManagerUser> GetMainCategoryServicesList(DashboardUserBody requestsBody);
        Task<DashboardRolesResponse> GetRolesPerService(DashboardRolesRequest requestsBody);
        Task<GetDepartmentGroupFromKeyResponse> GetDepartmentGroupsfromKey(DepartmentGroupsfromKeyInput requestsBody);
        Task<DashboardCategorizedResponse> GetUsersRequestsCategorized(DashboardRequestsBody requestsBody);

        Task<DashboardRequestsStatusesCountsResponse> GetRequestsStatusesCounts(DashboardRequestsBody requestsBody);
        Task<DashboardRequestsPerTeamResponse> GetMyTeamRequestsWithStatus(DashboardRequestsBodyWithStatusId requestsBodyWithStatusId);
        Task<Integration.Repositories.BpmRepository.Dtos.Dashboard.SubCategoryChartFromBpm> subCategoryChart(SelfService.Integration.Repositories.BpmRepository.Dtos.Dashboard.RequestSearchChartDto input);
        Task<VPDashboardRequestsStatusesCountsResponse_Chart> requestPerStatus(SelfService.Integration.Repositories.BpmRepository.Dtos.Dashboard.RequestSearchChartDto input);
        Task<VPDashboardRequestsStatusesCountsResponse> GetMainDashboardStatistics(MainServiceSummaryDto input);
        Task<GetTaskAssigneeResponse> GetTasksListAssignee(List<string> parallelTasks, Language language, string userEmail);
        Task<bool> HoldResumeTask(CompleteTaskBody completeTaskBody, string requestId, InitiateRequestPayload payload);
        Task<BpmCandidatesFillingVacancyResponse> BpmCandidatesFillingVacancy(BpmCandidatesFillingVacancyReq requestsBody);
        Task<BpmCandidatesFillingVacancyResponse> BpmCandidatesFillingVacancyByFileEmpIds(BpmCandidatesFillingVacancyByEmpIdsReq requestsBody);
        Task<bool> ValidateTaskOwner(ValidateTaskOwnerBody validateTaskOwnerBody);
    }
}

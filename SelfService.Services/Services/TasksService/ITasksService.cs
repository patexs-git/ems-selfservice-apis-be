using System.Threading.Tasks;
using Youxel.Dtos;
using SelfService.Services.Services.TasksService.Dto;
using SelfService.Services.Services.TasksService.Dto.Bpm;
using Youxel.BaseServices.Models;
using SelfService.Services.Common.Dtos;
using System;
using System.Collections.Generic;
using SelfService.Services.Services.TasksService.Dto.EMSTasks;

namespace SelfService.Services.Services.TasksService
{
   public interface ITasksService
    {
        Task<ServiceOutput> GetAsync(string bpmTaskId, string userEmail);
        Task<ServiceOutput> GetAllPagedAsync(BaseParam<TaskFilter> filter , string userEmail);
        Task<ServiceOutput> GetAllPagedAsync(BaseParam<EmployeeTasksFilter> filter,string userEmail);
        Task<ServiceOutput> ExecuteAction(ExecuteActionDto dto, string userEmail,  Language languageCode);
        Task<ServiceOutput> ExecuteActionFromBpm(ExecuteActionFromBpmDto dto, string userEmail, Language languageCode);

        Task<ServiceOutput> ExecuteMultipleAction(ExecuteMultipleActionDto dto, string userEmail,  Language languageCode);
        Task<ServiceOutput> ExecuteMultipleActionsWithComments(ExecuteMultipleActionswithCommentDto dto, string userEmail, Language languageCode);
        Task<bool> AddTask(BpmAddTaskDto dto);
        Task<object> AddSystemTask(BpmAddSystemTaskDto dto);
        Task<ServiceOutput> GetTaskAssignee(string bpmTaskId, string userEmail);
        Task<ServiceOutput> GetTaskAssigneePortal(string bpmTaskId,bool isAssignUser, string userEmail);
        Task<ServiceOutput> GetUserTasksAsync(string userEmail);
        Task<ServiceOutput> ExecuteAction(ExecuteActionOnTasksDto dto, string userEmail, Language languageCode);
        Task<ServiceOutput> GetPreviousActions(String RequestId);
         Task<ServiceOutput> GetPreviousActionsForDeviceRequest(string From, string To,string Language);
        Task<ServiceOutput> GetLastTask(String RequestId);
        Task<ServiceOutput> UpdateTaskImportance(UpdateTaskImportanceDto dto);
        Task<ServiceOutput> UpdateTaskActions(TaskActionsUpdate dto);
        Task<object> GetAddtionalFormDataFromTask(GetAddtionalFormDataFromTaskDto Dto);
        Task<List<object>> GetPayrollAddtionalFormDataFromTask(GetAddtionalFormDataFromTaskDto Dto);
        Task<ServiceOutput> ExecuteActionForRequests(ExecuteActionForRequestsDto dto, string userEmail, Language languageCode);
        Task<ServiceOutput> ExecuteActionOnSpecialCircumstancesTransferRequest(ExecuteActionDto dto, string userEmail, Language languageCode);
        Task<ServiceOutput> ExecuteActionJobInternal(ExecuteActionDto dto, string userEmail, Language languageCode);
        Task<ServiceOutput> ExecuteActionOnJobApplicationRequest(ExecuteActionDto dto, string userEmail, Language languageCode);
        Task<ServiceOutput> GetPreviousActionsForEndServiceRequest(string FormCode, string From, string To, string Language);
        Task<ServiceOutput> CompleteTaskForSlaValidations(ChangeStatusForSlaValidationsDto dto);
        Task<ServiceOutput> ExecuteActionProcessTransfer(ExecuteActionDto dto, string userEmail, Language languageCode);
        Task<ServiceOutput> ExecuteActionExceptionalTransfer(ExecuteActionDto dto, string userEmail, Language languageCode);
        Task<ServiceOutput> ExecuteActionRotationExtentionProcess(ExecuteActionDto dto, string userEmail, Language languageCode);
        Task<ServiceOutput> ExecuteActionFillVacancy(ExecuteActionDto dto, string userEmail, Language languageCode);
        Task<ServiceOutput> GetAllEMSTasksAsync(BaseParam<EmployeeEMSTasksFilter> filter, string userEmail);
        Task<ServiceOutput> GetPreviousActionsForJobOffer(string FormCode, string From, string To, string Language, string RequestNumber);

        Task<ServiceOutput> ExecuteActionOnRotation(ExecuteActionDto dto, string userEmail, Language languageCode);
        Task<ServiceOutput> ExecuteActionHandOver(ExecuteActionDto dto, string userEmail, Language languageCode);
        Task<ServiceOutput> GetBpmTasksBasedOnRequesterOrder(List<string> RequesterOrders);
        Task<ServiceOutput> GetAdditionalDataEditableLevel(Guid requestId, string userId);
        Task<ServiceOutput> GetEMSPreviousActions(Guid requestId, string userEmail = null);
    }
}

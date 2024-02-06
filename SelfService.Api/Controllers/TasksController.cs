using System.Threading.Tasks;
using Youxel;
using Youxel.Dtos.RequestAndResponse;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using SelfService.Services.Services.TasksService;
using SelfService.Services.Services.TasksService.Dto;
using SelfService.Services.Services.TasksService.Dto.Bpm;
using System;
using System.Threading.Tasks;
using Youxel;
using Youxel.BaseServices.Models;
using Youxel.Dtos.RequestAndResponse;
using Youxel.Responses;
using System;
using DocumentFormat.OpenXml.Office2010.ExcelAc;
using System.Collections.Generic;
using SelfService.Services.Services.TasksService.Dto.EMSTasks;

namespace SelfService.Api.Controllers
{
    /// <summary>
    /// Task Controller
    /// </summary>
    [Route("Api/[Controller]")]
    [Authorize]
    [ApiController]
    public class TasksController : IJusoorController
    {
        private readonly ITasksService _tasksService;
        private readonly IConfiguration _configuration;

        /// <inheritdoc />
        public TasksController(ITasksService tasksService, IConfiguration configuration)
        {
            _tasksService = tasksService;
            _configuration = configuration;
        }

        /// <summary>
        ///Get Request Details for Specific Request in User Inbox (Portal JWT - Calling BPM to Check if the User Authorized)
        /// </summary>
        /// <param name="bpmTaskId"></param>
        /// <returns></returns>
        /// [Authorize(Policy = "HasTask")]
        ///Comment (Policy = "HasTask")  as discussed with BPM Team to allow task owner and delegation to see task "will apply check is this user delegated or not" 
        [HttpGet("GetById/{bpmTaskId}")]
        public async Task<IActionResult> GetAsync(string bpmTaskId)
        {
            var userEmail = GetUserClaimByValue("user");

            userEmail = userEmail + _configuration["MailDomainName"]; ;

            var taskDetails = await _tasksService.GetAsync(bpmTaskId, userEmail);

            if (taskDetails == null)
            {
                return InternalError("You are not authorized to view this request", "ERR_Internal_031");
            }
            return Ok(new ApiResponse(taskDetails));
        }

        /// <summary>
        /// Calling BPM to get the Task Assignee By activeBpmTaskId (Admin JWT)
        /// </summary>
        /// <param name="bpmTaskId"></param>
        /// <returns></returns>
        [HttpGet("GetTaskAssignee/{bpmTaskId}")]
        public async Task<IActionResult> GetTaskAssigneeAsync(string bpmTaskId)
        {
            var useName = GetUserClaimByValue("user");
            var userEmail = useName + _configuration["MailDomainName"]; ;
            var result = await _tasksService.GetTaskAssignee(bpmTaskId, userEmail);
            return Ok(new ApiResponse(result));
        }
        /// <summary>
        /// Calling BPM to get the Task Assignee By activeBpmTaskId (Portal JWT)
        /// </summary>
        /// <param name="bpmTaskId"></param>
        /// <param name="isAssignUser"></param>
        /// <returns></returns>
        [HttpGet("task-assignee/{bpmTaskId}")]
        public async Task<IActionResult> GetTaskAssigneePortalAsync(string bpmTaskId, bool isAssignUser)
        {
            var useName = GetUserClaimByValue("user");
            var userEmail = useName + _configuration["MailDomainName"];
            var result = await _tasksService.GetTaskAssigneePortal(bpmTaskId, isAssignUser, userEmail);
            return Ok(new ApiResponse(result));
        }
        [Authorize(AuthenticationSchemes = "BasicAuthentication")]
        [ProducesResponseType(typeof(GenericGlobalResponse<object>), 200)]
        [HttpGet("GetTaskOwner/{bpmTaskId}")]
        public async Task<IActionResult> GetTaskOwnerAsync(string bpmTaskId, bool isAssignUser)
        {
            var result = await _tasksService.GetTaskAssigneePortal(bpmTaskId, isAssignUser, string.Empty);
            return Ok(new ApiResponse(result));
        }
        /// <summary>
        /// Calling BPM to Get User Inbox (Portal JWT)
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        [HttpPost("GetAllPaged")]
        public async Task<IActionResult> GetAllPaged([FromBody] BaseParam<TaskFilter> model)
        {
            var userEmail = GetUserClaimByValue("user");
            userEmail = userEmail + _configuration["MailDomainName"]; ;
            var tasksList = await _tasksService.GetAllPagedAsync(model, userEmail);
            return Ok(new ApiResponse(tasksList));
        }
        /// <summary>
        /// Calling BPM to Get Users Tasks (Portal JWT)
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        [HttpPost("GetAllTasksPaged")]
        public async Task<IActionResult> GetAllTasksPaged([FromBody] BaseParam<EmployeeTasksFilter> model)
        {
            var useName = GetUserClaimByValue("user");
            var userEmail = useName + _configuration["MailDomainName"];
            var tasksList = await _tasksService.GetAllPagedAsync(model, userEmail);
            return Ok(new ApiResponse(tasksList));
        }
        /// <summary>
        /// Used in Dashboard to get Requests that Waiting Approval to Draw the Chart (Portal JWT - Calling BPM)
        /// </summary>
        /// <returns></returns>
        [HttpGet("GetUserTasksAsync")]
        public async Task<IActionResult> GetUserTasksAsync()
        {
            var userEmail = GetUserClaimByValue("user");
            userEmail = userEmail + _configuration["MailDomainName"]; ;
            var result = await _tasksService.GetUserTasksAsync(userEmail);
            return Ok(new ApiResponse(result));
        }

        /// <summary>
        /// Used By BPM to Notify self-service backend that a human task is Queued (Basic Authorization)
        /// </summary>
        /// <param name="dto"></param>
        /// <returns></returns>
        [HttpPost("AddTask")]
        [Authorize(AuthenticationSchemes = "BasicAuthentication")]
        [ProducesResponseType(typeof(GenericGlobalResponse<object>), 200)]
        public async Task<IActionResult> AddTask([FromBody] BpmAddTaskDto dto)
        {
            return Success(await _tasksService.AddTask(dto));
        }

        /// <summary>
        /// Used By BPM to Notify self-service backend that a human task is Queued (Basic Authorization)
        /// </summary>
        /// <param name="RequestId"></param>
        /// <returns></returns> 
        [HttpGet("GetPreviousActions/{RequestId}")]
        [Authorize(AuthenticationSchemes = "BasicAuthentication")]
        [ProducesResponseType(typeof(GenericGlobalResponse<object>), 200)]
        public async Task<IActionResult> GetPreviousActions(string RequestId)
        {
            return Success(await _tasksService.GetPreviousActions(RequestId));
        }
        /// <summary>
        /// Used By BPM to Notify self-service backend that a human task is Queued (Basic Authorization)
        /// </summary>
        /// <param name="RequestId"></param>
        /// <returns></returns> 
        [HttpGet("GetPreviousActionsForDeviceRequest")]
        [Authorize(AuthenticationSchemes = "BasicAuthentication")]
        [ProducesResponseType(typeof(GenericGlobalResponse<object>), 200)]
        public async Task<IActionResult> GetPreviousActionsForDeviceRequest(string From, string To, string Lang)
        {
            return Success(await _tasksService.GetPreviousActionsForDeviceRequest(From, To, Lang));
        }
        /// <summary>
        /// Used By BPM to Notify self-service backend that a human task is Queued (Basic Authorization)
        /// </summary>
        /// <param name="FromCode"></param>
        /// <returns></returns> 
        [HttpGet("GetPreviousActionsForEndOfServiceRequest")]
        [Authorize(AuthenticationSchemes = "BasicAuthentication")]
        [ProducesResponseType(typeof(GenericGlobalResponse<object>), 200)]
        public async Task<IActionResult> GetPreviousActionsForEndOfServiceRequest(string FromCode, string From, string To, string Lang)
        {
            return Success(await _tasksService.GetPreviousActionsForEndServiceRequest(FromCode, From, To, Lang));
        }
        [HttpGet("GetPreviuosActionForJobOffer")]
        [Authorize(AuthenticationSchemes = "BasicAuthentication")]
        [ProducesResponseType(typeof(GenericGlobalResponse<object>), 200)]
        public async Task<IActionResult> GetPreviuosActionForJobOffer(string FromCode, string From, string To, string Lang, string RequestNumber)
        {
            return Success(await _tasksService.GetPreviousActionsForJobOffer(FromCode, From, To, Lang, RequestNumber));
        }
        /// <summary>
        /// Used By BPM to Notify self-service backend that a human task is Queued (Basic Authorization)
        /// </summary>
        /// <param name="RequestId"></param>
        /// <returns></returns> 
        [HttpGet("GetLastAction/{RequestId}")]
        [Authorize(AuthenticationSchemes = "BasicAuthentication")]
        [ProducesResponseType(typeof(GenericGlobalResponse<object>), 200)]
        public async Task<IActionResult> GetLastAction(String RequestId)
        {
            return Success(await _tasksService.GetLastTask(RequestId));

        }

        /// <summary>
        /// Used By BPM to Notify self-service backend that the request is updated due to BPM System Task (Basic Authorization)
        /// </summary>
        /// <param name="dto"></param>
        /// <returns></returns>
        /// 
        [HttpPost("AddSystemTask")]
        [Authorize(AuthenticationSchemes = "BasicAuthentication")]
        [ProducesResponseType(typeof(GenericGlobalResponse<object>), 200)]

        public async Task<IActionResult> AddSystemTask([FromBody] BpmAddSystemTaskDto dto)
        {
            return Success(await _tasksService.AddSystemTask(dto));
        }

        /// <summary>
        /// Execute Action on Opened Task like (Approve , Reject ,,etc)  (Portal JWT)
        /// </summary>
        /// <param name="dto"></param>
        /// <returns></returns>
        //[Authorize]
        [HttpPost("ExecuteAction")]
        public async Task<IActionResult> ExecuteAction([FromBody] ExecuteActionDto dto)
        {
            var userEmail = GetUserClaimByValue("user");
            userEmail = userEmail + _configuration["MailDomainName"];
            var ex = await _tasksService.ExecuteAction(dto, userEmail, Language);
            return Ok(new ApiResponse(ex));
        }

        /// <summary>
        /// Execute Action on Opened Task like (Approve , Reject ,,etc)  (From Bpm Basic Auth)
        /// </summary>
        /// <param name="dto"></param>
        /// <returns></returns>
        [HttpPost("ExecuteMultipleActionsFromBpm")]
        [Authorize(AuthenticationSchemes = "BasicAuthentication")]
        public async Task<IActionResult> ExecuteMultipleActionsFromBpm([FromBody] List<ExecuteActionDto> dto)
        {
            var userEmail = "";
            var response = new List<ServiceOutput>();
            var ex = new ServiceOutput();
            for (int i = 0; i < dto.Count; i++)
            {
                userEmail = dto[i].UserComment;
                dto[i].UserComment = "Automatic Approved By System On Behalf of  " + dto[i].UserComment;
                try
                {
                    ex = await _tasksService.ExecuteAction(dto[i], userEmail, Language);
                    ex.MessageCode = dto[i].BpmTaskId;
                    response.Add(ex);
                }
                catch (Exception ex2)
                {
                    ex.MessageCode = dto[i].BpmTaskId;
                    ex.MessageCode = ex.MessageCode + ";" + ex2.Message;
                    response.Add(ex);
                }
            }


            return Ok(response);
        }

        [HttpPost("ExecuteActionFromBpm")]
        [Authorize(AuthenticationSchemes = "BasicAuthentication")]

        public async Task<IActionResult> ExecuteActionFromBpm([FromBody] ExecuteActionFromBpmDto dto)
        {
            //var userEmail = GetUserClaimByValue("user");
            //userEmail = userEmail + _configuration["MailDomainName"];
            var ex = await _tasksService.ExecuteActionFromBpm(dto, dto.UserEmail, Language);
            return Ok(new ApiResponse(ex));
        }

        /// <summary>
        /// Execute Action On Task For Special Circumstances Transfer Request
        /// </summary>
        /// <param name="dto"></param>
        /// <returns></returns>
        //[Authorize]
        [HttpPost("execute-action-on-special-circumstances-transfer-request")]
        public async Task<IActionResult> ExecuteActionOnSpecialCircumstancesTransferRequest([FromBody] ExecuteActionDto dto)
        {
            var userEmail = GetUserClaimByValue("user");
            userEmail = userEmail + _configuration["MailDomainName"]; ;
            var ex = await _tasksService.ExecuteActionOnSpecialCircumstancesTransferRequest(dto, userEmail, Language);
            return Ok(new ApiResponse(ex));
        }

        /// <summary>
        /// Execute Multiple Action on Opened Task like (Approve , Reject ,,etc)  (Portal JWT)
        /// </summary>
        /// <param name="dto"></param>
        /// <returns></returns>
        //[Authorize]
        [HttpPost("ExecuteMultipleAction")]
        public async Task<IActionResult> ExecuteMultipleAction([FromBody] ExecuteMultipleActionDto dto)
        {
            var userEmail = GetUserClaimByValue("user");
            userEmail = userEmail + _configuration["MailDomainName"]; ;
            var ex = await _tasksService.ExecuteMultipleAction(dto, userEmail, Language);
            return Ok(new ApiResponse(ex));
        }

        /// <summary>
        /// Execute Multiple Action on Opened Task like (Approve , Reject ,,etc)  (Basic Auth)
        /// </summary>
        /// <param name="dto"></param>
        /// <returns></returns>
        [Authorize(AuthenticationSchemes = "BasicAuthentication")]
        [HttpPost("ExecuteMultipleTasks")]
        public async Task<IActionResult> ExecuteMultipleTasks([FromBody] ExecuteMultipleTasksDto dto)
        {
            var payload = new ExecuteMultipleActionDto()
            {
                ActionId = dto.ActionId,
                IsOwner = dto.IsOwner,
                BpmTaskIds = dto.BpmTaskIds
            };
            var ex = await _tasksService.ExecuteMultipleAction(payload, dto.UserMail, Language);
            return Ok(new ApiResponse(ex));
        }
        
        /// <summary>
        /// Execute Multiple Action on Opened Task like (Approve , Reject ,,etc)  (Basic Auth)
        /// </summary>
        /// <param name="dto"></param>
        /// <returns></returns>
        [Authorize(AuthenticationSchemes = "BasicAuthentication")]
        [HttpPost("ExecuteMultipleTasksWithComment")]
        public async Task<IActionResult> ExecuteMultipleTasks([FromBody] ExecuteMultipleTasksWithCommentDto dto)
        {
            var payload = new ExecuteMultipleActionswithCommentDto()
            {
                ActionId = dto.ActionId,
                IsOwner = dto.IsOwner,
                Comments = dto.Comments,
                BpmTaskIds = dto.BpmTaskIds
            };
            var ex = await _tasksService.ExecuteMultipleActionsWithComments(payload, dto.UserMail, Language);
            return Ok(new ApiResponse(ex));
        }
        /// <summary>
        /// Execute Action on Opened Task like (Approve , Reject ,,etc)  (Portal JWT)
        /// </summary>
        /// <param name="dto"></param>
        /// <returns></returns>
        //[Authorize]
        [HttpPost("execute-action-job-internal")]
        public async Task<IActionResult> ExecuteActionJobInternal([FromBody] ExecuteActionDto dto)
        {
            var userEmail = GetUserClaimByValue("user");
            userEmail = userEmail + _configuration["MailDomainName"]; ;
            var ex = await _tasksService.ExecuteActionJobInternal(dto, userEmail, Language);
            return Ok(new ApiResponse(ex));
        }

        /// <summary>
        /// Execute Action on Opened Tasks like (Approve , Reject ,,etc)  (Portal JWT)
        /// </summary>
        /// <param name="dto"></param>
        /// <returns></returns>
        //[Authorize]
        [HttpPost("ExecuteActionOnTasks")]
        public async Task<IActionResult> ExecuteAction([FromBody] ExecuteActionOnTasksDto dto)
        {
            var userEmail = GetUserClaimByValue("user");
            userEmail = userEmail + _configuration["MailDomainName"]; ;
            var ex = await _tasksService.ExecuteAction(dto, userEmail, Language);
            return Ok(new ApiResponse(ex));
        }
        /// <summary>
        /// Execute Action on Opened Task for job vacancy application request like (Approve , Reject ,,etc)  (Portal JWT)
        /// </summary>
        /// <param name="dto"></param>
        /// <returns></returns>
        //[Authorize]
        [HttpPost("execute-action-on-job-application-request")]
        public async Task<IActionResult> ExecuteActionOnJobApplicationRequest([FromBody] ExecuteActionDto dto)
        {
            var userEmail = GetUserClaimByValue("user");
            userEmail = userEmail + _configuration["MailDomainName"]; ;
            var ex = await _tasksService.ExecuteActionOnJobApplicationRequest(dto, userEmail, Language);
            return Ok(new ApiResponse(ex));
        }

        /// <summary>
        /// Mark Task Important Or Not
        /// </summary>
        /// <param name="dto"></param>
        /// <returns></returns>
        //[Authorize]
        [HttpPost("UpdateTaskImportance")]
        public async Task<IActionResult> UpdateTaskImportance([FromBody] UpdateTaskImportanceDto dto)
        {
            var ex = await _tasksService.UpdateTaskImportance(dto);
            return Ok(new ApiResponse(ex));
        }

        /// <summary>
        /// Used By BPM to Update Task Actions (Basic Authorization)
        /// </summary>
        /// <param name="dto"></param>
        /// <returns></returns>
        [HttpPost("UpdateTaskActions")]
        [Authorize(AuthenticationSchemes = "BasicAuthentication")]
        [ProducesResponseType(typeof(GenericGlobalResponse<object>), 200)]
        public async Task<IActionResult> UpdateTaskActions([FromBody] TaskActionsUpdate dto)
        {
            return Success(await _tasksService.UpdateTaskActions(dto));
        }


        /// <summary>
        /// Execute Action For Requests For Governor Dashboard (Approve , Reject ,,etc)  (Portal JWT)
        /// </summary>
        /// <param name="dto"></param>
        /// <returns></returns>
        //[Authorize]
        [HttpPost("execute-action-for-requests")]
        public async Task<IActionResult> ExecuteActionForRequests([FromBody] ExecuteActionForRequestsDto dto)
        {
            var userEmail = GetUserClaimByValue("user");
            userEmail = userEmail + _configuration["MailDomainName"];
            var ex = await _tasksService.ExecuteActionForRequests(dto, userEmail, Language);
            return Ok(new ApiResponse(ex));
        }

        [HttpPost("GetAddtionalFormDataFromTask")]
        public async Task<IActionResult> GetAddtionalFormDataFromTask([FromBody] GetAddtionalFormDataFromTaskDto dto)
        {
            return Success(await _tasksService.GetAddtionalFormDataFromTask(dto));

        }

        [HttpPost("get-Payroll-addtional-Task")]
        public async Task<IActionResult> GetPayrollAddtionalFormDataFromTask([FromBody] GetAddtionalFormDataFromTaskDto dto)
        {
            return Success(await _tasksService.GetPayrollAddtionalFormDataFromTask(dto));

        }

        [HttpPost("CompleteTaskForSlaValidations")]
        [Authorize(AuthenticationSchemes = "BasicAuthentication")]
        [ProducesResponseType(typeof(GenericGlobalResponse<object>), 200)]

        public async Task<IActionResult> CompleteTaskForSlaValidations([FromBody] ChangeStatusForSlaValidationsDto dto)
        {
            return Success(await _tasksService.CompleteTaskForSlaValidations(dto));
        }


        ///// <summary>
        ///// Pending my actions
        ///// </summary>
        ///// <returns></returns>
        //[HttpGet("PendingMyActions")]
        //public async Task<IActionResult> PendingMyActions([FromQuery] string email)
        //{
        //    if (email == null)
        //    {
        //        email = GetUserData();
        //    }
        //    var result = await _tasksService.PendingMyActions(email, Language);
        //    return Success(result);
        //}

        ///// <summary>
        ///// Filter
        ///// </summary>
        ///// <param name="filter"></param>
        ///// <param name="pageNum"></param>
        ///// <param name="pageSize"></param>
        ///// <returns></returns>
        //[Authorize]
        //[HttpPost("Filter")]
        //[ProducesResponseType(typeof(GenericGlobalResponse<ListCountDto>), 200)]
        //public async Task<IActionResult> Filter([FromBody] TasksFilter filter, int? pageNum = 1, int? pageSize = 10)
        //{
        //    var userEmail = GetUserData();
        //    var filtered = await _tasksService.Filter(filter, userEmail, ((pageNum - 1) * pageSize), pageSize, Language);
        //    return Success(filtered);
        //}

        ///// <summary>
        ///// 
        ///// </summary>
        ///// <param name="tasks"></param>
        ///// <param name="actionId"></param>
        ///// <returns></returns>
        //[Authorize]
        //[HttpPost("BulkApproval/{actionId}")]
        //[ProducesResponseType(typeof(GenericGlobalResponse<bool>), 200)]
        //public async Task<IActionResult> BulkApproval([FromBody] BulkApprovalDto tasks, Guid actionId)
        //{
        //    var result = await _tasksService.BulkApproval(tasks, actionId, GetUserData(), Language);
        //    return Success(result);
        //}
        [HttpPost("execute-action-process-transfer")]
        public async Task<IActionResult> ExecuteActionProcessTransfer([FromBody] ExecuteActionDto dto)
        {
            var userEmail = GetUserClaimByValue("user");
            userEmail = userEmail + _configuration["MailDomainName"]; ;
            var ex = await _tasksService.ExecuteActionProcessTransfer(dto, userEmail, Language);
            return Ok(new ApiResponse(ex));
        }
        [HttpPost("execute-action-exceptional-transfer")]
        public async Task<IActionResult> ExecuteActionExceptionalTransfer([FromBody] ExecuteActionDto dto)
        {
            var userEmail = GetUserClaimByValue("user");
            userEmail = userEmail + _configuration["MailDomainName"]; ;
            var ex = await _tasksService.ExecuteActionExceptionalTransfer(dto, userEmail, Language);
            return Ok(new ApiResponse(ex));
        }
        [HttpPost("execute-action-process-rotation-extention")]
        public async Task<IActionResult> ExecuteActionRotationExtentionProcess([FromBody] ExecuteActionDto dto)
        {
            var userEmail = GetUserClaimByValue("user");
            userEmail = userEmail + _configuration["MailDomainName"]; ;
            var ex = await _tasksService.ExecuteActionRotationExtentionProcess(dto, userEmail, Language);
            return Ok(new ApiResponse(ex));
        }

        [HttpPost("execute-action-fill-vacancy")]
        public async Task<IActionResult> ExecuteActionFillVacancy([FromBody] ExecuteActionDto dto)
        {
            var userEmail = GetUserClaimByValue("user");
            userEmail = userEmail + _configuration["MailDomainName"];
            var ex = await _tasksService.ExecuteActionFillVacancy(dto, userEmail, Language);
            return Ok(new ApiResponse(ex));
        }

        /// <summary>
        /// Calling BPM to Get Users Tasks For EMS Services (Portal JWT)
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        [HttpPost("get-emloyees-tasks")]
        public async Task<IActionResult> GetAllEMSTasks([FromBody] BaseParam<EmployeeEMSTasksFilter> model)
        {
            var useName = GetUserClaimByValue("user");
            var userEmail = useName + _configuration["MailDomainName"];
            var taskList = await _tasksService.GetAllEMSTasksAsync(model, userEmail);
            return Ok(new ApiResponse(taskList));
        }

        /// <summary>
        /// Execute Action on Rotation Opened Task like (Approve , Reject ,,etc)  (Portal JWT)
        /// </summary>
        /// <param name="dto"></param>
        /// <returns></returns>
        [HttpPost("execute-action-on-rotation")]
        public async Task<IActionResult> ExecuteActionOnRotation([FromBody] ExecuteActionDto dto)
        {
            var userEmail = GetUserClaimByValue("user");
            userEmail = userEmail + _configuration["MailDomainName"];
            var ex = await _tasksService.ExecuteActionOnRotation(dto, userEmail, Language);
            return Ok(new ApiResponse(ex));
        }

        [HttpPost("ExecuteAction-HandOver")]
        public async Task<IActionResult> ExecuteActionHandOver([FromBody] ExecuteActionDto dto)
        {
            var userEmail = GetUserClaimByValue("user");
            userEmail = userEmail + _configuration["MailDomainName"];
            var ex = await _tasksService.ExecuteActionHandOver(dto, userEmail, Language);
            return Ok(new ApiResponse(ex));
        }

        /// <summary>
        /// Get Bpm Tasks BasedOn Requester Order (Portal JWT)
        /// </summary>
        /// <param name="RequesterOrders"></param>
        /// <returns></returns>
        [HttpPost("GetBpmTasksBasedOnRequesterOrder")]
        public async Task<IActionResult> GetBpmTasksBasedOnRequesterOrder([FromBody] List<string> RequesterOrders)
        {
            var userEmail = GetUserClaimByValue("user");
            userEmail = userEmail + _configuration["MailDomainName"];
            var ex = await _tasksService.GetBpmTasksBasedOnRequesterOrder(RequesterOrders);
            return Ok(new ApiResponse(ex));
        }

        /// <summary>
        /// Get AdditionalDataEditableLevel For The Last User Compeleted Task
        /// </summary>
        /// <param name="requestId"></param>
        /// <returns></returns>
        [HttpGet("get-additional-data-editable-level/{requestId}")]
        public async Task<IActionResult> GetAdditionalDataEditableLevel(Guid requestId)
        {
            var userId = GetUserClaimByValue("user");
            var result = await _tasksService.GetAdditionalDataEditableLevel(requestId, userId);
            return Ok(new ApiResponse(result));
        }

        /// <summary>
        /// Get EMS Previous Actions
        /// </summary>
        /// <param name="requestId"></param>
        /// <returns></returns>
        [HttpGet("get-ems-previous-actions/{requestId}")]
        public async Task<IActionResult> GetEMSPreviousActions(Guid requestId)
        {
            var userEmail = GetUserClaimByValue("user");
            userEmail = userEmail + _configuration["MailDomainName"];
            var result = await _tasksService.GetEMSPreviousActions(requestId, userEmail);
            return Ok(new ApiResponse(result));
        }
    }
}

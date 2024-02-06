using System;
using System.Security.Claims;
using System.Threading.Tasks;
using Youxel;
using Youxel.Dtos.RequestAndResponse;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using SelfService.Domain.DTO;
using SelfService.Services.Services.RequestServices;
using SelfService.Services.Services.RequestServices.Dto;
using SelfService.Services.Services.RequestServices.Dto.Bpm;
using SelfService.Services.Services.TasksService.Dto;
using Youxel.BaseServices.Models;
using Youxel.Responses;
using Youxel.Helpers;
using SelfService.Api.Controllers.Base;
using Youxel.Dtos;
using System.Collections.Generic;
using DocumentFormat.OpenXml.Office2010.Excel;
using SelfService.Services.Services.SelfServicesService;
using DocumentFormat.OpenXml.Wordprocessing;
using Youxel.Exceptions;

namespace SelfService.Api.Controllers
{
    /// <summary>
    /// Request Controller
    /// </summary>
    [Route("Api/[Controller]")]
    [Authorize]
    [ApiController]
    public class RequestController : IJusoorController
    {
        private readonly IRequestService _requestService;
        private readonly IConfiguration _configuration;
        private readonly ISelfServicesService _selfServices;
        private readonly ILogger<RequestController> _logger;

        /// <summary>
        /// Constructor
        /// </summary>
        /// <param name="requestService"></param>
        /// <param name="configuration"></param>
        public RequestController(IRequestService requestService, ISelfServicesService selfServices, ILogger<RequestController> logger, IConfiguration configuration)
        {
            _requestService = requestService;
            _selfServices = selfServices;
            _logger = logger;
            _configuration = configuration;
        }

        /// <summary>
        /// Get Request Details By Id ( Request Order)   (Portal JWT)
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        [Authorize(Policy = "TookAction")]
        [HttpGet("GetById/{id}")]
        public async Task<IActionResult> GetAsync(string id)
        {
            var userEmail = GetUserClaimByValue("user");
            userEmail = userEmail + _configuration["MailDomainName"];
            var platform = Request.Headers["Platform"].ToString();
            var role = GetUserClaimByValue("http://schemas.microsoft.com/ws/2008/06/identity/claims/role");
            var isAdmin = !string.IsNullOrEmpty(role) && role.Equals("Admin");
            var result = await _requestService.GetAsync(id, platform, Language, userEmail,isAdmin);
            return Ok(new ApiResponse(result));
        }
        /// <summary>
        /// Get Request By Id (Request Order)  (Portal JWT)
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        [HttpGet("Get/{id}")]
        public async Task<IActionResult> Get(string id)
        {
            var userEmail = GetUserClaimByValue("user");
            userEmail = userEmail + _configuration["MailDomainName"];
            var platform = Request.Headers["Platform"].ToString();
            var role = GetUserClaimByValue("http://schemas.microsoft.com/ws/2008/06/identity/claims/role");
            var isAdmin = !string.IsNullOrEmpty(role) && role.Equals("Admin");
            var result = await _requestService.GetAsync(id, platform, Language, userEmail,isAdmin);
            return Ok(new ApiResponse(result));
        }

        /// <summary>
        /// GET Request Details without Forms(Using in Custom report - Basic Authorization)
        /// </summary>
        /// <param name="requestOrder"></param>
        /// <returns></returns>
        [HttpGet("details/{requestOrder}")]
        [Authorize(AuthenticationSchemes = "BasicAuthentication")]
        public async Task<IActionResult> GetRequestDetailsAsync(string requestOrder)
        {
            var result = await _requestService.GetRequestDetailsAsync(requestOrder);
            return Ok(new ApiResponse(result));
        }

        /// <summary>
        /// GET Request Details additional forms(BPM- Basic Authorization)
        /// </summary>
        /// <param name="requestOrder"></param>
        /// <returns></returns>
        [HttpGet("request-details-forms/{requestOrder}")]
        //[Authorize(AuthenticationSchemes = "BasicAuthentication")]
        [AllowAnonymous]
        public async Task<IActionResult> GetAllRequestDetailsAsync(string requestOrder)
        {
            var result = await _requestService.GetAllRequestDetailsAsync(requestOrder);
            return Ok(new ApiResponse(result));
        }

        /// <summary>
        /// Get Request Details By id (GUID) for non requester request detail (Portal JWT)
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        [Authorize]
        [HttpGet("request-details/{id}")]
        public async Task<IActionResult> RequestDetailsForTemplate(Guid id)
        {
            var userEmail = GetUserClaimByValue("user");
            userEmail += _configuration["MailDomainName"];
            var result = await _requestService.GetById(id, Language, userEmail);
            return Ok(new ApiResponse(result));
        }

        ///// <summary>
        ///// Get Request Details By Status ID  for Dashboard
        ///// </summary>
        ///// <param name="statusId"></param>
        ///// <returns></returns>
        //[HttpGet("GetByStatusId/{statusId}")]
        //public async Task<IActionResult> GetUserRequestsAsync(string statusId)
        //{
        //    var userEmail = GetUserClaimByValue("user");
        //    userEmail = userEmail + _configuration["MailDomainName"]; ;
        //    var result = await _requestService.GetUserRequestsAsync(statusId,userEmail);
        //    return Ok(new ApiResponse(result));
        //}

        /// <summary>
        /// Get Request Details For Template (Basic Authentication) 
        /// </summary>
        /// <param name="requestOrder"></param>
        /// <returns></returns>
        [Authorize(AuthenticationSchemes = "BasicAuthentication")]
        [HttpGet("GetRequestForTemplate")]
        public async Task<IActionResult> GetRequestForTemplate(string requestOrder)
        {
            var result = await _requestService.GetRequestForTemplate(requestOrder);
            return Ok(new ApiResponse(result));
        }

        /// <summary>
        /// Get My Requests With Paging Options And Sort (Portal JWT)
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        [HttpPost("GetAllPaged")]
        public async Task<IActionResult> GetAllPagedAsync([FromBody] BaseParam<RequestFilter> model)
        {
            var userEmail = GetUserClaimByValue("user");
            userEmail = userEmail + _configuration["MailDomainName"]; ;
            //_logger.LogInformation($"Email At Get My Requests:   {userEmail}");
            var result = await _requestService.GetAllPagedAsync(model, userEmail);
            return Ok(new ApiResponse(result));
        }





        /// <summary>
        /// Get Delegation Requests Numbers Used in Cancel Delegation Service Dropdown List (Basic Authentication) (Used In Form builder).
        /// </summary>
        /// <returns></returns>
        [HttpGet("DelegationRequestsNo")]
        [Authorize(AuthenticationSchemes = "BasicAuthentication")]
        public async Task<IActionResult> DelegationRequestsNo(string userName)
        {
            var userEmail = userName + _configuration["MailDomainName"]; ;
            //_logger.LogInformation($"Delegation RequestsNo For :   {userEmail}");
            var result = await _requestService.GetDelegationRequestsNoAsync(userEmail);
            return Ok(new ApiResponse(result));
        }
        /// <summary>
        ///  GET Change HR Policy Requests List (Portal JWT)
        /// </summary>
        /// <param name="keyWord"></param>
        /// <param name="pageNumber"></param>
        /// <param name="pageSize"></param>
        /// <returns></returns>
        [HttpGet("change-hr-policy-requests")]
        [Authorize]
        public async Task<IActionResult> ChangeHRPolicyRequestsList(string keyWord, int pageNumber = 1, int pageSize = 10)
        {
            var result = await _requestService.GetChangeHRPolicyRequestsAsync(pageNumber, pageSize, keyWord);
            return Ok(new ApiResponse(result));
        }

        /// <summary>
        ///  GET Change HR Policy Requests Details (Portal JWT)
        /// </summary>
        /// <param name="key"></param>
        /// <returns></returns>
        [HttpGet("change-hr-policy-requests/details")]
        [Authorize]
        public async Task<IActionResult> ChangeHRPolicyRequestsDetailsAsync(string key)
        {
            var result = await _requestService.GetChangeHRPolicyRequestsDetailsAsync(key);
            return Ok(new ApiResponse(result));
        }

        /// <summary>
        /// Get My Requests Approval History With Paging Options And Sort (Portal JWT)
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        [HttpPost("GetAllApprovalHistoryPaged")]
        public async Task<IActionResult> GetAllApprovalHistoryPagedAsync([FromBody] BaseParam<RequestFilter> model)
        {
            var userEmail = GetUserClaimByValue("user");
            userEmail = userEmail + _configuration["MailDomainName"];
            var result = await _requestService.GetAllApprovalHistoryPagedAsync(model, userEmail);
            return Ok(new ApiResponse(result));
        }

        /// <summary>
        /// Initiate Request (Portal JWT) (Calling BPM)
        /// </summary>
        /// <param name="serviceId"></param>
        /// <param name="payload"></param>
        /// <returns></returns>
        [HttpPost("InitiateRequest/{serviceId}")]
        public async Task<IActionResult> InitiateRequest(Guid serviceId, [FromBody] InitiateRequestDtoRoot payload)
        {
            var userEmail = GetUserClaimByValue("user");
            userEmail = userEmail + _configuration["MailDomainName"];
            var domain = GetUserClaimByValue("userdomain");
            payload.CreatedForUsername = string.IsNullOrEmpty(payload.CreatedForUsername) ? null : payload.CreatedForUsername + _configuration["MailDomainName"];
            var platform = Request.Headers["Platform"].ToString();
            var isVisable = await _selfServices.IsServiceVisibleAsync(serviceId, userEmail);
            if(isVisable.Result.Data.Equals(false))
                throw new YouxelException(Language == Language.En
                                                             ? "You don't have permission to initiate this request."
                                                             : "ليس لديك الصلاحيه لتنفيذ هذا الطلب");
            var result = await _requestService.InitiateRequest(serviceId, userEmail, payload, Language, platform);
            return Ok(new ApiResponse(result));
        }

        /// <summary>
        /// Initiate Request From BPM (BPM Basic Authentication)
        /// </summary>
        /// <param name="serviceId"></param>
        /// <param name="payload"></param>
        /// <returns></returns>
        [Authorize(AuthenticationSchemes = "BasicAuthentication")]
        [HttpPost("InitiateRequestFromBPM/{serviceId}")]
        public async Task<IActionResult> InitiateRequestFromBPM(Guid serviceId, [FromBody] InitiateRequestDtoRoot payload, string userEmail)
        {
            payload.CreatedForUsername = string.IsNullOrEmpty(payload.CreatedForUsername) ? null : payload.CreatedForUsername + _configuration["MailDomainName"];
            var platform = Request.Headers["Platform"].ToString();
            var result = await _requestService.InitiateRequest(serviceId, userEmail, payload, Language, platform ?? "RevWeb");
            return Ok(new ApiResponse(result));
        }

        /// <summary>
        /// Initiate Transfer Special Circumstances Request (Portal JWT) (Calling BPM)
        /// </summary>
        /// <param name="serviceId"></param>
        /// <param name="payload"></param>
        /// <returns></returns>
        [HttpPost("initiate-transfer-special-circumstances-request/{serviceId}")]
        public async Task<IActionResult> AddRequest(Guid serviceId, [FromBody] InitiateRequestDtoRoot payload)
        {
            var userEmail = GetUserClaimByValue("user");
            userEmail = userEmail + _configuration["MailDomainName"];
            payload.CreatedForUsername = string.IsNullOrEmpty(payload.CreatedForUsername) ? null : payload.CreatedForUsername + _configuration["MailDomainName"]; ;
            var result = await _requestService.InitiateTransferSpecialCircumstancesRequest(serviceId, userEmail, payload, Language);
            return Ok(new ApiResponse(result));
        }

        /// <summary>
        /// Initiate Transfer Special Circumstances Request (Portal JWT) (Calling BPM)
        /// </summary>
        /// <param name="serviceId"></param>
        /// <param name="payload"></param>
        /// <returns></returns>
        [HttpPost("initiate-job-vacancy-request/{serviceId}")]
        public async Task<IActionResult> AddJobVacancyRequest(Guid serviceId, [FromBody] InitiateJobVacencyDto payload)
        {
            var userEmail = GetUserClaimByValue("user");
            userEmail = userEmail + _configuration["MailDomainName"];

            payload.CreatedForUsername = string.IsNullOrEmpty(payload.CreatedForUsername) ? null : payload.CreatedForUsername + _configuration["MailDomainName"];

            var result = await _requestService.InitiateJobVacancyRequest(serviceId, userEmail, payload, Language);
            return Ok(new ApiResponse(result));
        }

        /// <summary>
        /// InitiateJob Application Request (Portal JWT) (Calling BPM)
        /// </summary>
        /// <param name="serviceId"></param>
        /// <param name="payload"></param>
        /// <returns></returns>
        [HttpPost("initiate-job-application-request/{serviceId}")]
        public async Task<IActionResult> InitiateJobApplicationRequest(Guid serviceId, [FromBody] InitiateJobApplicationRequestDtoRoot payload)
        {
            var userEmail = GetUserClaimByValue("user");
            userEmail = userEmail + _configuration["MailDomainName"];
            payload.CreatedForUsername = string.IsNullOrEmpty(payload.CreatedForUsername) ? null : payload.CreatedForUsername + _configuration["MailDomainName"];
            var platform = Request.Headers["Platform"].ToString();
            var result = await _requestService.InitiateJobApplicationRequest(serviceId, userEmail, payload, Language, platform);
            return Ok(new ApiResponse(result));
        }


        [HttpPost("initiate-transfer-process-request/{serviceId}")]
        public async Task<IActionResult> InitiateTransferProcessRequest(Guid serviceId, [FromBody] InitiateRequestDtoRoot payload)
        {
            var userEmail = GetUserClaimByValue("user");
            userEmail = userEmail + _configuration["MailDomainName"];
            payload.CreatedForUsername = string.IsNullOrEmpty(payload.CreatedForUsername) ? null : payload.CreatedForUsername + _configuration["MailDomainName"];
            var platform = Request.Headers["Platform"].ToString();
            var result = await _requestService.InitiateTransferProcessRequest(serviceId, userEmail, payload, Language, platform);
            return Ok(new ApiResponse(result));
        }

        /// <summary>
        /// Update Request (BPM Basic Authentication)
        /// </summary>
        /// <param name="dto"></param>
        /// <returns></returns>
        [Authorize(AuthenticationSchemes = "BasicAuthentication")]
        [HttpPost("UpdateRequest")]
        [ProducesResponseType(typeof(GenericGlobalResponse<bool>), 200)]

        public async Task<IActionResult> UpdateRequest([FromBody] BpmUpdateRequestDto dto)
        {
            var result = await _requestService.UpdateRequest(dto, Language);
            if (result == true)
            {
                return Success(result);
            }
            else
            {
                return Error("ERR_EMS_51", 500);
            }
        }


        /// <summary>
        /// Update Request Status (BPM Basic Authentication)
        /// </summary>
        /// <param name="dto"></param>
        /// <returns></returns>
        [Authorize(AuthenticationSchemes = "BasicAuthentication")]
        [HttpPost("UpdateRequestStatus")]
        [ProducesResponseType(typeof(GenericGlobalResponse<bool>), 200)]

        public async Task<IActionResult> UpdateRequestStatus([FromBody] BpmUpdateRequestStatusDto dto)
        {
            var result = await _requestService.UpdateRequestStatus(dto);
            if (result == true)
            {
                return Success(result);
            }
            else
            {
                return Error("Not Updated", 500);
            }
        }

        /// <summary>
        /// Update Request Status (BPM Basic Authentication)
        /// </summary>
        /// <param name="dto"></param>
        /// <returns></returns>
        [Authorize(AuthenticationSchemes = "BasicAuthentication")]
        [HttpPost("UpdateRequestAction")]
        [ProducesResponseType(typeof(GenericGlobalResponse<bool>), 200)]

        public async Task<IActionResult> UpdateRequestAction([FromBody] BpmUpdateRequestActionDto dto)
        {
            return Ok(new ApiResponse(await _requestService.UpdateRequestAction(dto)));
        }

        /// <summary>
        /// Update It Request (BPM Basic Authentication)
        /// </summary>
        /// <param name="dto"></param>
        /// <returns></returns>
        [Authorize(AuthenticationSchemes = "BasicAuthentication")]
        [HttpPost("UpdateRequestIt")]
        [Obsolete]
        public async Task<IActionResult> UpdateRequestItAsync([FromBody] BpmUpdateRequestDto dto)
        {
            return Ok(new ApiResponse(await _requestService.UpdateRequestIt(dto)));
        }


        /// <summary>
        /// Resubmit Request (Portal JWT) (Calling BPM)
        /// </summary>
        /// <param name="payload"></param>
        /// <returns></returns>
        [HttpPost("ResubmitRequest")]
        public async Task<IActionResult> ResubmitRequestAsync([FromBody] InitiateRequestDtoRoot payload)
        {
            var userEmail = GetUserClaimByValue("user");
            userEmail = userEmail + _configuration["MailDomainName"];
            return Ok(new ApiResponse(await _requestService.ResubmitRequest(userEmail, payload)));
        }

        /// <summary>
        /// Resubmit Multiple Requests (Portal JWT) (Calling BPM)
        /// </summary>
        /// <param name="payload"></param>
        /// <returns></returns>
        [HttpPost("ResubmitMultipleRequests")]
        public async Task<IActionResult> ResubmitMultipleRequestsAsync([FromBody] List<InitiateRequestDtoRoot> payload)
        {
            var userEmail = GetUserClaimByValue("user");
            userEmail = userEmail + _configuration["MailDomainName"];
            return Ok(new ApiResponse(await _requestService.SubmitMultipleActions(userEmail, payload)));
        }

        /// <summary>
        /// Resubmit Request (Portal JWT) (Calling BPM)
        /// </summary>
        /// <param name="requestOrder"></param>
        /// <returns></returns>
        [HttpPost("ResubmitRequest/{requestOrder}")]
        public async Task<IActionResult> ResubmitRequestAsync(string requestOrder)
        {
            var userEmail = GetUserClaimByValue("user");
            userEmail = userEmail + _configuration["MailDomainName"];
            if (_configuration["EnvironmentSS:Environment"] == "NonProduction")
            {
                var role = GetUserClaimByValue("http://schemas.microsoft.com/ws/2008/06/identity/claims/role");
                var isAdmin = !string.IsNullOrEmpty(role) && role.Equals("Admin");
                if (!isAdmin)
                    throw new YouxelException(Language == Language.En
                                                     ? "You don't have permission to resubmit this request comments."
                                                     : "ليس لديك الصلاحيه لإعادة تسجيل هذا الطلب");
            }
            return Ok(new ApiResponse(await _requestService.ResubmitRequest(userEmail, requestOrder, Language)));
        }

        /// <summary>
        /// Resend Request (Portal JWT) 
        /// </summary>
        /// <param name="dto"></param>
        /// <returns></returns>
        [HttpPost("resend-request")]
        public async Task<IActionResult> ResendRequestAsync([FromBody] ResendRequestDto dto)
        {
            var userEmail = GetUserClaimByValue("user");
            userEmail += _configuration["MailDomainName"]; ;
            return Ok(new ApiResponse(await _requestService.ResendRequestAsync(dto.ExecuteAction, userEmail, dto.InitiateRequestDto)));
        }

        /// <summary>
        /// Reopen Request (Portal JWT) (Calling BPM)
        /// </summary>
        /// <param name="dto"></param>
        /// <returns></returns>
        [HttpPost("ReopenRequest")]

        public async Task<IActionResult> ReopenRequestAsync([FromBody] ReopenRequestDto dto)
        {
            var userEmail = GetUserClaimByValue("user");
            userEmail = userEmail + _configuration["MailDomainName"]; ;
            return Ok(new ApiResponse(await _requestService.ReopenRequest(dto, userEmail)));
        }

        /// <summary>
        /// Withdraw Request (Portal JWT)  (Calling BPM)
        /// </summary>
        /// <param name="dto"></param>
        /// <returns></returns>
        [HttpPost("WithdrawRequest")]

        public async Task<IActionResult> WithdrawRequestAsync([FromBody] WithdrawRequestDto dto)
        {
            var userEmail = GetUserClaimByValue("user");
            userEmail = userEmail + _configuration["MailDomainName"]; ;
            return Ok(new ApiResponse(await _requestService.WithdrawRequest(dto, userEmail)));
        }
        [HttpPost("rotation-withdraw-request")]

        public async Task<IActionResult> RotationWithdrawRequestAsync([FromBody] WithdrawRequestDto dto)
        {
            var userEmail = GetUserClaimByValue("user");
            userEmail = userEmail + _configuration["MailDomainName"]; ;
            return Ok(new ApiResponse(await _requestService.RotationWithdrawRequest(dto, userEmail)));
        }

        /// <summary>
        /// Withdraw Job Application Request (Portal JWT)  (Calling BPM) (EMS)
        /// </summary>
        /// <param name="dto"></param>
        /// <returns></returns>
        [HttpPost("withdraw-job-application-request")]

        public async Task<IActionResult> WithdrawJobApplicationRequestAsync([FromBody] WithdrawRequestDto dto)
        {
            var userEmail = GetUserClaimByValue("user");
            userEmail = userEmail + _configuration["MailDomainName"];
            return Ok(new ApiResponse(await _requestService.WithdrawJobApplicationRequest(dto, userEmail)));
        }

        /// <summary>
        /// Submit Request Additional Form (Portal JWT)
        /// </summary>
        /// <param name="payload"></param>
        /// <returns></returns>
        [HttpPost("SubmitRequestAdditionalForm")]

        public async Task<IActionResult> SubmitRequestAdditionalForm([FromBody] InitiateRequestDtoRoot payload)
        {
            var userEmail = GetUserClaimByValue("user");
            return Ok(new ApiResponse(await _requestService.SubmitRequestAdditionalForm(payload, userEmail)));
        }

        /// <summary>
        /// Add {Previous Action} (BPM Basic Authentication)
        /// </summary>
        /// <param name="dto"></param>
        /// <returns></returns>
        [Authorize(AuthenticationSchemes = "BasicAuthentication")]
        [HttpPost("previous-action")]

        public async Task<IActionResult> AddPreviousAction([FromBody] AddPreviousActionDto dto)
        {
            return Success(await _requestService.AddPreviousAction(dto));

        }

        [HttpPost("mydashboardrequests")]
        public async Task<IActionResult> GetAllMyDashboardRequestsAsync(string? dateFrom, string? dateTo)
        {
            var userId = GetUserClaimByValue("user");

            var result = await _requestService.GetAllMyDashboardRequestsAsync(dateFrom, dateTo, userId);
            return Ok(new ApiResponse(result));
        }

        [HttpPost("dashboardServicesreqs")]
        public async Task<IActionResult> GetDashboardServicesReqsByDateAsync(string? dateFrom, string? dateTo)
        {
            var userId = GetUserClaimByValue("user");

            var result = await _requestService.GetDashboardServicesReqsByDateAsync(dateFrom, dateTo, userId);
            return Ok(new ApiResponse(result));
        }

        [HttpGet("GetMyTeamRequestsCounts")]
        public async Task<IActionResult> teamCategorizedRequests(string? dateFrom = "", string? dateTo = "")
        {
            var userId = GetUserClaimByValue("user");
            var result = await _requestService.teamCategorizedRequests(dateFrom, dateTo, userId);
            return Ok(new ApiResponse(result));
        }


        [HttpGet("AllRequestsStatusesCounts")]
        public async Task<IActionResult> GetRequestsStatusesCounts(string? dateFrom = "", string? dateTo = "")
        {
            var userName = GetUserClaimByValue("user");
            var result = await _requestService.GetRequestsStatusesCounts(dateFrom, dateTo, userName);
            return Ok(new ApiResponse(result));
        }

        [HttpGet("GetMyTeamLastRequests")]
        public async Task<IActionResult> GetMyTeamRequestsWithStatus(string? statusIDs = "2", string? dateFrom = "", string? dateTo = "")
        {
            var userName = GetUserClaimByValue("user");
            var result = await _requestService.GetMyTeamRequestsWithStatus(statusIDs, dateFrom, dateTo, userName);
            return Ok(new ApiResponse(result));
        }

        [HttpPost("GetAllRequestsFiltered")]
        public async Task<IActionResult> GetRequestsAllPaged([FromBody] BaseParam<RequestFilter> model)
        {
            var result = await _requestService.GetRequestsAllPaged(model);
            return Ok(new ApiResponse(result));
        }
        /// <summary>
        /// Mark Request Important Or Not
        /// </summary>
        /// <param name="dto"></param>
        /// <returns></returns>
        //[Authorize]
        [HttpPost("UpdateRequestImportance")]
        public async Task<IActionResult> UpdateRequestImportance([FromBody] UpdateRequestImportanceDto dto)
        {
            var ex = await _requestService.UpdateRequestImportance(dto);
            return Ok(new ApiResponse(ex));
        }
        [HttpGet("GetPendingOnDataByCode")]
        [Authorize(AuthenticationSchemes = "BasicAuthentication")]
        public async Task<IActionResult> GetPendingOnDataByCode(string pendingOnCode)
        {
            var ex = await _requestService.GetPendingOnDataByCode(pendingOnCode);
            return Ok(new ApiResponse(ex));
        }
        [HttpGet("GetPreviousRequestsForEducationAllowance")]
        public async Task<IActionResult> GetPreviousRequestsForEducationAllowance(string RequestID)
        {
            var userName = GetUserClaimByValue("user");
            var result = await _requestService.GetPreviousRequestsForEducationAllowance(RequestID, userName);
            return Ok(new ApiResponse(result));
        }


        /// <summary>
        /// Resubmit Transfer Special Circumstances Request (Portal JWT) (Calling BPM)
        /// </summary>
        /// <param name="payload"></param>
        /// <returns></returns>
        [HttpPost("resubmit-transfer-special-circumstances-request")]
        public async Task<IActionResult> ResubmitTransferSpecialCircumstancesRequest([FromBody] InitiateRequestDtoRoot payload)
        {
            var userEmail = GetUserClaimByValue("user");
            userEmail = userEmail + _configuration["MailDomainName"];
            return Ok(new ApiResponse(await _requestService.ResubmitTransferSpecialCircumstancesRequest(userEmail, payload)));
        }

        ///// <summary>
        ///// Resubmit Request
        ///// </summary>
        ///// <returns></returns>
        //[Authorize]
        //[HttpPost("ResubmitRequest/{requestId}")]
        //[ProducesResponseType(typeof(GenericGlobalResponse<bool>), 200)]

        //public async Task<IActionResult> ResubmitRequest(string requestId)
        //{
        //    var result = await _requestService.ResubmitRequest(requestId, Language);
        //    if (!result.Item1)
        //        return Error(result.Item2, 200);
        //    return Success(result.Item1);
        //}

        ///// <summary>
        ///// 
        ///// </summary>
        ///// <param name="requestsList"></param>
        ///// <returns></returns>
        //[Authorize]
        //[HttpPost("ResubmitBulkRequests")]
        //[ProducesResponseType(typeof(GenericGlobalResponse<bool>), 200)]

        //public async Task<IActionResult> ResubmitBulkRequests([FromBody] RequestsIdsDTO requestsList)
        //{
        //    var result = await _requestService.ResubmitBulkRequests(requestsList, Language);
        //    if (!result.Item1)
        //        return Error(result.Item2, 200);
        //    return Success(result.Item1);
        //}

        ///// <summary>
        ///// Get UnSubmitted Requests
        ///// </summary>
        ///// <returns></returns>
        //[Authorize]
        //[HttpPost("GetUnSubmittedRequests")]
        //[ProducesResponseType(typeof(GenericGlobalResponse<ListCountDto>), 200)]
        //public async Task<IActionResult> GetUnSubmittedRequests(string sortOrder, int? pageNum, int? pageSize)
        //{
        //    var result = await _requestService.GetUnSubmittedRequests(sortOrder, pageNum, pageSize, Language);
        //    return Success(result);
        //}
        /// <summary>
        /// Initiate Transfer Special Circumstances Request (Portal JWT) (Calling BPM)
        /// </summary>
        /// <param name="serviceId"></param>
        /// <param name="payload"></param>
        /// <returns></returns>
        [HttpPost("initiate-temporary-assignment-request/{serviceId}")]
        public async Task<IActionResult> TemporaryAssignment(Guid serviceId, [FromBody] InitiateRequestDtoRoot payload)
        {
            var userEmail = GetUserClaimByValue("user");
            userEmail = userEmail + _configuration["MailDomainName"];
            payload.CreatedForUsername = string.IsNullOrEmpty(payload.CreatedForUsername) ? null : payload.CreatedForUsername + _configuration["MailDomainName"]; ;
            var result = await _requestService.InitiateTemporaryAssignmentRequest(serviceId, userEmail, payload, Language);
            return Ok(new ApiResponse(result));
        }

        /// <summary>
        /// Resubmit Transfer Special Circumstances Request (Portal JWT) (Calling BPM)
        /// </summary>
        /// <param name="payload"></param>
        /// <returns></returns>
        [HttpPost("resubmit-temporary-assignment-request")]
        public async Task<IActionResult> ResubmitTemporaryAssignmentRequest([FromBody] InitiateRequestDtoRoot payload)
        {
            var userEmail = GetUserClaimByValue("user");
            userEmail = userEmail + _configuration["MailDomainName"];
            return Ok(new ApiResponse(await _requestService.ResubmitTemporaryAssignmentRequest(userEmail, payload)));
        }

        /// <summary>
        /// Initiate Transfer Special Circumstances Request (Portal JWT) (Calling BPM)
        /// </summary>
        /// <param name="serviceId"></param>
        /// <param name="payload"></param>
        /// <returns></returns>
        [HttpPost("initiate-rotation-extention-request/{serviceId}")]
        public async Task<IActionResult> RotationExtention(Guid serviceId, [FromBody] InitiateRequestDtoRoot payload)
        {
            var userEmail = GetUserClaimByValue("user");
            userEmail = userEmail + _configuration["MailDomainName"];
            payload.CreatedForUsername = string.IsNullOrEmpty(payload.CreatedForUsername) ? null : payload.CreatedForUsername + _configuration["MailDomainName"]; ;
            var result = await _requestService.InitiateRotationExtentionRequest(serviceId, userEmail, payload, Language);
            return Ok(new ApiResponse(result));
        }

        /// <summary>
        /// Resubmit Transfer Special Circumstances Request (Portal JWT) (Calling BPM)
        /// </summary>
        /// <param name="payload"></param>
        /// <returns></returns>
        [HttpPost("resubmit-rotation-extention-request")]
        public async Task<IActionResult> ResubmitRotationExtentionRequest([FromBody] InitiateRequestDtoRoot payload)
        {
            var userEmail = GetUserClaimByValue("user");
            userEmail = userEmail + _configuration["MailDomainName"];
            return Ok(new ApiResponse(await _requestService.ResubmitRotationExtentionRequest(userEmail, payload)));
        }

        [HttpPost("initiate-exceptional-transfer-request/{serviceId}")]
        public async Task<IActionResult> ExceptionalTransfer (Guid serviceId, [FromBody] InitiateRequestDtoRoot payload)
        {
            var userEmail = GetUserClaimByValue("user");
            userEmail = userEmail + _configuration["MailDomainName"];
            payload.CreatedForUsername = string.IsNullOrEmpty(payload.CreatedForUsername) ? null : payload.CreatedForUsername + _configuration["MailDomainName"]; ;
            var result = await _requestService.InitiateExceptionalTransferRequest(serviceId, userEmail, payload, Language);
            return Ok(new ApiResponse(result));
        }
        //[HttpGet("SendSavingDeductionEmail/{requestOrder}")]
        [HttpPost("SendSavingDeductionEmail")]

        [Authorize(AuthenticationSchemes = "BasicAuthentication")]

        //[AllowAnonymous]
        public async Task<IActionResult> SendSavingDeductionEmailAsync(string requestOrder)
        {
            
            var res = await _requestService.SendSavingDeductionEmailAsync(requestOrder, Language == Language.Ar);

            ServiceOutput result = new ServiceOutput() { Result = new Result() { Data = res }, Success = true };
            return Ok(new ApiResponse(result));
        }
        
        [HttpPost("resubmit-exceptional-transfer-request")]
        public async Task<IActionResult> ResubmitExceptionalTransfer ( [FromBody] InitiateRequestDtoRoot payload)
        {
            var userEmail = GetUserClaimByValue("user");
            userEmail = userEmail + _configuration["MailDomainName"];
            var result = await _requestService.ResubmitExceptionalTransferRequest( userEmail, payload);
            return Ok(new ApiResponse(result));
        }

        
        [HttpPost("initiate-fill-vacancy-request/{serviceId}/{fetchCandidate}")]
        public async Task<IActionResult> InitiateFillVacancyRequest(Guid serviceId,bool fetchCandidate, [FromBody] InitiateRequestDtoRoot payload)
        {
            var userEmail = GetUserClaimByValue("user");
            userEmail = userEmail + _configuration["MailDomainName"];
            payload.CreatedForUsername = string.IsNullOrEmpty(payload.CreatedForUsername) ? null : payload.CreatedForUsername + _configuration["MailDomainName"]; ;
            var result = await _requestService.InitiateFillVacancyRequest(serviceId, userEmail, payload, Language,fetchCandidate);
            return Ok(new ApiResponse(result));
        }

        [HttpPost("resubmit-fill-vacancy-request")]
        public async Task<IActionResult> ResubmitFillVacancyRequest( [FromBody] InitiateRequestDtoRoot payload)
        {
            var userEmail = GetUserClaimByValue("user");
            userEmail = userEmail + _configuration["MailDomainName"];
            var result = await _requestService.ResubmitFillVacancyRequest( userEmail, payload);
            return Ok(new ApiResponse(result));
        }

        /// <summary>
        /// Initiate Consultation Request (Portal JWT) (Calling BPM)
        /// </summary>
        /// <param name="serviceId"></param>
        /// <param name="payload"></param>
        /// <returns></returns>
        [HttpPost("initiate-consultation-request/{serviceId}")]
        public async Task<IActionResult> InitiateConsulationRequest(Guid serviceId, [FromBody] InitiateRequestDtoRoot payload)
        {
            var userEmail = GetUserClaimByValue("user");
            userEmail = userEmail + _configuration["MailDomainName"];
            payload.CreatedForUsername = string.IsNullOrEmpty(payload.CreatedForUsername) ? null : payload.CreatedForUsername + _configuration["MailDomainName"]; ;
            var result = await _requestService.InitiateConsultationRequest(serviceId, userEmail, payload, Language);
            return Ok(new ApiResponse(result));
        }

        ///// <summary>
        ///// Get UnSubmitted Requests
        ///// </summary>
        ///// <returns></returns>
        //[Authorize]
        //[HttpPost("GetUnSubmittedRequests")]
        //[ProducesResponseType(typeof(GenericGlobalResponse<ListCountDto>), 200)]
        //public async Task<IActionResult> GetUnSubmittedRequests(string sortOrder, int? pageNum, int? pageSize)
        //{
        //    var result = await _requestService.GetUnSubmittedRequests(sortOrder, pageNum, pageSize, Language);
        //    return Success(result);
        //}
        /// <summary>
        /// Initiate Rotation Request (Portal JWT) (Calling BPM)
        /// </summary>
        /// <param name="serviceId"></param>
        /// <param name="payload"></param>
        /// <returns></returns>
        [HttpPost("initiate-rotation-request/{serviceId}")]
        public async Task<IActionResult> InitiateRotationRequest(Guid serviceId, [FromBody] InitiateRequestDtoRoot payload)
        {
            var userEmail = GetUserClaimByValue("user");
            userEmail = userEmail + _configuration["MailDomainName"];
            payload.CreatedForUsername = string.IsNullOrEmpty(payload.CreatedForUsername) ? null : payload.CreatedForUsername + _configuration["MailDomainName"];
            var platform = Request.Headers["Platform"].ToString();
            var result = await _requestService.InitiateRotationRequest(serviceId, userEmail, payload, Language, platform);
            return Ok(new ApiResponse(result));
        }

        /// <summary>
        /// Resubmit Rotation Request (Portal JWT) (Calling BPM)
        /// </summary>
        /// <param name="payload"></param>
        /// <returns></returns>
        [HttpPost("resubmit-rotation-request")]
        public async Task<IActionResult> ResubmitRotationRequestAsync([FromBody] InitiateRequestDtoRoot payload)
        {
            var userEmail = GetUserClaimByValue("user");
            userEmail = userEmail + _configuration["MailDomainName"];
            return Ok(new ApiResponse(await _requestService.ResubmitRotationRequest(userEmail, payload)));
        }

        /// <summary>
        /// Initiate EMS Handover Request (Portal JWT) (Calling BPM)
        /// </summary>
        /// <param name="serviceId"></param>
        /// <param name="payload"></param>
        /// <returns></returns> 
        [HttpPost("initiate-handover-request/{serviceId}")]
        public async Task<IActionResult> InitiateHandoverRequest(Guid serviceId, [FromBody] InitiateRequestDtoRoot payload)
        {
            var userEmail = GetUserClaimByValue("user");
            userEmail = userEmail + _configuration["MailDomainName"];
            payload.CreatedForUsername = string.IsNullOrEmpty(payload.CreatedForUsername) ? null : payload.CreatedForUsername + _configuration["MailDomainName"];
            var platform = Request.Headers["Platform"].ToString();
            var result = await _requestService.InitiateHandoverRequest(serviceId, userEmail, payload, Language, platform);
            return Ok(new ApiResponse(result));
        }        
    }
}

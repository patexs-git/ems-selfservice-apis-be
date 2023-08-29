using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Youxel.Dtos;
using SelfService.Domain.DTO;
using SelfService.Domain.DTO.UserDetails;
using SelfService.Entities.Entities;
using SelfService.Services.Services.RequestServices.Dto;
using SelfService.Services.Services.RequestServices.Dto.Bpm;
using SelfService.Services.Services.TasksService.Dto;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Youxel.BaseServices.Models;
using Youxel.Dtos;
using Microsoft.AspNetCore.Mvc;

namespace SelfService.Services.Services.RequestServices
{
    public interface IRequestService
    {
        /********************Employee Services *******************/
        /// <summary>
        /// Get Request Details
        /// </summary>
        /// <param name="id"></param>
        /// <param name="lang"></param>
        /// <param name="userEmail"></param>
        /// <returns></returns>
        Task<ServiceOutput> GetAsync(string id, string platform, Language lang, string userEmail);


        //Task<ServiceOutput> GetUserRequestsAsync(string statusId, string userEmail);
        ///// <summary>
        ///// Get Request Details For Edit And Re-Request
        ///// </summary>
        ///// <param name="id"></param>
        ///// <param name="email"></param>
        ///// <returns></returns>
        //Task<ServiceOutput> GetRequestForEditAsync(string id, string email);
        /// <summary>
        /// Get Request For Template
        /// </summary>
        /// <param name="requestOrder"></param>
        /// <returns></returns>
        Task<ServiceOutput> GetRequestForTemplate(string requestOrder);
        /// <summary>
        /// Get Paged Requests
        /// </summary>
        /// <param name="model"></param>
        /// <param name="userEmail"></param>
        /// <returns></returns>
        Task<ServiceOutput> GetAllPagedAsync(BaseParam<RequestFilter> model, string userEmail);


        /// <summary>
        /// Get All Requests For Admin
        /// </summary>
        /// <param name="filter"></param>
        /// <returns></returns>
        Task<ServiceOutput> GetAllRequestsForAdminAsync(RequestFilter filter);

        /// <summary>
        /// Get Approval History
        /// </summary>
        /// <param name="model"></param>
        /// <param name="userEmail"></param>
        /// <returns></returns>
        Task<ServiceOutput> GetAllApprovalHistoryPagedAsync(BaseParam<RequestFilter> model, string userEmail);

        /// <summary>
        /// Initiate Request
        /// </summary>
        /// <param name="serviceId"></param>
        /// <param name="userEmails"></param>
        /// <param name="payload"></param>
        /// <param name="languageCode"></param>
        /// <param name="leaveRequestId"></param>
        /// <param name="platform"></param>
        /// <returns></returns>
        Task<ServiceOutput> InitiateRequest(Guid serviceId, string userEmails, InitiateRequestDtoRoot payload,
            Language languageCode, string platform, string leaveRequestId = null);
        /// <summary>
        ///   Initiate Transfer Special Circumstances Request(bpm request id)
        /// </summary>
        /// <param name="serviceId"></param>
        /// <param name="userEmail"></param>
        /// <param name="payload"></param>
        /// <param name="languageCode"></param>
        /// <param name="leaveRequestId"></param>
        /// <returns></returns>
        Task<ServiceOutput> InitiateTransferSpecialCircumstancesRequest(Guid serviceId, string userEmail,
            InitiateRequestDtoRoot payload, Language languageCode, string leaveRequestId = null);
        /// <summary>
        ///   Initiate Transfer Special Circumstances Request(bpm request id)
        /// </summary>
        /// <param name="serviceId"></param>
        /// <param name="userEmail"></param>
        /// <param name="payload"></param>
        /// <param name="languageCode"></param>
        /// <param name="leaveRequestId"></param>
        /// <returns></returns>
        Task<ServiceOutput> InitiateTemporaryAssignmentRequest(Guid serviceId, string userEmail,
           InitiateRequestDtoRoot payload, Language languageCode, string leaveRequestId = null);
        /// <summary>
        ///   Initiate Transfer Special Circumstances Request(bpm request id)
        /// </summary>
        /// <param name="serviceId"></param>
        /// <param name="userEmail"></param>
        /// <param name="payload"></param>
        /// <param name="languageCode"></param>
        /// <param name="leaveRequestId"></param>
        /// <returns></returns>
        Task<ServiceOutput> InitiateRotationExtentionRequest(Guid serviceId, string userEmail,
           InitiateRequestDtoRoot payload, Language languageCode, string leaveRequestId = null);

        /// <summary>
        ///   Initiate Exceptional Transfer Request(bpm request id)
        /// </summary>
        /// <param name="serviceId"></param>
        /// <param name="userEmail"></param>
        /// <param name="payload"></param>
        /// <param name="languageCode"></param>
        /// <param name="leaveRequestId"></param>
        /// <returns></returns>
        Task<ServiceOutput> InitiateExceptionalTransferRequest(Guid serviceId, string userEmail,
           InitiateRequestDtoRoot payload, Language languageCode, string leaveRequestId = null);

        /// <summary>
        ///    Initiate Job Vacancy Request(bpm request id)
        /// </summary>
        /// <param name="serviceId"></param>
        /// <param name="userEmail"></param>
        /// <param name="payload"></param>
        /// <param name="languageCode"></param>
        /// <param name="leaveRequestId"></param>
        /// <returns></returns>
        Task<ServiceOutput> InitiateJobVacancyRequest(Guid serviceId, string userEmail,
              InitiateJobVacencyDto Payload, Language languageCode, string leaveRequestId = null);

        /// <summary>
        ///   Initiate Job Application Request(bpm request id)
        /// </summary>
        /// <param name="serviceId"></param>
        /// <param name="userEmail"></param>
        /// <param name="payload"></param>
        /// <param name="languageCode"></param>
        /// <param name="leaveRequestId"></param>
        /// <returns></returns>
        Task<ServiceOutput> InitiateJobApplicationRequest(Guid serviceId, string userEmail,
            InitiateJobApplicationRequestDtoRoot payload, Language languageCode, string platform, string leaveRequestId = null);



        /// <summary>
        /// Update Request From Bpm
        /// </summary>
        /// <param name="dto"></param>
        /// <param name="languageCode"></param>
        /// <returns></returns>
        Task<bool> UpdateRequest(BpmUpdateRequestDto dto, Language languageCode);
        /// <summary>
        /// Update Request StatusFrom Bpm
        /// </summary>
        /// <param name="dto"></param>
        /// <returns></returns>
        Task<bool> UpdateRequestStatus(BpmUpdateRequestStatusDto dto);
        /// <summary>
        /// Update It Request From Bpm
        /// </summary>
        /// <param name="dto"></param>
        /// <returns></returns>
        Task<ServiceOutput> UpdateRequestIt(BpmUpdateRequestDto dto);
        /// <summary>
        /// Reopen Request
        /// </summary>
        /// <param name="dto"></param>
        /// <param name="email"></param>
        /// <returns></returns>
        Task<ServiceOutput> ReopenRequest(ReopenRequestDto dto, string email);

        /// <summary>
        /// Resubmit Request
        /// </summary>
        /// <param name="userEmail"></param>
        /// <param name="payload"></param>
        /// <param name="entity"></param>
        /// <returns></returns>
        Task<ServiceOutput> ResubmitRequest(string userEmail,
            InitiateRequestDtoRoot payload, Request entity = null);

        /// <summary>
        /// Resubmit Multiple Requests
        /// </summary>
        /// <param name="userEmail"></param>
        /// <param name="payload"></param>
        /// <param name="entity"></param>
        /// <returns></returns>
        Task<ServiceOutput> ResubmitMultipleRequests(string userEmail,
            List<InitiateRequestDtoRoot> payload, Request entity = null);


        /// <summary>
        /// Resubmit Request
        /// </summary>
        /// <param name="userEmail"></param>
        /// <param name="payload"></param>
        /// <param name="entity"></param>
        /// <returns></returns>
        Task<ServiceOutput> ResubmitRequest(string userEmail, string requestOrder, Language language);

        /// <summary>
        ///     Resend Request
        /// </summary>
        /// <param name="dto"></param>
        /// <param name="userEmail"></param>
        /// <param name="payload"></param>
        /// <param name="entity"></param>
        /// <returns></returns>
        Task<ServiceOutput> ResendRequestAsync(ExecuteActionDto dto, string userEmail,
            InitiateRequestDtoRoot payload, Request entity = null);
        /// <summary>
        /// Reopen Request
        /// </summary>
        /// <param name="dto"></param>
        /// <param name="email"></param>
        /// <returns></returns>
        Task<ServiceOutput> WithdrawRequest(WithdrawRequestDto dto, string email);

        /// <summary>
        ///     Withdraw Request By Business Service Name
        /// </summary>
        /// <param name="dto"></param>
        /// <param name="email"></param>
        /// <returns></returns>
        Task<ServiceOutput> WithdrawJobApplicationRequest(WithdrawRequestDto dto, string email);

        /// <summary>
        ///   Submit Request Additional Form
        /// </summary>
        /// <param name="payload"></param>
        /// <returns></returns>
        Task<ServiceOutput> SubmitRequestAdditionalForm(InitiateRequestDtoRoot payload, string userEmail);

        /// <summary>
        ///     Add Request Attachments
        /// </summary>
        /// <param name="requestId"></param>
        /// <param name="payload"></param>
        /// <param name="employee"></param>
        /// <returns></returns>
        Task<List<Guid>> AddRequestSubmittedAttachment(Guid requestId, InitiateRequestDtoRoot payload,
            CacheEmployeeDto employee);
        Task<ServiceOutput> AddPreviousAction(AddPreviousActionDto taskDto);
        Task<ServiceOutput> GetDelegationRequestsNoAsync(string userEmail);
        Task<ServiceOutput> GetChangeHRPolicyRequestsAsync(int pageNum, int pagesize, string keyWord);
        Task<ServiceOutput> GetChangeHRPolicyRequestsDetailsAsync(string key);
        Task<ServiceOutput> GetRequestDetailsAsync(string id);
        /// <summary>
        /// Get aL Request Details For BPM
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        Task<ServiceOutput> GetAllRequestDetailsAsync(string id);

        Task<ServiceOutput> GetById(Guid id, Language lang, string userEmail);
        /// </summary>
        /// <param DateTime="date"></param>
        /// <param userEmail="Email"></param>
        /// <returns></returns>
        Task<ServiceOutput> GetAllMyDashboardRequestsAsync(string? dateFrom, string? dateTo, string userEmail);

        Task<ServiceOutput> GetDashboardServicesReqsByDateAsync(string? dateFrom, string? dateTo, string userEmail);
        Task<ServiceOutput> UpdateRequestImportance(UpdateRequestImportanceDto dto);

        /*******************Admin Services ***********************/
        /// <summary>
        /// Get By Id For Admin
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        Task<ServiceOutput> GetByIdForAdminAsync(string id);
        /// <summary>
        /// Get Paged For Admin
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>

        Task<ServiceOutput> GetRequestsForAdminAllPagedAsync(BaseParam<RequestFilter> model);
        
        Task<ServiceOutput> GetRequestsAllPaged(BaseParam<RequestFilter> model);

        /// <summary>
        /// Export Excel Sheet Requests For Admin
        /// </summary>
        /// <param name="filter"></param>
        /// <returns></returns>
        Task<ServiceOutput> ExportRequestsForAdminAsync(RequestFilter filter);

        Task<ServiceOutput> teamCategorizedRequests(string dateFrom, string dateTo, string userName);
        Task<ServiceOutput> GetRequestsStatusesCounts(string dateFrom, string dateTo, string userName);
        Task<ServiceOutput> GetMyTeamRequestsWithStatus(string statusIds, string dateFrom, string dateTo, string userName);
        Task<ServiceOutput> GetPendingOnDataByCode(string pendingOnCode);
        Task<ServiceOutput> GetPreviousRequestsForEducationAllowance(string RequestID,string UserId);

        /// <summary>
        /// Resubmit Transfer Special Circumstances Request
        /// </summary>
        /// <param name="userEmail"></param>
        /// <param name="payload"></param>
        /// <param name="entity"></param>
        /// <returns></returns>
        Task<ServiceOutput> ResubmitTransferSpecialCircumstancesRequest(string userEmail, InitiateRequestDtoRoot payload);
        //Task<ServiceOutput> GetPreviousRequestsForEducationAllowance(Guid ServiceId, string UserId);
        Task<ServiceOutput> SendSavingDeductionEmailAsync(string requestOrder, bool isArrabic);
        System.Threading.Tasks.Task SendTempStopWithdrawReminderEmailAsync(bool isArrabic);


        /// <summary>
        /// Initiate Transfer Process Request
        /// </summary>
        /// <param name="serviceId"></param>
        /// <param name="userEmails"></param>
        /// <param name="payload"></param>
        /// <param name="languageCode"></param>
        /// <param name="leaveRequestId"></param>
        /// <param name="platform"></param>
        /// <returns></returns>
        Task<ServiceOutput> InitiateTransferProcessRequest(Guid serviceId, string userEmails, InitiateRequestDtoRoot payload,
            Language languageCode, string platform, string leaveRequestId = null);
        Task<ServiceOutput> ResubmitTemporaryAssignmentRequest(string userEmail, InitiateRequestDtoRoot payload);
        Task<ServiceOutput> ResubmitExceptionalTransferRequest(string userEmail, InitiateRequestDtoRoot payload, Request entity = null);
        Task<ServiceOutput> ResubmitRotationExtentionRequest(string userEmail, InitiateRequestDtoRoot payload);

        
        Task<ServiceOutput> InitiateFillVacancyRequest(Guid serviceId, string userEmail,
           InitiateRequestDtoRoot payload, Language languageCode, bool fetchCandidate);

        Task<ServiceOutput> ResubmitFillVacancyRequest(string userEmail, InitiateRequestDtoRoot payload, Request entity = null);

        Task<ServiceOutput> RotationWithdrawRequest(WithdrawRequestDto dto, string email);
        /// <summary>
        ///   Initiate Transfer Special Circumstances Request(bpm request id)
        /// </summary>
        /// <param name="serviceId"></param>
        /// <param name="userEmail"></param>
        /// <param name="payload"></param>
        /// <param name="languageCode"></param>
        /// <param name="leaveRequestId"></param>
        /// <returns></returns>
        Task<ServiceOutput> InitiateRotationProccessRequest(Guid serviceId, string userEmail,
           InitiateRequestDtoRoot payload, Language languageCode, string leaveRequestId = null);

        Task<ServiceOutput> InitiateConsultationRequest(Guid serviceId, string userEmail,
            InitiateRequestDtoRoot payload, Language languageCode, string leaveRequestId = null);

        Task<ActionResult<ServiceOutput>> UpdateRequestAction(BpmUpdateRequestActionDto dto);

    }
}

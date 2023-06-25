using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.Extensions.Configuration;
using RestSharp;
using SelfService.Domain.DTO;
using SelfService.Domain.Dto.Leaves;
using SelfService.Domain.DTO.Leaves;
using SelfService.Integration.Helpers.RestSharp;
using Youxel.Helpers.HttpClientHelper.ExternalHelper;
using System.IdentityModel.Tokens.Jwt;
using Youxel.Dtos.RequestAndResponse;

namespace SelfService.Integration.Repositories.LeaveRepository
{
    public class LeaveIntegrationRepository : ILeaveIntegrationRepository
    {
        #region Fields
        private readonly IConfiguration _configuration;
        private readonly IExternalHttpClient _externalHttpClient;
        private readonly IRestSharpContainer _restSharp;
        #endregion Fields


        #region Constructors

        public LeaveIntegrationRepository(IConfiguration configuration, IExternalHttpClient externalHttpClient, IRestSharpContainer restSharp)
        {
            _configuration = configuration;
            _externalHttpClient = externalHttpClient;
            _restSharp = restSharp;
        }

        #endregion Constructors


        #region Public Methods

        public async Task<AddEmployeeLeaveResponseDto> AddEmployeeLeave(AddEmployeeLeaveSapRequestDto employeeLeavesPostRequestDto, string employeeId)
        {
            var Environment = _configuration["EnvironmentSS:Environment"];
            if (employeeLeavesPostRequestDto.leaveType == "0650")
            {
                var employeeSickLeavesPostRequestDto = new AddEmployeeSickLeaveRequestDto();
                var startdate = DateTime.ParseExact(employeeLeavesPostRequestDto.startDate, "dd/MM/yyyy", null);
                employeeSickLeavesPostRequestDto.startDate = startdate.ToString("yyyy-MM-dd");
                var enddate = DateTime.ParseExact(employeeLeavesPostRequestDto.endDate, "dd/MM/yyyy", null);
                employeeSickLeavesPostRequestDto.endDate = enddate.ToString("yyyy-MM-dd");
                employeeSickLeavesPostRequestDto.attachment = employeeLeavesPostRequestDto.attachment;
                var url = _configuration["LeavesUrls:EmployeeSickLeavesPost"].Replace("{employee}", employeeId);
                var employeeLeaveResponse = await _restSharp.SendRequest<AddEmployeeLeaveResponseDto>(url, Method.POST,
                                    employeeSickLeavesPostRequestDto, headers: GetZatcaLeaveHeaders());
                return employeeLeaveResponse;
            }
            else
            {
                var url = _configuration["LeavesUrls:EmployeeLeaves"].Replace("{employee}", employeeId);
                var employeeLeaveResponse = await _restSharp.SendRequest<AddEmployeeLeaveResponseDto>(url, Method.POST,
                    employeeLeavesPostRequestDto, headers: GetZatcaLeaveHeaders());
                return employeeLeaveResponse;
            }

        }

        public async Task<AddEmployeeLeaveResponseDto> EditEmployeeLeavePut(EditEmployeeLeaveRequestDto employeeLeavesPostRequestDto, string leaveId, string employeeId)
        {
            var url = _configuration["LeavesUrls:EmployeeLeaves"].Replace("{employee}", employeeId) + "/" + leaveId;
            var employeeLeaveResponse = await _restSharp.SendRequest<AddEmployeeLeaveResponseDto>(url, Method.PUT,
                employeeLeavesPostRequestDto, headers: GetZatcaLeaveHeaders());
            return employeeLeaveResponse;
        }

        public async Task<AddEmployeeLeaveResponseDto> EditEmployeeLeavePatch(EditEmployeeLeaveRequestDto employeeLeavesPostRequestDto, string employeeId)
        {
            var url = _configuration["LeavesUrls:EmployeeLeaves"].Replace("{employee}", employeeId);
            var employeeLeaveResponse = await _restSharp.SendRequest<AddEmployeeLeaveResponseDto>(url, Method.PATCH,
                employeeLeavesPostRequestDto, headers: GetZatcaLeaveHeaders());
            return employeeLeaveResponse;
        }

        public async Task<AttachmentResponse> GetSapAttachment(string employeeId, string attachmentId)
        {
            var url = _configuration["GAZTMiddlewareServicesUrls:BaseV2URL"] + "/attachments/" + attachmentId;
            var response = await _restSharp.SendRequest<AttachmentResponse>(url, Method.GET,
                null, headers: GetZatcaHeaders());
            return response;
        }

        public async Task<PutEmployeeQuotaResponseDto> PutQuota(string employeeId, PutEmployeeQuotaRequestDto putEmployeeQuotaRequestDto)
        {
            var url = _configuration["LeavesUrls:PutEmployeeQuota"].Replace("{employee}", employeeId);
            var quota = await _restSharp.SendRequest<PutEmployeeQuotaResponseDto>(url, Method.PUT,
                putEmployeeQuotaRequestDto, headers: GetZatcaHeaders());
            return quota;
        }


        public async Task<AddEmployeeLeaveResponseDto> UpdateEmployeeLeave(string employeeId, string leaveType, string externalCode)
        {
            var url = _configuration["LeavesUrls:EmployeeLeaves"].Replace("{employee}", employeeId);
            var payload = new UpdateEmployeeLeaveSapRequestDto()
            {
                approvalStatus = "Pending",
                externalCode = externalCode,
                leaveType = leaveType
            };
            var response = await _restSharp.SendRequest<AddEmployeeLeaveResponseDto>(url, Method.PATCH,
                payload, headers: GetZatcaLeaveHeaders());
            return response;
        }


        public async Task<ContinueEducationCheckResponseDto> IsValidStudyExamLeave(string employeeId, string startDate, string endDate)
        {
            var url = _configuration["MicroServicesBaseUrls:BusinessService"] + _configuration["MicroServicesEndPoints:BusinessService:ContinueEducationCheck"];
            var payload = new ContinueEducationCheckRequestDto()
            {
                employeeId = employeeId,
                startDate = startDate,
                endDate = endDate
            };

            var response = await _restSharp.SendBasicRequest<ContinueEducationCheckResponseDto>(url, Method.POST, payload);
            return response;
        }

        #endregion Public Methods


        #region Private Methods
        private Dictionary<string, string> GetIBMHeaders()
        {
            return new Dictionary<string, string>()
            {
                {_configuration["GAZTERPHeaders:X-IBM-Client-Id-Header"], _configuration["GAZTERPHeaders:X-IBM-Client-Id"]},
                {_configuration["GAZTERPHeaders:X-IBM-Client-Secret-Header"], _configuration["GAZTERPHeaders:X-IBM-Client-Secret"]},
                { "Request-ID", Guid.NewGuid().ToString()}
            };

        }
        private Dictionary<string, string> GetZatcaHeaders()
        {
            return new Dictionary<string, string>()
            {
                {_configuration["GAZTERPHeaders:X-ZATCA-Client-Id-Header"], _configuration["GAZTERPHeaders:X-ZATCA-Client-Id"]},
                {_configuration["GAZTERPHeaders:X-ZATCA-Client-Secret-Header"], _configuration["GAZTERPHeaders:X-ZATCA-Client-Secret"]},
                { "Request-ID", Guid.NewGuid().ToString()}
            };

        }

        private Dictionary<string, string> GetZatcaLeaveHeaders()
        {
            return new Dictionary<string, string>()
            {
                {_configuration["GAZTERPHeaders:X-Leaves-Client-Id-Header"], _configuration["GAZTERPHeaders:X-ZATCA-Client-Id"]},
                {_configuration["GAZTERPHeaders:X-Leaves-Client-Secret-Header"], _configuration["GAZTERPHeaders:X-ZATCA-Client-Secret"]},
                { "Request-ID", Guid.NewGuid().ToString()}
            };

        }

        #endregion Private Methods




    }
}
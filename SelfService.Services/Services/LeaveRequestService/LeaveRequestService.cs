using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using SelfService.Domain.Abstraction;
using SelfService.Domain.DTO;
using SelfService.Domain.DTO.Leaves;
using SelfService.Entities.Entities;
using SelfService.Integration.Helpers;
using SelfService.Integration.Repositories.FileRepository;
using SelfService.Integration.Repositories.FileRepository.Dtos;
using SelfService.Integration.Repositories.LeaveRepository;
using SelfService.Services.Services.DelegationsService;
using SelfService.Services.Services.RequestServices;
using SelfService.Services.Services.UserServices;
using Youxel.BaseServices;
using Youxel.BaseServices.Models;
using Youxel.Dtos;
using StatusParent = SelfService.Entities.Enum.StatusParent;
using Task = System.Threading.Tasks.Task;

namespace SelfService.Services.Services.LeaveRequestService
{
    public class LeaveRequestService : ServiceResponse, ILeaveRequestService
    {
        #region Fields

        private readonly ILeaveIntegrationRepository _leaveIntegrationRepository;
        private readonly IUserCacheService _userCacheService;
        private readonly IConfiguration _configuration;
        private readonly IRequestService _requestService;
        private readonly IFileRepository _fileRepository;
        private readonly IIRequestRepository _requestRepository;
        private readonly IDelegationsService _delegationsService;
       


        #endregion Fields

        #region Constructors

        public LeaveRequestService(ILeaveIntegrationRepository leaveIntegrationRepository, IDelegationsService delegationsService,
            IUserCacheService userCacheService,
            IConfiguration configuration,
            IRequestService requestService,
            IFileRepository fileRepository, IIRequestRepository requestRepository)
        {
            _leaveIntegrationRepository = leaveIntegrationRepository;
            _userCacheService = userCacheService;
            _configuration = configuration;
            _requestService = requestService;
            _fileRepository = fileRepository;
            _requestRepository = requestRepository;
            _delegationsService = delegationsService;
        }

        #endregion Constructors

        #region Public Methods

        public async Task<ServiceOutput> AddEmployeeLeaveAsync(EmployeeLeaveRequestDto dto, string userEmail,
            Language languageCode,string platform)
        {
            dto.ActionType = "ADD";
            var employee = await _userCacheService.RestoreUserFromCache(userEmail, languageCode);
            if (employee == null) return GetResponse(false, "ERR_INT_25", false);
            AddEmployeeLeaveResponseDto employeeLeave;
            if (dto.AttachmentId is null && !dto.Attachments.Value.Any())
            {
                var sapDto = await MapToEditSapObject(dto, employee.PersonId);
                employeeLeave = await _leaveIntegrationRepository.EditEmployeeLeavePatch(sapDto, employee.PersonId);
            }
            else
            {
                var sapDto = await MapToAddSapObject(dto);

                //if (sapDto.leaveType == "7001" ) // Study Exam Leave type
                //{
                //    var isValidStudyExamLeaveResponse = await _leaveIntegrationRepository.IsValidStudyExamLeave(employee.PersonId, sapDto.startDate, sapDto.endDate);
                //    if (isValidStudyExamLeaveResponse?.Result?.IsValid != true)
                //        return GetResponse(new MoreInformation
                //        {
                //            ProviderErrorDetails = new ProviderErrorDetails
                //            {
                //                Message = isValidStudyExamLeaveResponse?.Result?.ErrorMessage,
                //                Status = "ERROR"
                //            }
                //        }, GetGeneralInitErrorCode(null), false);
                //}

                employeeLeave =
                    await _leaveIntegrationRepository.AddEmployeeLeave(sapDto, employee.PersonId);
            }
            if (employeeLeave == null)
                return GetResponse(false, "ERR_INT_61", false);
            if (employeeLeave?.Header?.Status?.Code != GaztStatusCode.Success)
            {
                if ((dto.LeaveType.Key == "0650" || dto.LeaveType.Key == "SickLeave_V3") && employeeLeave.Header?.MoreInformation?.ProviderErrorDetails == null)
                {
                    if (employeeLeave.Header?.MoreInformation == null)
                        employeeLeave.Header.MoreInformation = new MoreInformation();
                    employeeLeave.Header.MoreInformation.ProviderErrorDetails = new ProviderErrorDetails { Status = "ERROR", Message = employeeLeave.Header.MoreInformation.ProviderErrorMessage, Key = "ERROR" };
                    return GetResponse(employeeLeave.Header.MoreInformation, GetGeneralInitErrorCode(employeeLeave.Header.MoreInformation), false);
                }
                return GetResponse(employeeLeave.Header.MoreInformation, GetGeneralInitErrorCode(employeeLeave.Header.MoreInformation), false);
            }

                var employeeLeaveUpdate =  await _leaveIntegrationRepository.UpdateEmployeeLeave(employee.PersonId, SetValue(dto.LeaveType?.Key), employeeLeave.Result.ExternalCode);

            if (employeeLeaveUpdate.Header.Status.Code != GaztStatusCode.Success)
                return GetResponse(employeeLeaveUpdate.Header.MoreInformation, GetGeneralInitErrorCode(employeeLeaveUpdate.Header.MoreInformation), false);


            dto.ExternalCode = employeeLeave.Result.ExternalCode;
            var result = await CallInitiateRequest(dto, userEmail, languageCode, employeeLeave.Result.ExternalCode,platform);

            return result;
        }

        public async Task<ServiceOutput> EditLeaveRequestAsync(EmployeeLeaveRequestDto dto, string userEmail,
            Language languageCode,string platform)
        {
            string Status = "";
            if (!String.IsNullOrEmpty(dto.leaveStatus))
            {
                Status = dto.leaveStatus;
            }

            dto.ActionType = "EDIT";

            if (Status != "" && Status == "PENDING")
            {
                return await EditOrCancelLeaveRequestAsync(dto, userEmail, languageCode, EditSap, platform);
                //************************************************************************************************************************************************
                //*********************************************************Private local Methods******************************************************************
                //************************************************************************************************************************************************
                async Task<ServiceOutput> EditSap()
                {
                    var employee = await _userCacheService.RestoreUserFromCache(userEmail, languageCode);
                    if (employee == null) return GetResponse(false, "ERR_INT_25", false);
                    var sapDto = await MapToEditSapObject(dto, employee.PersonId);
                    AddEmployeeLeaveResponseDto employeeLeave;
                    if (dto.AttachmentId is null && !dto.Attachments.Value.Any())
                    {
                        employeeLeave = await _leaveIntegrationRepository.EditEmployeeLeavePatch(sapDto, employee.PersonId);
                    }
                    else
                    {
                        employeeLeave = await _leaveIntegrationRepository.EditEmployeeLeavePut(sapDto, sapDto.externalCode, employee.PersonId);
                    }

                    return employeeLeave.Header.Status.Code switch
                    {
                        GaztStatusCode.Success => null,
                        _ => GetResponse(employeeLeave.Header.MoreInformation, GetGeneralInitErrorCode(employeeLeave.Header.MoreInformation), false)
                    };
                }
            }

            return await EditOrCancelLeaveRequestAsync(dto, userEmail, languageCode, /*EditSap,*/ platform);

            //************************************************************************************************************************************************
            //*********************************************************Private local Methods******************************************************************
            //************************************************************************************************************************************************
            //async Task<ServiceOutput> EditSap()
            //{
            //    var employee = await _userCacheService.RestoreUserFromCache(userEmail, languageCode);
            //    if (employee == null) return GetResponse(false, "ERR_INT_25", false);
            //    var sapDto = await MapToEditSapObject(dto, employee.PersonId);
            //    AddEmployeeLeaveResponseDto employeeLeave;
            //    if (dto.AttachmentId is null && !dto.Attachments.Value.Any())
            //    {
            //        employeeLeave = await _leaveIntegrationRepository.EditEmployeeLeavePatch(sapDto, employee.PersonId);
            //    }
            //    else
            //    {
            //        employeeLeave = await _leaveIntegrationRepository.EditEmployeeLeavePut(sapDto, sapDto.externalCode, employee.PersonId);
            //    }

            //    return employeeLeave.Header.Status.Code switch
            //    {
            //        GaztStatusCode.Success => null,
            //        _ => GetResponse(employeeLeave.Header.MoreInformation, GetGeneralInitErrorCode(employeeLeave.Header.MoreInformation), false)
            //    };
            //}
        }

        public async Task<ServiceOutput> CancelLeaveRequestAsync(EmployeeLeaveRequestDto dto, string userEmail,string platform,
            Language languageCode)
        {
            dto.ActionType = "CANCEL";
            var employee = await _userCacheService.RestoreUserFromCache(userEmail, languageCode);
            if (employee == null) return GetResponse(false, "ERR_INT_25", false);
            if (!dto.IsFileManager && !string.IsNullOrEmpty(dto.AttachmentId))
            {
                var attachment = await GetAttachmentsSap(dto.AttachmentId, employee.PersonId);
                dto.AttachmentName = attachment?.name;
            }
            return await EditOrCancelLeaveRequestAsync(dto, userEmail, languageCode, null,"");
        }

        #endregion Public Methods


        #region Private Methods

        private async Task<ServiceOutput> EditOrCancelLeaveRequestAsync(EmployeeLeaveRequestDto dto, string userEmail,
            Language languageCode, Func<Task<ServiceOutput>> updateSapFunc ,string platform)
        {
            //update sap
            if (updateSapFunc != null)
            {
                var funResult = await updateSapFunc();
                if (funResult != null) return funResult;
            }


            var delegation = await _delegationsService.GetByCodeAsync(dto.ExternalCode);
            if (delegation != null)
            {
                dto.DelegationId = delegation?.Id?.ToString();
            }
          
            var request =
                await _requestRepository.FirstOrDefaultAsync(t =>
                    t.LeaveRequestId.ToLower() == dto.ExternalCode.ToLower(), include: t => t.Include(x => x.Service));
            if (request is null || request.StatusId == (int)StatusParent.Approved)
                return await CallInitiateRequest(dto, userEmail, languageCode, dto.ExternalCode,platform);
            return await CallResubmitRequest(dto, userEmail, request);
        }

        private async Task<ServiceOutput> EditOrCancelLeaveRequestAsync(EmployeeLeaveRequestDto dto, string userEmail,
            Language languageCode,  string platform)
        {


            var delegation = await _delegationsService.GetByCodeAsync(dto.ExternalCode);
            if (delegation != null)
            {
                dto.DelegationId = delegation?.Id?.ToString();
            }

            var request =
                await _requestRepository.FirstOrDefaultAsync(t =>
                    t.LeaveRequestId.ToLower() == dto.ExternalCode.ToLower(), include: t => t.Include(x => x.Service));
            if (request is null || request.StatusId == (int)StatusParent.Approved)
                return await CallInitiateRequest(dto, userEmail, languageCode, dto.ExternalCode, platform);
            return await CallResubmitRequest(dto, userEmail, request);
        }

        /// <summary>
        ///     Get Attachments As Base 64
        /// </summary>
        /// <param name="fileIds"></param>
        /// <returns></returns>
        private async Task<List<Base64ResponseDto>> GetAttachmentsBase64(List<Guid> fileIds)
        {
            var tokens = await _fileRepository.GetTokens(fileIds);
            var fileTokenDtoList = new List<FileTokenDto>();
            fileIds.ForEach(e =>
            {
                var dto = new FileTokenDto
                {
                    FileId = e,
                    Token = tokens.First(x => x.Id == e).Token
                };
                fileTokenDtoList.Add(dto);
            });
            var attachments = await _fileRepository.GetBase64ByFileIds(fileTokenDtoList);
            return attachments;
        }

        private string GetGeneralInitErrorCode(MoreInformation moreInformation)
        {
            return moreInformation?.ProviderErrorDetails == null
                ? "ERR_INT_05"
                : null;
        }
        private async Task<AddEmployeeLeaveSapRequestDto> MapToAddSapObject(EmployeeLeaveRequestDto dto)
        {
            var sapDto = new AddEmployeeLeaveSapRequestDto
            {
                accompanyingRelation = SetValue(dto.AccompanyingRelation?.Key),
                approvalStatus = "Pending",
                businessPermissionPurpose = SetValue(dto.BusinessPermissionPurpose?.Key),
                compassionateRelation = SetValue(dto.CompassionateRelation?.Key),
                endDate = dto.EndDate,
                endTime = dto.EndTime,
                leaveType = SetValue(dto.LeaveType?.Key),
                replacementUser = SetValue(dto.ReplacementUser?.Key),
                startDate = dto.StartDate,
                startTime = dto.StartTime,
                examDate = dto.ExamDate
            };
            var attachments = dto.Attachments != null
                ? await GetAttachmentsBase64(dto.Attachments.Value.Select(t => t.FileId).ToList())
                : null;
            if (attachments != null && attachments.Any())
            {
                var attachment = attachments.FirstOrDefault();
                if (attachment != null)
                {
                    sapDto.attachment = new LeaveRequestAttachment
                    {
                        name = attachment.AttachmentName,
                        content = attachment.AttachmentContent
                    };
                }
            }

            return sapDto;
        }

        private async Task<EditEmployeeLeaveRequestDto> MapToEditSapObject(EmployeeLeaveRequestDto dto, string personId)
        {
            var sapDto = new EditEmployeeLeaveRequestDto
            {
                accompanyingRelation = SetValue(dto.AccompanyingRelation?.Key),
                approvalStatus = "Pending",
                businessPermissionPurpose = SetValue(dto.BusinessPermissionPurpose?.Key),
                compassionateRelation = SetValue(dto.CompassionateRelation?.Key),
                endDate = dto.EndDate,
                endTime = dto.EndTime,
                leaveType = SetValue(dto.LeaveType?.Key),
                replacementUser = SetValue(dto.ReplacementUser?.Key),
                startDate = dto.StartDate,
                startTime = dto.StartTime,
                externalCode = dto.ExternalCode,
                examDate = dto.ExamDate
            };

            if (dto.IsFileManager)
                await GetAttachmentsFromFileManager();
            else
                await GetAttachmentsFromSap();


            return sapDto;
            //************************************************************************************************************************************************
            //*********************************************************Private local Methods******************************************************************
            //************************************************************************************************************************************************
            async Task GetAttachmentsFromFileManager()
            {
                var attachments = dto.Attachments != null
                    ? await GetAttachmentsBase64(dto.Attachments.Value.Select(t => t.FileId).ToList())
                    : null;
                if (attachments != null && attachments.Any())
                {
                    var attachment = attachments.FirstOrDefault();
                    if (attachment != null)
                    {
                        sapDto.attachment = new LeaveRequestAttachment
                        {
                            name = attachment.AttachmentName,
                            content = attachment.AttachmentContent
                        };
                    }
                }
            }

            async Task GetAttachmentsFromSap()
            {
                var attachment = await GetAttachmentsSap(dto.AttachmentId, personId);
                if (attachment != null)
                {
                    sapDto.attachment = new LeaveRequestAttachment
                    {
                        name = attachment.name,
                        content = attachment.content
                    };
                    dto.AttachmentName = attachment.name;
                }
            }
        }

        async Task<AttachmentData> GetAttachmentsSap(string attachmentId, string personId)
        {
            var attachment = attachmentId != null
                ? await _leaveIntegrationRepository.GetSapAttachment(personId, attachmentId)
                : null;
            return attachment?.data;
        }

        private InitiateRequestDtoRoot PrepareInitiateRequest(dynamic dto)
        {
            return new InitiateRequestDtoRoot
            {
                Payload = new[]
                {
                    new InitiateRequestDto
                    {
                        id = "leavesDataView",
                        multipleValue = false,
                        type = "customComponent",
                        name = "leaves",
                        label = "leaves",
                        value = new List<dynamic> {dto}
                    },
                    new InitiateRequestDto
                    {
                        id = "oldLeavesDataView",
                        multipleValue = false,
                        label = "oldLeaves",
                        type = "customComponent",
                        name = "oldLeaves",
                        value = new List<dynamic>()
                    }
                },
                FormCode = _configuration["LeavesFormCode"],
                FormVersion = int.Parse(_configuration["LeavesFormVersion"]),
                ControllersNamesAr = new List<string>(),
                ControllersNamesEn = new List<string>()
            };
        }

        private async Task<ServiceOutput> CallInitiateRequest(dynamic dto, string userEmail, Language languageCode,
            string externalCode,string platform)
        {
            var serviceId = Guid.Parse(_configuration["LeavesServiceId"]);

            var result = await _requestService.InitiateRequest(serviceId, userEmail, PrepareInitiateRequest(dto),
                languageCode, platform,
                externalCode);

            return result;
        }

        private async Task<ServiceOutput> CallResubmitRequest(dynamic dto, string userEmail, Request request)
        {

            var result = await _requestService.ResubmitRequest(userEmail, PrepareInitiateRequest(dto), request);
            return result;
        }

        private string SetValue(string value)
        {
            return string.IsNullOrEmpty(value) ? null : value;
        }
        #endregion Private Methods
    }
}
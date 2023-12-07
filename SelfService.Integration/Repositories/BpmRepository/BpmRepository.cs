using System;
using System.Collections.Generic;
using System.Dynamic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using Newtonsoft.Json;
using RestSharp;
using SelfService.Domain.DTO;
using SelfService.Domain.DTO.BpmDto.Request.RequestDtos;
using SelfService.Domain.DTO.UserDetails;
using SelfService.Domain.IntegrationUrls;
using SelfService.Entities.Entities;
using SelfService.Integration.Dto;
using SelfService.Integration.Helpers.RestSharp;
using SelfService.Integration.Repositories.BpmRepository.Dtos.AddComment;
using SelfService.Integration.Repositories.BpmRepository.Dtos.CompleteTask;
using SelfService.Integration.Repositories.BpmRepository.Dtos.DelegateTask;
using SelfService.Integration.Repositories.BpmRepository.Dtos.GetDelegatedTasks;
using SelfService.Integration.Repositories.BpmRepository.Dtos.GetMyTasks;
using SelfService.Integration.Repositories.BpmRepository.Dtos.GetTasksByRequest;
using SelfService.Integration.Repositories.BpmRepository.Dtos.InitiateRequest;
using SelfService.Integration.Repositories.BpmRepository.Dtos.ReopenRequest;
using SelfService.Integration.Repositories.BpmRepository.Dtos.Dashboard;
using SelfService.Integration.Repositories.BpmRepository.Dtos.RoleMembers;
using SelfService.Integration.Repositories.BpmRepository.Dtos.TaskAssignee;
using SelfService.Integration.Repositories.BpmRepository.Dtos.TerminateProcess;
using Youxel;
using Youxel.Configurations;
using Youxel.Dtos;
using Youxel.Exceptions;
using Youxel.Helpers.Regex;
using Youxel.BaseServices.Models;
using RestSharp.Extensions;
using ServiceStack;
using SelfService.Entities.Consts;
using System.Reflection.Metadata;
using SelfService.Integration.Repositories.BpmCandidatesFillingVacancy;
using SelfService.Integration.Repositories.BpmRepository.Dtos.ValidateTaskOwner;

namespace SelfService.Integration.Repositories.BpmRepository
{
    public class BpmRepository : IBpmRepository
    {
        private readonly IConfiguration _configuration;
        private readonly ExternalServicesUrls _externalServicesUrls;
        private readonly string _language;
        private readonly ILogger<BpmRepository> _logger;
        private readonly IRestSharpContainer _restSharpContainer;

        public BpmRepository(ExternalServicesUrls externalServicesUrls,
            ILogger<BpmRepository> logger, IConfiguration configuration, IRestSharpContainer restSharpContainer)
        {
            _externalServicesUrls = externalServicesUrls;
            _logger = logger;
            _configuration = configuration;
            _restSharpContainer = restSharpContainer;
            _language = Thread.CurrentThread.CurrentCulture.TwoLetterISOLanguageName;
        }

        #region Public Methods

        /// <summary>
        /// Initiate Request With Bpm
        /// </summary>
        /// <param name="service"></param>
        /// <param name="userDetails"></param>
        /// <param name="lang"></param>
        /// <param name="payload"></param>
        /// <param name="requestOrder"></param>
        /// <param name="isResubmit"></param>
        /// <returns></returns>
        public async Task<bool> InitiateBpmRequest(Service service, UserProfileDto userDetails, Language lang,
            InitiateRequestPayload payload, string requestOrder, bool isResubmit, string requestedBy, OnBehalf onGstcBehalf = null)
        {
            if (userDetails == null)
                throw new YouxelException("User Details is Null from cache and user manager service");


            var dto = PrepareInitiateBpmRequestDto(payload, service, userDetails, lang, requestOrder, isResubmit, requestedBy, onGstcBehalf);
            LogWriter1.LogWrite(JsonConvert.SerializeObject( dto), "InitiateBpmRequest", "requestOrder: "+ requestOrder);
            var root = new InitiateRequestRootRequest
            {
                ProvisionServiceRq = dto
            };
            _logger.LogInformation("Bpm-INFO: Initiate Request Payload" + JsonConvert.SerializeObject(root));

            var result =
                await _restSharpContainer.SendBasicRequest<InitiateRequestResponse>(
                    _externalServicesUrls.BpmInitiateRequestUrl, Method.POST, root, null, _externalServicesUrls.LogBpmProvisionResponse?.ToLower() == "true");

            if (result == null)
            {
                _logger.LogInformation("Response From Bpm Is Null");
                return false;
            }

            return result?.Status?.ToLower() == "success";
        }

        /// <summary>
        /// Initiate Request With EMS Bpm
        /// </summary>
        /// <param name="service"></param>
        /// <param name="userDetails"></param>
        /// <param name="lang"></param>
        /// <param name="payload"></param>
        /// <param name="requestOrder"></param>
        /// <param name="isResubmit"></param>
        /// <returns></returns>
        public async Task<bool> InitiateEmsBpmRequest(Service service, UserProfileDto userDetails, Language lang,
            InitiateRequestPayload payload, string requestOrder, bool isResubmit, string requestedBy)
        {
            if (userDetails == null)
                throw new YouxelException("User Details is Null from cache and user manager service");


            var dto = PrepareInitiateBpmRequestDto(payload, service, userDetails, lang, requestOrder, isResubmit, requestedBy);

            var root = new InitiateRequestRootRequest
            {
                ProvisionServiceRq = dto
            };
            _logger.LogInformation("Bpm-INFO: Initiate Request Payload" + JsonConvert.SerializeObject(root));

            var result =
                await _restSharpContainer.SendBasicRequest<InitiateRequestResponse>(
                    _externalServicesUrls.EMsBpmInitiateRequestUrl, Method.POST, root, null, _externalServicesUrls.LogBpmProvisionResponse?.ToLower() == "true");

            if (result == null)
            {
                _logger.LogInformation("Response From Bpm Is Null");
                return false;
            }

            return result.Status.ToLower() == "success";

        }

        /// <summary>
        /// Get My Tasks Total Count
        /// </summary>
        /// <param name="userEmail"></param>
        /// <param name="lang"></param>
        /// <returns></returns>
        public async Task<int> GetTotalBpmTasks(List<string> userEmails, Language lang)
        {
            var userEmailsList = userEmails.Aggregate(string.Empty, (current, userEmail) => current + userEmail);
            var root = PrepareGetMyTasksDto(userEmails, 0, 1);
            var result =
                await _restSharpContainer.SendBasicRequest<GetMyTasksResponse>(_externalServicesUrls.BpmGetMyTasksUrl,
                    Method.POST, root);


            if (result != null)
            {
                if (result.TotalTasksCount != null)
                {
                    var total = int.Parse(result.TotalTasksCount);

                    return total;
                }

                SharedMethods.SetUserIdLogError(userEmailsList);
                _logger.LogError("Bpm-ERROR: GetTotalBpmTasks Api Returns " + result.ErrorDescription);
                return 0;
            }

            return 0;
        }

        /// <summary>
        /// Get My Tasks
        /// </summary>
        /// <param name="userEmails"></param>
        /// <param name="lang"></param>
        /// <param name="startIndex"></param>
        /// <param name="endIndex"></param>
        /// <returns></returns>
        public async Task<(BpmTasks, int)> GetBpmTasks(List<string> userEmails, Language lang, int? startIndex, int? endIndex)
        {
            var total = 0;
            int? sIndex = startIndex, eIndex = endIndex;

            var rootRequest = PrepareGetMyTasksDto(userEmails, null, null);

            var result =
                await _restSharpContainer.SendBasicRequest<GetMyTasksResponse>(_externalServicesUrls.BpmGetMyTasksUrl,
                    Method.POST, rootRequest);

            if (result?.Status.ToLower() != "success")
            {
                _logger.LogError("Bpm-ERROR: GetBpmTasks Api Returns " + result?.ErrorDescription);
                return (null, 0);
            }

            if (result.TotalTasksCount != null)
            {
                total = int.Parse(result.TotalTasksCount);
            }


            // reverse index
            if (eIndex > 0)
            {
                startIndex = total > eIndex ? total - eIndex : 0;
                endIndex = total - sIndex;
            }

            // get list

            var tasksList = result.TasksList.OrderBy(r => r.Date).ToList();
            //var lst = tasksList.GetRange(Convert.ToInt32(startIndex), Convert.ToInt32(endIndex) - Convert.ToInt32(startIndex));
            var tasks = new BpmTasks
            {
                Tasks = tasksList,
                TotalTasksCount = result.TotalTasksCount
            };
            return (tasks, total);

        }

        public async Task<GetDelegatedTasksRs> GetDelegatedTasks(GetDelegatedTasksBody dto)
        {
            var result =
                await _restSharpContainer.SendBasicRequest<GetDelegatedTasksResponseRoot>(_externalServicesUrls.BpmGetDelegatedTasksUrl,
                    Method.POST, PreparePbmDto());

            return result?.GetDelegatedTasksRs?.TasksList == null ? LogErrorAndReturnNull() : result.GetDelegatedTasksRs;


            //************************************************************************************************************************************************
            //*********************************************************Private local Methods******************************************************************
            //************************************************************************************************************************************************
            GetDelegatedTasksRootRequest PreparePbmDto()
            {
                return new GetDelegatedTasksRootRequest
                {
                    GetDelegatedTasksRq = new GetDelegatedTasksRq()
                    {
                        Body = dto,
                        Header = PrepareCommonHeader("GetDelegatedTasks")
                    }
                };
            }

            GetDelegatedTasksRs LogErrorAndReturnNull()
            {
                _logger.LogError("Bpm-ERROR: GetDelegatedTasks Api Returns " + JsonConvert.SerializeObject(result));
                return null;
            }
        }


        public async Task<bool> GetPrivateCommentsaAailabilityPerUser(string userName)
        {
            var result =
                await _restSharpContainer.SendBasicRequest<IsWithListForPrivateComments>(_externalServicesUrls.BpmPrivateCommentsWhiteListURL + userName, Method.GET);

            return result?.IsWhiteListed?.ToLower() == "true";
        }

        /// <summary>
        /// Get Employees Assigned On Task
        /// </summary>
        /// <param name="taskId"></param>
        /// <param name="lang"></param>
        /// <param name="userEmail"></param>
        /// <returns></returns>
        public async Task<GetTaskAssigneeResponse> GetTaskAssignee(string taskId, Language lang, string userEmail)
        {
            var requester = "";
            if (!string.IsNullOrEmpty(userEmail))
                try
                {
                    requester = Regex.GetUserId(userEmail);

                }
                catch (Exception ex)
                {
                    _logger.LogError($"Bpm-ERROR: Get Task Assignee for user {userEmail} with error :{ex.InnerException}");
                }
            var body = new GetTaskAssigneeBody
            {
                TaskId = taskId,
                Requester = requester
            };
            var getTaskAssigneeRq = new GetTaskAssigneeRq
            {
                Header = PrepareCommonHeader("GetTaskAssignee"),
                Body = body
            };

            var root = new GetTaskAssigneeRootRequest
            {
                GetTaskAssigneeRq = getTaskAssigneeRq
            };


            var result =
                await _restSharpContainer.SendBasicRequest<GetTaskAssigneeResponse>(
                    _externalServicesUrls.BpmGetTaskAssigneeUrl, Method.POST, root);

            if (result?.Status.ToLower() != "success")
            {
                //throw new YouxelException($"Bpm Error - Get Task Assignee: {result?.ErrorDescription}");
                return new GetTaskAssigneeResponse();
            }

            return result;
        }

        /// <summary>
        /// Get Employees Assigned On Tasks List
        /// </summary>
        /// <param name="taskId"></param>
        /// <param name="lang"></param>
        /// <param name="userEmail"></param>
        /// <returns></returns>
        public async Task<GetTaskAssigneeResponse> GetTasksListAssignee(List<string> tasksIds, Language lang, string userEmail)
        {
            var requester = "";
            if (!string.IsNullOrEmpty(userEmail))
                try
                {
                    requester = Regex.GetUserId(userEmail);
                }
                catch (Exception ex)
                {
                    _logger.LogError($"Bpm-ERROR: Get Task Assignee for user {userEmail} with error :{ex.InnerException}");
                }
            var body = new GetTaskListAssigneeBody
            {
                TasksIdList = tasksIds,
                Requester = requester
            };
            var getTaskListAssigneeRq = new GetTaskListAssigneeRq
            {
                Header = PrepareCommonHeader("GetTaskListAssignee"),
                Body = body
            };

            var root = new GetTaskListAssigneeRootRequest
            {
                GetTaskListAssigneeRq = getTaskListAssigneeRq
            };
            var result =
                await _restSharpContainer.SendBasicRequest<GetTaskAssigneeResponse>(
                    _externalServicesUrls.BpmGetTaskListAssigneeUrl, Method.POST, root);

            if (result?.Status.ToLower() != "success")
            {
                //throw new YouxelException($"Bpm Error - Get Task Assignee: {result?.ErrorDescription}");
                return new GetTaskAssigneeResponse();
            }

            return result;
        }

        /// <summary>
        /// Get Tasks Count By request Id ( Used For Policy Authorization )
        /// </summary>
        /// <param name="userEmail"></param>
        /// <param name="requestId"></param>
        /// <returns></returns>
        public async Task<BpmRequestTasks> GetTasksCountByRequestId(string userEmail, string requestId)
        {
            var rootRequest = PrepareGetTasksByRequestIdDto("Get Task By Request Id", userEmail, requestId);

            var result =
                await _restSharpContainer.SendBasicRequest<GetMyTasksResponse>(
                    _externalServicesUrls.BpmGetTasksByRequestUrl, Method.POST, rootRequest);

            if (result?.Status.ToLower() != "success")
            {
                _logger.LogError("Bpm-ERROR: Get Tasks By Request Id Api Returns " + result?.ErrorDescription);
                return null;
            }

            var tasks = new BpmRequestTasks
            {
                TotalTasksCount = result.TotalTasksCount
            };
            return tasks;
        }

        /// <summary>
        /// Delegate Task To Another Level
        /// </summary>
        /// <param name="body"></param>
        /// <returns></returns>
        public async Task<bool> DelegateTask(DelegateTaskBody body)
        {
            var delegateObj = new DelegateTaskRq
            {
                Body = body,
                Header = PrepareCommonHeader("DelegateTask", body.RequestId)
            };

            var rootRequest = new DelegateTaskRootRequest
            {
                ReassignTaskRq = delegateObj
            };

            //_logger.LogInformation("Bpm-INFO:Delegate Task" + JsonConvert.SerializeObject(rootRequest));



            var result =
                await _restSharpContainer.SendBasicRequest<DelegateTaskResponse>(
                    _externalServicesUrls.BpmDelegateTaskUrl, Method.POST, rootRequest);

            if (result?.Status.ToLower() != "success") throw new YouxelException(result?.ErrorDescription);

            return true;
        }

        public async Task<bool> ValidateTaskOwner(ValidateTaskOwnerBody validateTaskOwnerBody)
        {
            //_logger.LogInformation("Bpm-INFO: Complete Task Payload" + JsonConvert.SerializeObject(root));
            var result =
                await _restSharpContainer.SendBasicRequest<ValidateTaskOwnerResponse>(
                    _externalServicesUrls.ValidateTaskOwnerUrl, Method.POST, validateTaskOwnerBody);

            if (result?.errorMessage.ToLower() != "success")
                return false;

            return result.IsOwner;
        }
        /// <summary>
        /// Execute Action On My Task
        /// </summary>
        /// <param name="completeTaskBody"></param>
        /// <param name="requestId"></param>
        /// <param name="payload"></param>
        /// <returns></returns>
        public async Task<bool> CompleteTask(CompleteTaskBody completeTaskBody, string requestId, InitiateRequestPayload payload)
        {
            //completeTaskBody.AdditionalForm = PrepareForm(payload);
            var completeTaskRq = new CompleteTaskRq
            {
                Header = PrepareCommonHeader("CompleteTask", requestId),
                Body = completeTaskBody,
            };

            var root = new CompleteTaskRootRequest
            {
                CompleteTaskRq = completeTaskRq
            };

            //_logger.LogInformation("Bpm-INFO: Complete Task Payload" + JsonConvert.SerializeObject(root));
            var result =
                await _restSharpContainer.SendBasicRequest<CompleteTaskResponse>(
                    _externalServicesUrls.BpmCompleteTaskUrl, Method.POST, root);

            if (result?.Status.ToLower() != "success")
                throw new YouxelException($"Bpm Error - CompleteTask: {result?.ErrorDescription}");

            return true;
        }
        public async Task<bool> HoldResumeTask(CompleteTaskBody completeTaskBody, string requestId, InitiateRequestPayload payload)
        {
            //completeTaskBody.AdditionalForm = PrepareForm(payload);
            var completeTaskRq = new CompleteTaskRq
            {
                Header = PrepareCommonHeader("CompleteTask", requestId),
                Body = completeTaskBody,
            };

            var root = new CompleteTaskRootRequest
            {
                CompleteTaskRq = completeTaskRq
            };
            var taskStatus = completeTaskBody.UserAction == "SUSPEND" ? "suspended" : "active";
            var url = "?taskId=" + completeTaskBody.TaskId + "&taskStatus=" + taskStatus;
            //_logger.LogInformation("Bpm-INFO: Complete Task Payload" + JsonConvert.SerializeObject(root));
            var result =
                await _restSharpContainer.SendBasicRequest<CompleteTaskResponse>(
                    _externalServicesUrls.BpmSuspendResumeTask + url, Method.POST, "{}");

            if (result?.Status?.ToLower() != "success")
                throw new YouxelException($"Bpm Error - CompleteTask: {result?.ErrorDescription}");

            return true;
        }
        /// <summary>
        /// Terminate Process At Bpm Side Using ProcessId
        /// </summary>
        /// <param name="terminateProcessBody"></param>
        /// <returns></returns>
        public async Task<bool> TerminateProcess(TerminateProcessBody terminateProcessBody, string requestOrder)
        {
            var terminateRq = new TerminateProcessRq
            {
                Body = terminateProcessBody,
                Header = PrepareCommonHeader("TerminateProcess", requestOrder)
            };

            var rootRequest = new TerminateProcessRootRequest
            {
                TerminateProcessRq = terminateRq
            };

            var result =
                await _restSharpContainer.SendBasicRequest<TerminateProcessResponse>(
                    _externalServicesUrls.BpmTerminateProcessUrl, Method.POST, rootRequest);

            if (result.Status.ToLower() != "success")
                throw new YouxelException($"Bpm Error - Terminate Process: {result.ErrorDescription}");

            return true;
        }

        /// <summary>
        /// Reopen Request With Bpm
        /// </summary>
        /// <param name="reopenRequestBody"></param>
        /// <param name="requestId"></param>
        /// <returns></returns>
        public async Task<bool> ReopenRequest(ReopenRequestBody reopenRequestBody, string requestId)
        {
            var completeTaskRq = new ReopenServiceRequestRqRq
            {
                Header = PrepareCommonHeader("Re-open Request", requestId),
                Body = reopenRequestBody
            };

            var root = new ReopenRequestRootRequest
            {
                ReopenServiceRequestRqRq = completeTaskRq
            };


            var result =
                await _restSharpContainer.SendBasicRequest<ReopenRequestResponse>(
                    _externalServicesUrls.BpmReopenRequestUrl, Method.POST, root);

            if (result?.Status.ToLower() != "success")
                throw new YouxelException($"Bpm Error - Reopen Request: {result?.ErrorDescription}");
            return true;
        }

        /// <summary>
        /// Add Comment For IT Service To Remedy System
        /// </summary>
        /// <param name="dto"></param>
        /// <param name="requestId"></param>
        /// <returns></returns>
        public async Task<bool> AddCommentToRemdySystem(AddBpmRequestCommentBody dto, string requestId)
        {
            var addCommentRq = new AddBpmRequestCommentRq
            {
                Header = PrepareCommonHeader("Add Comment", requestId),
                Body = dto
            };

            var root = new AddBpmRequestCommentRoot
            {
                AddCommentRq = addCommentRq
            };

            //_logger.LogInformation("Bpm-INFO: Add Comment  Payload" + JsonConvert.SerializeObject(root));

            var result =
                await _restSharpContainer.SendBasicRequest<ReopenRequestResponse>(_externalServicesUrls.BpmAddComment,
                    Method.POST, root);

            if (result?.Status.ToLower() != "success")
                throw new YouxelException($"Bpm Error - Add Comment : {result?.ErrorDescription}");
            return true;
        }


        public ProvisionServiceRq PrepareInitiateBpmRequestDto(InitiateRequestPayload payload, Service service,
            UserProfileDto userDetails, Language lang, string requestOrder, bool isResubmit, string requestedBy, OnBehalf onGstcBehalf = null)
        {
            var additionalObjects = new List<AdditionalInfo>();
            var additionalInfo = new AdditionalInfo
            {
                Name = "ProcessType",
                Value = service.BusinessServiceName
            };
            if (service.BusinessServiceName.Contains(":"))
            {
                var names = service.BusinessServiceName.Split(":");
                additionalInfo.Value = names[0];
                var additionalInfo2 = new AdditionalInfo
                {
                    Name = "SubProcessType",
                    Value = names[1]
                };
                additionalObjects.Add(additionalInfo2);
            }

            additionalObjects.Insert(0, additionalInfo);




            var channelId = "";

            var root = AppSettingsConfigurations.ReadConfigurationFromAppSettings();

            var aspnetcoreEnvironment = root.GetSection("ENVIRONMENT");


            if ("Development" == aspnetcoreEnvironment["Current"]) channelId = "DEV";

            var request =
                new ProvisionServiceRq
                {
                    Header = new BpmCommonHeader(service.BusinessServiceName, "Diwan", channelId: channelId,
                        language: lang == Language.En ? "ENGLISH" : "ARABIC", additionalInfo: additionalObjects,
                        requestId: requestOrder, isResubmit: isResubmit ? "true" : "false"),
                    Body = new ProvisionServiceBody()
                };


            request.Body.Form = PrepareForm(payload);

            request.Body.User = userDetails.UserERP;
            request.Body.UserAd = userDetails.UserAD;
            request.Body.OnBehalf = onGstcBehalf ?? new OnBehalf { RequestBy = requestedBy };
            //Console.Clear();
            //Console.WriteLine(JsonConvert.SerializeObject(request));

            return request;
        }

        /// <summary>
        /// Get My Tasks
        /// </summary>
        /// <param name="userEmails"></param>
        /// <returns></returns>
        public async Task<(BpmTasks, int)> GetBpmTasks(List<string> userEmails)
        {
            var total = 0;
            var rootRequest = PrepareGetMyTasksDto(userEmails, null, null);
            var result =
            await _restSharpContainer.SendBasicRequest<GetMyTasksResponse>(_externalServicesUrls.BpmGetMyTasksUrl,
            Method.POST, rootRequest);
            if (result?.Status.ToLower() != "success")
            {
                _logger.LogError("Bpm-ERROR: GetBpmTasks Api Returns " + result?.ErrorDescription);
                return (null, 0);
            }

            if (result.TotalTasksCount != null)
            {
                total = int.Parse(result.TotalTasksCount);
            }
            var tasks = new BpmTasks
            {
                Tasks = result.TasksList,
                TotalTasksCount = result.TotalTasksCount
            };
            return (tasks, total);
        }

        /// <summary>
        /// Get Role Members
        /// </summary>
        /// <param name="roleName"></param>
        /// <returns></returns>
        public async Task<GetRoleMembersResponse> GetRoleMembers(string roleName)
        {
            var getRoleMembersRq = new GetRoleMembersRq
            {
                Header = PrepareCommonHeader("GetRoleMember"),
            };

            var root = new GetRoleMembersRootRequest
            {
                GetRoleMembersRq = getRoleMembersRq
            };

            var url = string.Concat(_externalServicesUrls.BpmGetRoleMembersUrl, roleName);
            var result =
                await _restSharpContainer.SendBasicRequest<GetRoleMembersResponse>(
                    url, Method.GET, root);

            //if (result?.Status.ToLower() != "success")
            //{
            //    return new GetRoleMembersResponse();
            //}

            return result;
        }
        public async Task<DashboardCategoriesPerManagerUser> GetMainCategoryServicesList(DashboardUserBody requestsBody)
        {
            var result =
                await _restSharpContainer.SendBasicRequest<DashboardCategoriesPerManagerUser>(
                    _externalServicesUrls.GetMainCategoryServicesList, Method.POST, requestsBody);

            if (result == null)
            {
                _logger.LogError("Bpm-ERROR: GetMainCategoryServicesList " + result?.ErrorDescription);
                return null;
            }

            return result;
        }

        public async Task<DashboardRolesResponse> GetRolesPerService(DashboardRolesRequest requestsBody)
        {
            var result =
                await _restSharpContainer.SendBasicRequest<DashboardRolesResponse>(
                    _externalServicesUrls.GetRolesPerService, Method.POST, requestsBody);

            if (result == null)
            {
                _logger.LogError("Bpm-ERROR: GetRolesPerService " + result?.ErrorDescription);
                return null;
            }

            return result;
        }
        public async Task<GetDepartmentGroupFromKeyResponse> GetDepartmentGroupsfromKey(DepartmentGroupsfromKeyInput requestsBody)
        {
            var result =
                await _restSharpContainer.SendBasicRequest<GetDepartmentGroupFromKeyResponse>(
                    _externalServicesUrls.GetDepartmentGroupsfromKey, Method.POST, requestsBody);

            if (result == null)
            {
                _logger.LogError("Bpm-ERROR: GetRolesPerService " + result?.ErrorDescription);
                return null;
            }

            return result;
        }



        public async Task<DashboardCategorizedResponse> GetUsersRequestsCategorized(DashboardRequestsBody requestsBody)
        {


            var result =
                await _restSharpContainer.SendBasicRequest<DashboardCategorizedResponse>(
                    _externalServicesUrls.BpmGetUsersRequestsCategorized, Method.POST, requestsBody);

            if (result == null)
            {
                _logger.LogError("Bpm-ERROR: GetUsersRequestsCategorized " + result?.ErrorDescription);
                return null;
            }

            return result;
        }


        public async Task<DashboardRequestsStatusesCountsResponse> GetRequestsStatusesCounts(DashboardRequestsBody requestsBody)
        {


            var result =
                await _restSharpContainer.SendBasicRequest<DashboardRequestsStatusesCountsResponse>(
                    _externalServicesUrls.BpmGetAllRequestsStatusesCounts, Method.POST, requestsBody);

            if (result == null)
            {
                _logger.LogError("Bpm-ERROR: GetRequestsStatusesCounts " + result?.ErrorDescription);
                return null;
            }

            return result;
        }


        public async Task<DashboardRequestsPerTeamResponse> GetMyTeamRequestsWithStatus(DashboardRequestsBodyWithStatusId requestsBodyWithStatusId)
        {


            var result =
                await _restSharpContainer.SendBasicRequest<DashboardRequestsPerTeamResponse>(
                    _externalServicesUrls.BpmGetMyTeamRequestsWithStatus, Method.POST, requestsBodyWithStatusId);

            if (result == null)
            {
                _logger.LogError("Bpm-ERROR: GetMyTeamRequestsWithStatus " + result?.ErrorDescription);
                return null;
            }

            return result;
        }

        public async Task<Integration.Repositories.BpmRepository.Dtos.Dashboard.SubCategoryChartFromBpm> subCategoryChart(SelfService.Integration.Repositories.BpmRepository.Dtos.Dashboard.RequestSearchChartDto input)
        {
            var inputToBpm = new RequestSearchToBpm()
            {
                RequestOrder = String.IsNullOrEmpty(input.RequestId) ? null : input.RequestId,
                CatId = input.SubCategoryId.HasValue ? input.SubCategoryId.ToString() : null,
                ParentCategoryId = input.MainCategoryId.HasValue ? input.MainCategoryId.ToString() : null,
                ServiceId = input.ServiceId.HasValue ? input.ServiceId.ToString() : null,
                StatusId = input.StatusId.HasValue ? input.StatusId.ToString() : null,
                FromDate = input.FromDate.ToString("yyyy-MM-dd"),
                ToDate = input.ToDate.AddDays(1).ToString("yyyy-MM-dd"),
            };

            if (!String.IsNullOrEmpty(inputToBpm.ServiceId))
            {
                inputToBpm.ParentCategoryId = null;
                inputToBpm.CatId = null;
            }
            var result =
                await _restSharpContainer.SendBasicRequest<Integration.Repositories.BpmRepository.Dtos.Dashboard.SubCategoryChartFromBpm>(
                    _externalServicesUrls.BpmsubCategoryChart, Method.POST, inputToBpm);

            if (result == null)
            {
                _logger.LogError("Bpm-ERROR: subCategoryChart " + result?.ErrorDescription);
                return null;
            }

            return result;
        }
        public async Task<VPDashboardRequestsStatusesCountsResponse_Chart> requestPerStatus(SelfService.Integration.Repositories.BpmRepository.Dtos.Dashboard.RequestSearchChartDto input)
        {
            var inputToBpm = new RequestSearchToBpm()
            {
                RequestOrder =String.IsNullOrEmpty(input.RequestId)?null: input.RequestId,
                CatId = input.SubCategoryId.HasValue? input.SubCategoryId.ToString() : null,
                ParentCategoryId = input.MainCategoryId.HasValue ? input.MainCategoryId.ToString(): null,
                ServiceId = input.ServiceId.HasValue? input.ServiceId.ToString():null,
                StatusId = input.StatusId.HasValue ? input.StatusId.ToString() : null,
                FromDate = input.FromDate.ToString("yyyy-MM-dd"),
                ToDate = input.ToDate.AddDays(1).Date.ToString("yyyy-MM-dd"),
               //PendingOnId = String.IsNullOrEmpty(input.PendingOnId) ? null : input.PendingOnId,
               //EmployeeId = String.IsNullOrEmpty(input.EmployeeId) ? null : input.EmployeeId,

            };
            if (!String.IsNullOrEmpty(inputToBpm.ServiceId))
            {
                inputToBpm.ParentCategoryId = null;
                inputToBpm.CatId = null;
            }
            var result =
                await _restSharpContainer.SendBasicRequest<VPDashboardRequestsStatusesCountsResponse_Chart>(
                    _externalServicesUrls.BpmrequestPerStatus, Method.POST, inputToBpm);

            if (result == null)
            {
                _logger.LogError("Bpm-ERROR: BpmrequestPerStatus " + result?.ErrorDescription);
                return null;
            }

            return result;
        }
        public async Task<VPDashboardRequestsStatusesCountsResponse> GetMainDashboardStatistics(MainServiceSummaryDto input)
        {

            var inputToBpm = new MainServiceSummaryDtoToBpm()
            {
                MainCategoryId = input.MainCategoryId.ToString(),
                FromDate = input.FromDate.ToString("yyyy-MM-dd"),
                ToDate = input.ToDate.AddDays(1).ToString("yyyy-MM-dd"),
            };
            var result =
                await _restSharpContainer.SendBasicRequest<VPDashboardRequestsStatusesCountsResponse>(
                    _externalServicesUrls.BpmMainServiceSummary, Method.POST, inputToBpm);

            if (result == null)
            {
                _logger.LogError("Bpm-ERROR: MainServiceSummaryDto " + result?.ErrorDescription);
                return null;
            }

            return result;
        }

        public async Task<BpmCandidatesFillingVacancyResponse> BpmCandidatesFillingVacancy(BpmCandidatesFillingVacancyReq requestsBody)
        {
            var result =
                await _restSharpContainer.SendBasicRequest<BpmCandidatesFillingVacancyResponse>(
                    _externalServicesUrls.GetBpmCandidatesFillingVacancy, Method.POST, requestsBody);

            if (result == null)
            {
                _logger.LogError("Bpm-ERROR: BpmCandidatesFillingVacancy " + result?.ErrorDescription);
                return null;
            }

            return result;
        }

        public async Task<BpmCandidatesFillingVacancyResponse> BpmCandidatesFillingVacancyByFileEmpIds(BpmCandidatesFillingVacancyByEmpIdsReq requestsBody)
        {
            var result =
                await _restSharpContainer.SendBasicRequest<BpmCandidatesFillingVacancyResponse>(
                    _externalServicesUrls.GetBpmCandidatesFillingVacancyByEmpIds, Method.POST, requestsBody);

            if (result == null)
            {
                _logger.LogError("Bpm-ERROR: BpmCandidatesFillingVacancy " + result?.ErrorDescription);
                return null;
            }

            return result;
        }


        #endregion


        #region Private Methods

        private GetMyTasksRootRequest PrepareGetMyTasksDto(List<string> userEmails,
            int? startIndex, int? endIndex)
        {
            //Regex.GetUserId(userEmail)
            //var newList = userEmails.Select(Regex.GetUserId).ToList();
            var username = string.Join(",", userEmails.Select(Regex.GetUserId).ToList());

            //var username = Regex.GetUserId(userEmails.FirstOrDefault());
            //username = userEmails.Distinct().Aggregate(username, (current, userEmail) => current +","+Regex.GetUserId(userEmail));
            ////var username = userEmails.Aggregate(string.Empty, (current, userEmail) => current +","+Regex.GetUserId(userEmail));
            var request = new GetMyTasksRq
            {
                Body = new GetMyTasksBody
                {
                    StartIndex = startIndex?.ToString(),
                    EndIndex = endIndex != null ? endIndex > 0 ? endIndex.ToString() : "1000" : null,
                    UserName = username
                },
                Header = PrepareCommonHeader("GetMyInbox")
            };



            var rootDto = new GetMyTasksRootRequest
            {
                GetMyInboxRq = request
            };
            return rootDto;
        }

        private BpmCommonHeader PrepareCommonHeader(string businessServiceName, string requestId = null)
        {
            var requestLanguage = _language == "en" ? "ENGLISH" : "ARABIC";


            var channelId = _configuration["ENVIRONMENT:Current"] == "Development" ? "Dev" : "";

            return new BpmCommonHeader(businessServiceName, "Diwan", channelId: channelId,
                language: requestLanguage, requestId: requestId);
        }

        private GetTasksByRequestRootRequest PrepareGetTasksByRequestIdDto(string businessServiceName, string userEmail,
            string requestId)
        {
            var request = new GetTasksByRequestRq
            {
                Body = new GetTasksByRequestBody { UserName = userEmail },
                Header = PrepareCommonHeader(businessServiceName, requestId)
            };

            var rootDto = new GetTasksByRequestRootRequest
            {
                GetMyInboxRq = request
            };
            return rootDto;
        }


        private object PrepareForm(InitiateRequestPayload payload)
        {
            var formDtos = payload.Payload.Select(x => new FormDto
            {
                Name = x.name,
                Values = x.value,
                MultipleValue = x.multipleValue
            }).ToList();
            dynamic formDto = new ExpandoObject();
            var dictionary = (IDictionary<string, dynamic>)formDto;
            foreach (var item in formDtos.Where(item => item.Values != null))
            {
                if (item.Values.Count() == 1 && item.Name != "attachments" && item.MultipleValue != true)
                {
                    dictionary.Add(item.Name, item.Values.First());
                }
                //if is single value and value is optional => ""
                else if (!item.Values.Any() && item.MultipleValue != true)
                {
                    dictionary.Add(item.Name, "");
                }
                // for custom form multiple values
                else if (item.MultipleValue == true)
                {
                    dictionary.Add(item.Name, item.Values);
                }
                else
                {
                    dictionary.Add(item.Name, item.Values);
                }
            }

            dynamic obj = dictionary;
            return obj;
        }
        #endregion

    }
}
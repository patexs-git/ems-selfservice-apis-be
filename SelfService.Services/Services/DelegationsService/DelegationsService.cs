using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Runtime.InteropServices.ComTypes;
using System.Threading;
using System.Threading.Tasks;
using AutoMapper;
using DocumentFormat.OpenXml.Wordprocessing;
using LinqKit;
using Microsoft.Extensions.Configuration;
using RestSharp;
using SelfService.Domain.Abstraction;
using SelfService.Domain.DTO;
using SelfService.Domain.DTO.UserDetails;
using SelfService.Domain.IntegrationUrls;
using SelfService.Entities.Entities;
using SelfService.Integration.Helpers.RestSharp;
using SelfService.Integration.Repositories.BpmRepository;
using SelfService.Integration.Repositories.BpmRepository.Dtos.DelegateTask;
using SelfService.Integration.Repositories.BpmRepository.Dtos.GetDelegatedTasks;
using SelfService.Integration.Repositories.NotificationRepository;
using SelfService.Integration.Repositories.NotificationRepository.Dto;
using SelfService.Integration.Repositories.UserRepository;
using SelfService.Services.Helpers.Mq.Publishers;
using SelfService.Services.Services.DelegationsService.Dto;
using SelfService.Services.Services.TasksService.Dto;
using SelfService.Services.Services.UserServices;
using Youxel.BaseServices;
using Youxel.BaseServices.Models;
using Youxel.Dtos;
using Youxel.Dtos.RequestAndResponse;
using Youxel.EntityFramework;
using Youxel.Helpers.Regex;

namespace SelfService.Services.Services.DelegationsService
{
    public class DelegationsService : CrudService<Delegations, AddDelegationDto, DelegationDto>, IDelegationsService
    {
        #region fields

        private readonly MicroServicesUrls _microServicesUrls;
        private readonly INotificationRepository _notificationRepository;
        private readonly IBpmRepository _bpmRepository;
        private readonly IMapper _mapper;
        private readonly IUserRepository _userRepository;
        private readonly IRepository<Entities.Entities.Action> _actionRepository;
        private readonly IRepository<Entities.Entities.Task> _taskRepository;
        private readonly IUnitOfWork _uow;
        private readonly IPublisher _publisher; 
        private readonly IUserCacheService _userCacheService;
        private readonly IConfiguration _configuration;
        private readonly IRestSharpContainer _restSharpContainer;
        #endregion fields

        #region Constructors


        public DelegationsService(IConfiguration configuration, IUnitOfWork uow, IPublisher publisher, IUserRepository userRepository, INotificationRepository notificationRepository, IMapper mapper,
            IServiceBaseParameter<Delegations, Guid?> businessBaseParameter, MicroServicesUrls microServicesUrls, IUserCacheService userCacheService,
            IBpmRepository bpmRepository , IRestSharpContainer restSharpContainer) : base(businessBaseParameter)
        {
            _uow = uow;
            _microServicesUrls = microServicesUrls;
            _bpmRepository = bpmRepository;
            _mapper = mapper;
            _notificationRepository = notificationRepository;
            _userRepository = userRepository;
            _publisher = publisher;
            _configuration = configuration;
            _taskRepository = _uow.GetRepository<IRepository<Entities.Entities.Task>>();
            _actionRepository = _uow.GetRepository<IRepository<Entities.Entities.Action>>();
            _userCacheService = userCacheService;
            _restSharpContainer = restSharpContainer;

        }

        #endregion Constructors


        #region Public Methods

        public async Task<ServiceOutput> AddDelegatePortalAsync(AddDelegationDto delegationDto, string userName)
        {
            //Check if the current user is the allowed user to add delegation
            var user = delegationDto.DelegateFrom.Split("@").FirstOrDefault();
            if (user == null)
            {
                throw new Exception("DelegateFrom is invalid.");
            }
            if (user.ToLower() != userName.ToLower())
            {
                throw new Exception("You are not allowed to perform this task.");
            }
            var predicate = PredicateBuilderFunction(delegationDto);
            var sameDelegation = await Repository.GetAsync(predicate);
            if (sameDelegation?.Id != null) return GetResponse(null, "ERR_INT_26", false);

            var delegation = Mapper.Map<AddDelegationDto, Delegations>(delegationDto);
            await Repository.AddAsync(delegation);
            var affectedRows = await UnitOfWork.CommitAsync();
            SendNotificationMq(delegationDto, "DELEGATE_ADDED");
            return GetResponse(affectedRows > 0);
        }

        public async Task<ServiceOutput> AddDelegateAdminAsync(AddDelegationDto delegationDto)
        {
            var predicate = PredicateBuilderFunction(delegationDto);
            var sameDelegation = await Repository.GetAsync(predicate);
            if (sameDelegation?.Id != null)
            {
                if (sameDelegation.DelegateType?.ToLower() == "manual")
                {
                    sameDelegation.IsActive = false;
                    await Repository.UpdateAsync(sameDelegation);
                }
                else
                {
                    return GetResponse(null, "ERR_INT_26", false);
                }
            }

            var delegation = Mapper.Map<AddDelegationDto, Delegations>(delegationDto);
            await Repository.AddAsync(delegation);
            var affectedRows = await UnitOfWork.CommitAsync();
            return GetResponse(affectedRows > 0);
        }

        public async Task<ServiceOutput> UpdateDelegatePortalAsync(AddDelegationDto delegationDto, string userName)
        {
            var user = delegationDto.DelegateFrom.Split("@").FirstOrDefault();
            if (user == null)
            {
                throw new Exception("DelegateFrom is invalid.");
            }
            if (user != userName.ToLower())
            {
                throw new Exception("You are not allowed to perform this task.");
            }
            var predicate = PredicateBuilderFunction(delegationDto);
            var sameDelegation = await Repository.GetAsync(predicate);
            if (sameDelegation?.Id != null && sameDelegation.IsActive == delegationDto.IsActive ||
                sameDelegation?.Id != null && sameDelegation.IsActive == true &&
                sameDelegation.DelegateType != delegationDto.DelegateType)
                return GetResponse(null, "ERR_INT_26", false);
            //if (sameDelegation?.Id != null && sameDelegation.IsActive == true &&sameDelegation.DelegateType!=delegationDto.DelegateType)
            //{
            //    return GetResponse(null, "ERR_INT_26", false);
            //}
            var delegation = Mapper.Map<AddDelegationDto, Delegations>(delegationDto);
            await Repository.UpdateAsync(delegation);
            var affectedRows = await UnitOfWork.CommitAsync();
            if (delegationDto.IsActive != true)
            {
                SendNotificationMq(delegationDto, "DELEGATE_REMOVED");
            }
           
            return GetResponse(affectedRows > 0);
        }

        public async Task<ServiceOutput> UpdateDelegateAdminAsync(AddDelegationDto delegationDto)
        {
            var delegation = Mapper.Map<AddDelegationDto, Delegations>(delegationDto);
            await Repository.UpdateAsync(delegation);
            var affectedRows = await UnitOfWork.CommitAsync();
            return GetResponse(affectedRows > 0);
        }

        public async Task<ServiceOutput> GetAllAsync(string userName , string domain)
        {
           var language = Thread.CurrentThread?.CurrentCulture?.TwoLetterISOLanguageName == "en" ? Language.En : Language.Ar;

            var delegations =
                await Repository.GetAllAsync(
                    r => r.DelegateFromUserName.ToLower() == userName.ToLower() && r.EndDate >= DateTime.Now.Date,
                    r => r.StartDate, OrderingType.Ascending);
            var data =
                Mapper.Map<IEnumerable<Delegations>, IEnumerable<DelegationDto>>(delegations);
            foreach (var delegation in data)
            {
         
                var employee = await _userRepository.UserInfo(delegation?.DelegateToUserName, domain, language);

                delegation.DelegateToJobTitle = employee?.JobTitle;

                delegation.DelegateFromImage = _microServicesUrls.GetUserImageByMail + "/?userMail=" +
                                               (delegation.DelegateFrom ?? delegation.DelegateFromName);
                delegation.DelegateToImage = _microServicesUrls.GetUserImageByMail + "/?userMail=" +
                                             (delegation.DelegateTo ?? delegation.DelegateToName);
            }

            return GetResponse(data);
        }

        public async Task<DelegationDto> GetByCodeAsync(string leaveId)
        {
            var delegations =
                await Repository.GetAsync(r => r.LeaveId == leaveId);
            var data =
                Mapper.Map<Delegations, DelegationDto>(delegations);


            return data;
        }

        public async Task<List<GetDelegatedTasksBody>> GetUsersDelegateUSerAsync(string userMail)
        {
            var users = (await Repository.GetAllAsync(r =>
                    r.DelegateToUserName == Regex.GetUserId(userMail) && r.StartDate <= DateTime.Now.Date && r.EndDate >= DateTime.Now.Date &&
                    r.IsActive == true))
                .Select(r => new GetDelegatedTasksBody
                { UserName = r.DelegateFrom, StartDate = r.StartDate, EndDate = r.EndDate}).ToList();
            users.ForEach(t => t.UserName = Regex.GetUserId(t.UserName));
            return users;
        }

        /// <summary>
        ///     Delegate Task
        /// </summary>
        /// <param name="dto"></param>
        /// <param name="domain"></param>
        /// <param name="assignFromUsername"></param>
        /// <returns></returns>
        public async Task<ServiceOutput> DelegateTask(DelegateTaskDto dto,string domain , string assignFromUsername, string userEmail)
        {
            dto.ActionType = "Complete";
            dto.AssignTo = Regex.GetUserId(dto.AssignTo);
            var body = _mapper.Map<DelegateTaskBody>(dto);
            var employee = await _userRepository.UserInfo(assignFromUsername, domain, Language.En);
            var employeeDto = await GetEmployeeData(userEmail, Language.En);
            body.AssignFrom = employee.MailNickname;
            body.AssignFromNameAr = employee.GivenName;
            body.AssignFromNameEn = employee.UserProfileInfoAd.DisplayName;
            var result = await _bpmRepository.DelegateTask(body);
            Entities.Entities.Action action; 
            if (dto.ChangeReassignFlag == true )
            {
                action = await _actionRepository.GetAsync(x => x.ActionCode == "ASSIGN");
            }
            else
            {
                action = await _actionRepository.GetAsync(x => x.ActionCode == "DELEGATION");
            }
            var oldTask = await _taskRepository.GetAsync(x => x.BpmTaskId == dto.TaskId, a => a.Request);
            oldTask.IsReassignRequired = false; 
            oldTask.Request.IsAssignUser = false;
            oldTask.TaskOnUserDepartmentNameAr = employeeDto.CreatedByDepartmentNameAr;
            oldTask.TaskOnUserDepartmentNameEn = employeeDto.CreatedByDepartmentNameEn;
            oldTask.TaskOnUserEmail = employeeDto.CreatedByEmail;
            oldTask.TaskOnUserEmployeeNumber = employeeDto.CreatedByEmployeeNumber;
            oldTask.IsOwner = employeeDto.IsOwner;
            oldTask.TakenActionId = action.Id;
            await _taskRepository.UpdateAsync(oldTask);
            var task = new Entities.Entities.Task(){};
            task.RequestId = oldTask.RequestId;
            task.IsReassignRequired = false;
            task.IsCompleted  = true;
            task.TaskOnUserDepartmentNameAr = employeeDto.CreatedByDepartmentNameAr;
            task.TaskOnUserDepartmentNameEn = employeeDto.CreatedByDepartmentNameEn;
            task.TaskOnUserEmail = employeeDto.CreatedByEmail;
            task.TaskOnUserJobTitleAr = (!String.IsNullOrEmpty(employeeDto.CreatedByJobTitleAr))? employeeDto.CreatedByJobTitleAr : employeeDto.CreatedByJobTitleEn;
            task.TaskOnUserJobTitleEn = (!String.IsNullOrEmpty(employeeDto.CreatedByJobTitleEn))? employeeDto.CreatedByJobTitleEn : employeeDto.CreatedByJobTitleAr;
            task.TaskOnUserNameAr = employeeDto.CreatedByNameAr;
            task.TaskOnUserNameEn = employeeDto.CreatedByNameEn;
            task.TaskOnUserPersonId = employeeDto.CreatedByPersonId;
            task.TaskOnUserEmployeeNumber = employeeDto.CreatedByEmployeeNumber;
            task.IsOwner = employeeDto.IsOwner;
            task.TakenActionId = action.Id;
            task.CreatedDate = DateTime.UtcNow;
            task.CompletionDate = DateTime.UtcNow;
            task.TaskOnUserId = Regex.GetUserId(employee.Mail);
            task.TaskPendingOnId = oldTask.Request.RequestPendingOnId;
            await _taskRepository.AddAsync(task);
            var affectedRows = await _uow.CommitAsync();
            GetResponse(affectedRows>0);

            // Update Request Status in Report Micro-Service
            if(affectedRows > 0) UpdateRequestInReport(oldTask, employee.MailNickname);

            return GetResponse(result);
        }
        /// <summary>
        ///     Delegate Tasks on Operation Control
        /// </summary>
        /// <param name="dto"></param>
        /// <param name="domain"></param>
        /// <param name="assignFromUsername"></param>
        /// <returns></returns>
        public async Task<ServiceOutput> DelegateTasks(DelegateEmployeeTasksDto dto, string domain, string assignFromUsername)
        {
            dto.ActionType = "Complete";
            dto.AssignTo = Regex.GetUserId(dto.AssignTo);
            var employee = await _userRepository.UserInfo(assignFromUsername, domain, Language.En);
            foreach (var delegateEmployeeTaskDetail in dto.DelegateEmployeeTaskDetails)
            {
                var delegateTaskDto = new DelegateTaskDto()
                {
                    ActionType = dto.ActionType,
                    AssignTo = dto.AssignTo,
                    AssignToNameAr = dto.AssignToNameAr,
                    AssignToNameEn = dto.AssignToNameEn,
                    ChangeReassignFlag = dto.ChangeReassignFlag,
                    RequestId = delegateEmployeeTaskDetail.RequestId,
                    TaskId = delegateEmployeeTaskDetail.TaskId,
                };
                var body = _mapper.Map<DelegateTaskBody>(delegateTaskDto);
                body.AssignFrom = employee.MailNickname;
                body.AssignFromNameAr = employee.GivenName;
                body.AssignFromNameEn = employee.UserProfileInfoAd.DisplayName;
                var result = await _bpmRepository.DelegateTask(body);
                if (result && dto.ChangeReassignFlag == true)
                {
                    var task = await _taskRepository.FirstOrDefaultAsync(x => x.BpmTaskId == delegateEmployeeTaskDetail.TaskId);
                    task.IsReassignRequired = false;
                    await _taskRepository.UpdateAsync(task);
                    await _uow.CommitAsync();
                }
            }
            return GetResponse(true);
        }


        /// <summary>
        /// Check If User Assign Before
        /// </summary>
        /// <param name="dto"></param>
        /// <param name="domain"></param>
        /// <param name="assignFromUsername"></param>
        /// <returns></returns>
        public async Task<ServiceOutput> CheckIfUserAssignBefore(DelegateTaskDto dto, string domain, string assignFromUsername, string userEmail)
        {
            var task = await _taskRepository.FirstOrDefaultAsync(x => x.BpmTaskId == dto.TaskId);
            var requestIdFromTaskTbl = task.RequestId;

            var taskRelatedToSameUser = await _taskRepository.FirstOrDefaultAsync(x => x.IsCompleted == true && x.AdditionalDataEditableLevel == "2" && x.RequestId == requestIdFromTaskTbl && x.TaskOnUserId == assignFromUsername);

            if (taskRelatedToSameUser != null)
            {
                return GetResponse(true);
            }

            return GetResponse(false);
        }

        /// <summary>
        ///     Delegate EMS Tasks
        /// </summary>
        /// <param name="dto"></param>
        /// <param name="domain"></param>
        /// <param name="assignFromUsername"></param>
        /// <returns></returns>
        public async Task<ServiceOutput> DelegateEMSTasks(DelegateEMSTasksDto dto, string domain, string assignFromUsername, string userEmail)
        {
            dto.ActionType = "Complete";
            dto.AssignTo = Regex.GetUserId(dto.AssignTo);
            var employee = await _userRepository.UserInfo(assignFromUsername, domain, Language.En);
            var employeeDto = await GetEmployeeData(userEmail, Language.En);
            Entities.Entities.Action action;
            if (dto.ChangeReassignFlag == true)
                action = await _actionRepository.GetAsync(x => x.ActionCode == "ASSIGN");
            else
                action = await _actionRepository.GetAsync(x => x.ActionCode == "DELEGATION");

            foreach (var emsTask in dto.DelegateEmployeeEMSTaskDetails)
            {
                var delegateTaskDto = new DelegateTaskDto()
                {
                    ActionType = dto.ActionType,
                    AssignTo = dto.AssignTo,
                    AssignToNameAr = dto.AssignToNameAr,
                    AssignToNameEn = dto.AssignToNameEn,
                    ChangeReassignFlag = dto.ChangeReassignFlag,
                    RequestId = emsTask.RequestId,
                    TaskId = emsTask.TaskId,
                };
                var body = _mapper.Map<DelegateTaskBody>(delegateTaskDto);
                body.AssignFrom = employee.MailNickname;
                body.AssignFromNameAr = employee.GivenName;
                body.AssignFromNameEn = employee.UserProfileInfoAd.DisplayName;
                var result = await _bpmRepository.DelegateTask(body);
                var oldTask = await _taskRepository.GetAsync(x => x.BpmTaskId == emsTask.TaskId, a => a.Request);
                oldTask.IsReassignRequired = false;
                oldTask.Request.IsAssignUser = false;
                oldTask.TaskOnUserDepartmentNameAr = employeeDto.CreatedByDepartmentNameAr;
                oldTask.TaskOnUserDepartmentNameEn = employeeDto.CreatedByDepartmentNameEn;
                oldTask.TaskOnUserEmail = employeeDto.CreatedByEmail;
                oldTask.TaskOnUserEmployeeNumber = employeeDto.CreatedByEmployeeNumber;
                oldTask.IsOwner = employeeDto.IsOwner;
                oldTask.TakenActionId = action.Id;
                await _taskRepository.UpdateAsync(oldTask);

                var newTask = new Entities.Entities.Task() { };
                newTask.RequestId = oldTask.RequestId;
                newTask.TaskPendingOnId = oldTask.Request.RequestPendingOnId;
                newTask.IsReassignRequired = false;
                newTask.IsCompleted = true;
                newTask.TaskOnUserDepartmentNameAr = employeeDto.CreatedByDepartmentNameAr;
                newTask.TaskOnUserDepartmentNameEn = employeeDto.CreatedByDepartmentNameEn;
                newTask.TaskOnUserEmail = employeeDto.CreatedByEmail;
                newTask.TaskOnUserJobTitleAr = (!String.IsNullOrEmpty(employeeDto.CreatedByJobTitleAr)) ? employeeDto.CreatedByJobTitleAr : employeeDto.CreatedByJobTitleEn;
                newTask.TaskOnUserJobTitleEn = (!String.IsNullOrEmpty(employeeDto.CreatedByJobTitleEn)) ? employeeDto.CreatedByJobTitleEn : employeeDto.CreatedByJobTitleAr;
                newTask.TaskOnUserNameAr = employeeDto.CreatedByNameAr;
                newTask.TaskOnUserNameEn = employeeDto.CreatedByNameEn;
                newTask.TaskOnUserPersonId = employeeDto.CreatedByPersonId;
                newTask.TaskOnUserEmployeeNumber = employeeDto.CreatedByEmployeeNumber;
                newTask.IsOwner = employeeDto.IsOwner;
                newTask.TakenActionId = action.Id;
                newTask.CreatedDate = DateTime.UtcNow;
                newTask.CompletionDate = DateTime.UtcNow;
                newTask.TaskOnUserId = Regex.GetUserId(employee.Mail);
                await _taskRepository.AddAsync(newTask);
            }

            var affectedRows = await _uow.CommitAsync();
            return GetResponse(affectedRows > 0);
        }

        #endregion Public Methods

        #region Private Methods

        private Expression<Func<Delegations, bool>> PredicateBuilderFunction(AddDelegationDto delegationDto)
        {
            var predicate = PredicateBuilder.New<Delegations>(true);
            //https://stackoverflow.com/questions/13513932/algorithm-to-detect-overlapping-periods
            predicate = predicate.And(e =>
                e.DelegateFrom == delegationDto.DelegateFrom && e.IsActive == true &&e.Id!= delegationDto.Id&&
                e.StartDate.Value.Date <= delegationDto.EndDate.Value.Date && delegationDto.StartDate.Value.Date <= e.EndDate.Value.Date
            );
            return predicate;
        }

        private void SendNotificationMq(AddDelegationDto delegationDto, string eventCode)
        {

            var message = new SendDelegateEmailMq
            {
                eventCode = eventCode,
                payload = new Payload()
                {
                    userEmail = new List<string>() { delegationDto.DelegateTo },
                    delegatedNameAr = delegationDto.DelegateFromName,
                    delegatedNameEn = delegationDto.DelegateFromName,
                    delegateFrom = delegationDto.StartDate.ToString(),
                    delegateTo = delegationDto.EndDate.ToString()
                }
            };
            var queueName = _configuration["MqQueues:NotificationQueue"];
            System.Threading.Tasks.Task.Run(() => _publisher.Publish(message, queueName, null));
        }

        private async Task<CacheEmployeeDto> GetEmployeeData(string userEmail, Language languageCode)
        {
            var fullProfile = await _userCacheService.RestoreUserFromCache(userEmail, languageCode);
            var requestEmployeeDto = new CacheEmployeeDto
            {
                BusinessGroup = "Business",
                CreatedByDepartmentNameAr =
                    fullProfile?.UserProfileInfoErp?.data?.genericProfile?.jobInfo?.department?.name,
                CreatedByDepartmentNameEn =
                    fullProfile?.UserProfileInfoErp?.data?.genericProfile?.jobInfo?.department?.name,
                CreatedByEmail = fullProfile?.Mail,
                CreatedByEmpId = fullProfile?.UserProfileInfoAd?.MailNickname,
                CreatedByEmployeeNumber = fullProfile?.EmployeeId,
                CreatedByJobTitleAr =
                    fullProfile?.UserProfileInfoErp?.data?.genericProfile?.jobInfo?.position?.nameArabic,
                CreatedByJobTitleEn = fullProfile?.JobTitle,
                CreatedByNameAr = fullProfile?.GivenName,
                CreatedByNameEn = fullProfile?.NameEn,
                CreatedByPersonId = fullProfile?.PersonId,
                EmployeeCategory = fullProfile?.UserProfileInfoErp?.data?.genericProfile?.jobInfo?.employeeClass,
                IsErpUser = true,
                MobileNumber = fullProfile?.Phone,
                PersonId = fullProfile?.PersonId,
                PersonType = fullProfile?.UserProfileInfoAd?.UserType,
                UserId = fullProfile?.UserProfileInfoAd?.MailNickname,
                CreatedByEmpDomain = fullProfile?.Domain
            };
            return requestEmployeeDto;
        }

        private void UpdateRequestInReport(Entities.Entities.Task taskEntity , string currentApprover = "")
        {
           
            if (taskEntity.Request.ServiceId.ToString() == "ea6343c2-d85b-4ff0-98fe-a7b99a95e5f3" && _configuration["EnvironmentSS:Environment"] == "NonProduction")
            {
                var root = new UpdateRequestStatusDto
                {
                    RequestOrder = taskEntity.Request.RequestOrder,
                    CurrentApprover = currentApprover,
                    Comment = DateTime.UtcNow.ToString()
                };

                var initiateNewProjectURL = _microServicesUrls.UpdateRequest + "?reportType=Create/CancelCustomInvoicesreport";
                _ = _restSharpContainer.SendBasicRequest<GenericGlobalResponse<bool>>(initiateNewProjectURL, Method.PUT, root).Result;
            }
        }
        #endregion Private Methods

    }
}
using AutoMapper;
using DocumentFormat.OpenXml.Office2021.DocumentTasks;
using LinqKit;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using Microsoft.VisualBasic;
using Newtonsoft.Json;
using RestSharp;
using SelfService.Domain.Abstraction;
using SelfService.Domain.DomainEvents;
using SelfService.Domain.DTO;
using SelfService.Domain.DTO.BpmDto.Request.RequestDtos;
using SelfService.Domain.DTO.UserDetails;
using SelfService.Domain.Enum;
using SelfService.Domain.IntegrationUrls;
using SelfService.Domain.Lookup;
using SelfService.Entities.Entities;
using SelfService.Integration.Helpers.RestSharp;
using SelfService.Integration.Repositories.BpmRepository;
using SelfService.Integration.Repositories.BpmRepository.Dtos.CompleteTask;
using SelfService.Integration.Repositories.BpmRepository.Dtos.GetMyTasks;
using SelfService.Integration.Repositories.BpmRepository.Dtos.TaskAssignee;
using SelfService.Integration.Repositories.FileRepository;
using SelfService.Integration.Repositories.FormRepository;
using SelfService.Integration.Repositories.FormRepository.Dtos.FormView;
using SelfService.Integration.Repositories.OracleRepository;
using SelfService.Integration.Repositories.OracleRepository.Dtos.SpecialCircumstancesTransferRequest;
using SelfService.Integration.Repositories.UserRepository;
using SelfService.Integration.Repositories.UserRepository.Dtos;
using SelfService.Services.Common.Dtos;
using SelfService.Services.InternalServices.SpecialCircuTransferRequestInternalServices;
using SelfService.Services.Services.AdminDashboard.DomainEvents.AdminDashboardUpdated;
using SelfService.Services.Services.DelegationsService;
using SelfService.Services.Services.EMS.DomainEvents.SapUpdatedInSpecialTransferRequest;
using SelfService.Services.Services.EMS.Enum;
using SelfService.Services.Services.JobInternal.DTO;
using SelfService.Services.Services.GSTCService;
using SelfService.Services.Services.RequestServices.Dto;
using SelfService.Services.Services.ScoringEngineConfig;
using SelfService.Services.Services.TasksService.Dto;
using SelfService.Services.Services.TasksService.Dto.Bpm;
using SelfService.Services.Services.TieBreakCriteriaConfig;
using SelfService.Services.Services.UserServices;
using ServiceStack;
using System;
using System.Collections.Generic;
using System.Json;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using Youxel.BaseServices;
using Youxel.BaseServices.Models;
using Youxel.Dtos;
using Youxel.Dtos.RequestAndResponse;
using Youxel.EntityFramework;
using Youxel.Exceptions;
using Youxel.Helpers.Regex;
using Action = SelfService.Entities.Entities.Action;
using Status = SelfService.Domain.Enum.Status;
using Task = SelfService.Entities.Entities.Task;
using MoreLinq;
using System.Dynamic;
using System.Globalization;
using static SelfService.Integration.Repositories.FormRepository.Dtos.FormView.TaskSubmittedRowDataJsonDto;
using Microsoft.AspNetCore.Mvc.ApplicationModels;
using DocumentFormat.OpenXml.Wordprocessing;
using System.Security.Policy;
using SelfService.Domain.Enum.EMS;
using static ClosedXML.Excel.XLPredefinedFormat;
using DateTime = System.DateTime;
using SelfService.Services.Services.EMS;
using SelfService.Integration.Repositories.EMSRepository;
using DocumentFormat.OpenXml.Office2010.Excel;
using SelfService.Services.Services.SpecialCircuTransferRequestService.Dto;
using SelfService.Integration.Repositories.EMSRepository.Dtos.Responses;
using ActionEnum = SelfService.Domain.Enum.Action;
using SelfService.Services.Services.EMSFillVacancy.Enum;
using SelfService.Services.Services.TasksService.Dto.EMSTasks;
using SelfService.Services.Services.EMS.DomainEvents.SAPUpdateExceptionalTransfer;
using SelfService.Services.Services.EMSFillVacancyService;
using SelfService.Domain.DTO.EMSFillVacancy;
using Dapper;
using Microsoft.Data.SqlClient;
using System.Data;
using SelfService.Domain.DTO.Surveys;
using SelfService.Services.Services.EMSRotationRequestService.Dto;
using SelfService.Services.InternalServices.EMSRotationRequestInternalService.Dto;
using SelfService.Services.Services.EMS.DomainEvents.SAPUpdateFillVacancy;
using SelfService.Services.Services.FireForgetRepositoryHandlerService;
using Microsoft.AspNetCore.Mvc;
using SelfService.Integration.Repositories.NotificationRepository.Dto.EMSDTO;
using SelfService.Integration.Repositories.NotificationRepository;
using SelfService.Integration.Repositories.NotificationRepository.Dto;
using SelfService.Services.InternalServices.CompensationInternalService.Dto;
using SelfService.Domain.Lookup.EMS;
using SelfService.Integration.Repositories.BpmRepository.Dtos.ValidateTaskOwner;
using System.IdentityModel.Tokens.Jwt;
using SelfService.Services.Services.SeizureService;

namespace SelfService.Services.Services.TasksService
{
    public class TasksService : ServiceResponse, ITasksService
    {
        public TasksService(IDomainEventManager domainEventManager, IMapper mapper, ISpecialCircuTransferRequestInternalServices specialCircuTransferRequestInternalServices,
            IUserCacheService userCacheService, IUnitOfWork uow, IConfiguration configuration,
            ILogger<TasksService> logger, IBpmRepository bpmRepository, IFileRepository fileRepository, IDelegationsService delegationsService,
            MicroServicesUrls microServicesUrls, IFormRepository formRepository, IUserRepository userRepository, IRestSharpContainer restSharpContainer,
            IAdminDashboardRequestRepository adminDashboardRequestRepository,
            IJobApplicationRepository jobApplicationRepository,
            IScoringEngineConfigService iScoringEngineConfigService, IJobVacancyRepository jobVacancyRepository,
            ITieBreakCriteriaConfigService iTieBreakCriteriaConfigService, IOracleRepository oracleRepository, IEmployeeProfileRepository employeeProfileRepository,
            IEMSRepository emsRepository,
            IEMSTransferProcessDashboardRepositoy eMSTransferProcessDashboardRepositoy,
            IGSTCService gstcService,
            IEMSExceptionalTransferRequestsDashboardsRepository emsExceptionalTransferRequestsDashboardsRepository,
            IEMSMobilityFillVacancyRepository fillVacancyRepo,
            IEMSFillVacancyService fillVacancyService, IEMSRotationCandidateDestinationRepository emsRotationCandidateDestinationRepository,
            IEMSRotationRequestRepository emsRotationRequestRepository, IEMSRotationCandidateRepository emsRotationCandidateRepository, IFireForgetRepositoryHandler fireForgetRepositoryHandler,
            IEMSRotationProcessGridRepository emsRotationProcessGridRepository, IEMSMobilityFillVacancyCandidateRepository mobilityFillVacancyCandidateRepository,
            INotificationRepository notificationRepository, IMobilityEngineConfigurationRepository mobilityEngineConfigurationRepository)
        {
            _uow = uow;
            _domainEventManager = domainEventManager;
            _mapper = mapper;
            _specialCircuTransferRequestInternalServices = specialCircuTransferRequestInternalServices;
            _userCacheService = userCacheService;
            _configuration = configuration;
            _logger = logger;
            _requestRepository = _uow.GetRepository<IIRequestRepository>();
            _statusRepository = _uow.GetRepository<IStatusRepository>();
            _actionRepository = _uow.GetRepository<IActionRepository>();
            _taskRepository = _uow.GetRepository<ITaskRepository>();
            _pendingOnRepository = _uow.GetRepository<IPendingOnRepository>();
            _serviceRepository = _uow.GetRepository<IServiceRepository>();
            _taskAttachmentRepository = uow.GetRepository<IRepository<TaskAttachment>>();
            _taskActionRepository = uow.GetRepository<IRepository<TaskAction>>();
            _generalSettingsConfigRepository = uow.GetRepository<IRepository<GeneralSettingsConfigurations>>();
            _scoringEngineConfigRepository = uow.GetRepository<IRepository<ScoringEngineConfigurations>>();
            _tieBreakCriteriaConfigRepository = uow.GetRepository<IRepository<TieBreakCriteriaConfigurations>>();
            _interviewAssessmentWeightageConfigurations = uow.GetRepository<IRepository<InterviewAssessmentWeightageConfigurations>>();
            _interviewEvaluationTemplateConfigurations = uow.GetRepository<IRepository<InterviewEvaluationTemplateConfigurations>>();
            _paramAppliedDuringSmartMatchJobConfigurations = uow.GetRepository<IRepository<ParamAppliedDuringSmartMatchJobConfigurations>>();
            _smartJobMatchingNotificationsConfigurations = uow.GetRepository<IRepository<SmartJobMatchingNotificationsConfigurations>>();
            _sLARequirementsConfigurations = uow.GetRepository<IRepository<SLARequirementsConfigurations>>();
            _bpmRepository = bpmRepository;
            _fileRepository = fileRepository;
            _microServicesUrls = microServicesUrls;
            _formRepository = formRepository;
            _userRepository = userRepository;
            _delegationsService = delegationsService;
            _language = Thread.CurrentThread.CurrentCulture.TwoLetterISOLanguageName == "en"
                ? Language.En
                : Language.Ar;
            _restSharpContainer = restSharpContainer;
            _iScoringEngineConfigService = iScoringEngineConfigService;
            _adminDashboardRequestRepository = adminDashboardRequestRepository;
            _jobVacancyRepository = jobVacancyRepository;
            _jobApplicationRepository = jobApplicationRepository;
            _iTieBreakCriteriaConfigService = iTieBreakCriteriaConfigService;
            _oracleRepository = oracleRepository;
            _employeeProfileRepository = employeeProfileRepository;
            _emsRepository = emsRepository;
            _eMSTransferProcessDashboardRepositoy = eMSTransferProcessDashboardRepositoy;
            _gstcService = gstcService;
            _emsExceptionalTransferRequestsDashboardsRepository = emsExceptionalTransferRequestsDashboardsRepository;
            _fillVacancyRepo = fillVacancyRepo;
            _fillVacancyService = fillVacancyService;
            _emsRotationCandidateDestinationRepository = emsRotationCandidateDestinationRepository;
            _emsRotationRequestRepository = emsRotationRequestRepository;
            _emsRotationCandidateRepository = emsRotationCandidateRepository;
            _fireForgetRepositoryHandler = fireForgetRepositoryHandler;
            _emsRotationProcessGridRepository = emsRotationProcessGridRepository;
            _fillVacancyCandidateRepo = mobilityFillVacancyCandidateRepository;
            _notificationRepository = notificationRepository;
            _mobilityEngineConfigurationRepository = mobilityEngineConfigurationRepository;
            _seizureRepository = _uow.GetRepository<ISeizureRepository>(); 
        }

        #region Private Fields

        private readonly IActionRepository _actionRepository;
        private readonly IBpmRepository _bpmRepository;
        private readonly IConfiguration _configuration;
        private readonly IFileRepository _fileRepository;
        private readonly IFormRepository _formRepository;
        private readonly IAdminDashboardRequestRepository _adminDashboardRequestRepository;
        private readonly ILogger _logger;
        private readonly IDomainEventManager _domainEventManager;
        private readonly IMapper _mapper;
        private readonly ISpecialCircuTransferRequestInternalServices _specialCircuTransferRequestInternalServices;
        private readonly MicroServicesUrls _microServicesUrls;
        private readonly IPendingOnRepository _pendingOnRepository;
        private readonly IIRequestRepository _requestRepository;
        private readonly IServiceRepository _serviceRepository;
        private readonly IStatusRepository _statusRepository;
        private readonly IRepository<TaskAttachment> _taskAttachmentRepository;
        private readonly IRepository<TaskAction> _taskActionRepository;
        private readonly IRepository<GeneralSettingsConfigurations> _generalSettingsConfigRepository;
        private readonly IRepository<ScoringEngineConfigurations> _scoringEngineConfigRepository;
        private readonly IRepository<TieBreakCriteriaConfigurations> _tieBreakCriteriaConfigRepository;
        private readonly IRepository<InterviewAssessmentWeightageConfigurations> _interviewAssessmentWeightageConfigurations;
        private readonly IRepository<InterviewEvaluationTemplateConfigurations> _interviewEvaluationTemplateConfigurations;
        private readonly IRepository<ParamAppliedDuringSmartMatchJobConfigurations> _paramAppliedDuringSmartMatchJobConfigurations;
        private readonly IRepository<SmartJobMatchingNotificationsConfigurations> _smartJobMatchingNotificationsConfigurations;
        private readonly IRepository<SLARequirementsConfigurations> _sLARequirementsConfigurations;
        private readonly ITaskRepository _taskRepository;
        private readonly IUserRepository _userRepository;
        private readonly IUnitOfWork _uow;
        private readonly IUserCacheService _userCacheService;
        private readonly IDelegationsService _delegationsService;
        private readonly Language _language;
        private readonly IRestSharpContainer _restSharpContainer;
        private readonly IJobApplicationRepository _jobApplicationRepository;
        private readonly IScoringEngineConfigService _iScoringEngineConfigService;
        private readonly IJobVacancyRepository _jobVacancyRepository;
        private readonly ITieBreakCriteriaConfigService _iTieBreakCriteriaConfigService;
        private readonly IOracleRepository _oracleRepository;
        private readonly IEmployeeProfileRepository _employeeProfileRepository;
        private readonly IEMSRepository _emsRepository;
        private readonly IEMSTransferProcessDashboardRepositoy _eMSTransferProcessDashboardRepositoy;

        private readonly IGSTCService _gstcService;
        private readonly IEMSExceptionalTransferRequestsDashboardsRepository _emsExceptionalTransferRequestsDashboardsRepository;
        private readonly IEMSMobilityFillVacancyRepository _fillVacancyRepo;
        private readonly IEMSFillVacancyService _fillVacancyService;
        private readonly IEMSRotationCandidateDestinationRepository _emsRotationCandidateDestinationRepository;
        private readonly IEMSRotationRequestRepository _emsRotationRequestRepository;
        private readonly IEMSRotationCandidateRepository _emsRotationCandidateRepository;
        private readonly IFireForgetRepositoryHandler _fireForgetRepositoryHandler;
        private readonly IEMSRotationProcessGridRepository _emsRotationProcessGridRepository;
        private readonly IEMSMobilityFillVacancyCandidateRepository _fillVacancyCandidateRepo;

        private readonly INotificationRepository _notificationRepository;
        private readonly IMobilityEngineConfigurationRepository _mobilityEngineConfigurationRepository;
        private readonly ISeizureRepository _seizureRepository;

        #endregion

        #region Public Methods

        /// <summary>
        ///     Get My Tasks
        /// </summary>
        /// <param name="filter"></param>
        /// <param name="userEmail"></param>
        /// <returns></returns>
        public async Task<ServiceOutput> GetAllPagedAsync(BaseParam<TaskFilter> filter, string userEmail)
        {
            var tasks = new List<TaskListRs>();
            int? startIndex = (filter.PageNumber - 1) * filter.PageSize;

            int? endIndex = (filter.PageNumber - 1) * filter.PageSize + filter.PageSize;
            var users = new List<string> { userEmail };
            var bpmResponse = await _bpmRepository.GetBpmTasks(users, Language.En, startIndex, endIndex);
            if (bpmResponse.Item1?.Tasks != null) tasks.AddRange(bpmResponse.Item1.Tasks);

            List<string> delegationtasksIds = new List<string>();
            //delegation
            var delegationsUsers = await _delegationsService.GetUsersDelegateUSerAsync(userEmail);
            if (delegationsUsers != null && delegationsUsers.Any())
            {
                foreach (var user in delegationsUsers)
                {
                    var delegationTasks = await _bpmRepository.GetDelegatedTasks(user);
                    if (delegationTasks != null)
                    {
                        delegationtasksIds.AddRange(delegationTasks.TasksList.Select(a => a.TaskId).ToList());
                        tasks.AddRange(delegationTasks.TasksList);
                    }
                }
            }
            var tasksIds = tasks.Select(a => a.TaskId).Distinct();

            var limit = filter.PageSize;

            var offset = --filter.PageNumber * filter.PageSize;

            var isServiceParent = false;
            if (filter?.Filter?.ServiceId != Guid.Empty && filter?.Filter?.ServiceId != null)
            {
                var serviceObj = await _serviceRepository.FindAsync(filter.Filter.ServiceId);
                if (serviceObj != null && serviceObj.HasSubService)
                {
                    isServiceParent = true;
                }
            }
            try
            {
                var connectionString = _configuration["ConnectionStrings:SelfServiceDatabase"];
                using (var connection = new SqlConnection(connectionString))
                {
                    var lang = Thread.CurrentThread.CurrentCulture.TwoLetterISOLanguageName.ToLower();
                    var userId = Regex.GetUserId(userEmail).ToLower();
                    var parameters = new DynamicParameters();
                    string statusIdsCsv = string.Join(",", filter.Filter.StatusIds);
                    var dataTable = new DataTable();
                    dataTable.Columns.Add("ID", typeof(string));
                    foreach (var id in tasksIds)
                    {
                        dataTable.Rows.Add(id);
                    }

                    parameters.Add("@statusIds", statusIdsCsv);
                    parameters.Add("@tasksIds", dataTable.AsTableValuedParameter("dbo.TasksListIdType"));
                    parameters.Add("@statusId", filter.Filter.StatusId);
                    parameters.Add("@page", offset);
                    parameters.Add("@limit", limit);
                    parameters.Add("@username", userId);
                    parameters.Add("@email", userEmail);
                    parameters.Add("@lang", lang);
                    parameters.Add("@serviceId", filter.Filter.ServiceId);
                    parameters.Add("@employeeName", filter.Filter.EmployeeName);
                    parameters.Add("@requestId", filter.Filter.RequestId);
                    parameters.Add("@fromDate", filter.Filter.From);
                    parameters.Add("@toDate", filter.Filter.To.HasValue ? filter.Filter.To.Value.ToShortDateString() + " 23:59:59" : null);
                    parameters.Add("@TIN", filter.Filter.TIN);
                    parameters.Add("@taxpayer", filter.Filter.Taxpayer);
                    parameters.Add("@taxRegNumber", filter.Filter.TaxRegNumber);
                    parameters.Add("@isServiceParent", isServiceParent);

                    var sqlQuery = generateSqlQuery(filter);
                    var sqlQueryCount = generateSqlCountQuery();

                    await connection.OpenAsync();
                    var query1 = await connection.QueryAsync<TaskPagedQueryList>(
                        sqlQuery, parameters,
                        commandType: CommandType.Text);

                    var countQuery = await connection.QueryAsync<TaskPagedQueryList>(
                       sqlQueryCount, parameters,
                       commandType: CommandType.Text);
                    await connection.CloseAsync();

                    var totalCount = countQuery.Count();

                    var query2 = new List<TaskPagedList>();

                    foreach (var task in query1)
                    {
                        task.IsOwner = tasks.Where(r => r.TaskId == task.Id).Select(r => r.IsOwner).FirstOrDefault() == "true";

                        if (delegationtasksIds.Where(x => x.Equals(task.Id)).FirstNonDefault() != null)
                            task.ActionCode = "DELEGATION";

                        if (task.BusinessServiceName == "ReportingViolation")
                            task.EmpName = null;

                        var query4 = _mapper.Map<TaskPagedList>(task);

                        var query3 = _mapper.Map<RequestPagedList>(task);
                        query4.Employee = new Employee
                        {
                            Department = task.EmpDepartment,
                            Domain = task.EmpDomain,
                            Email = task.EmpEmail,
                            Id = task.EmpId,
                            Name = task.EmpName,
                            PersonId = task.EmpPersonId,
                            Position = task.EmpPosition,
                            Photo = _microServicesUrls.GetUserImageByMail + "/?userMail=" +
                                                 (task.EmpEmail ?? task.EmpName) + "&domain=" +
                                                 task.EmpDomain
                        };

                        query3.Status = new StatusDto
                        {
                            Id = task.StatusId,
                            NameAr = task.StatusNameAr,
                            NameEn = task.StatusNameEn,
                            StatusCode = task.StatusCode,
                            StatusColor = task.StatusColor,
                            Name = task.StatusName
                        };
                        query3.RequestPendingOn = new PendingOnDto
                        {
                            Id = task.PendingOnId,
                            Name = task.PendingOnName,
                            PendingOnCode = task.PendingOnCode
                        };
                        query3.ServiceImage = _microServicesUrls.GetAttachmentById + "/" + task.ServiceImage;
                        query4.Request = query3;
                        query2.Add(query4);
                    }
                    return GetPaginatedResponse(query2.ToList(), totalCount, Convert.ToInt32(Math.Ceiling((double)totalCount / limit)));
                }
            }
            catch (Exception ex)
            {
                // Handle the exception
                throw ex;
            }

        }
        private string generateSqlQuery(BaseParam<TaskFilter> filter)
        {
            var sqlQuery = $@"
                          SET TRANSACTION ISOLATION LEVEL READ UNCOMMITTED;



                          SELECT [ts].[BpmTaskId] as Id,
                          [t].[ItRequestId], 
                          [t].[LeaveRequestId], 
                          [ts].[IsCompleted], 
                          [ts].[IsOwner], 
                          [s].[IsRequestAgain], 
                          [t].[RequestOrder] as RequestId, 
                          [s].[PageCode], 
                          [t].[Platform], 
                          [t].[CreatedDate], 
                          [t].[ModifiedDate],DATEDIFF(DAY, [t].[CreatedDate], GETDATE()) AS DaysRequested,
                          [t].[CreatedByEmpId] as EmpId, 
                          [t].[CreatedByPersonId] as EmpPersonId,
                          [t].[RequestPendingOnId],
                          [t].[RequestedBy], 
                          [t].[ServiceId], 
                          [t].[StatusId],
                          [t].[UserId],
                          [s].[ImageUrl] as ServiceImage,
                          CASE 
                           WHEN @lang='en' THEN [t].[CreatedByNameEn]
                           ELSE [t].[CreatedByNameAr]
                          END as EmpName,
                          [t].[CreatedByEmail] as EmpEmail, 
                          CASE 
                           WHEN @lang='en' THEN [t].[CreatedByDepartmentNameEn]
                           ELSE [t].[CreatedByDepartmentNameAr]
                          END as EmpDepartment,
                          CASE 
                           WHEN @lang='en' THEN  [t].[CreatedForJobTitleEn]
                           ELSE [t].[CreatedForJobTitleAr]
                          END as EmpPosition,
                          [t].[CreatedByEmpDomain] as EmpDomain,

                          CASE
        	WHEN [s0].[Id] IS NULL AND @lang='en' THEN [s].[NameEn]
        	WHEN [s0].[Id] IS NULL AND @lang='ar' THEN [s].[NameAr]
        	WHEN @lang='en' THEN [s0].[NameEn]
        	ELSE [s0].[NameAr]
        END as ServiceName
                          ,
        CASE
        	WHEN [s0].[Id] IS NULL AND @lang='en' THEN [s].[DisplayNameEn]
        	WHEN [s0].[Id] IS NULL AND @lang='ar' THEN [s].[DisplayNameAr]
        	WHEN @lang='en' THEN [s0].[DisplayNameEn]
        	ELSE [s0].[DisplayNameAr]
        END as DisplayServiceName,

                          [r0].[Id] as PendingOnId, 
                          CASE 
                           WHEN @lang='en' THEN [r0].[NameEn]
                           ELSE [r0].[NameAr]
                          END as PendingOnName,
                          [r0].[PendingOnCode], 

                          [r1].[Id] as StatusId, 
                          [r1].[NameEn] as StatusNameEn, 
                          [r1].[NameAr] as StatusNameAr, 
                          CASE 
                           WHEN @lang='en' THEN  [r1].[NameEn]
                           ELSE [r1].[NameAr]
                              END as StatusName,
                          [r1].[StatusCode], 
                          [r1].[StatusColor]


                         FROM Tasks AS [ts]                            
                             INNER JOIN @tasksIds tmp ON [ts].[BpmTaskId] = tmp.ID 
                                      AND ( [ts].[IsCompleted] = CAST(0 AS bit)
                                          AND [ts].[IsHidden] = CAST(0 AS bit))

        INNER JOIN
                            (
                              SELECT [r].[Id], 
                           [r].[ServiceId], 
                           [r].[RequestOrder], 
                           [r].[Platform], 
                           [r].[ModifiedDate], 
                           [r].[LeaveRequestId],
                           [r].[ItRequestId],
                           [r].[RequestPendingOnId], 
                           [r].[StatusId], 
                           [r].[CreatedDate], 
                           [r].[CreatedByEmpId], 
                           [r].[CreatedByPersonId], 
                           [r].[CreatedByNameEn],
                           [r].[CreatedByNameAr],
                           [r].[CreatedByEmail],
                           [r].[CreatedByDepartmentNameEn],
                           [r].[CreatedByDepartmentNameAr],
                           [r].[CreatedForJobTitleEn],
                           [r].[CreatedForJobTitleAr],
                           [r].[CreatedByEmpDomain],
                           [r].[RequestedBy],
                           [r].[UserId]
                              FROM [Requests] AS [r]
                              WHERE
                                  ((@isServiceParent=CAST(1 AS bit) OR @serviceId IS NULL)  OR [r].[ServiceId] = CAST(@serviceId AS UNIQUEIDENTIFIER))
                               AND ((@employeeName IS NULL OR @employeeName='') OR [r].[CreatedByNameEn] =@employeeName)
                               AND ((@employeeName IS NULL OR @employeeName='') OR [r].[CreatedByNameAr] =@employeeName)
                               AND ((@requestId IS NULL OR @requestId ='') OR (LOWER([r].[RequestOrder]) LIKE '%'+LOWER(@requestId)+'%') OR (LOWER([r].[ItRequestId]) LIKE '%'+LOWER(@requestId)+'%'))
                               AND ((@statusId IS NULL OR @statusId ='') OR (LOWER([r].[StatusId]) =@statusId) )
                                  AND (
                                      (@statusIds IS NULL OR @statusIds='')
                                      OR [r].[StatusId] IN (SELECT value FROM STRING_SPLIT(@statusIds, ','))
                               )
                                  AND (
                                      (@TIN IS NULL OR @TIN='' OR [r].[ServiceId] != '1a8c63d1-7dcf-4ab1-b08e-2dc1f9778dac')
                                      OR (SELECT JSON_VALUE(dbo.Requests.SubmittedRowDataJson, '$[1].value[0].TIN') FROM dbo.Requests where Id = [r].Id ) = @TIN
                               )
                                  AND (
                                      (@taxpayer IS NULL OR @taxpayer='' OR [r].[ServiceId] != '1a8c63d1-7dcf-4ab1-b08e-2dc1f9778dac')
                                      OR (SELECT JSON_VALUE(dbo.Requests.SubmittedRowDataJson, '$[1].value[0].taxpayer') FROM dbo.Requests where Id = [r].Id ) = @taxpayer
                               ) 
                                  AND (
                                      (@taxRegNumber IS NULL OR @taxRegNumber='' OR [r].[ServiceId] != '1a8c63d1-7dcf-4ab1-b08e-2dc1f9778dac')
                                      OR (SELECT JSON_VALUE(dbo.Requests.SubmittedRowDataJson, '$[1].value[0].taxRegNumber') FROM dbo.Requests where Id = [r].Id ) = @taxRegNumber
                               )
                               AND ((@fromDate IS NULL OR @fromDate ='') OR ([r].[CreatedDate] >= @fromDate))
                               AND ((@toDate IS NULL OR @toDate ='') OR ([r].[CreatedDate] <= @toDate))
                           ) 
                          AS [t] ON [t].Id = [ts].RequestId                            
                          INNER JOIN [Services] AS [s] ON [t].[ServiceId] = [s].[Id]
        AND ((@isServiceParent=CAST(0 AS bit) OR @serviceId IS NULL) OR [s].[ParentId] = CAST(@serviceId AS UNIQUEIDENTIFIER))
                          LEFT JOIN [Services] AS [s0] ON [s].[ParentId] = [s0].[Id]
                          LEFT JOIN [RequestPendingOns] AS [r0] ON [t].[RequestPendingOnId] = [r0].[Id]
                          LEFT JOIN [RequestStatuses] AS [r1] ON [t].[StatusId] = [r1].[Id] 
                          ORDER BY " + filter.OrderByValue.FirstOrDefault().ColId + " " + filter.OrderByValue.FirstOrDefault().Sort +
                        " OFFSET @page ROWS FETCH NEXT @limit ROWS ONLY " +
                        "SET TRANSACTION ISOLATION LEVEL READ COMMITTED;";
            return sqlQuery;
        }

        private string generateSqlCountQuery()
        {
            var sqlQuery = $@"


                          SET TRANSACTION ISOLATION LEVEL READ UNCOMMITTED;

                          SELECT [ts].[BpmTaskId] as Id


                         FROM Tasks AS [ts]                            
                             INNER JOIN @tasksIds tmp ON [ts].[BpmTaskId] = tmp.ID 
                                      AND ( [ts].[IsCompleted] = CAST(0 AS bit)
                                          AND [ts].[IsHidden] = CAST(0 AS bit))

        INNER JOIN
                            (
                              SELECT [r].[Id], 
        	[r].[ServiceId]
                              FROM [Requests] AS [r]
                              WHERE
                                  ((@isServiceParent=CAST(1 AS bit) OR @serviceId IS NULL)  OR [r].[ServiceId] = CAST(@serviceId AS UNIQUEIDENTIFIER))
                               AND ((@employeeName IS NULL OR @employeeName='') OR [r].[CreatedByNameEn] =@employeeName)
                               AND ((@employeeName IS NULL OR @employeeName='') OR [r].[CreatedByNameAr] =@employeeName)
                               AND ((@requestId IS NULL OR @requestId ='') OR (LOWER([r].[RequestOrder]) LIKE '%'+LOWER(@requestId)+'%') OR (LOWER([r].[ItRequestId]) LIKE '%'+LOWER(@requestId)+'%'))
                               AND ((@statusId IS NULL OR @statusId ='') OR (LOWER([r].[StatusId]) =@statusId) )
                                  AND (
                                      (@statusIds IS NULL OR @statusIds='')
                                      OR [r].[StatusId] IN (SELECT value FROM STRING_SPLIT(@statusIds, ','))
                               )
                                  AND (
                                      (@TIN IS NULL OR @TIN='' OR [r].[ServiceId] != '1a8c63d1-7dcf-4ab1-b08e-2dc1f9778dac')
                                      OR (SELECT JSON_VALUE(dbo.Requests.SubmittedRowDataJson, '$[1].value[0].TIN') FROM dbo.Requests where Id = [r].Id ) = @TIN
                               )
                                  AND (
                                      (@taxpayer IS NULL OR @taxpayer='' OR [r].[ServiceId] != '1a8c63d1-7dcf-4ab1-b08e-2dc1f9778dac')
                                      OR (SELECT JSON_VALUE(dbo.Requests.SubmittedRowDataJson, '$[1].value[0].taxpayer') FROM dbo.Requests where Id = [r].Id ) = @taxpayer
                               ) 
                                  AND (
                                      (@taxRegNumber IS NULL OR @taxRegNumber='' OR [r].[ServiceId] != '1a8c63d1-7dcf-4ab1-b08e-2dc1f9778dac')
                                      OR (SELECT JSON_VALUE(dbo.Requests.SubmittedRowDataJson, '$[1].value[0].taxRegNumber') FROM dbo.Requests where Id = [r].Id ) = @taxRegNumber
                               )
                               AND ((@fromDate IS NULL OR @fromDate ='') OR ([r].[CreatedDate] >= @fromDate))
                               AND ((@toDate IS NULL OR @toDate ='') OR ([r].[CreatedDate] <= @toDate))
                           ) 
                          AS [t] ON [t].Id = [ts].RequestId                            
                          INNER JOIN [Services] AS [s] ON [t].[ServiceId] = [s].[Id]
        AND ((@isServiceParent=CAST(0 AS bit) OR @serviceId IS NULL) OR [s].[ParentId] = CAST(@serviceId AS UNIQUEIDENTIFIER)) " +
                        "SET TRANSACTION ISOLATION LEVEL READ COMMITTED;";

            return sqlQuery;
        }


        //public async Task<ServiceOutput> GetAllPagedAsync(BaseParam<TaskFilter> filter, string userEmail)
        //{
        //    var tasks = new List<TaskListRs>();
        //    int? startIndex = (filter.PageNumber - 1) * filter.PageSize;

        //    int? endIndex = (filter.PageNumber - 1) * filter.PageSize + filter.PageSize;
        //    var users = new List<string> { userEmail };
        //    var bpmResponse = await _bpmRepository.GetBpmTasks(users, Language.En, startIndex, endIndex);
        //    if (bpmResponse.Item1?.Tasks != null) tasks.AddRange(bpmResponse.Item1.Tasks);

        //    List<string> delegationtasksIds = new List<string>();
        //    //delegation
        //    var delegationsUsers = await _delegationsService.GetUsersDelegateUSerAsync(userEmail);
        //    if (delegationsUsers != null && delegationsUsers.Any())
        //    {
        //        foreach (var user in delegationsUsers)
        //        {
        //            var delegationTasks = await _bpmRepository.GetDelegatedTasks(user);
        //            if (delegationTasks != null)
        //            {
        //                delegationtasksIds.AddRange(delegationTasks.TasksList.Select(a => a.TaskId).ToList());
        //                tasks.AddRange(delegationTasks.TasksList);
        //            }
        //        }
        //    }
        //    var tasksIds = tasks.Select(a => a.TaskId);

        //    var limit = filter.PageSize;

        //    var offset = --filter.PageNumber * filter.PageSize;

        //    var isServiceParent = false;
        //    if (filter?.Filter?.ServiceId != Guid.Empty && filter?.Filter?.ServiceId != null)
        //    {
        //        var serviceObj = await _serviceRepository.FindAsync(filter.Filter.ServiceId);
        //        if (serviceObj != null && serviceObj.HasSubService)
        //        {
        //            isServiceParent = true;
        //        }
        //    }


        //    var predicate = PredicateBuilderFunction(filter.Filter, tasksIds, isServiceParent);

        //    var query = await _taskRepository.FindPagedAsync(predicate, offset,
        //        limit, filter.OrderByValue,
        //        src =>
        //            src.Include(t => t.TakenAction)
        //            .Include(s => s.Request)
        //            .ThenInclude(r => r.Status)
        //                .Include(r => r.Request)
        //                .Include(p => p.Request).ThenInclude(r => r.RequestPendingOn)
        //                .Include(sr => sr.Request).ThenInclude(r => r.Service).ThenInclude(ps => ps.ParentService));

        //    var data = _mapper.Map<IEnumerable<Task>, IEnumerable<TaskPagedList>>(query.Item2);

        //    foreach (var task in data)
        //    {
        //        task.ServiceName = task.Request?.ServiceDto?.ParentService == null ? task.Request?.ServiceDto?.Name : task.Request?.ServiceDto?.ParentName;

        //        task.Employee.Photo = _microServicesUrls.GetUserImageByMail + "/?userMail=" +
        //                              (task.Employee.Email ?? task.Employee.Name);
        //        task.IsOwner = tasks.Where(r => r.TaskId == task.Id).Select(r => r.IsOwner).FirstOrDefault() == "true";
        //        if (task.BusinessServiceName == "ReportingViolation")
        //            task.Employee.Name = null;
        //        if (delegationtasksIds.Where(x => x.Equals(task.Id)).FirstNonDefault() != null)
        //            task.ActionCode = "DELEGATION";
        //    }
        //    return GetPaginatedResponse(data, query.Item1, Convert.ToInt32(Math.Ceiling((double)query.Item1 / limit)));
        //}

        /// <summary>
        ///     Get Tasks Of Employees In The Same Group Selected Related To Service Type
        /// </summary>
        /// <param name="filter"></param>
        /// <returns></returns>
        public async Task<ServiceOutput> GetAllPagedAsync(BaseParam<EmployeeTasksFilter> filter, string userEmail)
        {
            var userTasks = new List<TaskListRs>();
            var loginedUserTasks = new List<TaskListRs>();
            int? startIndex = (filter.PageNumber - 1) * filter.PageSize;
            int? endIndex = (filter.PageNumber - 1) * filter.PageSize + filter.PageSize;
            var bpmLoginedUserTasksResponse = await _bpmRepository.GetBpmTasks(new List<string>() { userEmail }, Language.En, startIndex, endIndex);
            if (bpmLoginedUserTasksResponse.Item1?.Tasks != null) loginedUserTasks.AddRange(bpmLoginedUserTasksResponse.Item1.Tasks);
            var bpmUserTasksResponse = await _bpmRepository.GetBpmTasks(filter.Filter.UserEmails, Language.En, startIndex, endIndex);
            if (bpmUserTasksResponse.Item1?.Tasks != null) userTasks.AddRange(bpmUserTasksResponse.Item1.Tasks);

            //delegation
            foreach (var email in filter.Filter.UserEmails)
            {
                var delegationsUsers = await _delegationsService.GetUsersDelegateUSerAsync(email);
                if (delegationsUsers != null && delegationsUsers.Any())
                {
                    foreach (var user in delegationsUsers)
                    {
                        var delegationTasks = await _bpmRepository.GetDelegatedTasks(user);
                        if (delegationTasks != null)
                            if (email == userEmail)
                            {
                                userTasks.AddRange(delegationTasks.TasksList);
                                loginedUserTasks.AddRange(delegationTasks.TasksList);
                            }
                    }
                }
            }
            var userTasksIds = userTasks.Select(a => a.TaskId);
            var loginedUserTaskIds = loginedUserTasks.Select(a => a.TaskId).Distinct();
            var limit = filter.PageSize;
            var offset = --filter.PageNumber * filter.PageSize;
            var predicate = PredicateBuilderFunction(filter.Filter, userTasksIds);

            var query = await _taskRepository.FindAllAsync(predicate, filter.OrderByValue,
               src =>
                   src.Include(s => s.Request).ThenInclude(r => r.Status)
                       .Include(p => p.Request).ThenInclude(r => r.RequestPendingOn)
                       .Include(sr => sr.Request).ThenInclude(r => r.Service));

            //RequestLabels
            var tasks = query;
            var requestLabels = new GetRequestLabelsDto();
            var loginedUserRequestsCount = query.Where(t => loginedUserTaskIds.Contains(t.BpmTaskId)).Count();
            foreach (var task in tasks)
            {
                var employees = await _bpmRepository.GetTaskAssignee(task.BpmTaskId, _language, userEmail);
                if (employees.Emails.Count > 1)
                    ++requestLabels.NewRequests;
            }
            if (loginedUserRequestsCount > requestLabels.NewRequests)
                requestLabels.MyRequests = loginedUserRequestsCount - requestLabels.NewRequests;
            requestLabels.OpenRequests = tasks.Count() - requestLabels.NewRequests;

            //To Get Request Type Name
            //It Will Be Enhanced By Create Tables For That Lookups
            var resUserTasks = query;
            var serviceId = filter.Filter.ServiceId;
            var tasksIdsPendingOnGroup = new List<string>();
            Dictionary<string, string> taskIdsPerRequestSubmittedRowDataJson = new Dictionary<string, string>();
            foreach (var task in resUserTasks)
            {
                taskIdsPerRequestSubmittedRowDataJson.Add(task.BpmTaskId, task.Request.SubmittedRowDataJson);
            }

            var employeeTasks = _mapper.Map<IEnumerable<Task>, IEnumerable<UserTasksPagedList>>(resUserTasks);
            var consoleRequests = SelfService.Domain.Lookup.ConsoleRequest.GetByConsoleServiceId(serviceId);
            foreach (var employeeTask in employeeTasks)
            {
                var requestSubmittedRowDataJson = taskIdsPerRequestSubmittedRowDataJson.FirstOrDefault(c => c.Key == employeeTask.Id).Value;
                var consoleRequest = consoleRequests.FirstOrDefault(c => requestSubmittedRowDataJson.Contains("\"key\":\"" + c.Code + "\""));
                employeeTask.RequestTypeName = _language == Language.En ? consoleRequest?.NameEn : consoleRequest?.NameAr;

                var employees = await _bpmRepository.GetTaskAssignee(employeeTask.Id, _language, userEmail);
                if (employees.Emails.Count > 1)
                {
                    employeeTask.Assignee = employeeTask.RequestPendingOn.Name;
                    if (filter.Filter.UserEmails.Count == 1)
                        tasksIdsPendingOnGroup.Add(employeeTask.Id);
                }
                else
                    employeeTask.Assignee = Regex.GetUserId(employees.Emails.FirstOrDefault());

                //employeeTask.Employee.Photo = _microServicesUrls.GetUserImageByMail + "/?userMail=" +
                //                      (employeeTask.Employee.Email ?? employeeTask.Employee.Name);
                employeeTask.IsOwner = userTasks.Where(r => r.TaskId == employeeTask.Id).Select(r => r.IsOwner).FirstOrDefault() == "true";
                if (employeeTask.BusinessServiceName == "ReportingViolation")
                    employeeTask.Employee.Name = null;
            }
            if (tasksIdsPendingOnGroup.Any())//expet pending on when filter by user 
                employeeTasks = employeeTasks.Where(c => !tasksIdsPendingOnGroup.Contains(c.Id));
            employeeTasks = employeeTasks.ToList().Skip(offset).Take(limit);
            return GetPaginatedResponse(new UserTasksDto
            {
                UserTasks = employeeTasks,
                GetRequestLabels = requestLabels
            }, query.Count(), query.Count() / limit);
        }

        /// <summary>
        ///     Get User Tasks Statistics
        /// </summary>
        /// <param name="userEmail"></param>
        /// <returns></returns>
        public async Task<ServiceOutput> GetUserTasksAsync(string userEmail)
        {
            var users = new List<string> { userEmail };
            //users.AddRange(await _delegationsService.GetUsersDelegateUSerAsync(userEmail));
            var bpmResponse = await _bpmRepository.GetBpmTasks(users, Language.En, null, null);
            var taskIds = bpmResponse.Item1.Tasks.Select(a => a.TaskId).ToList();
            var tasks = bpmResponse.Item1.Tasks;
            //delegation
            var delegationsUsers = await _delegationsService.GetUsersDelegateUSerAsync(userEmail);
            if (delegationsUsers != null && delegationsUsers.Any())
            {
                foreach (var user in delegationsUsers)
                {
                    var delegationTasks = await _bpmRepository.GetDelegatedTasks(user);
                    if (delegationTasks != null)
                        taskIds.AddRange(delegationTasks.TasksList.Select(a => a.TaskId));

                }
            }
            var requestsIds = await _taskRepository.FindAllSelectAsync(a => new { a.RequestId },
                a => taskIds.Contains(a.BpmTaskId));
            var requestsIdsList = requestsIds.Select(a => a.RequestId).ToList();
            var requests = (await _requestRepository
                .FindAllAsync(a => requestsIdsList.Contains(a.Id),
                    include: src =>
                        src.Include(x => x.Service).ThenInclude(a => a.Category).ThenInclude(r => r.Parent))).ToList();
            var requestsGroupByCategory = requests.GroupBy(t =>
                    _language == Language.En
                        ? t.Service?.Category.Parent == null ? t.Service?.Category?.NameEn : t.Service?.Category?.Parent?.NameEn
                        : t.Service?.Category?.Parent == null ? t.Service?.Category?.NameAr : t.Service?.Category?.Parent?.NameAr)
                .Select(g => new { g.Key, Count = g.Count() });
            var dashboardRequestsDto = new DashboardRequestsDto
            {
                TotalCount = requests.Count(),
                CategoryRequests = requestsGroupByCategory.Select(a => new CategoryRequestsDto
                {
                    Count = a.Count,
                    CategoryName = a.Key,
                    Ratio = Math.Round(a.Count * 100.0 / requests.Count(), 0).ToString()
                }).ToList()
            };
            var totalRatio = dashboardRequestsDto.CategoryRequests.Select(a => int.Parse(a.Ratio)).Sum();
            var excess = totalRatio - 100;
            if (excess > 0)
            {
                var maxRatio = dashboardRequestsDto.CategoryRequests.Select(a => int.Parse(a.Ratio)).Max();
                foreach (var item in dashboardRequestsDto.CategoryRequests)
                {
                    if (int.Parse(item.Ratio) == maxRatio) item.Ratio = int.Parse(item.Ratio) - excess + "%";

                    item.Ratio = item.Ratio + "%";
                }
            }
            else
            {
                dashboardRequestsDto.CategoryRequests.ForEach(a => { a.Ratio = a.Ratio + "%"; });
            }

            return GetResponse(dashboardRequestsDto);
        }
        public async Task<bool> ValidateTaskOwner(string userEmail, string BpmTaskId)
        {
            //Get Delegated Tasks
            var delegationsUsers = await _delegationsService.GetUsersDelegateUSerAsync(userEmail);
            List<string> userList = new List<string>();
            userList.Add(userEmail.ToLower());
            userList.AddRange(delegationsUsers.Select(e => e.UserName.ToLower()));
            //Check BPM for users validity
            ValidateTaskOwnerBody input = new ValidateTaskOwnerBody()
            {
                UserEmails = userList,
                TaskId = BpmTaskId
            };
            var result = await _bpmRepository.ValidateTaskOwner(input);

            return result;
            //return result;
        }
        /// <summary>
        ///     Execute Action
        /// </summary>
        /// <param name="dto"></param>
        /// <param name="userEmail"></param>
        /// <param name="languageCode"></param>
        /// <returns></returns>
        public async Task<ServiceOutput> ExecuteAction(ExecuteActionDto dto, string userEmail, Language languageCode)
        {
            //Validation Step (Check if user or delegated from users are assigned to this task)
            var isValid=await ValidateTaskOwner(userEmail, dto.BpmTaskId);
            if (!isValid)
            {
                throw new Exception(languageCode == Language.En
                           ? "You don't have permission to take action on this task."
                           : "ليس لديك الصلاحيه لتنفيذ هذا الطلب");
            }

            var employeeData = new CacheEmployeeDto();
            if (!String.IsNullOrEmpty(userEmail) && userEmail.ToLower() == "diwan@zatca.gov.sa")
            {
                //employee static data
                employeeData = GetDiwanSystemDetails();
            }
            else
            {
                employeeData = await GetEmployeeData(userEmail, languageCode);
            }
            employeeData.IsOwner = dto.IsOwner;

            var task = await _taskRepository.GetAsync(a => a.BpmTaskId == dto.BpmTaskId);
            if (task == null)
                return GetResponse(false);
            var request = await _requestRepository.GetAsync(a => a.Id == task.RequestId);

            var action = await _actionRepository.GetAsync(x => x.Id == dto.ActionId);
            //var addForm = await _uow.GetEntityRepository<RequestSubmittedForms>()
            //    .GetAsync(a => a.RequestId == task.RequestId);
            //requestDto.ViewAdditionalForm = JsonConvert.DeserializeObject<object>(addForm?.SubmittedRowDataJson);


            //Save national id for device report
            if (request.ServiceId == new Guid("1a0914ac-079a-43dc-9dc2-ffcf6b60022b") || request.ServiceId == new Guid("3dd921b5-ad72-4f9d-9075-72aca8f3f2d9"))
            {
                task.TaskOnUserEmpId = dto.Payload.Payload[dto.Payload.Payload.Length - 1].value[0];
                var root = new UpdateRequestStatusDto
                {
                    RequestOrder = request.RequestOrder,
                    Comment = dto.Payload.Comment
                };

                var url = _microServicesUrls.UpdateRequest + "?reportType=DevicesRequest";

                _ = _restSharpContainer.SendBasicRequest<GenericGlobalResponse<bool>>(url, Method.PUT, root).Result;

            }

            if (action.ActionCode == "HOLD" || action.ActionCode == "RESUME")
            {
                var completeTaskBody = new CompleteTaskBody
                {
                    TaskId = task.BpmTaskId,
                    ProcessId = task.BpmProcessId.ToString(),
                    ActionType = action.Name,
                    UserAction = action.ActionCode
                };
                var bpmResult = await _bpmRepository.CompleteTask(completeTaskBody, request.RequestOrder, dto.Payload);
                if (!bpmResult)
                {
                    throw new Exception(languageCode == Language.En
                        ? "can't execute action from bpm side'"
                        : "لا يمكن تنفيذ هذا الاجراء");
                }
                else
                {
                    var result = await UpdateTask(task, action, dto.Payload, employeeData);
                    if (!result)
                        return GetResponse(false);
                }


                var newtask = new Entities.Entities.Task() { };
                newtask.RequestId = task.RequestId;
                newtask.IsReassignRequired = false;
                newtask.IsCompleted = true;
                newtask.TaskOnUserDepartmentNameAr = task.TaskOnUserDepartmentNameAr;
                newtask.TaskOnUserDepartmentNameEn = task.TaskOnUserDepartmentNameEn;
                newtask.TaskOnUserEmail = employeeData.CreatedByEmail;
                newtask.TaskOnUserJobTitleAr = employeeData.CreatedByJobTitleAr;
                newtask.TaskOnUserJobTitleEn = employeeData.CreatedByJobTitleEn;
                newtask.TaskOnUserNameAr = employeeData.CreatedByNameAr;
                newtask.TaskOnUserNameEn = employeeData.CreatedByNameEn;
                newtask.TaskOnUserPersonId = employeeData.CreatedByPersonId;
                newtask.TaskOnUserEmployeeNumber = employeeData.CreatedByEmployeeNumber;
                newtask.IsOwner = employeeData.IsOwner;
                newtask.TakenActionId = action.Id;
                newtask.CreatedDate = DateTime.UtcNow;
                newtask.CompletionDate = DateTime.UtcNow;
                newtask.TaskOnUserId = task.TaskOnUserId;
                newtask.TaskPendingOnId = request.RequestPendingOnId;
                await _taskRepository.AddAsync(newtask);
                var affectedRows = await _uow.CommitAsync();
            }
            else if (action.ActionCode == "SUSPEND" || action.ActionCode == "RESUMESUSPEND")
            {


                var completeTaskBody = new CompleteTaskBody
                {
                    TaskId = task.BpmTaskId,
                    ProcessId = task.BpmProcessId.ToString(),
                    ActionType = action.Name,
                    UserAction = action.ActionCode
                };

                if ((request.ServiceId == new Guid("1a0914ac-079a-43dc-9dc2-ffcf6b60022b") || request.ServiceId == new Guid("3dd921b5-ad72-4f9d-9075-72aca8f3f2d9")) && action.ActionCode == "SUSPEND")
                {
                    var requestSubmittedForm = await _uow.GetEntityRepository<RequestSubmittedForms>()
              .GetAsync(x => x.RequestId == task.RequestId) ?? new RequestSubmittedForms();
                    requestSubmittedForm.RequestId = task.RequestId;
                    var values = new List<ViewValue>();
                    if (dto.Payload.Payload.Length > 1 && dto.Payload.Payload[1].name.Contains("holdReasonText"))
                    {
                        dto.Payload.Payload[0].value[0] = dto.Payload.Payload[0].value[0] + "-" + dto.Payload.Payload[1].value[0];
                    }
                    values.Add(new ViewValue()
                    {
                        Type = "textbox",
                        Name = "HoldReason",
                        Value = dto.Payload.Payload[0].value,
                    });
                    values.Add(new ViewValue()
                    {
                        Type = "textbox",
                        Name = "HoldResumeDate",
                        Value = new List<object>() { DateTime.Now.ToString("MM/dd/yyyy h:mm tt") },
                    });
                    var payload = new List<AdditionalJsonDto>();
                    payload.Add(new AdditionalJsonDto()
                    {
                        Id = "oldDataView",
                        Type = "customComponent",
                        Name = "oldDevicesAditional",
                        Value = null,
                        Label = null,
                        MultipleValue = null,
                        SubmitUser = null
                    });
                    payload.Add(new AdditionalJsonDto()
                    {
                        Id = "updatedDataView",
                        Type = "customComponent",
                        Name = "newDevicesAditional",
                        Value = values,
                        Label = null,
                        MultipleValue = null,
                        SubmitUser = null
                    });


                    requestSubmittedForm.SubmittedRowDataJson = JsonConvert.SerializeObject(payload);

                    var res = JsonConvert.DeserializeObject<InitiateRequestDto[]>(requestSubmittedForm.SubmittedRowDataJson);
                    var deserilized = PrepareForm(JsonConvert.DeserializeObject<InitiateRequestDto[]>(JsonConvert.SerializeObject(res[1].value)), userEmail);


                    var url = _microServicesUrls.SetAdditionalFormData + "/" + "DevicesRequest" + "/" + request.RequestOrder;

                    var requestDetails = _restSharpContainer.SendBasicRequest<GenericGlobalResponse<bool>>(url, Method.PUT, deserilized).Result;
                }

                var result = await UpdateTask(task, action, dto.Payload, employeeData);
                if (!result)
                    return GetResponse(false);
                var bpmResult = await _bpmRepository.HoldResumeTask(completeTaskBody, request.RequestOrder, dto.Payload);
                if (!bpmResult)
                {
                    throw new Exception(languageCode == Language.En
                        ? "can't execute action from bpm side'"
                        : "لا يمكن تنفيذ هذا الاجراء");
                }
                /*else
                {
                    var result = await UpdateTask(task, action, dto.Payload, employeeData);
                    if (!result)
                        return GetResponse(false);
                }*/


                //var newtask = new Entities.Entities.Task() { };
                //newtask.RequestId = task.RequestId;
                //newtask.IsReassignRequired = false;
                //newtask.IsCompleted = true;
                //newtask.TaskOnUserDepartmentNameAr = task.TaskOnUserDepartmentNameAr;
                //newtask.TaskOnUserDepartmentNameEn = task.TaskOnUserDepartmentNameEn;
                //newtask.TaskOnUserEmail = employeeData.CreatedByEmail;
                //newtask.TaskOnUserJobTitleAr = employeeData.CreatedByJobTitleAr;
                //newtask.TaskOnUserJobTitleEn = employeeData.CreatedByJobTitleEn;
                //newtask.TaskOnUserNameAr = employeeData.CreatedByNameAr;
                //newtask.TaskOnUserNameEn = employeeData.CreatedByNameEn;
                //newtask.TaskOnUserPersonId = employeeData.CreatedByPersonId;
                //newtask.TaskOnUserEmployeeNumber = employeeData.CreatedByEmployeeNumber;
                //newtask.IsOwner = employeeData.IsOwner;
                //newtask.TakenActionId = action.Id;
                //newtask.CreatedDate = DateTime.UtcNow;
                //newtask.CompletionDate = DateTime.UtcNow;
                //newtask.TaskOnUserId = task.TaskOnUserId;
                //newtask.TaskPendingOnId = task.Request.RequestPendingOnId;
                //await _taskRepository.AddAsync(newtask);
                //var affectedRows = await _uow.CommitAsync();
            }
            else
            {

                await AddTaskAttachment(dto.Attachments, task.Id);

                var completeTaskBody = new CompleteTaskBody
                {
                    TaskId = dto.BpmTaskId,
                    ProcessId = task.BpmProcessId.ToString(),
                    ActionType = "Complete",
                    UserAction = action.ActionCode,
                    AssignTo = "",
                    CompletedBy = String.IsNullOrEmpty(employeeData.CreatedByEmail) ? "" : Regex.GetUserId(employeeData.CreatedByEmail),
                    NextApproval = dto.NextApproval,
                    UserComment = dto.Payload?.Comment
                };

                //Translation Request
                if (request.ServiceId.ToString() == "bd94304b-f014-4a4c-a569-835ce68d603d" && action?.ActionCode == "APPROVE_WITH_ATTACHMENT" && task?.AdditionalDataEditableLevel?.ToString() == "TranslationServiceCompletion")
                {
                    if (dto.Attachments.Count == 0)
                    {
                        throw new Exception(languageCode == Language.En
                       ? "Please Add the needed attachment in the Comment Section to Approve this request"
                       : "من فضلك ارفق الملف المطلوب حتى يمكنك الموافقة على هذا الطلب");
                    }

                    var file = dto.Attachments?.OfType<AddTaskAttachmentDto>().FirstOrDefault().FileId.ToString();
                    if (file != null)
                    {
                        var fileGuid = new Guid(file);
                        var fileAsList = new List<Guid>();
                        fileAsList.Add(fileGuid);
                        var tokenDto = await _fileRepository.GetTokens(fileAsList);
                        string token = tokenDto.First(x => x.Id == fileGuid).Token.ToString();
                        completeTaskBody.UserComment = _microServicesUrls.DownloadFile + "/" + file + "?token=" + token;
                    }
                }
                var bpmResult = await _bpmRepository.CompleteTask(completeTaskBody, request.RequestOrder, dto.Payload);


                //save approval date for Process Documentation in report
                if (request.ServiceId == new Guid("9487ff50-3857-4ad4-8bd5-3dea8e952105"))
                {
                    var pendingOn = await _pendingOnRepository.GetAsync(x => x.Id == task.TaskPendingOnId);
                    var requestSubmittedForm = await _uow.GetEntityRepository<RequestSubmittedForms>()
                         .GetAsync(x => x.RequestId == task.RequestId) ?? new RequestSubmittedForms();
                    var values = new List<ViewValue>();
                    var payload = new List<AdditionalJsonDto>();
                    requestSubmittedForm.RequestId = task.RequestId;

                    if (pendingOn.PendingOnCode.Contains("OrganizationalExellance"))
                    {
                        values.Add(new ViewValue()
                        {
                            Type = "textbox",
                            Name = "FirstLevelApproval",
                            Value = languageCode == Language.En ? new List<object>() { employeeData.CreatedByNameEn } :
                                              new List<object>() { employeeData.CreatedByNameAr },
                        });
                        values.Add(new ViewValue()
                        {
                            Type = "textbox",
                            Name = "FirstLevelApprovalAction",
                            Value = languageCode == Language.En ? new List<object>() { action.LabelEn } :
                            new List<object>() { action.LabelAr },
                        });
                        values.Add(new ViewValue()
                        {
                            Type = "textbox",
                            Name = "ActionDate",
                            Value = new List<object>() { DateTime.Now.ToString("MM/dd/yyyy h:mm tt") },
                        });
                    }
                    if (pendingOn.PendingOnCode.Contains("ExecutionTeam"))
                    {
                        values.Add(new ViewValue()
                        {
                            Type = "textbox",
                            Name = "ExactionTeamUser",
                            Value = languageCode == Language.En ? new List<object>() { employeeData.CreatedByNameEn } :
                                              new List<object>() { employeeData.CreatedByNameAr },
                        });
                    }
                    if (values.Count() != 0)
                    {
                        payload.Add(new AdditionalJsonDto()
                        {
                            Id = "oldDataView",
                            Type = "customComponent",
                            Name = "oldProcessDocumentation",
                            Value = null,
                            Label = null,
                            MultipleValue = null,
                            SubmitUser = null
                        });
                        payload.Add(new AdditionalJsonDto()
                        {
                            Id = "updatedDataView",
                            Type = "customComponent",
                            Name = "newProcessDocumentation",
                            Value = values,
                            Label = null,
                            MultipleValue = null,
                            SubmitUser = null
                        });


                        requestSubmittedForm.SubmittedRowDataJson = JsonConvert.SerializeObject(payload);

                        var res = JsonConvert.DeserializeObject<InitiateRequestDto[]>(requestSubmittedForm.SubmittedRowDataJson);
                        var deserilized = PrepareForm(JsonConvert.DeserializeObject<InitiateRequestDto[]>(JsonConvert.SerializeObject(res[1].value)), userEmail);


                        var url = _microServicesUrls.SetAdditionalFormData + "/" + "Organizationalexcellencedocumentationservicerequest" + "/" + request.RequestOrder;

                        var requestDetails = _restSharpContainer.SendBasicRequest<GenericGlobalResponse<bool>>(url, Method.PUT, deserilized).Result;


                    }
                }

                if (!bpmResult)
                {
                    throw new Exception(languageCode == Language.En
                            ? "can't execute action from bpm side'"
                            : "لا يمكن تنفيذ هذا الاجراء");
                }
                else
                {
                    var result = await UpdateTask(task, action, dto.Payload, employeeData);
                    if (!result)
                        return GetResponse(false);
                }
                task.IsCompleted = true;
                task.CompletionDate = DateTime.UtcNow;
                await _taskRepository.UpdateAsync(task);
                await _uow.CommitAsync();
                //requested by tamer
                if (action.IsCommentRequired.HasValue && action.IsCommentRequired.Value)
                {
                    var root = new UpdateRequestStatusDto
                    {
                        StatusEn = action.ActionTakenLabelEn,
                        StatusAr = action.ActionTakenLabelAr,
                        RequestOrder = request.RequestOrder,
                        Comment = dto.Payload?.Comment
                    };

                    var url = _microServicesUrls.UpdateRequest + "?reportType=" + "RequestForApprovalToPostponeCustomDuties";

                    var requestDetails = _restSharpContainer.SendBasicRequest<GenericGlobalResponse<bool>>(url, Method.PUT, root).Result;
                }
                // integration with Report micro service for update StatusCategorize with static values
                if (action.ActionCode == "INFORMEMPLOYEE" || action.ActionCode == "TRANSFERCUSTOM")
                {

                    var categorize = action.ActionCode == "INFORMEMPLOYEE" ? "احتساب نقاط" : "تستوجب نقل";

                    var root = new UpdateRequestStatusDto
                    {
                        RequestOrder = request.RequestOrder,
                        StatusCategorize = categorize
                    };

                    var url = _microServicesUrls.UpdateRequest + "?reportType=" + "TransferRequestForSpecialCircumstances";

                    var requestDetails = _restSharpContainer.SendBasicRequest<GenericGlobalResponse<bool>>(url, Method.PUT, root).Result;
                }
                if (request.ServiceId.ToString() == "9d5039cb-a466-4370-b0f1-74dfff4c6f10")//Travel Request Service
                {
                    var root = new UpdateRequestStatusDto
                    {
                        RequestOrder = request.RequestOrder,
                        CurrentApprover = employeeData.CreatedByNameEn
                    };

                    var url = _microServicesUrls.UpdateRequest + "?reportType=" + "TravelRequest";

                    var requestDetails = _restSharpContainer.SendBasicRequest<GenericGlobalResponse<bool>>(url, Method.PUT, root).Result;
                }

                if (request.ServiceId.ToString() == "9541e233-62df-400c-8a1f-2a5e3e5c1d64")//transfer Request Service
                {
                    var root = new UpdateRequestStatusDto
                    {
                        RequestOrder = request.RequestOrder,
                        CurrentApprover = employeeData.CreatedByNameEn,
                        NextApprover = dto.NextApproval,
                        Comment = task.CompletionDate.ToString()
                    };

                    var url = _microServicesUrls.UpdateRequest + "?reportType=" + "TransferRequest";

                    var requestDetails = _restSharpContainer.SendBasicRequest<GenericGlobalResponse<bool>>(url, Method.PUT, root).Result;
                }
                if (request.FormCode == "PartnershipForm")//Partnership Request Service
                {
                  
                    var root = new UpdateRequestStatusDto
                    {
                        RequestOrder = request.RequestOrder,
                        CurrentApprover = employeeData.CreatedByNameEn,
                        Comment = action.ActionTakenLabelEn
                    };

                    var url = _microServicesUrls.UpdateRequest + "?reportType=" + "PartnershipRequest";

                    var requestDetails = _restSharpContainer.SendBasicRequest<GenericGlobalResponse<bool>>(url, Method.PUT, root).Result;
                }
                if (request.FormCode == "OvertimeRequestForm" && action.ActionCode == "REJECT" && _configuration["EnvironmentSS:Environment"] == "NonProduction")
                {
                    var root = new UpdateRequestStatusDto
                    {
                        Comment = employeeData.CreatedByEmail,
                    };

                    var url = _microServicesUrls.UpdateRequest + "?reportType=OvertimeRequest";

                    var requestDetails = _restSharpContainer.SendBasicRequest<GenericGlobalResponse<bool>>(url, Method.PUT, root).Result;
                }
                //save approval date for education allowane in report
                if (request.ServiceId == new Guid("5bb23530-e291-4206-a3e7-72541f343451") && action.ActionCode == "APPROVE")
                {
                    var requestSubmittedForm = await _uow.GetEntityRepository<RequestSubmittedForms>()
              .GetAsync(x => x.RequestId == task.RequestId) ?? new RequestSubmittedForms();
                    requestSubmittedForm.RequestId = task.RequestId;
                    var values = new List<ViewValue>();


                    values.Add(new ViewValue()
                    {
                        Type = "textbox",
                        Name = "ApprovedDate",
                        Value = new List<object>() { DateTime.Now.ToString("MM/dd/yyyy h:mm tt") },
                    });
                    var payload = new List<AdditionalJsonDto>();
                    payload.Add(new AdditionalJsonDto()
                    {
                        Id = "oldDataView",
                        Type = "customComponent",
                        Name = "oldEducationalAllowanceAditional",
                        Value = null,
                        Label = null,
                        MultipleValue = null,
                        SubmitUser = null
                    });
                    payload.Add(new AdditionalJsonDto()
                    {
                        Id = "updatedDataView",
                        Type = "customComponent",
                        Name = "newEducationalAllowanceAditional",
                        Value = values,
                        Label = null,
                        MultipleValue = null,
                        SubmitUser = null
                    });


                    requestSubmittedForm.SubmittedRowDataJson = JsonConvert.SerializeObject(payload);

                    var res = JsonConvert.DeserializeObject<InitiateRequestDto[]>(requestSubmittedForm.SubmittedRowDataJson);
                    var deserilized = PrepareForm(JsonConvert.DeserializeObject<InitiateRequestDto[]>(JsonConvert.SerializeObject(res[1].value)), userEmail);


                    var url = _microServicesUrls.SetAdditionalFormData + "/" + "EducationalAllowance" + "/" + request.RequestOrder;

                    var requestDetails = _restSharpContainer.SendBasicRequest<GenericGlobalResponse<bool>>(url, Method.PUT, deserilized).Result;
                }
            }

            return GetResponse(true);
        }

        public async Task<ServiceOutput> ExecuteActionFromBpm(ExecuteActionFromBpmDto dto, string userEmail, Language languageCode)
        {
            var employeeData = await GetEmployeeData(userEmail, languageCode);
            employeeData.IsOwner = dto.IsOwner;
            var task = await _taskRepository.GetAsync(a => a.BpmTaskId == dto.BpmTaskId);
            var request = await _requestRepository.GetAsync(a => a.Id == task.RequestId);

            var action = await _actionRepository.GetAsync(x => x.Id == dto.ActionId);
            //var addForm = await _uow.GetEntityRepository<RequestSubmittedForms>()
            //    .GetAsync(a => a.RequestId == task.RequestId);
            //requestDto.ViewAdditionalForm = JsonConvert.DeserializeObject<object>(addForm?.SubmittedRowDataJson);

            await AddTaskAttachment(dto.Attachments, task.Id);

            var completeTaskBody = new CompleteTaskBody
            {
                TaskId = dto.BpmTaskId,
                ProcessId = task.BpmProcessId.ToString(),
                ActionType = "Complete",
                UserAction = action.ActionCode,
                AssignTo = "",
                CompletedBy = Regex.GetUserId(employeeData.CreatedByEmail),
                NextApproval = dto.NextApproval,
                UserComment = dto.Payload?.Comment
            };

            var bpmResult = await _bpmRepository.CompleteTask(completeTaskBody, request.RequestOrder, dto.Payload);
            if (!bpmResult)
            {
                throw new Exception(languageCode == Language.En
                        ? "can't execute action from bpm side'"
                        : "لا يمكن تنفيذ هذا الاجراء");
            }
            else
            {
                var result = await UpdateTask(task, action, dto.Payload, employeeData, request.RequestPendingOnId);
                if (!result)
                    return GetResponse(false);
            }

            task.IsCompleted = true;
            task.CompletionDate = DateTime.UtcNow;
            await _taskRepository.UpdateAsync(task);
            await _uow.CommitAsync();

            return GetResponse(true);
        }


        // Requested by tamer to exclude device request from bulk approve
        public async Task<ServiceOutput> ExecuteMultipleAction(ExecuteMultipleActionDto dto, string userEmail, Language languageCode)
        {
            var employeeData = await GetEmployeeData(userEmail, languageCode);
            employeeData.IsOwner = dto.IsOwner;
            TaskActionStatisticsDto taskActionStatisticsDto = new TaskActionStatisticsDto();
            foreach (var BpmTaskId in dto.BpmTaskIds)
            {
                var task = await _taskRepository.FirstOrDefaultAsync(a => a.BpmTaskId == BpmTaskId);
                if (task != null)
                {
                    var request = await _requestRepository.GetAsync(a => a.Id == task.RequestId, r => r.Service);
                    if (string.IsNullOrEmpty(request.Service.AdditionalFormCode) && request?.Service?.AdditionalFormCode != "DevicesAdditionalForm")
                    {

                        var action = await _actionRepository.GetAsync(x => x.Id == dto.ActionId);
                        //var addForm = await _uow.GetEntityRepository<RequestSubmittedForms>()
                        //    .GetAsync(a => a.RequestId == task.RequestId);
                        //requestDto.ViewAdditionalForm = JsonConvert.DeserializeObject<object>(addForm?.SubmittedRowDataJson);
                        var result = await UpdateTask(task, action, dto.Payload,
                            employeeData);
                        if (result)
                        {
                            if (action.ActionCode == "HOLD" || action.ActionCode == "RESUME")
                            {
                                var completeTaskBody = new CompleteTaskBody
                                {
                                    TaskId = task.BpmTaskId,
                                    ProcessId = task.BpmProcessId.ToString(),
                                    ActionType = action.Name,
                                    UserAction = action.ActionCode
                                };
                                var bpmResult = await _bpmRepository.CompleteTask(completeTaskBody, request.RequestOrder, dto.Payload);
                                if (!bpmResult)
                                    throw new Exception(languageCode == Language.En
                                        ? "can't execute action from bpm side'"
                                        : "لا يمكن تنفيذ هذا الاجراء");
                            }
                            else
                            {
                                await AddTaskAttachment(dto.Attachments, task.Id);
                                var completeTaskBody = new CompleteTaskBody
                                {
                                    TaskId = BpmTaskId,
                                    ProcessId = task.BpmProcessId.ToString(),
                                    ActionType = "Complete",
                                    UserAction = action.ActionCode,
                                    AssignTo = "",
                                    CompletedBy = Regex.GetUserId(employeeData.CreatedByEmail),
                                    NextApproval = dto.NextApproval,
                                    UserComment = dto.UserComment
                                };
                                if (request?.FormCode == "OvertimeRequestForm" && action.ActionCode == "REJECT" && _configuration["EnvironmentSS:Environment"] == "NonProduction")
                                {
                                    completeTaskBody.CompletedBy = "HR – Employee";
                                }
                                var bpmResult = await _bpmRepository.CompleteTask(completeTaskBody, request.RequestOrder, dto.Payload);
                                if (!bpmResult)
                                    throw new Exception(languageCode == Language.En
                                        ? "can't execute action from bpm side'"
                                        : "لا يمكن تنفيذ هذا الاجراء");
                                task.IsCompleted = true;
                                task.CompletionDate = DateTime.UtcNow;
                                await _taskRepository.UpdateAsync(task);
                                await _uow.CommitAsync();
                                //requested by tamer
                                if (action.IsCommentRequired.HasValue && action.IsCommentRequired.Value)
                                {
                                    var root = new UpdateRequestStatusDto
                                    {
                                        StatusEn = action.ActionTakenLabelEn,
                                        StatusAr = action.ActionTakenLabelAr,
                                        RequestOrder = request.RequestOrder,
                                        Comment = dto.Payload?.Comment
                                    };

                                    var url = _microServicesUrls.UpdateRequest + "?reportType=" + "RequestForApprovalToPostponeCustomDuties";

                                    var requestDetails = _restSharpContainer.SendBasicRequest<GenericGlobalResponse<bool>>(url, Method.PUT, root).Result;
                                }
                                // integration with Report micro service for update StatusCategorize with static values
                                if (action.ActionCode == "INFORMEMPLOYEE" || action.ActionCode == "TRANSFERCUSTOM")
                                {
                                    var categorize = action.ActionCode == "INFORMEMPLOYEE" ? "احتساب نقاط" : "تستوجب نقل";
                                    var root = new UpdateRequestStatusDto
                                    {
                                        RequestOrder = request.RequestOrder,
                                        StatusCategorize = categorize
                                    };
                                    var url = _microServicesUrls.UpdateRequest + "?reportType=" + "TransferRequestForSpecialCircumstances";
                                    var requestDetails = _restSharpContainer.SendBasicRequest<GenericGlobalResponse<bool>>(url, Method.PUT, root).Result;
                                }
                                if (request?.FormCode == "OvertimeRequestForm" && action.ActionCode == "REJECT" && _configuration["EnvironmentSS:Environment"] == "NonProduction")
                                {
                                    var root = new UpdateRequestStatusDto
                                    {
                                        RequestOrder = request.RequestOrder,
                                        Comment = employeeData.CreatedByEmail
                                    };
                                    var url = _microServicesUrls.UpdateRequest + "?reportType=OvertimeRequest";
                                    var requestDetails = _restSharpContainer.SendBasicRequest<GenericGlobalResponse<bool>>(url, Method.PUT, root).Result;
                                }
                            }
                            taskActionStatisticsDto.ActionDone.Add(request.RequestOrder);
                            if (request?.FormCode == "OvertimeRequestForm")
                            {
                                var requestActionHistory = (await _taskRepository.FindAllAsync(a => a.RequestId == request.Id, include: src => src.Include(s => s.RequestPendingOn)));

                                var isHR_Updated = requestActionHistory.Where(x => x.TakenActionId == Guid.Parse("a585c16d-5d98-4da0-a57d-842958ffb7d3")
                                && x.RequestPendingOn.PendingOnCode == "EmptyGroupHROvertime").OrderByDescending(x => x.CreatedDate).Take(1).FirstNonDefault();
                                if (isHR_Updated != null)
                                {
                                    SendDelegateMailRequest sendEmailTemplate = new SendDelegateMailRequest();
                                    sendEmailTemplate.PayLoad = new PayLoad
                                    {
                                        Subject = "تعديل عدد الساعات الإضافي الخاص بطلبك"
                                    };
                                    List<string> emialLst = new List<string>();
                                    emialLst.Add(request.CreatedByEmail);
                                    sendEmailTemplate.Emails = emialLst;
                                    sendEmailTemplate.TemplateCode = "Email_OvertimeUpdated";
                                    var _res = _notificationRepository.SendEmailWithTemplate(sendEmailTemplate);
                                }
                            }
                        }
                    }
                    else
                        taskActionStatisticsDto.HasAdditionalForm.Add(request.RequestOrder);
                }
            }
            return GetResponse(taskActionStatisticsDto);
        }
        
        public async Task<ServiceOutput> ExecuteMultipleActionsWithComments(ExecuteMultipleActionswithCommentDto dto, string userEmail, Language languageCode)
        {
            var employeeData = await GetEmployeeData(userEmail, languageCode);
            employeeData.IsOwner = dto.IsOwner;
            TaskActionStatisticsDto taskActionStatisticsDto = new TaskActionStatisticsDto();
            foreach (var BpmTask in dto.BpmTaskIds)
            {
                var task = await _taskRepository.FirstOrDefaultAsync(a => a.BpmTaskId == BpmTask);
                if (task != null)
                {
                    var request = await _requestRepository.GetAsync(a => a.Id == task.RequestId, r => r.Service);
                    if (string.IsNullOrEmpty(request.Service.AdditionalFormCode) && request?.Service?.AdditionalFormCode != "DevicesAdditionalForm")
                    {

                        var action = await _actionRepository.GetAsync(x => x.Id == dto.ActionId);
                        //var addForm = await _uow.GetEntityRepository<RequestSubmittedForms>()
                        //    .GetAsync(a => a.RequestId == task.RequestId);
                        //requestDto.ViewAdditionalForm = JsonConvert.DeserializeObject<object>(addForm?.SubmittedRowDataJson);
                        var result = await UpdateTask(task, action, dto.Payload,
                            employeeData);
                        if (result)
                        {
                            if (action.ActionCode == "HOLD" || action.ActionCode == "RESUME")
                            {
                                var completeTaskBody = new CompleteTaskBody
                                {
                                    TaskId = task.BpmTaskId,
                                    ProcessId = task.BpmProcessId.ToString(),
                                    ActionType = action.Name,
                                    UserComment = dto.Comments.FirstOrDefault(r => r.RequestId == request.RequestOrder)?.UserComment,
                                    UserAction = action.ActionCode
                                };
                                var bpmResult = await _bpmRepository.CompleteTask(completeTaskBody, request.RequestOrder, dto.Payload);
                                if (!bpmResult)
                                    throw new Exception(languageCode == Language.En
                                        ? "can't execute action from bpm side'"
                                        : "لا يمكن تنفيذ هذا الاجراء");
                            }
                            else
                            {
                                await AddTaskAttachment(dto.Attachments, task.Id);
                                var completeTaskBody = new CompleteTaskBody
                                {
                                    TaskId = BpmTask,
                                    ProcessId = task.BpmProcessId.ToString(),
                                    ActionType = "Complete",
                                    UserAction = action.ActionCode,
                                    UserComment = dto.Comments.FirstOrDefault(r=> r.RequestId == request.RequestOrder)?.UserComment,
                                    AssignTo = "",
                                    CompletedBy = Regex.GetUserId(employeeData.CreatedByEmail),
                                    NextApproval = dto.NextApproval,
                                };
                                if (request?.FormCode == "OvertimeRequestForm" && action.ActionCode == "REJECT" && _configuration["EnvironmentSS:Environment"] == "NonProduction")
                                {
                                    completeTaskBody.CompletedBy = "HR – Employee";
                                }
                                var bpmResult = await _bpmRepository.CompleteTask(completeTaskBody, request.RequestOrder, dto.Payload);
                                if (!bpmResult)
                                    throw new Exception(languageCode == Language.En
                                        ? "can't execute action from bpm side'"
                                        : "لا يمكن تنفيذ هذا الاجراء");
                                task.IsCompleted = true;
                                task.Comment = dto.Comments.FirstOrDefault(r => r.RequestId == request.RequestOrder)?.UserComment;
                                task.CompletionDate = DateTime.UtcNow;
                                await _taskRepository.UpdateAsync(task);
                                await _uow.CommitAsync();
                                //requested by tamer
                                if (action.IsCommentRequired.HasValue && action.IsCommentRequired.Value)
                                {
                                    var root = new UpdateRequestStatusDto
                                    {
                                        StatusEn = action.ActionTakenLabelEn,
                                        StatusAr = action.ActionTakenLabelAr,
                                        RequestOrder = request.RequestOrder,
                                        Comment = dto.Payload?.Comment
                                    };

                                    var url = _microServicesUrls.UpdateRequest + "?reportType=" + "RequestForApprovalToPostponeCustomDuties";

                                    var requestDetails = _restSharpContainer.SendBasicRequest<GenericGlobalResponse<bool>>(url, Method.PUT, root).Result;
                                }
                                // integration with Report micro service for update StatusCategorize with static values
                                if (action.ActionCode == "INFORMEMPLOYEE" || action.ActionCode == "TRANSFERCUSTOM")
                                {
                                    var categorize = action.ActionCode == "INFORMEMPLOYEE" ? "احتساب نقاط" : "تستوجب نقل";
                                    var root = new UpdateRequestStatusDto
                                    {
                                        RequestOrder = request.RequestOrder,
                                        StatusCategorize = categorize
                                    };
                                    var url = _microServicesUrls.UpdateRequest + "?reportType=" + "TransferRequestForSpecialCircumstances";
                                    var requestDetails = _restSharpContainer.SendBasicRequest<GenericGlobalResponse<bool>>(url, Method.PUT, root).Result;
                                }
                                if (request?.FormCode == "OvertimeRequestForm" && action.ActionCode == "REJECT" && _configuration["EnvironmentSS:Environment"] == "NonProduction")
                                {
                                    var root = new UpdateRequestStatusDto
                                    {
                                        RequestOrder = request.RequestOrder,
                                        Comment = dto.Comments.FirstOrDefault(r => r.RequestId == request.RequestOrder)?.UserComment,
                                    };
                                    var url = _microServicesUrls.UpdateRequest + "?reportType=OvertimeRequest";
                                    var requestDetails = _restSharpContainer.SendBasicRequest<GenericGlobalResponse<bool>>(url, Method.PUT, root).Result;
                                }
                            }
                            taskActionStatisticsDto.ActionDone.Add(request.RequestOrder);
                            if (request?.FormCode == "OvertimeRequestForm")
                            {
                                if (dto.Comments.FirstOrDefault(r => r.RequestId == request.RequestOrder)?.HrUpdate == true)
                                {
                                    SendDelegateMailRequest sendEmailTemplate = new SendDelegateMailRequest();
                                    sendEmailTemplate.PayLoad = new PayLoad
                                    {
                                        Subject = "تعديل عدد الساعات الإضافي الخاص بطلبك"
                                    };
                                    List<string> emialLst = new List<string>();
                                    emialLst.Add(request.CreatedByEmail);
                                    sendEmailTemplate.Emails = emialLst;
                                    sendEmailTemplate.TemplateCode = "Email_OvertimeUpdated";
                                    var _res = _notificationRepository.SendEmailWithTemplate(sendEmailTemplate);
                                }
                            }
                        }
                    }
                    else
                        taskActionStatisticsDto.HasAdditionalForm.Add(request.RequestOrder);
                }
            }
            return GetResponse(taskActionStatisticsDto);
        }


        /// <summary>
        ///     Add Bpm Task
        /// </summary>
        /// <param name="dto"></param>
        /// <returns></returns>
        public async Task<bool> AddTask(BpmAddTaskDto dto)
        {
            try
            {
                _logger.LogInformation($"-----Bpm Add Task Request Body -------- : {JsonConvert.SerializeObject(dto)}");

                var LastApprover = "";

                var requestEntity = await _requestRepository.GetAsync(request => request.RequestOrder == dto.RequestId, includes: src => src.Service);
                if (requestEntity == null)
                    throw new Exception("Request Id Not Exist In Database");
                //IF NOT HOUSING TASK AND DEVICE
                if (requestEntity.ServiceId != new Guid("E472F2E6-2B99-44DA-B0BF-6041D45BF6B0")
                    && requestEntity.ServiceId != new Guid("1a0914ac-079a-43dc-9dc2-ffcf6b60022b")
                    && requestEntity.ServiceId != new Guid("3dd921b5-ad72-4f9d-9075-72aca8f3f2d9")
                    && requestEntity.ServiceId != new Guid("f1813554-29e8-4af6-8a68-c76cb1639238"))
                {
                    var taskIdExist = await _taskRepository.GetAsync(task => task.BpmTaskId == dto.TaskId);
                    if (taskIdExist != null)
                        throw new Exception("Task Number Already Exist");
                }
                else
                {
                    var taskIdExist = await _taskRepository.GetAsync(task => task.BpmTaskId == dto.TaskId);
                    if (taskIdExist != null)
                    {                        
                        LastApprover = taskIdExist.TaskOnUserId;
                        taskIdExist.BpmTaskId = null;
                        taskIdExist.BpmProcessId = null;
                        taskIdExist.IsCompleted = true;
                        taskIdExist.CompletionDate = DateTime.UtcNow;
                        await _taskRepository.UpdateAsync(taskIdExist);
                        await _uow.CommitAsync();
                    }

                }

                var actions =
                    (await _actionRepository.FindAllAsync(action => dto.Actions.Contains(action.ActionCode.Trim()),
                        orderBy: q => q.OrderBy(t => t.Name)))
                    .ToList();
                var actionIds = actions.Count() != 0 ? actions.Select(x => x.Id).ToList() : null;

                var statusEntity =
                    dto?.WorkflowStatusEn == "WATTING_RETURN_CAR" ? await _statusRepository.GetAsync(status => status.StatusCode.Trim() == "WATTING_RETURN_CAR") :
                    await _statusRepository.GetAsync(status => status.StatusCode.Trim() == dto.RequestStatus.Trim());
                if (statusEntity == null)
                    throw new Exception("Status Code Not Exist In The Database");
                var pendingOnEntity =
                    await _pendingOnRepository.GetAsync(pending => pending.PendingOnCode.Trim() == dto.PendingOn.Trim());
                if (pendingOnEntity == null)
                    throw new Exception("Pending On Code Not Exist In The Database");
                if (string.IsNullOrEmpty(dto.ActionMobileVisibility))
                    dto.ActionMobileVisibility = "TRUE";
                await _serviceRepository.GetAsync(service => service.Id == requestEntity.ServiceId);

                var service = await _serviceRepository.GetAsync(service => service.Id == requestEntity.ServiceId);

                var taskDto = _mapper.Map<BpmAddTaskDto, TaskDto>(dto);

                var taskEntity = new Task
                {
                    IsCompleted = false,
                    ActionsMobileVisibility = taskDto.ActionMobileVisibility,
                    BpmTaskId = taskDto.BpmTaskId,
                    IsParallel = taskDto.IsParallel == "TRUE",
                    Comment = taskDto.Comment,
                    IsQuickAction = taskDto.IsQuickAction,
                    IsReassignRequired = taskDto.IsReassignRequired,
                    IsTaskDataAvailableNextTasks = taskDto.IsTaskDataAvailableNextTasks,
                    RequestId = requestEntity.Id,
                    HasAttachment = false,
                    CreatedDate = DateTime.UtcNow,
                    HiddenControlName = dto.HiddenControlName,
                    HintEn = dto.HintEn,
                    HintAr = dto.HintAr,
                    AdditionalDataEditableLevel = dto.AdditionalDataEditableLevel,
                    CustomAction = dto.CustomAction,
                    DueDate = dto?.DueDate,
                    NumberOfDays = dto?.NumberOfDays,
                    Action = dto?.Action,
                    EscalationDueDate = dto?.EscalationDueDate,
                    EscalationNumberOfDays = dto?.EscalationNumberOfDays,
                    EscelationAction = dto?.EscelationAction,
                    IsPrintable = dto?.IsPrintable,
                    TaskPendingOnId = pendingOnEntity.Id,
                    IsHidden = !string.IsNullOrEmpty(dto.IsHidden) && dto.IsHidden.ToLower() == "true" ? true : false
                };
                var taskActions = actionIds != null
                    ? actionIds.Select(actionId => new TaskAction
                    {
                        Id = Guid.NewGuid(),
                        TaskId = taskEntity.Id,
                        ActionId = actionId
                    }).ToList()
                    : null;

                taskEntity.TaskActions = taskActions != null ? taskActions : null;
                taskEntity.BpmProcessId = dto.BpmProcessId;
                await _taskRepository.AddAsync(taskEntity);
                requestEntity.StatusId = statusEntity.Id;
                requestEntity.ApproverLevelName = dto.ApproverLevelName;
                requestEntity.RequestPendingOnId = pendingOnEntity.Id;
                requestEntity.BpmProcessId = dto.BpmProcessId;
                requestEntity.IsEditable = dto.IsEditable == "TRUE";
                if (!string.IsNullOrEmpty(dto.IsMobileEditable))
                    requestEntity.IsMobileEditable = dto.IsMobileEditable != "FALSE";
                requestEntity.IsAssignUser = dto.IsAssignUser == "TRUE";
                requestEntity.IsWithdrawal = dto.IsWithdrawal == "TRUE";
                requestEntity.IsAdditionalDataEditable = dto.IsAdditionalDataEditable == "TRUE";
                requestEntity.IsReopenAllowed = dto.IsReopenAllowed == "TRUE";
                requestEntity.ModifiedDate = DateTime.UtcNow;
                if (dto.PendingOn == "DeputySecurityAffairsEmpty" && dto.RequestId.Contains("ORS-"))
                {
                    var entity = await _seizureRepository.FirstOrDefaultAsync(a => a.RequestOrder == dto.RequestId);
                    if (entity == null)
                        throw new Exception("Error Seizure Request Is Not Found");

                    entity.BPMActiveTask = taskDto.BpmTaskId;
                    entity.status = 1;
                    entity.PendingOnId = Guid.Parse("6d22d3c3-fae0-4d2d-8d65-52d91e589967");
                    await _seizureRepository.UpdateAsync(entity);
                }
                await _requestRepository.UpdateAsync(requestEntity);
                var affectedRows = await _uow.CommitAsync();
                if (affectedRows > 0)
                {
                    // Update Related Tables 
                    await UpdateRelatedRequest(requestEntity, service);
                }
                //call report service 
                if (requestEntity.FormCode == "OvertimeRequestForm" || requestEntity.FormCode == "RFPInitiationForm" ||
                    requestEntity.FormCode == "DevicesForm" || requestEntity.FormCode == "NewDevicesForm" || requestEntity.FormCode == "ProcessDocumentationRequestForm" || requestEntity.FormCode == "UpdatingEnforcementPoliciesRequestForm"
                    || requestEntity.FormCode == "VendorInvoicePaymentForm" || requestEntity.FormCode == "SRV32" ||
                    requestEntity.FormCode == "newauthorizedeconomicoperatorprogram" || requestEntity.FormCode == "SMSNotificationForm"
                    || requestEntity.FormCode == "RequestForApprovalToPostponeCustomDuties" || requestEntity.FormCode == "EmployeeAppreciationRequest"
                    || requestEntity.FormCode == "PenaltyExemptionRequest" || requestEntity.FormCode == "MoveEmployeesForm"
                    || requestEntity.FormCode == "FacilityMaintenanceRequestForm" || requestEntity.FormCode == "OfficersAndInformantsRewardsForm" || requestEntity.FormCode == "TravelRequestForm"
                    || requestEntity.FormCode == "ClearanceRequestForm" || requestEntity.FormCode == "TrainingRequestForm" || requestEntity.FormCode == "JobOfferAcceptanceForm"
                    || requestEntity.FormCode == "RequestCarForm" || requestEntity.FormCode == "LegalEnforcementWorkshopForm" || requestEntity.FormCode == "ScholarshipFormRequest"
                    || requestEntity.FormCode == "TransferRequestHRForm" || requestEntity.FormCode == "ContinueEducationForm"
                    || requestEntity.FormCode == "ResignationForm" || requestEntity.FormCode == "WithdrawalFromCompetencyProgramForm"
                    || requestEntity.FormCode == "NonRenewalOfAContractForm" || requestEntity.FormCode == "DependentsForm" || requestEntity.FormCode == "DrugTestingForm"
                    || requestEntity.FormCode == "AccessManagementForm" || requestEntity.FormCode == "CybersecurityIncidentForm" || requestEntity.FormCode == "ApprovalToUpdateEPListForm"
                    || requestEntity.FormCode == "BIDataRequestForm" || requestEntity.FormCode == "newCreateOrCancelCustomsInvoiceForm"
                    || _gstcService.IsBusinessServiceHasGSTC(requestEntity.Service.BusinessServiceName))
                {



                    var root = new UpdateRequestStatusDto
                    {
                        RequestOrder = requestEntity.RequestOrder,
                        StatusAr = dto?.WorkflowStatusAr,
                        StatusEn = dto?.WorkflowStatusEn,
                        NextApprover = dto?.NextApprover,
                        CurrentApprover = dto?.CurrentApprover,
                        PendingOn = dto?.PendingOn,
                        PendingOnName = _language == Language.Ar ? pendingOnEntity?.NameAr : pendingOnEntity?.NameEn,
                        PendingOnNameAr = pendingOnEntity?.NameAr,
                        RequesterName = requestEntity.UserId,
                        RequesterRoleEn = requestEntity.CreatedByJobTitleEn,
                        RequesterRoleAr = requestEntity.CreatedByJobTitleAr,
                    };

                    if (dto.CurrentApprover != null)
                    {
                        if (dto.PendingOn == "EmptyGroupHROvertime" && requestEntity.FormCode == "OvertimeRequestForm")
                        {
                            root.PendingOn = "EmptyGroupHROvertime";
                            root.PendingOnEmployeeEmail = "HRIS-GMA@zatca.gov.sa";
                        }
                        else
                        {
                            var pendingOnDataUrl = _microServicesUrls.GetUserProfileByUsername + $"/{dto?.CurrentApprover}";

                            var headers = new Dictionary<string, string>()
                            {
                                {"languageCode",_language.ToString()},
                                {"platForm","Web"}
                            };

                            var pendingOn = await _restSharpContainer.SendBasicRequest<GenericGlobalResponse<EmployeeInfoDto>>(pendingOnDataUrl, Method.GET, null, headers);
                            if (pendingOn.Result != null && pendingOn.Result.Data != null)
                            {
                                if (pendingOn.Result.Data.GivenName != null)
                                {
                                    root.PendingOn = pendingOn.Result.Data.GivenName;
                                    root.PendingOnEmployeeEmail = pendingOn.Result.Data.Mail;
                                }

                            }
                        }
                    }



                    if (dto.NextApprover != null)
                    {
                        var nextApproverDataUrl = _microServicesUrls.GetUserProfileByUsername + $"/{dto?.NextApprover}";

                        var headers = new Dictionary<string, string>()
                        {
                            {"languageCode",_language.ToString()},
                            {"platForm","Web"}
                        };

                        var result = await _restSharpContainer.SendBasicRequest<GenericGlobalResponse<EmployeeInfoDto>>(nextApproverDataUrl, Method.GET, null, headers);
                        if (result.Result != null && result.Result.Data != null)
                        {
                            if (result.Result.Data.GivenName != null)
                                root.NextApprover = result.Result.Data.GivenName;
                        }
                    }

                    if (_gstcService.IsBusinessServiceHasGSTC(requestEntity.Service.BusinessServiceName))
                    {
                        var gstcUrl = _microServicesUrls.UpdateRequest + "?reportType=GSTCSupportReport";
                        _ = _restSharpContainer.SendBasicRequest<GenericGlobalResponse<bool>>(gstcUrl, Method.PUT, root).Result;
                    }

                    string url = string.Empty;
                    if (requestEntity.FormCode == "RFPInitiationForm")
                    {
                        url = _microServicesUrls.UpdateRequest + "?reportType=InitiateNewProject";
                        _ = _restSharpContainer.SendBasicRequest<GenericGlobalResponse<bool>>(url, Method.PUT, root).Result;

                        url = _microServicesUrls.UpdateRequest + "?reportType=InitiateNewProjectRequestLog";
                        _ = _restSharpContainer.SendBasicRequest<GenericGlobalResponse<bool>>(url, Method.PUT, root).Result;

                    }
                    else
                    {
                        if (requestEntity.FormCode == "UpdatingEnforcementPoliciesRequestForm")
                            url = _microServicesUrls.UpdateRequest + "?reportType=UpdatingEnforcementPoliciesRequest";

                        else if (requestEntity.FormCode == "TravelRequestForm")
                            url = _microServicesUrls.UpdateRequest + "?reportType=TravelRequest";

                        else if (requestEntity.FormCode == "DevicesForm" || requestEntity.FormCode == "NewDevicesForm")
                            url = _microServicesUrls.UpdateRequest + "?reportType=DevicesRequest";

                        else if (requestEntity.FormCode == "ProcessDocumentationRequestForm")
                            url = _microServicesUrls.UpdateRequest + "?reportType=Organizationalexcellencedocumentationservicerequest";

                        else if (requestEntity.FormCode == "VendorInvoicePaymentForm")
                            url = _microServicesUrls.UpdateRequest + "?reportType=VendorInvoicePayment";

                        else if (requestEntity.FormCode == "EmployeeAppreciationRequest")
                            url = _microServicesUrls.UpdateRequest + "?reportType=EmployeeAppreciationRequest";

                        else if (requestEntity.FormCode == "SRV32")
                            url = _microServicesUrls.UpdateRequest + "?reportType=EscalationSuspectedEvasionCases";

                        else if (requestEntity.FormCode == "newauthorizedeconomicoperatorprogram")
                            url = _microServicesUrls.UpdateRequest + "?reportType=AuthorizedEconomicOperatorProgram";

                        else if (requestEntity.FormCode == "SMSNotificationForm")
                            url = _microServicesUrls.UpdateRequest + "?reportType=SMSNotificationService";

                        else if (requestEntity.FormCode == "RequestForApprovalToPostponeCustomDuties")
                            url = _microServicesUrls.UpdateRequest + "?reportType=RequestForApprovalToPostponeCustomDuties";

                        else if (requestEntity.FormCode == "PenaltyExemptionRequest")
                            url = _microServicesUrls.UpdateRequest + "?reportType=PenaltyExemptionRequest";

                        else if (requestEntity.FormCode == "MoveEmployeesForm")
                            url = _microServicesUrls.UpdateRequest + "?reportType=MoveEmployeesRequest";

                        else if (requestEntity.FormCode == "FacilityMaintenanceRequestForm")
                            url = _microServicesUrls.UpdateRequest + "?reportType=FacilityMaintenanceRequest";

                        else if (requestEntity.FormCode == "OvertimeRequestForm")
                            url = _microServicesUrls.UpdateRequest + "?reportType=OvertimeRequest";

                        else if (requestEntity.FormCode == "OfficersAndInformantsRewardsForm")
                            url = _microServicesUrls.UpdateRequest + "?reportType=OfficersAndInformantsRewards";

                        else if (requestEntity.FormCode == "DrugTestingForm")
                            url = _microServicesUrls.UpdateRequest + "?reportType=DrugTesting";

                        else if (requestEntity.FormCode == "ClearanceRequestForm")
                        {
                            if (!String.IsNullOrEmpty(dto.previousApprover))
                                root.Comment = dto.previousApprover;
                            url = _microServicesUrls.UpdateRequest + "?reportType=ClearanceRequest";
                        }

                        else if (requestEntity.FormCode == "TrainingRequestForm")
                            url = _microServicesUrls.UpdateRequest + "?reportType=TrainingRequest";

                        else if (requestEntity.FormCode == "JobOfferAcceptanceForm")
                            url = _microServicesUrls.UpdateRequest + "?reportType=JobOfferAcceptance";

                        else if (requestEntity.FormCode == "RequestCarForm")
                            url = _microServicesUrls.UpdateRequest + "?reportType=RequestCar";

                        else if (requestEntity.FormCode == "LegalEnforcementWorkshopForm")
                            url = _microServicesUrls.UpdateRequest + "?reportType=LegalEnforcementworkshop";

                        else if (requestEntity.FormCode == "ScholarshipFormRequest")
                            url = _microServicesUrls.UpdateRequest + "?reportType=ScholarshipRequest";

                        else if (requestEntity.FormCode == "TransferRequestHRForm")
                        {
                            if (root.PendingOn != "HRBPTeam" || root.PendingOn != "HRBP Team" || root.PendingOn != "HRBP")
                            {
                                root.Comment = DateTime.Now.ToString();
                            }
                            url = _microServicesUrls.UpdateRequest + "?reportType=TransferRequest";
                        }

                        else if (requestEntity.FormCode == "ContinueEducationForm")
                            url = _microServicesUrls.UpdateRequest + "?reportType=ContinueEducationRequest";

                        else if ((requestEntity.FormCode == "ResignationForm" || requestEntity.FormCode == "WithdrawalFromCompetencyProgramForm" || requestEntity.FormCode == "NonRenewalOfAContractForm"))
                        {
                            if (!String.IsNullOrEmpty(dto.previousApprover))
                                root.Comment = dto.previousApprover;
                            url = _microServicesUrls.UpdateRequest + "?reportType=EndOfService";
                        }

                        else if (requestEntity.FormCode == "DependentsForm")
                            url = _microServicesUrls.UpdateRequest + "?reportType=Dependents";

                        else if (requestEntity.FormCode == "AccessManagementForm")
                        {
                            if (!String.IsNullOrEmpty(dto.previousApprover))
                                root.Comment = dto.previousApprover;
                            url = _microServicesUrls.UpdateRequest + "?reportType=AccessManagementForm";
                        }

                        else if (requestEntity.FormCode == "CybersecurityIncidentForm")
                            url = _microServicesUrls.UpdateRequest + "?reportType=CybersecurityIncident";

                        else if (requestEntity.FormCode == "ApprovalToUpdateEPListForm")
                        {
                            root.PendingOnName = pendingOnEntity.NameEn;
                            url = _microServicesUrls.UpdateRequest + "?reportType=ApprovalToUpdateEPListRequest";
                        }

                        else if (requestEntity.FormCode == "BIDataRequestForm")
                        {
                            if (!String.IsNullOrEmpty(dto.previousApprover))
                                root.Comment = dto.previousApprover;
                            url = _microServicesUrls.UpdateRequest + "?reportType=BIDataRequest";
                        }
                        
                        else if (requestEntity.FormCode == "newCreateOrCancelCustomsInvoiceForm")
                        {
                            if (!String.IsNullOrEmpty(requestEntity.ModifiedDate.ToString()))
                                root.Comment = requestEntity.ModifiedDate.ToString();
                            url = _microServicesUrls.UpdateRequest + "?reportType=Create/CancelCustomInvoicesreport";
                        }

                        if (!string.IsNullOrEmpty(url))
                            _ = _restSharpContainer.SendBasicRequest<GenericGlobalResponse<bool>>(url, Method.PUT, root).Result;
                    }
                }

                if (affectedRows > 0) return true;
                return false;
            }
            catch (Exception e)
            {
                _logger.LogError("Error At Add Task", JsonConvert.SerializeObject(e.Message));
                throw;
            }

        }

        /// <summary>
        ///     Add Bpm System Task
        /// </summary>
        /// <param name="dto"></param>
        /// <returns></returns>
        public async Task<object> AddSystemTask(BpmAddSystemTaskDto dto)
        {
            try
            {
                _logger.LogInformation($"-----Bpm Add System Task Request Body -------- : {JsonConvert.SerializeObject(dto)}");

                var requestEntity =
                    await _requestRepository.GetAsync(request => request.RequestOrder == dto.RequestId,
                     includes: src => src.Service);
                if (requestEntity == null)
                    throw new EntityNotFoundException(dto.RequestId);
                var action =
                    await _actionRepository.FirstOrDefaultAsync(a => a.ActionCode == dto.Action);
                if (action == null)
                    throw new EntityNotFoundException(dto.Action);
                var takenActionId = action.Id;

                var statusEntity =
                    await _statusRepository.GetAsync(status => status.StatusCode.Trim() == dto.RequestStatus.Trim());
                if (statusEntity == null)
                    throw new EntityNotFoundException(dto.RequestStatus);
                await _serviceRepository.GetAsync(service => service.Id == requestEntity.ServiceId);

                var pendingOnEntity =
                    await _pendingOnRepository.GetAsync(pending =>
                        pending.PendingOnCode.Trim() == dto.PendingOn.Trim());
                if (pendingOnEntity == null) throw new EntityNotFoundException(dto.PendingOn);
                var task = new Task
                {
                    Id = Guid.NewGuid(),
                    BpmTaskId = Guid.NewGuid().ToString(),
                    TakenActionId = takenActionId,
                    RequestId = requestEntity.Id,
                    BpmProcessId = dto.BpmProcessId,
                    CreatedDate = DateTime.UtcNow,
                    CompletionDate = DateTime.UtcNow,
                    IsQuickAction = false,
                    Comment = dto.Comment,
                    IsTaskDataAvailableNextTasks = dto.IsTaskDataAvailableNextTasks == "TRUE",
                    IsCompleted = true,
                    IsCompletedByUser = false
                };
                var taskActions = new List<TaskAction>
                {
                    new TaskAction
                    {
                        Id = Guid.NewGuid(),
                        TaskId = task.Id,
                        ActionId = action.Id
                    }
                };
                task.TaskActions = taskActions;
                var system = SetSystemTaskData(task, dto.System);
                task.System = system == 0 ? Entities.Enum.System.Diwan : (Entities.Enum.System)system;
                await _taskRepository.AddAsync(task);
                await _uow.CommitAsync();

                requestEntity.StatusId = statusEntity.Id;
                requestEntity.RequestPendingOnId = pendingOnEntity.Id;
                requestEntity.IsCompleted = dto.IsRequestCompleted == "TRUE";
                requestEntity.BpmProcessId = dto.BpmProcessId;
                requestEntity.IsEditable = dto.IsEditable == "TRUE";
                if (!string.IsNullOrEmpty(dto.IsMobileEditable))
                    requestEntity.IsMobileEditable = dto.IsMobileEditable != "FALSE";
                requestEntity.IsAssignUser = dto.IsAssignUser == "TRUE";
                requestEntity.IsWithdrawal = dto.IsWithdrawal == "TRUE";
                requestEntity.IsAdditionalDataEditable = dto.IsAdditionalDataEditable == "True";
                requestEntity.IsReopenAllowed = dto.IsReopenAllowed == "TRUE";
                requestEntity.ModifiedDate = DateTime.UtcNow;
                await _requestRepository.UpdateAsync(requestEntity);
                var affectedRows = await _uow.CommitAsync();

                //call report service 
                if (requestEntity.FormCode == "OvertimeRequestForm" || requestEntity.FormCode == "RFPInitiationForm" ||
                    requestEntity.FormCode == "DevicesForm" || requestEntity.FormCode == "NewDevicesForm" || requestEntity.FormCode == "ProcessDocumentationRequestForm" || requestEntity.FormCode == "UpdatingEnforcementPoliciesRequestForm"
                    || requestEntity.FormCode == "VendorInvoicePaymentForm" || requestEntity.FormCode == "SRV32" ||
                    requestEntity.FormCode == "newauthorizedeconomicoperatorprogram" || requestEntity.FormCode == "SMSNotificationForm"
                    || requestEntity.FormCode == "RequestForApprovalToPostponeCustomDuties" || requestEntity.FormCode == "EmployeeAppreciationRequest"
                    || requestEntity.FormCode == "PenaltyExemptionRequest" || requestEntity.FormCode == "MoveEmployeesForm"
                    || requestEntity.FormCode == "FacilityMaintenanceRequestForm" || requestEntity.FormCode == "OfficersAndInformantsRewardsForm" || requestEntity.FormCode == "TravelRequestForm"
                    || requestEntity.FormCode == "ClearanceRequestForm" || requestEntity.FormCode == "TrainingRequestForm" || requestEntity.FormCode == "ApprovalToUpdateEPListForm" ||
                    _gstcService.IsBusinessServiceHasGSTC(requestEntity.Service.BusinessServiceName))
                {

                    var root = new UpdateRequestStatusDto
                    {
                        RequestOrder = requestEntity.RequestOrder,
                        StatusAr = statusEntity.NameAr,
                        StatusEn = statusEntity.NameEn,
                        PendingOn = dto?.PendingOn,
                        RequesterName = requestEntity.UserId,
                        RequesterRoleEn = requestEntity.CreatedByJobTitleEn,
                        RequesterRoleAr = requestEntity.CreatedByJobTitleAr,
                    };

                    if (dto.CurrentApprover != null)
                    {
                        if (dto.PendingOn == "EmptyGroupHROvertime" && requestEntity.FormCode == "OvertimeRequestForm")
                        {
                            root.PendingOn = "EmptyGroupHROvertime";
                            root.PendingOnEmployeeEmail = "HRIS-GMA@zatca.gov.sa";
                        }
                        else
                        {
                            var pendingOnDataUrl = _microServicesUrls.GetUserProfileByUsername + $"/{dto?.CurrentApprover}";

                            var headers = new Dictionary<string, string>()
                            {
                                {"languageCode",_language.ToString()},
                                {"platForm","Web"}
                            };

                            var pendingOn = await _restSharpContainer.SendBasicRequest<GenericGlobalResponse<EmployeeInfoDto>>(pendingOnDataUrl, Method.GET, null, headers);
                            if (pendingOn.Result != null && pendingOn.Result.Data != null)
                            {
                                if (pendingOn.Result.Data.GivenName != null)
                                {
                                    root.PendingOn = pendingOn.Result.Data.GivenName;
                                    root.PendingOnEmployeeEmail = pendingOn.Result.Data.Mail;
                                }

                            }
                        }
                    }

                    if (_gstcService.IsBusinessServiceHasGSTC(requestEntity.Service.BusinessServiceName))
                    {
                        var gstcUrl = _microServicesUrls.UpdateRequest + "?reportType=GSTCSupportReport";
                        _ = _restSharpContainer.SendBasicRequest<GenericGlobalResponse<bool>>(gstcUrl, Method.PUT, root).Result;
                    }

                    string url = string.Empty;
                    if (requestEntity.FormCode == "RFPInitiationForm")
                    {
                        url = _microServicesUrls.UpdateRequest + "?reportType=InitiateNewProject";
                        _ = _restSharpContainer.SendBasicRequest<GenericGlobalResponse<bool>>(url, Method.PUT, root).Result;

                        url = _microServicesUrls.UpdateRequest + "?reportType=InitiateNewProjectRequestLog";
                        _ = _restSharpContainer.SendBasicRequest<GenericGlobalResponse<bool>>(url, Method.PUT, root).Result;

                    }
                    else
                    {
                        if (requestEntity.FormCode == "UpdatingEnforcementPoliciesRequestForm")
                            url = _microServicesUrls.UpdateRequest + "?reportType=UpdatingEnforcementPoliciesRequest";

                        else if (requestEntity.FormCode == "TravelRequestForm")
                            url = _microServicesUrls.UpdateRequest + "?reportType=TravelRequest";

                        else if (requestEntity.FormCode == "DevicesForm" || requestEntity.FormCode == "NewDevicesForm")
                            url = _microServicesUrls.UpdateRequest + "?reportType=DevicesRequest";

                        else if (requestEntity.FormCode == "ProcessDocumentationRequestForm")
                            url = _microServicesUrls.UpdateRequest + "?reportType=Organizationalexcellencedocumentationservicerequest";

                        else if (requestEntity.FormCode == "VendorInvoicePaymentForm")
                            url = _microServicesUrls.UpdateRequest + "?reportType=VendorInvoicePayment";

                        else if (requestEntity.FormCode == "EmployeeAppreciationRequest")
                            url = _microServicesUrls.UpdateRequest + "?reportType=EmployeeAppreciationRequest";

                        else if (requestEntity.FormCode == "SRV32")
                            url = _microServicesUrls.UpdateRequest + "?reportType=EscalationSuspectedEvasionCases";

                        else if (requestEntity.FormCode == "newauthorizedeconomicoperatorprogram")
                            url = _microServicesUrls.UpdateRequest + "?reportType=AuthorizedEconomicOperatorProgram";

                        else if (requestEntity.FormCode == "SMSNotificationForm")
                            url = _microServicesUrls.UpdateRequest + "?reportType=SMSNotificationService";

                        else if (requestEntity.FormCode == "RequestForApprovalToPostponeCustomDuties")
                            url = _microServicesUrls.UpdateRequest + "?reportType=RequestForApprovalToPostponeCustomDuties";

                        else if (requestEntity.FormCode == "PenaltyExemptionRequest")
                            url = _microServicesUrls.UpdateRequest + "?reportType=PenaltyExemptionRequest";

                        else if (requestEntity.FormCode == "MoveEmployeesForm")
                            url = _microServicesUrls.UpdateRequest + "?reportType=MoveEmployeesRequest";

                        else if (requestEntity.FormCode == "FacilityMaintenanceRequestForm")
                            url = _microServicesUrls.UpdateRequest + "?reportType=FacilityMaintenanceRequest";

                        else if (requestEntity.FormCode == "OvertimeRequestForm")
                            url = _microServicesUrls.UpdateRequest + "?reportType=OvertimeRequest";

                        else if (requestEntity.FormCode == "OfficersAndInformantsRewardsForm")
                            url = _microServicesUrls.UpdateRequest + "?reportType=OfficersAndInformantsRewards";

                        else if (requestEntity.FormCode == "ClearanceRequestForm")
                            url = _microServicesUrls.UpdateRequest + "?reportType=ClearanceRequest";

                        else if (requestEntity.FormCode == "TrainingRequestForm")
                            url = _microServicesUrls.UpdateRequest + "?reportType=TrainingRequest";

                        if (!string.IsNullOrEmpty(url))
                            _ = _restSharpContainer.SendBasicRequest<GenericGlobalResponse<bool>>(url, Method.PUT, root).Result;
                    }
                }

                if (affectedRows > 0)
                {
                    if (dto.Attachments.Count > 0)
                    {
                        dto.Attachments.ForEach(t => t.TaskId = task.Id);
                        await AddBpmTaskAttachment(dto.Attachments);
                    }

                    return task.Id;
                }

                return false;
            }
            catch (Exception e)
            {
                _logger.LogError("Error At Add System Task", JsonConvert.SerializeObject(e.Message));
                throw;
            }
        }

        /// <summary>
        ///     Get Task Details
        /// </summary>
        /// <param name="bpmTaskId"></param>
        /// <param name="userEmail"></param>
        /// <returns></returns>
        public async Task<ServiceOutput> GetAsync(string bpmTaskId, string userEmail)
        {
            //Validation Step (Check if user or delegated from users are assigned to this task)
            var isValid = await ValidateTaskOwner(userEmail, bpmTaskId);
            if (!isValid)
            {
                throw new Exception("You don't have permission to view this task.");
            }

            var task = await _taskRepository.FirstOrDefaultAsync(x => x.BpmTaskId == bpmTaskId);
            var connectionString = _configuration["ConnectionStrings:SelfServiceDatabase"];
            bool isLanguageEn = Thread.CurrentThread.CurrentCulture.TwoLetterISOLanguageName == Language.En.ToString().ToLower();
            using (var connection = new SqlConnection(connectionString))
            {
                await connection.OpenAsync();

                string commentsquery = "Select * from RequestComments WHERE RequestId=@requestId;";
                string actionsquery = "Select TA.*,A.* from TaskActions TA LEFT JOIN Actions AS A ON TA.ActionId = A.Id WHERE TA.TaskId=@taskId;";
                var basicResult = await connection.QueryAsync<RequestDetailDto>(BuildGetAsyncQuery(), new { bpmTaskId = bpmTaskId });
                var commentsResult = await connection.QueryAsync<RequestComment>(commentsquery, new { requestId = basicResult.FirstOrDefault().RequestId });
                var actionsResult = await connection.QueryAsync<Action>(actionsquery, new { taskId = task.Id });
                await connection.CloseAsync();
                var requestDto = basicResult.FirstOrDefault();
                if (requestDto == null)
                    throw new BusinessException("ERR_Internal_031");

                requestDto.Employee = new Employee();
                requestDto.Employee.Id = requestDto.CreatedByEmpId;
                requestDto.Employee.PersonId = requestDto.CreatedByEmpId;
                requestDto.Employee.Email = requestDto.CreatedByEmail;
                requestDto.Employee.Domain = requestDto.CreatedByEmpDomain;
                requestDto.Employee.Name = isLanguageEn ? requestDto.CreatedByNameEn : requestDto.CreatedByNameAr;
                requestDto.Employee.Department = isLanguageEn ? requestDto.CreatedByDepartmentNameEn : requestDto.CreatedByDepartmentNameAr;
                requestDto.Employee.Position = isLanguageEn ? requestDto.CreatedByJobTitleEn : requestDto.CreatedByJobTitleAr;
                requestDto.ServiceName = isLanguageEn ? requestDto.ServiceNameEn : requestDto.ServiceNameAr;
                requestDto.DisplayServiceName = isLanguageEn ? requestDto.DisplayServiceNameEn : requestDto.DisplayServiceNameAr;
                requestDto.HasComments = commentsResult.Any();
                requestDto.Status = new StatusDto();
                requestDto.Status.Id = requestDto.StatusId;
                requestDto.Status.NameAr = requestDto.StatusNameAr;
                requestDto.Status.NameEn = requestDto.StatusNameEn;
                requestDto.Status.StatusCode = requestDto.StatusCode;
                requestDto.Status.StatusColor = requestDto.StatusColor;
                requestDto.Status.Name = isLanguageEn ? requestDto.StatusNameEn : requestDto.StatusNameAr;
                // make request read true 
                if (!task.IsRead)
                {
                    task.IsRead = true;
                    await _taskRepository.UpdateAsync(task);
                    await _uow.CommitAsync();
                }


                requestDto.HiddenControlName = task.HiddenControlName;
                requestDto.BpmTaskId = task.BpmTaskId;
                requestDto.IsReassignRequired = task.IsReassignRequired;
                requestDto.AdditionalDataEditableLevel = task.AdditionalDataEditableLevel;
                requestDto.CustomAction = task.CustomAction;
                requestDto.TaskHint = _language == Language.Ar ? task.HintAr : task.HintEn;
                requestDto.IsPrintable = task?.IsPrintable == true ? true : false;

                // View Default Form
                var viewRequest = new ViewFormRequest
                {
                    FormCode = requestDto.FormCode,
                    Version = requestDto.FormVersion,
                    Values = JsonConvert.DeserializeObject<List<ViewValue>>(requestDto.ViewForm.ToString())
                };

                if (requestDto.ViewAdditionalForm != null)
                {
                    var requestSubmittedForm = new ViewFormRequest
                    {
                        FormCode = requestDto.AdditionalFormCode,
                        Version = requestDto.AdditionalFormVersion,
                        Values = JsonConvert.DeserializeObject<List<ViewValue>>(requestDto.ViewAdditionalForm.ToString())
                    };
                    //requestDto.ViewAdditionalForm = await _formRepository.GetViewForm(requestSubmittedForm);
                    var addForm = await _uow.GetEntityRepository<RequestSubmittedForms>()
                        .GetAsync(a => a.RequestId == task.RequestId);
                    requestDto.ViewAdditionalForm = JsonConvert.DeserializeObject<object>(addForm?.SubmittedRowDataJson);
                }

                // get view form data from form builder
                requestDto.ViewForm = await _formRepository.GetViewForm(viewRequest);
                if (!task.IsCompleted)
                    requestDto.Actions = actionsResult.ToList().OrderBy(t => t.Name).Select(a => new ActionDto
                    {
                        Id = a.Id,
                        ActionCode = a.ActionCode,
                        Name = a.Name,
                        Label = _language == Language.Ar ? a.LabelAr : a.LabelEn,
                        ButtonStyleCode = a.ButtonStyleCode,
                        StyleCode = a.StyleCode,
                        IsCommentRequired = a.IsCommentRequired,
                        IsFormValidateBeforeExecuteActionRequired = a.IsFormValidateBeforeExecuteActionRequired,
                        IsAttachmentRequired = a.IsAttachmentRequired
                    }).ToList();
                requestDto.Employee.Photo = _microServicesUrls.GetUserImageByMail + "?userMail=" +
                                            (requestDto.Employee.Email ?? requestDto.Employee.Name) + "&domain=" +
                                            requestDto.Employee.Domain;
                requestDto.ActionsMobileVisibility = task.ActionsMobileVisibility;
                await GetPreviousActions(requestDto, userEmail);
                requestDto.ManipulatePreviousActions();
                return GetResponse(requestDto);
            }
        }
        private string BuildGetAsyncQuery()
        {
            string query = string.Empty;
            query += $@"SET TRANSACTION ISOLATION LEVEL READ UNCOMMITTED;
                        SELECT 
                        T.*,
                        R.*,
                        SF.SubmittedRowDataJson ViewAdditionalForm,
                        S.AdditionalFormCode AdditionalFormCode,
                        S.ViewFromMobile ViewFromMobile,
                        R.SubmittedRowDataJson ViewForm,
                        R.CreatedByDepartmentNameAr CreatedByDepartmentNameAr,
                        R.CreatedByDepartmentNameEn CreatedByDepartmentNameEn,
                        R.CreatedByJobTitleAr CreatedByJobTitleAr,
                        R.CreatedByJobTitleEn CreatedByJobTitleEn,
                        S.NameAr ServiceNameAr,
                        S.NameEn ServiceNameEn,
                        S.IsRequestAgain IsRequestAgain,
                        S.DisplayNameAr displayServiceNameAr,
                        S.DisplayNameEn displayServiceNameEn,
                        S.RequestSubmissionMobileVisibilityIos RequestSubmissionMobileVisibilityIos,
                        S.RequestSubmissionMobileVisibilityAndroid RequestSubmissionMobileVisibilityAndroid,
                        ST.Id StatusId,
                        ST.NameAr StatusNameAr,
                        ST.NameEn StatusNameEn,
                        ST.StatusCode StatusCode,
                        ST.StatusColor StatusColor,
                        RP.NameAr RequestPendingOnNameAr,
                        RP.NameEn RequestPendingOnNameEn
                        FROM Tasks AS T 
                        JOIN Requests AS R ON T.RequestId = R.Id 
                        LEFT JOIN RequestPendingOns AS RP ON R.RequestPendingOnId = RP.Id 
                        LEFT JOIN Services AS S ON R.ServiceId = S.Id 
                        LEFT JOIN RequestSubmittedForms AS SF ON R.Id = SF.RequestId 
                        LEFT JOIN RequestStatuses AS ST ON R.StatusId = ST.Id 
                        LEFT JOIN RequestComments AS C ON R.Id = C.RequestId 
                        LEFT JOIN TaskActions AS TA ON T.Id = TA.TaskId 
                        LEFT JOIN Actions AS A ON TA.ActionId = A.Id 
                        WHERE T.BpmTaskId =@bpmTaskId;
                        SET TRANSACTION ISOLATION LEVEL READ COMMITTED;";

            return query;
        }

        //public async Task<ServiceOutput> GetAsync(string bpmTaskId, string userEmail)
        //{
        //    var task = await _taskRepository.FirstOrDefaultAsync(x => x.BpmTaskId == bpmTaskId,
        //        include: a =>
        //            a.Include(a => a.Request).ThenInclude(s => s.RequestPendingOn)
        //                .Include(a => a.Request).ThenInclude(s => s.Service)
        //                .Include(a => a.Request).ThenInclude(st => st.SubmittedForm)
        //                .Include(a => a.Request).ThenInclude(st => st.Status)
        //                .Include(a => a.Request).ThenInclude(at => at.Comments)
        //                .Include(a => a.TaskActions).ThenInclude(a => a.Action));

        //    var request = task.Request;
        //    // make request read true 
        //    task.IsRead = true;
        //    await _taskRepository.UpdateAsync(task);
        //    await _uow.CommitAsync();

        //    if (request == null) throw new BusinessException("ERR_Internal_031");

        //    var requestDto = _mapper.Map<Request, RequestDetailDto>(request);

        //    requestDto.HiddenControlName = task.HiddenControlName;
        //    requestDto.BpmTaskId = task.BpmTaskId;
        //    requestDto.IsReassignRequired = task.IsReassignRequired;
        //    requestDto.AdditionalDataEditableLevel = task.AdditionalDataEditableLevel;
        //    requestDto.CustomAction = task.CustomAction;
        //    requestDto.TaskHint = _language == Language.Ar ? task.HintAr : task.HintEn;
        //    requestDto.IsPrintable = task?.IsPrintable == true ? true : false;

        //    // View Default Form
        //    var viewRequest = new ViewFormRequest
        //    {
        //        FormCode = request.FormCode,
        //        Version = request.FormVersion,
        //        Values = JsonConvert.DeserializeObject<List<ViewValue>>(requestDto.ViewForm.ToString())
        //    };

        //    if (request.SubmittedForm != null)
        //    {
        //        var requestSubmittedForm = new ViewFormRequest
        //        {
        //            FormCode = request.AdditionalFormCode,
        //            Version = request.AdditionalFormVersion,
        //            Values = JsonConvert.DeserializeObject<List<ViewValue>>(requestDto.ViewAdditionalForm.ToString())
        //        };
        //        //requestDto.ViewAdditionalForm = await _formRepository.GetViewForm(requestSubmittedForm);
        //        var addForm = await _uow.GetEntityRepository<RequestSubmittedForms>()
        //            .GetAsync(a => a.RequestId == task.RequestId);
        //        requestDto.ViewAdditionalForm = JsonConvert.DeserializeObject<object>(addForm?.SubmittedRowDataJson);
        //    }

        //    // get view form data from form builder
        //    requestDto.ViewForm = await _formRepository.GetViewForm(viewRequest);
        //    if (!task.IsCompleted)
        //        requestDto.Actions = task.TaskActions.OrderBy(t => t.Action.Name).Select(a => new ActionDto
        //        {
        //            Id = a.ActionId,
        //            ActionCode = a.Action.ActionCode,
        //            Name = a.Action.Name,
        //            Label = _language == Language.Ar ? a.Action.LabelAr : a.Action.LabelEn,
        //            ButtonStyleCode = a.Action.ButtonStyleCode,
        //            StyleCode = a.Action.StyleCode,
        //            IsCommentRequired = a.Action.IsCommentRequired,
        //            IsFormValidateBeforeExecuteActionRequired = a.Action.IsFormValidateBeforeExecuteActionRequired,
        //            IsAttachmentRequired = a.Action.IsAttachmentRequired
        //        }).ToList();
        //    requestDto.Employee.Photo = _microServicesUrls.GetUserImageByMail + "?userMail=" +
        //                                (requestDto.Employee.Email ?? requestDto.Employee.Name) + "&domain=" +
        //                                requestDto.Employee.Domain;
        //    requestDto.ActionsMobileVisibility = task.ActionsMobileVisibility;
        //    //TODo get task form from formBuilder

        //    await GetPreviousActions(requestDto, userEmail);
        //    return GetResponse(requestDto);
        //}


        /// <summary>
        ///     Update Task Actions
        /// </summary>
        /// <param name="dto"></param>
        /// <returns></returns>
        public async Task<ServiceOutput> UpdateTaskActions(TaskActionsUpdate dto)
        {


            var task = await _taskRepository.FirstOrDefaultAsync(x => x.BpmTaskId == dto.BpmTaskId);
            var items = await _taskActionRepository.FindAllAsync(a => a.TaskId == task.Id);

            _taskActionRepository.DeleteRange(items);


            await _uow.CommitAsync();

            var actions = (await _actionRepository.FindAllAsync(action => dto.ActionCodes.Contains(action.ActionCode.Trim()),
                                    orderBy: q => q.OrderBy(t => t.Name)))
                                .ToList();

            var actionIds = actions.Count() != 0 ? actions.Select(x => x.Id).ToList() : null;

            var taskActions = actionIds != null ? actionIds.Select(actionId => new TaskAction
            {
                Id = Guid.NewGuid(),
                TaskId = task.Id,
                ActionId = actionId
            }).ToList() : null;




            await _taskActionRepository.AddRangeAsync(taskActions);

            var affectedRows = await _uow.CommitAsync();
            if (affectedRows > 0)
                return GetResponse(true);
            throw new YouxelException("Error Executing User Task In Database");
        }


        /// <summary>
        ///     Get Employees Assigned On Task
        /// </summary>
        /// <param name="bpmTaskId"></param>
        /// <returns></returns>
        public async Task<ServiceOutput> GetTaskAssignee(string bpmTaskId, string userEmail)
        {
            var employeeEmails = await _bpmRepository.GetTaskAssignee(bpmTaskId, _language, userEmail);
            //var employees = await _userRepository.GetEmployeesByEmails(employeeEmails, _language);
            //var mappedEmployees = GetMappedEmployees(employees);
            return GetResponse(employeeEmails.Emails);
        }

        /// <summary>
        /// Get Employees Assigned On Task In Portal 
        /// </summary>
        /// <param name="bpmTaskId"></param>
        /// <param name="isAssignUser"></param>
        /// <param name="userEmail"></param>
        /// <returns></returns>
        public async Task<ServiceOutput> GetTaskAssigneePortal(string bpmTaskId, bool isAssignUser, string userEmail)
        {
            var task = await _taskRepository.FirstOrDefaultAsync(x => x.BpmTaskId == bpmTaskId);
            if (task == null)
                return GetResponse(new List<Employee>());
            GetTaskAssigneeResponse employees;
            if (task.IsParallel)
            {
                var parallelTasks = (await _taskRepository.FindAllSelectAsync(x => x.BpmTaskId, x => x.RequestId == task.RequestId && x.IsParallel && !x.IsCompleted)).ToList();
                employees = await _bpmRepository.GetTasksListAssignee(parallelTasks, _language, userEmail);

            }
            else
                employees = await _bpmRepository.GetTaskAssignee(bpmTaskId, _language, userEmail);
            List<EmployeeInfoDto> employeesByEmails;
            if (!isAssignUser)
            {
                employeesByEmails = (await _userRepository.GetEmployeesByEmails(employees.Emails, _language)).ToList();
                return GetResponse(GetMappedEmployees(employeesByEmails));
            }
            employeesByEmails = employees.IsSupervisor == "true" ? (await _userRepository.GetEmployeesByEmails(employees.Emails, _language)).ToList() : (await _userRepository.GetEmployeesByEmails(new List<string>() { userEmail }, _language)).ToList();
            return GetResponse(GetMappedEmployees(employeesByEmails));
        }


        /// <summary>
        ///     Execute Action On Tasks
        /// </summary>
        /// <param name="dto"></param>
        /// <param name="userEmail"></param>
        /// <param name="languageCode"></param>
        /// <returns></returns>
        public async Task<ServiceOutput> ExecuteAction(ExecuteActionOnTasksDto dto, string userEmail, Language languageCode)
        {
            var employeeData = await GetEmployeeData(userEmail, languageCode);
            List<string> taskIdsFailed = new List<string>();
            var action = await _actionRepository.FindAsync(dto.ActionId);

            foreach (var bpmTaskDetails in dto.BpmTaskDetails)
            {
                employeeData.IsOwner = bpmTaskDetails.IsOwner;
                var task = await _taskRepository.GetAsync(a => a.BpmTaskId == bpmTaskDetails.Id, a => a.Request);
                var result = await UpdateTask(task, action, dto.Payload, employeeData);
                if (!result)
                    taskIdsFailed.Add(bpmTaskDetails.Id);
                else
                {
                    if (dto.Attachments.Count > 0)
                        await AddTaskAttachment(dto.Attachments, task.Id);
                    var completeTaskBody = new CompleteTaskBody
                    {
                        TaskId = bpmTaskDetails.Id,
                        ProcessId = task.BpmProcessId.ToString(),
                        ActionType = "Complete",
                        UserAction = action.ActionCode,
                        AssignTo = "",
                        CompletedBy = Regex.GetUserId(employeeData.CreatedByEmail),
                        NextApproval = dto.NextApproval,
                        UserComment = dto.UserComment
                    };
                    await _bpmRepository.CompleteTask(completeTaskBody, task.Request.RequestOrder, dto.Payload);
                    task.IsCompleted = true;
                    task.CompletionDate = DateTime.UtcNow;
                    await _taskRepository.UpdateAsync(task);
                    await _uow.CommitAsync();
                    // integration with Report micro service for update StatusCategorize with static values
                    if (action.ActionCode == "INFORMEMPLOYEE" || action.ActionCode == "TRANSFERCUSTOM")
                    {
                        var categorize = action.ActionCode == "INFORMEMPLOYEE" ? "احتساب نقاط" : "تستوجب نقل";
                        var root = new UpdateRequestStatusDto
                        {
                            RequestOrder = task.Request.RequestOrder,
                            StatusCategorize = categorize
                        };
                        var url = _microServicesUrls.UpdateRequest + "?reportType=" + "TransferRequestForSpecialCircumstances";
                        var requestDetails = _restSharpContainer.SendBasicRequest<GenericGlobalResponse<bool>>(url, Method.PUT, root).Result;
                    }
                }

            }
            if (taskIdsFailed.Count > 0)
                return GetResponse(string.Join("/ ", taskIdsFailed), "ERR_Internal_32", false);
            return GetResponse(true);
        }

        /// <summary>
        ///     Mark Task Important Or Not
        /// </summary>
        /// <param name="dto"></param>
        /// <returns></returns>
        public async Task<ServiceOutput> UpdateTaskImportance(UpdateTaskImportanceDto dto)
        {
            var task = await _taskRepository.GetAsync(c => c.BpmTaskId == dto.bpmTaskId);
            if (task == null)
                return GetResponse(null, "ERR_Internal_23", false);

            task.IsImportant = dto.IsImportant;
            await _taskRepository.UpdateAsync(task);
            var affectedRows = await _uow.CommitAsync();
            if (affectedRows == 0)
                return GetResponse(null, "ERR_Internal_23", false);

            return GetResponse(true);
        }




        /// <summary>
        ///    CompleteTaskForSlaValidations
        /// </summary>
        /// <param name="dto"></param>
        /// <returns></returns>
        public async Task<ServiceOutput> CompleteTaskForSlaValidations(ChangeStatusForSlaValidationsDto dto)
        {
            try
            {
                var task = await _taskRepository.FirstOrDefaultAsync(a => a.BpmTaskId == dto.TaskId && a.RequestId == dto.Requestid);
                task.IsCompleted = true;
                await _taskRepository.UpdateAsync(task);

                var affectedRows = await _uow.CommitAsync();
                if (affectedRows == 0)
                    return GetResponse(null, "ERR_Internal_23", false);

                return GetResponse(true);
            }
            catch (Exception e)
            {
                _logger.LogError("Error when update System Task", JsonConvert.SerializeObject(e.Message));
                throw;
            }
        }

        /// <summary>
        ///     Get Tasks Of Employees For EMS Services
        /// </summary>
        /// <param name="filter"></param>
        /// <returns></returns>
        public async Task<ServiceOutput> GetAllEMSTasksAsync(BaseParam<EmployeeEMSTasksFilter> filter, string userEmail)
        {
            var taskList = new List<TaskListRs>();
            int? startIndex = (filter.PageNumber - 1) * filter.PageSize;
            int? endIndex = (filter.PageNumber - 1) * filter.PageSize + filter.PageSize;
            var bpmUserTasksResponse = await _bpmRepository.GetBpmTasks(filter.Filter.UserEmails, Language.En, startIndex, endIndex);
            if (bpmUserTasksResponse.Item1?.Tasks != null)
                taskList.AddRange(bpmUserTasksResponse.Item1.Tasks);

            //delegation
            foreach (var email in filter.Filter.UserEmails)
            {
                var delegationsUsers = await _delegationsService.GetUsersDelegateUSerAsync(email);
                if (delegationsUsers != null && delegationsUsers.Any())
                    foreach (var user in delegationsUsers)
                    {
                        var delegationTasks = await _bpmRepository.GetDelegatedTasks(user);
                        if (delegationTasks != null)
                            taskList.AddRange(delegationTasks.TasksList);
                    }
            }
            var taskListIds = taskList.Select(a => a.TaskId).Distinct();
            var limit = filter.PageSize;
            var offset = --filter.PageNumber * filter.PageSize;
            var predicate = PredicateBuilderFunctionForEMSTasks(filter.Filter, limit, offset, taskListIds);

            var (count, tasks) = await _taskRepository.FindPagedAsync(predicate, offset, limit, filter.OrderByValue,
                include: src =>
                    src.Include(s => s.Request).ThenInclude(r => r.Status)
                       .Include(p => p.Request).ThenInclude(r => r.RequestPendingOn)
                       .Include(sr => sr.Request).ThenInclude(r => r.Service));

            var employeesTasks = _mapper.Map<IEnumerable<Task>, IEnumerable<TaskPagedList>>(tasks);
            foreach (var employeeTask in employeesTasks)
            {
                var taskAssignees = await _bpmRepository.GetTaskAssignee(employeeTask.Id, _language, userEmail);
                if (taskAssignees.Emails.Count > 1)
                    employeeTask.Assignee = employeeTask.RequestPendingOn.Name;
                else
                    employeeTask.Assignee = Regex.GetUserId(taskAssignees.Emails.FirstOrDefault());

                employeeTask.IsOwner = taskList.Where(r => r.TaskId == employeeTask.Id).Select(r => r.IsOwner).FirstOrDefault() == "true";
            }

            return GetPaginatedResponse(employeesTasks, count, count / filter.PageSize);
        }

        /// <summary>
        ///     Execute Action On Rotation
        /// </summary>
        /// <param name="dto"></param>
        /// <param name="userEmail"></param>
        /// <param name="languageCode"></param>
        /// <returns></returns>
        public async Task<ServiceOutput> ExecuteActionOnRotation(ExecuteActionDto dto, string userEmail, Language languageCode)
        {
            try
            {
                //Validation Step (Check if user or delegated from users are assigned to this task)
                var isValid = await ValidateTaskOwner(userEmail, dto.BpmTaskId);
                if (!isValid)
                {
                    throw new Exception(languageCode == Language.En
                               ? "You don't have permission to take action on this task."
                               : "ليس لديك الصلاحيه لتنفيذ هذا الطلب");
                }

                var employeeData = new CacheEmployeeDto();
                if (!String.IsNullOrEmpty(userEmail) && userEmail.ToLower() == "diwan@zatca.gov.sa")
                {
                    //employee static data
                    employeeData = GetDiwanSystemDetails();
                }
                else
                {
                    employeeData = await GetEmployeeData(userEmail, languageCode);
                }
                employeeData.IsOwner = dto.IsOwner;

                var task = await _taskRepository.FirstOrDefaultAsync(a => a.BpmTaskId == dto.BpmTaskId,
                        include: src => src.Include(ta => ta.Request).Include(ta => ta.RequestPendingOn));

                var action = await _actionRepository.GetAsync(x => x.Id == dto.ActionId);

                //validations
                if (task?.RequestPendingOn?.PendingOnCode == PendingOn.EMSCompensationDirector)
                {
                    var hadRotationCandidateSendBack = await _emsRotationCandidateDestinationRepository.Any(c => c.RequestOrder == task.Request.RequestOrder && c.DidCompensationDirectorSendBack == true);
                    if (action.ActionCode == Domain.Enum.Action.Approve && hadRotationCandidateSendBack)
                    {
                        throw new YouxelException(languageCode == Language.En
                               ? "can't execute action because one or more candidates have been selected to send back"
                               : "لا يمكن تنفيذ هذا الاجراء لأنه تم تحديد واحد أو أكثر من المرشحين لإعادته");
                    }
                    else if (action.ActionCode == Domain.Enum.Action.SendBack && !hadRotationCandidateSendBack)
                    {
                        throw new YouxelException(languageCode == Language.En
                               ? "can't execute action because no one or more candidates have been selected to send back"
                               : "لا يمكن تنفيذ هذا الاجراء لأنه لم يتم تحديد واحد أو أكثر من المرشحين لإعادته");
                    }
                }

                // prepare bpm payload
                var bpmPayload = new Dictionary<string, dynamic>();

                bpmPayload.Add("additionalDataEditableLevel", task.AdditionalDataEditableLevel);

                if (task?.RequestPendingOn?.PendingOnCode == PendingOn.EMSCompensationDirector &&
                    action.ActionCode == Domain.Enum.Action.SendBack)
                {
                    var rotationCandidates = await _emsRotationCandidateRepository.FindAllAsync(c => c.RequestOrder == task.Request.RequestOrder &&
                        c.EMSRotationCandidateDestination.DidCompensationDirectorSendBack == true, include: src => src.Include(c => c.EMSRotationCandidateDestination));

                    var compensationFocalPoints = rotationCandidates.DistinctBy(c => c.CompensationFocalPoint).Select(c => c.CompensationFocalPoint).ToList();

                    bpmPayload.Add("compensationTeamList", compensationFocalPoints);
                }

                else if (task?.RequestPendingOn?.PendingOnCode == PendingOn.EMSMobilityTeam && action.ActionCode == Domain.Enum.Action.Approve)
                {
                    var rotationCandidates = await _emsRotationCandidateDestinationRepository.FindAllAsync(c => c.RequestOrder == task.Request.RequestOrder, include: src => src.Include(c => c.EMSRotationCandidate));
                    var employees = new List<BpmHandoverEmployee>();
                    foreach (var employee in rotationCandidates)
                    {
                        employees.Add(new BpmHandoverEmployee
                        {
                            EmployeeId = employee.EmployeeId,
                            EmployeeNameEn = employee.EmployeeNameEn,
                            EmployeeNameAr = employee.EmployeeNameAr,
                            JobId = employee.EMSRotationCandidate.JobCode,
                            CurrentPositionId = employee.EMSRotationCandidate.PositionCode,
                            FuturePositionId = employee.PositionCode,
                            Sector = new InfoDetails(employee.SectorId, employee.SectorEn, employee.SectorAr),
                            CurrentLocation = new InfoDetails(employee.EMSRotationCandidate.LocationId, employee.EMSRotationCandidate.LocationEn, employee.EMSRotationCandidate.LocationAr),
                            FutureLocation = new InfoDetails(employee.LocationId, employee.LocationEn, employee.LocationAr),
                            FutureManagerId = employee.HRBPData.FromJson<HRFutureInfoDto>().FutureManagerId,
                            FutureManager = new BpmHandoverManager
                            {
                                Id = employee.HRBPData.FromJson<HRFutureInfoDto>().FutureManagerId,
                                ManagerName = employee.HRBPData.FromJson<HRFutureInfoDto>().FutureManagerEn
                            },
                        });
                    }

                    bpmPayload.Add("employeesData", employees);
                }


                else if (task?.RequestPendingOn?.PendingOnCode == PendingOn.EMSGoverner && action.ActionCode == Domain.Enum.Action.Approve)
                {
                    var rotationCandidates = await _emsRotationCandidateDestinationRepository.FindAllAsync(c => c.RequestOrder == task.Request.RequestOrder, include: src => src.Include(c => c.EMSRotationCandidate));
                    var employees = new List<BpmHandoverEmployee>();
                    foreach (var employee in rotationCandidates)
                    {
                        employees.Add(new BpmHandoverEmployee
                        {
                            EmployeeId = employee.EmployeeId,
                            EmployeeNameEn = employee.EmployeeNameEn,
                            EmployeeNameAr = employee.EmployeeNameAr,
                            JobId = employee.EMSRotationCandidate.JobCode,
                            CurrentPositionId = employee.EMSRotationCandidate.PositionCode,
                            FuturePositionId = employee.PositionCode,
                            Sector = new InfoDetails(employee.SectorId, employee.SectorEn, employee.SectorAr),
                            CurrentLocation = new InfoDetails(employee.EMSRotationCandidate.LocationId, employee.EMSRotationCandidate.LocationEn, employee.EMSRotationCandidate.LocationAr),
                            FutureLocation = new InfoDetails(employee.LocationId, employee.LocationEn, employee.LocationAr),
                            FutureManagerId = employee.HRBPData.FromJson<HRFutureInfoDto>().FutureManagerId,
                            FutureManager = new BpmHandoverManager
                            {
                                Id = employee.HRBPData.FromJson<HRFutureInfoDto>().FutureManagerId,
                                ManagerName = employee.HRBPData.FromJson<HRFutureInfoDto>().FutureManagerEn
                            },
                            FutureCompensation = employee.LastCompensationData != null ? employee.LastCompensationData.FromJson<AutoFutureEmployeeCompensationDto>() : employee.AutoCompensationData.FromJson<AutoFutureEmployeeCompensationDto>(),
                        });
                    }

                    bpmPayload.Add("employeesData", employees);
                }

                var completeTaskBody = new CompleteTaskBody
                {
                    TaskId = dto.BpmTaskId,
                    ProcessId = task.BpmProcessId.ToString(),
                    ActionType = "Complete",
                    UserAction = action.ActionCode,
                    AssignTo = "",
                    CompletedBy = String.IsNullOrEmpty(employeeData.CreatedByEmail) ? "" : Regex.GetUserId(employeeData.CreatedByEmail),
                    NextApproval = dto.NextApproval,
                    UserComment = dto.Payload?.Comment,
                    payload = JsonConvert.SerializeObject(bpmPayload),
                };

                var bpmResult = await _bpmRepository.CompleteTask(completeTaskBody, task.Request.RequestOrder, dto.Payload);

                if (!bpmResult)
                {
                    throw new Exception(languageCode == Language.En
                            ? "can't execute action from bpm side'"
                            : "لا يمكن تنفيذ هذا الاجراء");
                }
                else
                {

                    dto.Payload.Payload = new InitiateRequestDto[1]; //payload.ToArray();
                    dto.Payload.Payload[0] = new InitiateRequestDto
                    {
                        value = new List<dynamic>()
                    {
                        DictionaryToObject(bpmPayload)
                    }
                    };

                    task.IsCompleted = true;
                    task.CompletionDate = DateTime.UtcNow;
                    var result = await UpdateTask(task, action, dto.Payload, employeeData);
                    if (!result)
                        return GetResponse(false);
                }

                if (dto.Attachments != null && dto.Attachments.Any())
                    await AddTaskAttachment(dto.Attachments, task.Id);

                if (task?.RequestPendingOn?.PendingOnCode == PendingOn.EMSHRBusinessPartner &&
                   action.ActionCode == Domain.Enum.Action.Approve)
                {
                    var rotationCandidates = await _emsRotationCandidateRepository.FindAllAsync(c => c.RequestOrder == task.Request.RequestOrder &&
                        c.HRBPFocalPoint == Regex.GetUserId(userEmail),
                        include: src => src.Include(c => c.EMSRotationCandidateDestination), disableTracking: false);

                    if (rotationCandidates.Any())
                    {
                        _fireForgetRepositoryHandler.ExecuteGettingFutureEmployeeCompensation(async (compensationInternalService, emsRepository, k9ConfigurationsRepository, housingConfigurationsRepository, relocationConfigurationsRepository, transportationConfigurationsRepository,
                            distantLocationConfigurationsRepository, fieldPortAllowanceConfigurationsRepository, emsRotationCandidateRepository, unitOfWork) =>
                        {
                            try
                            {
                                foreach (var rotationCandidate in rotationCandidates)
                                {
                                    var employeeCompensation = await compensationInternalService.GetAutoFutureEmployeeCompensation(rotationCandidate.EmployeeId, rotationCandidate.PositionCode);
                                    rotationCandidate.CurrentTotalSalary = employeeCompensation.CurrentEmployeeCompensation.TotalSalary;
                                    rotationCandidate.CurrentCompensationData = employeeCompensation.CurrentEmployeeCompensation.ToJson();
                                    rotationCandidate.EMSRotationCandidateDestination.FutureTotalSalary = employeeCompensation.AutoFutureEmployeeCompensation.TotalSalary;
                                    rotationCandidate.EMSRotationCandidateDestination.AutoCompensationData = employeeCompensation.AutoFutureEmployeeCompensation.ToJson();
                                    rotationCandidate.EMSRotationCandidateDestination.HasFinancialImpact = employeeCompensation.CurrentEmployeeCompensation.TotalSalary != employeeCompensation.AutoFutureEmployeeCompensation.TotalSalary;
                                }
                                emsRotationCandidateRepository.UpdateRange(rotationCandidates);
                                var affectedRows = await unitOfWork.CommitAsync();
                                if (affectedRows <= 0)
                                    throw new YouxelException("Error Adding Future Employee Compensation!");
                            }
                            catch (Exception ex)
                            {
                                throw new YouxelException(ex.Message);
                            }
                        });
                    }
                }

                else if (task?.RequestPendingOn?.PendingOnCode == PendingOn.EMSCompensation &&
                    action.ActionCode == Domain.Enum.Action.Approve)
                {
                    var rotationCandidates = await _emsRotationCandidateDestinationRepository.FindAllAsync(c => c.RequestOrder == task.Request.RequestOrder &&
                        c.EMSRotationCandidate.CompensationFocalPoint == Regex.GetUserId(userEmail) && c.DidCompensationDirectorSendBack == true, disableTracking: false);

                    if (rotationCandidates.Any())
                    {
                        rotationCandidates.ForEach(c =>
                        {
                            c.DidCompensationDirectorSendBack = false;
                            c.CompensationDirectorSendBackComment = null;
                        });
                        _emsRotationCandidateDestinationRepository.UpdateRange(rotationCandidates);
                        await _uow.CommitAsync();
                    }
                }

                else if (task?.RequestPendingOn?.PendingOnCode == PendingOn.EMSCompensationDirector &&
                    action.ActionCode == Domain.Enum.Action.SendBack)
                {
                    var rotationCandidates = await _emsRotationCandidateDestinationRepository.FindAllAsync(c => c.RequestOrder == task.Request.RequestOrder &&
                        c.DidCompensationDirectorSendBack == null, disableTracking: false);

                    if (rotationCandidates.Any())
                    {
                        rotationCandidates.ForEach(c => c.DidCompensationDirectorSendBack = false);
                        _emsRotationCandidateDestinationRepository.UpdateRange(rotationCandidates);
                        await _uow.CommitAsync();
                    }
                }

                else if (task?.RequestPendingOn?.PendingOnCode == PendingOn.EMSGoverner &&
                   action.ActionCode == Domain.Enum.Action.Approve)
                {
                    var rotationRequest = await _emsRotationRequestRepository.FirstOrDefaultAsync(c => c.RequestId == task.Request.Id,
                            include: src => src.Include(c => c.EMSRotationCandidates).ThenInclude(c => c.EMSRotationCandidateDestination), disableTracking: false);
                    rotationRequest.IsGovernorApprove = true;
                    await _emsRotationRequestRepository.UpdateAsync(rotationRequest);

                    // Add Rotation Extension Candidates
                    DateTime? tenureEndDate = null;
                    DateTime? extensionNotificationDate = null;
                    var isPlanType = Enum.TryParse<PlanType>(rotationRequest.RequestType, true, out PlanType planType);
                    if (isPlanType && planType == PlanType.Rotation)
                    {
                        var isRotationPeriodType = Enum.TryParse<RotationPeriodType>(rotationRequest.RotationPeriodType, true, out RotationPeriodType rotationPeriodType);
                        if (isRotationPeriodType)
                        {
                            var mobilityEngineConfig = await _mobilityEngineConfigurationRepository.FirstOrDefaultAsync(g => g.IsDeleted == false);
                            if (mobilityEngineConfig != null && mobilityEngineConfig.DaysBeforeRotationEnd.HasValue)
                            {
                                double daysBeforeRotationEnd = (double)mobilityEngineConfig.DaysBeforeRotationEnd;
                                switch (rotationPeriodType)
                                {
                                    case RotationPeriodType.Short:
                                        tenureEndDate = DateTime.Now.AddMonths(6);
                                        break;
                                    case RotationPeriodType.Long:
                                        tenureEndDate = DateTime.Now.AddYears(4);
                                        break;
                                }
                                extensionNotificationDate = tenureEndDate.HasValue ? tenureEndDate.Value.AddDays(-daysBeforeRotationEnd) : (DateTime?)null;
                            }
                        }
                    }
                    var rotationExtensionCandidates = rotationRequest.EMSRotationCandidates.Select(c => new EMSCandidateRotationExtension
                    {
                        EmployeeId = c.EmployeeId,
                        EmployeeNameAr = c.EmployeeNameAr,
                        EmployeeNameEn = c.EmployeeNameEn,
                        ManagerId = c.EMSRotationCandidateDestination.ManagerId,
                        ManagerNameAr = c.EMSRotationCandidateDestination.ManagerNameAr,
                        ManagerNameEn = c.EMSRotationCandidateDestination.ManagerNameEn,
                        JobCode = c.EMSRotationCandidateDestination.JobCode,
                        JobTitleAr = c.EMSRotationCandidateDestination.JobTitleAr,
                        JobTitleEn = c.EMSRotationCandidateDestination.JobTitleEn,
                        LocationId = c.EMSRotationCandidateDestination.LocationId,
                        LocationAr = c.EMSRotationCandidateDestination.LocationAr,
                        LocationEn = c.EMSRotationCandidateDestination.LocationEn,
                        GovernorApprovalDate = DateTime.Now,
                        EffectiveDate = rotationRequest.EffectiveDate,
                        ExtensionNotificationDate = extensionNotificationDate,
                        TenureEndDate = tenureEndDate,
                        RotationPeriodType = rotationRequest.RotationPeriodType,
                        EMSRotationRequestId = rotationRequest.Id
                    });

                    _emsRotationProcessGridRepository.AddRange(rotationExtensionCandidates);
                    await _uow.CommitAsync();
                }

                return GetResponse(true);
            }
            catch (Exception ex)
            {
                _logger.LogError("Error At Execute Action On Rotation Task", JsonConvert.SerializeObject(ex.Message));
                return GetResponse(null, "ERR_EMS_51", false);
            }           
        }

        private static dynamic DictionaryToObject(IDictionary<String, dynamic> dictionary)
        {
            var expandoObj = new ExpandoObject();
            var expandoObjCollection = (ICollection<KeyValuePair<String, dynamic>>)expandoObj;

            foreach (var keyValuePair in dictionary)
            {
                expandoObjCollection.Add(keyValuePair);
            }
            dynamic eoDynamic = expandoObj;
            return eoDynamic;
        }

        /// <summary>
        /// Get AdditionalDataEditableLevel For The Last User Compeleted Task
        /// </summary>
        /// <param name="requestId"></param>
        /// <param name="userId"></param>
        /// <returns></returns>
        public async Task<ServiceOutput> GetAdditionalDataEditableLevel(Guid requestId, string userId)
        {
            var userTasks = await _taskRepository.FindAllAsync(t => t.RequestId == requestId && t.IsCompleted && t.TaskOnUserId == userId);
            if (!userTasks.Any())
                return null;
            var userTask = userTasks.OrderByDescending(t => t.CreatedDate).FirstOrDefault();
            return GetResponse(userTask.AdditionalDataEditableLevel);
        }

        /// <summary>
        /// Get EMS Previous Actions
        /// </summary>
        /// <param name="requestId"></param>
        /// <param name="userEmail"></param>
        /// <returns></returns>
        public async Task<ServiceOutput> GetEMSPreviousActions(Guid requestId, string userEmail = null)
        {
            var completedTasks = await _taskRepository.FindAllAsync(x => x.RequestId == requestId && x.IsCompleted && x.TakenAction != null && x.TaskOnUserEmail != null,
                include:
                src => src.Include(ta => ta.Attachments)
                    .Include(ta => ta.TakenAction)
                    .Include(p => p.RequestPendingOn));

            var taskDtos = _mapper.Map<IEnumerable<Task>, IEnumerable<TaskDetailDto>>(completedTasks).ToList();
            foreach (var task in taskDtos)
            {
                task.TaskOnUserPhoto = _microServicesUrls.GetUserImageByMail + "?userMail=" +
                                       (task.TaskOnUserEmail ?? task.TaskOnUserName) + "&domain=" +
                                       task.TaskOnUserDomain;

                if (task?.BpmTaskId == null && string.IsNullOrEmpty(task?.TaskOnUserDepartmentName))
                {
                    var taskEntity = completedTasks.First(x => x.Id == task.Id);
                    task.TaskOnUserDepartmentName = _language == Language.En
                        ? taskEntity?.TaskOnUserDepartmentNameEn
                        : taskEntity?.TaskOnUserDepartmentNameAr;
                }
                else
                {
                    var isValid = Guid.TryParse(task?.BpmTaskId, out var tempGuid);
                    if (isValid) SetTaskOnDepartment(task);
                }

                if (task.TaskSubmittedRowDataJson != null)
                    task.TaskSubmittedRowDataJsonValue = JsonConvert.DeserializeObject<TaskSubmittedRowDataJsonDto>(task.TaskSubmittedRowDataJson);

                if (task.Attachments.Count > 0) await GetAttachmentTokens(task.Attachments);
            }

            taskDtos = taskDtos.OrderBy(x => x.CompletionDate).ToList();

            var currentTask = (await _taskRepository.FindAllAsync(x => x.RequestId == requestId && !x.IsCompleted))?.OrderByDescending(x => x.CreatedDate).FirstOrDefault();

            if (currentTask != null)
            {
                bool isParallel = currentTask.IsParallel;
                RequestPendingOn taskPendingOnName = new RequestPendingOn();
                if (!String.IsNullOrEmpty(currentTask.TaskPendingOnId.ToString()))
                { taskPendingOnName = await _pendingOnRepository.GetAsync(x => x.Id == (Guid)currentTask.TaskPendingOnId); }

                if (currentTask != null)
                {
                    if (currentTask.IsParallel)
                    {
                        var parallelTasks = (await _taskRepository.FindAllAsync(x => x.RequestId == currentTask.RequestId && x.IsParallel && !x.IsCompleted)).ToList();
                        foreach (var item in parallelTasks)
                        {
                            if (!String.IsNullOrEmpty(item.TaskPendingOnId.ToString()))
                            { taskPendingOnName = await _pendingOnRepository.GetAsync(x => x.Id == (Guid)item.TaskPendingOnId); }
                            taskDtos.Add(await GetTaskAction(item));
                        }
                    }
                    else
                    {
                        if (!String.IsNullOrEmpty(currentTask.TaskPendingOnId.ToString()))
                        { taskPendingOnName = await _pendingOnRepository.GetAsync(x => x.Id == (Guid)currentTask.TaskPendingOnId); }
                        taskDtos.Add(await GetTaskAction(currentTask));
                    }

                    async Task<TaskDetailDto> GetTaskAction(Task currentTask)
                    {
                        var usersAssignee = "";
                        var employeeEmails = await _bpmRepository.GetTaskAssignee(currentTask.BpmTaskId, _language, userEmail);
                        var email = "";
                        var job = "";

                        var emailcount = employeeEmails?.Emails?.Count();
                        if (employeeEmails != null && employeeEmails?.Emails != null)
                            foreach (var item in employeeEmails?.Emails)
                            {
                                var createdUserDetails = await _userCacheService.RestoreUserFromCache(item, _language);
                                if (createdUserDetails != null)
                                {
                                    if (string.IsNullOrWhiteSpace(usersAssignee))
                                    {
                                        usersAssignee += createdUserDetails?.Name;
                                        email = item;
                                        //job = (_language == Language.En) ? !string.IsNullOrEmpty(createdUserDetails.UserProfileInfoErp.data.genericProfile.jobInfo.position.name) ?
                                        //        createdUserDetails.UserProfileInfoErp.data.genericProfile.jobInfo.position.name :
                                        //        createdUserDetails.UserProfileInfoErp.data.genericProfile.jobInfo.position.nameArabic
                                        //        : string.IsNullOrEmpty(createdUserDetails.UserProfileInfoErp.data.genericProfile.jobInfo.position.nameArabic) ?
                                        //        createdUserDetails.UserProfileInfoErp.data.genericProfile.jobInfo.position.name :
                                        //        createdUserDetails.UserProfileInfoErp.data.genericProfile.jobInfo.position.nameArabic;

                                        var JobTitleAD_Ar = createdUserDetails.UserProfileInfoAd?.JobTitleAr;
                                        var JobTitleAD_En = createdUserDetails.UserProfileInfoAd?.JobTitle;
                                        var JobTitleERP_Ar = createdUserDetails.UserProfileInfoErp?.data?.genericProfile?.jobInfo?.position?.nameArabic;
                                        var JobTitleERP_En = createdUserDetails.UserProfileInfoErp?.data?.genericProfile?.jobInfo?.position?.name;

                                        job = "";

                                        if (_language == Language.En)
                                        {
                                            job =
                                                !string.IsNullOrEmpty(JobTitleERP_En) ? JobTitleERP_En :
                                                !string.IsNullOrEmpty(JobTitleERP_Ar) ? JobTitleERP_Ar :
                                                !string.IsNullOrEmpty(JobTitleAD_En) ? JobTitleAD_En :
                                                JobTitleAD_Ar;
                                        }
                                        else
                                        {
                                            job =
                                                !string.IsNullOrEmpty(JobTitleERP_Ar) ? JobTitleERP_Ar :
                                                !string.IsNullOrEmpty(JobTitleERP_En) ? JobTitleERP_En :
                                                !string.IsNullOrEmpty(JobTitleAD_Ar) ? JobTitleAD_Ar :
                                                JobTitleAD_En;
                                        }
                                    }
                                    else
                                        usersAssignee += ", " + createdUserDetails?.Name;
                                }
                            }
                        if (employeeEmails != null && employeeEmails?.Emails != null && string.IsNullOrWhiteSpace(usersAssignee))
                            foreach (var item in employeeEmails?.Emails)
                                if (string.IsNullOrWhiteSpace(usersAssignee))
                                {
                                    usersAssignee += item.Split('@')[0]; email = item;
                                }
                                else
                                    usersAssignee += ", " + item.Split('@')[0];

                        if (emailcount == 1)
                        {
                            return new TaskDetailDto()
                            {
                                TaskOnUserEmail = email,
                                TaskOnUserJobTitle = job,
                                BpmTaskId = currentTask?.BpmTaskId,
                                TakenAction = new ActionDto()
                                {
                                    ActionCode = "InProgress",
                                    ActionTakenLabel = (_language == Language.En) ? "In Progress" : "قيد التنفيذ",
                                    ButtonStyleCode = "PRIMARY",
                                    Label = (_language == Language.En) ? "In Progress" : "قيد التنفيذ",
                                    Name = "InProgress",
                                    StyleCode = "ORANGE",
                                },
                                TaskOnUserPhoto = _microServicesUrls.GetUserImageByMail + "?userMail=" + email + "&domain=" + currentTask?.TaskOnUserDomain,
                                CompletionDate = currentTask?.CreatedDate,
                                TaskOnUserDepartmentName = _language == Language.En ? taskPendingOnName?.NameEn : taskPendingOnName?.NameAr,
                                TaskOnUserName = usersAssignee
                            };
                        }
                        else
                        {
                            return new TaskDetailDto()
                            {
                                BpmTaskId = currentTask?.BpmTaskId,
                                TakenAction = new ActionDto()
                                {
                                    ActionCode = "InProgress",
                                    ActionTakenLabel = (_language == Language.En) ? "In Progress" : "قيد التنفيذ",
                                    ButtonStyleCode = "PRIMARY",
                                    Label = (_language == Language.En) ? "In Progress" : "قيد التنفيذ",
                                    Name = "InProgress",
                                    StyleCode = "ORANGE",
                                },
                                TaskOnUserPhoto = _microServicesUrls.GetUserImageByMail + "?userMail=" + "diwandemoa@zatca.gov.sa" + "&domain=" + currentTask?.TaskOnUserDomain,
                                CompletionDate = currentTask?.CreatedDate,
                                TaskOnUserDepartmentName = _language == Language.En ? taskPendingOnName?.NameEn : taskPendingOnName?.NameAr,
                                TaskOnUserName = usersAssignee
                            };
                        }
                    }
                }
            }

            return GetResponse(taskDtos);
        }

        #endregion

        #region Private Methods
        /// <summary>
        /// Prepare Form
        /// </summary>
        /// <param name="payload"></param>
        /// <returns></returns>
        private object PrepareForm(IEnumerable<InitiateRequestDto> payload, string userEmail = null)
        {
            var formDtos = payload.Select(x => new FormDto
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
            if (!string.IsNullOrEmpty(userEmail))
                dictionary.Add("submituser", userEmail);

            dynamic obj = dictionary;
            return obj;
        }


        /// <summary>
        ///     Get Employees For Task Assigned
        /// </summary>
        /// <param name="employees"></param>
        /// <returns></returns>
        private List<Employee> GetMappedEmployees(IEnumerable<EmployeeInfoDto> employees)
        {
            var mappedEmployees = new List<Employee>();
            foreach (var employee in employees)
            {
                var mappedEmployee = new Employee
                {
                    Department = employee?.DepartmentName,
                    Email = employee?.Mail,
                    Name = _language == Language.En ? employee?.NameEn ?? employee?.Name : employee?.GivenName,
                    Position = employee?.JobTitle,
                    PersonId = employee?.EmployeeId,
                    Photo = employee?.Photo,
                    Domain = employee?.Domain
                };
                mappedEmployees.Add(mappedEmployee);
            }

            return mappedEmployees;
        }

        /// <summary>
        ///     Predicate Builder For My Tasks
        /// </summary>
        /// <param name="filter"></param>
        /// <param name="tasksIds"></param>
        /// <returns></returns>
        private Expression<Func<Task, bool>> PredicateBuilderFunction(TaskFilter filter, IEnumerable<string> tasksIds, bool isServiceParent = false)
        {
            var predicate = PredicateBuilder.New<Task>(true);

            predicate = predicate.And(t => tasksIds.Contains(t.BpmTaskId) && !t.IsCompleted && !t.IsHidden);

            if (!string.IsNullOrWhiteSpace(filter?.EmployeeName))
            {
                if (_language == Language.En)
                    predicate = predicate.And(b =>
                        b.Request.CreatedByNameEn.ToLower().Contains(filter.EmployeeName.ToLower()));
                else
                    predicate = predicate.And(b =>
                        b.Request.CreatedByNameAr.ToLower().Contains(filter.EmployeeName.ToLower()));
            }

            if (!string.IsNullOrWhiteSpace(filter?.RequestId))
                predicate = predicate.And(e =>
                    e.Request.RequestOrder.ToLower().Trim().Contains(filter.RequestId.ToLower().Trim()) ||
                    e.Request.ItRequestId.ToLower().Trim().Contains(filter.RequestId.ToLower().Trim()));

            if (isServiceParent == false)
            {
                if (filter?.ServiceId != Guid.Empty && filter?.ServiceId != null)
                    predicate = predicate.And(e => e.Request.ServiceId == filter.ServiceId);
            }
            else
            {
                if (filter?.ServiceId != Guid.Empty && filter?.ServiceId != null)
                    predicate = predicate.And(e => e.Request.Service.ParentId == filter.ServiceId);
            }

            if (filter?.StatusId != 0 && filter?.StatusId != null)
                predicate = predicate.And(b => b.Request.StatusId == filter.StatusId);

            if (filter?.StatusIds?.Any() == true)
                predicate = predicate.And(b => filter.StatusIds.ToList().Contains(b.Request.StatusId.Value));


            if (filter?.From != null)
                predicate = predicate.And(e => e.Request.CreatedDate.Date >= filter.From.Value.Date);

            if (filter?.To != null) predicate = predicate.And(e => e.Request.CreatedDate.Date <= filter.To.Value.Date);

            if (filter != null && filter.ServiceId.HasValue)
            {
                //CR 5007
                var serviceId = Guid.Parse("1a8c63d1-7dcf-4ab1-b08e-2dc1f9778dac");
                if (filter?.ServiceId.Value == serviceId)
                {
                    /*var value= "TaxpayerName"*/
                    if (!String.IsNullOrEmpty(filter?.Taxpayer))
                    {
                        var value = Newtonsoft.Json.JsonConvert.SerializeObject(new { TaxpayerName = filter?.Taxpayer });
                        var finalValue = value.Replace("{", "").Replace("}", "");
                        predicate.And(e => e.Request.SubmittedRowDataJson.Trim().Contains(finalValue));
                    }
                    if (!String.IsNullOrEmpty(filter?.TIN))
                    {
                        var value = Newtonsoft.Json.JsonConvert.SerializeObject(new { TIN = filter?.TIN });
                        var finalValue = value.Replace("{", "").Replace("}", "");
                        predicate.And(e => e.Request.SubmittedRowDataJson.Trim().Contains(finalValue));
                    }
                    if (!String.IsNullOrEmpty(filter?.TaxRegNumber))
                    {
                        var value = Newtonsoft.Json.JsonConvert.SerializeObject(new { CRNumber = filter?.TaxRegNumber });
                        var finalValue = value.Replace("{", "").Replace("}", "");
                        predicate.And(e => e.Request.SubmittedRowDataJson.Trim().Contains(finalValue));
                    }
                }
            }
            return predicate;
        }

        /// <summary>
        ///     Predicate Builder For Employee Tasks
        /// </summary>
        /// <param name="filter"></param>
        /// <param name="tasksIds"></param>
        /// <returns></returns>
        private Expression<Func<Task, bool>> PredicateBuilderFunction(EmployeeTasksFilter filter, IEnumerable<string> tasksIds)
        {
            var predicate = PredicateBuilder.New<Task>(true);

            predicate = predicate.And(t => tasksIds.Contains(t.BpmTaskId));
            predicate = predicate.And(e => e.Request.ServiceId == filter.ServiceId);
            predicate = predicate.And(e => e.Request.RequestPendingOn.PendingOnCode == filter.GroupCode);

            if (!string.IsNullOrWhiteSpace(filter?.RequestId))
                predicate = predicate.And(e =>
                    e.Request.RequestOrder.ToLower().Trim().Contains(filter.RequestId.ToLower().Trim()) ||
                    e.Request.ItRequestId.ToLower().Trim().Contains(filter.RequestId.ToLower().Trim()));

            if (!string.IsNullOrWhiteSpace(filter?.RequestTypeCode))
                predicate = predicate.And(c => c.Request.SubmittedRowDataJson.Contains("\"key\":\"" + filter.RequestTypeCode + "\""));
            // predicate = predicate.And(c => c.Request.SubmittedRowDataJson.Contains(filter.RequestTypeCode));

            if (!string.IsNullOrWhiteSpace(filter?.EmployeeName))
            {
                if (_language == Language.En)
                    predicate = predicate.And(b =>
                        b.Request.CreatedByNameEn.ToLower().Contains(filter.EmployeeName.ToLower()));
                else
                    predicate = predicate.And(b =>
                        b.Request.CreatedByNameAr.ToLower().Contains(filter.EmployeeName.ToLower()));
            }

            if (filter?.StatusId != 0 && filter?.StatusId != null)
                predicate = predicate.And(b => b.Request.StatusId == filter.StatusId);

            if (filter?.From != null)
                predicate = predicate.And(e => e.Request.CreatedDate.Date >= filter.From.Value.Date);

            if (filter?.To != null) predicate = predicate.And(e => e.Request.CreatedDate.Date <= filter.To.Value.Date);

            return predicate;
        }

        /// <summary>
        ///     Predicate Builder For Employee Tasks For EMS Services
        /// </summary>
        /// <param name="filter"></param>
        /// <param name="tasksIds"></param>
        /// <returns></returns>
        private Expression<Func<Task, bool>> PredicateBuilderFunctionForEMSTasks(EmployeeEMSTasksFilter filter, int limit, int offset, IEnumerable<string> tasksIds)
        {
            var predicate = PredicateBuilder.New<Task>(true);

            predicate = predicate.And(t => tasksIds.Contains(t.BpmTaskId) && !t.IsCompleted && !t.IsHidden);
            predicate = predicate.And(e => e.Request.ServiceId == filter.ServiceId);
            predicate = predicate.And(e => e.Request.RequestPendingOn.PendingOnCode == filter.GroupCode);

            if (!string.IsNullOrWhiteSpace(filter?.RequestId))
                predicate = predicate.And(e =>
                    e.Request.RequestOrder.ToLower().Trim().Contains(filter.RequestId.ToLower().Trim()));

            if (filter.FromDate.HasValue)
                predicate = predicate.And(e => e.Request.CreatedDate.Date >= filter.FromDate.Value.Date);

            if (filter.ToDate.HasValue)
                predicate = predicate.And(e => e.Request.CreatedDate.Date <= filter.ToDate.Value.Date);

            return predicate;
        }

        /// <summary>
        ///     Update Task
        /// </summary>
        /// <param name="task"></param>
        /// <param name="action"></param>
        /// <param name="payload"></param>
        /// <param name="dto"></param>
        /// <returns></returns>
        private async Task<bool> UpdateTask(Task task, Action action, InitiateRequestPayload payload,
            CacheEmployeeDto dto)
        {
            dynamic payloadData = JsonConvert.DeserializeObject(JsonConvert.SerializeObject(payload?.Payload));

            if (payloadData != null)
                foreach (var item in payloadData)
                {
                    if (item.name == null) continue;
                    if (item.name != "uploadedFiles") continue;
                    task.HasAttachment = true;
                    break;
                }

            task.TaskOnUserDepartmentNameAr = dto.CreatedByDepartmentNameAr;
            task.TaskOnUserDepartmentNameEn = dto.CreatedByDepartmentNameEn;
            task.TaskOnUserEmail = dto.CreatedByEmail;
            task.TaskOnUserJobTitleAr = dto.CreatedByJobTitleAr;
            task.TaskOnUserJobTitleEn = dto.CreatedByJobTitleEn;
            task.TaskOnUserNameAr = dto.CreatedByNameAr;
            task.TaskOnUserNameEn = dto.CreatedByNameEn;
            task.TaskOnUserPersonId = dto.CreatedByPersonId;
            task.TaskOnUserEmployeeNumber = dto.CreatedByEmployeeNumber;
            task.IsOwner = dto.IsOwner;
            task.TakenActionId = action.Id;
            task.TaskOnUserId = Regex.GetUserId(dto.CreatedByEmail);
            task.TaskSubmittedRowDataJson = JsonConvert.SerializeObject(payload);
            task.Comment = payload?.Comment;
            task.IsCommentPrivate = payload == null ? false : payload.IsPrivate;
            //task.TaskPendingOnId = task.Request.RequestPendingOnId;
            task.TaskOnUserDomain = dto.CreatedByEmpDomain;

            var isTaskUpdatedFromBpm = CheckTaskUpdatedFromBpm(task?.TaskOnUserPersonId, task?.TaskOnUserEmployeeNumber);

            if (isTaskUpdatedFromBpm)
            {
                task.System = Entities.Enum.System.Bpm;
                task.TaskOnUserPersonId = "0";
                task.TaskOnUserEmployeeNumber = "0";
            }
            await _taskRepository.UpdateAsync(task);
            var affectedRows = await _uow.CommitAsync();
            if (affectedRows > 0)
                return true;
            throw new YouxelException("Error Executing User Task In Database");
        }

        //Update Task From Bpm
        private async Task<bool> UpdateTask(Task task, Action action, InitiateRequestPayload payload,
           CacheEmployeeDto dto, Guid? PendingOnId)
        {
            dynamic payloadData = JsonConvert.DeserializeObject(JsonConvert.SerializeObject(payload?.Payload));

            if (payloadData != null)
                foreach (var item in payloadData)
                {
                    if (item.name == null) continue;
                    if (item.name != "uploadedFiles") continue;
                    task.HasAttachment = true;
                    break;
                }

            task.TaskOnUserDepartmentNameAr = dto.CreatedByDepartmentNameAr;
            task.TaskOnUserDepartmentNameEn = dto.CreatedByDepartmentNameEn;
            task.TaskOnUserEmail = dto.CreatedByEmail;
            task.TaskOnUserJobTitleAr = dto.CreatedByJobTitleAr;
            task.TaskOnUserJobTitleEn = dto.CreatedByJobTitleEn;
            task.TaskOnUserNameAr = dto.CreatedByNameAr;
            task.TaskOnUserNameEn = dto.CreatedByNameEn;
            task.TaskOnUserPersonId = dto.CreatedByPersonId;
            task.TaskOnUserEmployeeNumber = dto.CreatedByEmployeeNumber;
            task.IsOwner = dto.IsOwner;
            task.TakenActionId = action.Id;
            task.TaskOnUserId = Regex.GetUserId(dto.CreatedByEmail);
            task.TaskSubmittedRowDataJson = JsonConvert.SerializeObject(payload);
            task.Comment = payload?.Comment;
            task.IsCommentPrivate = payload == null ? false : payload.IsPrivate;
            task.TaskPendingOnId = PendingOnId;
            task.TaskOnUserDomain = dto.CreatedByEmpDomain;

            //if (action.IsLocalAction)
            //{
            //    var pendingOn =
            //        await _pendingOnRepository.FirstOrDefaultAsync(x => x.PendingOnCode == PendingOn.Requester);
            //    task.Request.RequestPendingOnId = pendingOn.Id;
            //    task.Request.StatusId = (int) Status.SentBack;
            //    task.Request.IsEditable = true;
            //}

            await _taskRepository.UpdateAsync(task);

            var affectedRows = await _uow.CommitAsync();
            if (affectedRows > 0)
                return true;
            throw new YouxelException("Error Executing User Task In Database");
        }

        /// <summary>
        ///     Add Bpm Task Attachments
        /// </summary>
        /// <param name="dtos"></param>
        /// <returns></returns>
        private async System.Threading.Tasks.Task AddBpmTaskAttachment(List<AddBpmTaskAttachmentDto> dtos)
        {
            foreach (var dto in dtos)
            {
                var file = await _fileRepository.UploadFile(dto.AttachmentName, dto.AttachmentContent,
                    dto.AttachmentExtension, Language.En);
                var entity = _mapper.Map<AddBpmTaskAttachmentDto, TaskAttachment>(dto);
                entity.Url = file.Url;
                entity.Size = file.FileSize;
                entity.FileName = file.Name;
                entity.Extension = dto.AttachmentExtension;
                entity.FileId = file.Id;
                await _taskAttachmentRepository.AddAsync(entity);
                await _uow.CommitAsync();
            }
        }

        /// <summary>
        ///     Add Task Attachments
        /// </summary>
        /// <param name="attachments"></param>
        /// <param name="taskId"></param>
        /// <returns></returns>
        private async System.Threading.Tasks.Task AddTaskAttachment(ICollection<AddTaskAttachmentDto> attachments,
            Guid taskId)
        {
            var entities =
                _mapper.Map<IEnumerable<AddTaskAttachmentDto>, List<TaskAttachment>>(attachments);
            entities.ForEach(e => e.TaskId = taskId);
            await _uow.GetEntityRepository<TaskAttachment>().AddRangeAsync(entities);
            await _uow.CommitAsync();
        }

        /// <summary>
        ///     Get Employee Data
        /// </summary>
        /// <param name="userEmail"></param>
        /// <param name="languageCode"></param>
        /// <returns></returns>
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
                CreatedByEmail = String.IsNullOrEmpty(fullProfile?.Mail) ? userEmail : fullProfile.Mail,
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

        /// <summary>
        ///     Get Previous Action
        /// </summary>
        /// <param name="dto"></param>
        /// <returns></returns>
        private async System.Threading.Tasks.Task GetPreviousActions(RequestDetailDto dto, string userEmail = null)
        {
            var completedTasks = await _taskRepository.FindAllAsync(x => x.RequestId == dto.RequestId && x.IsCompleted && x.TakenAction != null && x.TaskOnUserEmail != null,
                include:
                src => src.Include(ta => ta.Attachments)
                    .Include(ta => ta.TakenAction)
                    .Include(p => p.RequestPendingOn));
            var taskDtos = _mapper.Map<IEnumerable<Task>, IEnumerable<TaskDetailDto>>(completedTasks).ToList();
            foreach (var task in taskDtos)
            {
                task.TaskOnUserPhoto = _microServicesUrls.GetUserImageByMail + "?userMail=" +
                                       (task.TaskOnUserEmail ?? task.TaskOnUserName) + "&domain=" +
                                       task.TaskOnUserDomain;

                if (dto?.CreatedByEmail == userEmail && task.IsCommentPrivate)
                    task.Comment = "";
                if (task?.BpmTaskId == null && string.IsNullOrEmpty(task?.TaskOnUserDepartmentName))
                {
                    var taskEntity = completedTasks.First(x => x.Id == task.Id);
                    task.TaskOnUserDepartmentName = _language == Language.En
                        ? taskEntity?.TaskOnUserDepartmentNameEn
                        : taskEntity?.TaskOnUserDepartmentNameAr;
                }
                else
                {
                    var isValid = Guid.TryParse(task?.BpmTaskId, out var tempGuid);
                    if (isValid) SetTaskOnDepartment(task);
                }

                if (task.TaskSubmittedRowDataJson != null)
                    task.TaskSubmittedRowDataJsonValue = JsonConvert.DeserializeObject<TaskSubmittedRowDataJsonDto>(task.TaskSubmittedRowDataJson);

                if (task.Attachments.Count > 0) await GetAttachmentTokens(task.Attachments);
            }

            dto.PreviousActions = taskDtos.OrderBy(x => x.CompletionDate).ToList();

            if (dto?.Status?.Id == 2)
            {
                var currentTask = (await _taskRepository.FindAllAsync(x => x.RequestId == dto.RequestId && !x.IsCompleted))?.OrderByDescending(x => x.CreatedDate).FirstOrDefault();
                bool isParallel = currentTask.IsParallel;
                RequestPendingOn taskPendingOnName = new RequestPendingOn();
                if (!String.IsNullOrEmpty(currentTask.TaskPendingOnId.ToString()))
                { taskPendingOnName = await _pendingOnRepository.GetAsync(x => x.Id == (Guid)currentTask.TaskPendingOnId); }

                if (currentTask != null)
                {
                    if (currentTask.IsParallel)
                    {
                        var parallelTasks = (await _taskRepository.FindAllAsync(x => x.RequestId == currentTask.RequestId && x.IsParallel && !x.IsCompleted)).ToList();
                        foreach (var item in parallelTasks)
                        {
                            if (!String.IsNullOrEmpty(item.TaskPendingOnId.ToString()))
                            { taskPendingOnName = await _pendingOnRepository.GetAsync(x => x.Id == (Guid)item.TaskPendingOnId); }
                            dto.PreviousActions.Add(await GetTaskAction(item));
                        }
                    }
                    else
                    {
                        if (!String.IsNullOrEmpty(currentTask.TaskPendingOnId.ToString()))
                        { taskPendingOnName = await _pendingOnRepository.GetAsync(x => x.Id == (Guid)currentTask.TaskPendingOnId); }
                        dto.PreviousActions.Add(await GetTaskAction(currentTask));
                    }

                    async Task<TaskDetailDto> GetTaskAction(Task currentTask)
                    {
                        var usersAssignee = "";
                        var employeeEmails = await _bpmRepository.GetTaskAssignee(currentTask.BpmTaskId, _language, userEmail);
                        var email = "";
                        var job = "";

                        var emailcount = employeeEmails?.Emails?.Count();
                        if (employeeEmails != null && employeeEmails?.Emails != null)
                            foreach (var item in employeeEmails?.Emails)
                            {
                                var createdUserDetails = await _userCacheService.RestoreUserFromCache(item, _language);
                                if (createdUserDetails != null)
                                {
                                    if (string.IsNullOrWhiteSpace(usersAssignee))
                                    {
                                        usersAssignee += createdUserDetails?.Name;
                                        email = item;
                                        //job = (_language == Language.En) ? !string.IsNullOrEmpty(createdUserDetails.UserProfileInfoErp.data.genericProfile.jobInfo.position.name) ?
                                        //        createdUserDetails.UserProfileInfoErp.data.genericProfile.jobInfo.position.name :
                                        //        createdUserDetails.UserProfileInfoErp.data.genericProfile.jobInfo.position.nameArabic
                                        //        : string.IsNullOrEmpty(createdUserDetails.UserProfileInfoErp.data.genericProfile.jobInfo.position.nameArabic) ?
                                        //        createdUserDetails.UserProfileInfoErp.data.genericProfile.jobInfo.position.name :
                                        //        createdUserDetails.UserProfileInfoErp.data.genericProfile.jobInfo.position.nameArabic;

                                        var JobTitleAD_Ar = createdUserDetails.UserProfileInfoAd?.JobTitleAr;
                                        var JobTitleAD_En = createdUserDetails.UserProfileInfoAd?.JobTitle;
                                        var JobTitleERP_Ar = createdUserDetails.UserProfileInfoErp?.data?.genericProfile?.jobInfo?.position?.nameArabic;
                                        var JobTitleERP_En = createdUserDetails.UserProfileInfoErp?.data?.genericProfile?.jobInfo?.position?.name;


                                        job = "";

                                        if (_language == Language.En)
                                        {
                                            job =
                                                !string.IsNullOrEmpty(JobTitleERP_En) ? JobTitleERP_En :
                                                !string.IsNullOrEmpty(JobTitleERP_Ar) ? JobTitleERP_Ar :
                                                !string.IsNullOrEmpty(JobTitleAD_En) ? JobTitleAD_En :
                                                JobTitleAD_Ar;
                                        }
                                        else
                                        {
                                            job =
                                                !string.IsNullOrEmpty(JobTitleERP_Ar) ? JobTitleERP_Ar :
                                                !string.IsNullOrEmpty(JobTitleERP_En) ? JobTitleERP_En :
                                                !string.IsNullOrEmpty(JobTitleAD_Ar) ? JobTitleAD_Ar :
                                                JobTitleAD_En;
                                        }
                                    }
                                    else
                                        usersAssignee += ", " + createdUserDetails?.Name;

                                }
                            }
                        if (employeeEmails != null && employeeEmails?.Emails != null && string.IsNullOrWhiteSpace(usersAssignee))
                            foreach (var item in employeeEmails?.Emails)
                                if (string.IsNullOrWhiteSpace(usersAssignee))
                                {
                                    usersAssignee += item.Split('@')[0]; email = item;
                                }
                                else
                                    usersAssignee += ", " + item.Split('@')[0];




                        if (emailcount == 1)
                        {
                            return new TaskDetailDto()
                            {

                                TaskOnUserEmail = email,
                                TaskOnUserJobTitle = job,
                                BpmTaskId = currentTask?.BpmTaskId,
                                TakenAction = new ActionDto()
                                {
                                    ActionCode = "InProgress",
                                    ActionTakenLabel = (_language == Language.En) ? "In Progress" : "قيد التنفيذ",
                                    ButtonStyleCode = "PRIMARY",
                                    Label = (_language == Language.En) ? "In Progress" : "قيد التنفيذ",
                                    Name = "InProgress",
                                    StyleCode = "ORANGE",


                                },

                                TaskOnUserPhoto = _microServicesUrls.GetUserImageByMail + "?userMail=" + email + "&domain=" + currentTask?.TaskOnUserDomain,

                                CompletionDate = currentTask?.CreatedDate,
                                TaskOnUserDepartmentName = isParallel ?
                                ((_language == Language.En) ? taskPendingOnName?.NameEn : taskPendingOnName?.NameAr) :
                                ((_language == Language.En) ? dto?.RequestPendingOnNameEn : dto?.RequestPendingOnNameAr),

                                TaskOnUserName = usersAssignee
                            };
                        }
                        else
                        {
                            return new TaskDetailDto()
                            {

                                BpmTaskId = currentTask?.BpmTaskId,
                                TakenAction = new ActionDto()
                                {
                                    ActionCode = "InProgress",
                                    ActionTakenLabel = (_language == Language.En) ? "In Progress" : "قيد التنفيذ",
                                    ButtonStyleCode = "PRIMARY",
                                    Label = (_language == Language.En) ? "In Progress" : "قيد التنفيذ",
                                    Name = "InProgress",
                                    StyleCode = "ORANGE",
                                },

                                TaskOnUserPhoto = _microServicesUrls.GetUserImageByMail + "?userMail=" + "diwandemoa@zatca.gov.sa" + "&domain=" + currentTask?.TaskOnUserDomain,

                                CompletionDate = currentTask?.CreatedDate,
                                TaskOnUserDepartmentName = isParallel ?
                                ((_language == Language.En) ? taskPendingOnName?.NameEn : taskPendingOnName?.NameAr) :
                                ((_language == Language.En) ? dto?.RequestPendingOnNameEn : dto?.RequestPendingOnNameAr),
                                TaskOnUserName = usersAssignee
                            };

                        }
                    }
                }
            }

        }

        public async System.Threading.Tasks.Task<ServiceOutput> GetPreviousActions(String RequestId)
        {
            var completedTasks = await _taskRepository.FindAllAsync(x => x.Request.RequestOrder == RequestId && x.IsCompleted && x.TakenAction != null && x.TaskOnUserEmail != null,
                include:
                src => src.Include(ta => ta.Attachments)
                    .Include(ta => ta.TakenAction)
                    .Include(p => p.RequestPendingOn)
                    .Include(P => P.Request));
            var taskDtos = _mapper.Map<IEnumerable<Task>, IEnumerable<TaskDetailDto>>(completedTasks).ToList();
            foreach (var task in taskDtos)
            {
                var isValid = Guid.TryParse(task.BpmTaskId, out var tempGuid);
                if (isValid) SetTaskOnDepartment(task);
                task.TaskOnUserPhoto = _microServicesUrls.GetUserImageByMail + "?userMail=" +
                                       (task.TaskOnUserEmail ?? task.TaskOnUserName) + "&domain=" +
                                       task.TaskOnUserDomain;
                if (task.Attachments.Count > 0) await GetAttachmentTokens(task.Attachments);
            }

            return GetResponse(taskDtos.OrderBy(x => x.CompletionDate).ToList());
        }
        //get log actions for device report
        public async System.Threading.Tasks.Task<ServiceOutput> GetPreviousActionsForDeviceRequest(string From, string To, string Language)
        {
            var completedTasks = await _taskRepository.FindAllAsync(x => (x.Request.ServiceId == new Guid("1a0914ac-079a-43dc-9dc2-ffcf6b60022b")
          || x.Request.ServiceId == new Guid("3dd921b5-ad72-4f9d-9075-72aca8f3f2d9"))
          && (!string.IsNullOrWhiteSpace(From) ? x.Request.CreatedDate.Date >= Convert.ToDateTime(From).Date : true)
          && (!string.IsNullOrWhiteSpace(To) ? x.Request.CreatedDate.Date <= Convert.ToDateTime(To).Date : true)
          ,
               include:
               src => src.Include(ta => ta.Attachments)
                   .Include(ta => ta.TakenAction)
                   .Include(p => p.RequestPendingOn)
                   .Include(P => P.Request));
            if (Language.ToLower() == "en")
            {
                var taskDtos = _mapper.Map<IEnumerable<Task>, IEnumerable<LogReportDto>>(completedTasks).ToList();
                foreach (var item in taskDtos)
                {
                    if (item.TakenAction != null && item.TakenAction.ActionTakenLabel == "Suspend")
                        item.TakenAction.ActionTakenLabel = "Hold";

                    if (item.CreatedDate != null)
                        item.CreatedDate = item.CreatedDate.ToLocalTime();

                    if (item.CompletionDate != null)
                    {
                        if (item.CompletionDate.ToString().Contains("1/1/0001"))
                        {
                            item.CompletionDate = null;
                        }
                        else
                        {
                            item.CompletionDate = item.CompletionDate.Value.ToLocalTime();

                        }
                    }

                    if (item.TakenAction == null)
                    {
                        item.TakenAction = new ActionDto() { ActionTakenLabel = "InProgress" };
                    }
                }
                return GetResponse(taskDtos.OrderBy(x => x.CompletionDate).ToList());

            }
            else
            {
                var taskDtos = _mapper.Map<IEnumerable<Task>, IEnumerable<LogReportArDto>>(completedTasks).ToList();
                foreach (var item in taskDtos)
                {
                    if (item.TakenAction != null && item.TakenAction.ActionTakenLabel == "Suspend")
                        item.TakenAction.ActionTakenLabel = "تعليق";
                    else if (item.TakenAction != null && item.TakenAction.ActionTakenLabel?.ToLower() == "resume")
                        item.TakenAction.ActionTakenLabel = "استكمال";


                    if (item.CreatedDate != null)
                        item.CreatedDate = item.CreatedDate.ToLocalTime();

                    if (item.CompletionDate != null)
                    {
                        if (item.CompletionDate.ToString().Contains("1/1/0001"))
                        {
                            item.CompletionDate = null;
                        }
                        else
                        {
                            item.CompletionDate = item.CompletionDate.Value.ToLocalTime();

                        }
                    }
                    if (item.TakenAction == null)
                    {
                        item.TakenAction = new ActionDto() { ActionTakenLabel = "قيد التنفيذ" };
                    }
                }
                return GetResponse(taskDtos.OrderBy(x => x.CompletionDate).ToList());

            }


        }

        //get log actions for End Service Report
        public async System.Threading.Tasks.Task<ServiceOutput> GetPreviousActionsForEndServiceRequest(string FormCode, string From, string To, string Language)
        {
            var completedTasks = await _taskRepository.FindAllAsync(x => (x.Request.FormCode == "ResignationForm"
            || x.Request.FormCode == "WithdrawalFromCompetencyProgramForm" || x.Request.FormCode == "NonRenewalOfAContractForm")
          && (!string.IsNullOrWhiteSpace(From) ? x.Request.CreatedDate.Date >= Convert.ToDateTime(From).Date : true)
          && (!string.IsNullOrWhiteSpace(To) ? x.Request.CreatedDate.Date <= Convert.ToDateTime(To).Date : true)
          ,
               include:
               src => src.Include(ta => ta.Attachments)
                   .Include(ta => ta.TakenAction)
                   .Include(p => p.RequestPendingOn)
                   .Include(P => P.Request));
            if (Language.ToLower() == "en")
            {
                var taskDtos = _mapper.Map<IEnumerable<Task>, IEnumerable<LogReportDto>>(completedTasks).ToList();
                foreach (var item in taskDtos)
                {
                    if (item.CreatedDate != null)
                        item.CreatedDate = item.CreatedDate.ToLocalTime();

                    if (item.CompletionDate != null)
                    {
                        if (item.CompletionDate.ToString().Contains("1/1/0001"))
                        {
                            item.CompletionDate = null;
                        }
                        else
                        {
                            item.CompletionDate = item.CompletionDate.Value.ToLocalTime();

                        }
                    }

                    if (item.TakenAction == null)
                    {
                        item.TakenAction = new ActionDto() { ActionTakenLabel = "InProgress" };
                    }
                }
                return GetResponse(taskDtos.OrderBy(x => x.CompletionDate).ToList());

            }
            else
            {
                var taskDtos = _mapper.Map<IEnumerable<Task>, IEnumerable<LogReportArDto>>(completedTasks).ToList();
                foreach (var item in taskDtos)
                {


                    if (item.CreatedDate != null)
                        item.CreatedDate = item.CreatedDate.ToLocalTime();

                    if (item.CompletionDate != null)
                    {
                        if (item.CompletionDate.ToString().Contains("1/1/0001"))
                        {
                            item.CompletionDate = null;
                        }
                        else
                        {
                            item.CompletionDate = item.CompletionDate.Value.ToLocalTime();

                        }
                    }
                    if (item.TakenAction == null)
                    {
                        item.TakenAction = new ActionDto() { ActionTakenLabel = "قيد التنفيذ" };
                    }
                }
                return GetResponse(taskDtos.OrderBy(x => x.CompletionDate).ToList());

            }


        }

        public async System.Threading.Tasks.Task<ServiceOutput> GetLastTask(String RequestId)
        {
            var pendingTasks = await _taskRepository.FindAllAsync(x => x.Request.RequestOrder == RequestId && x.IsCompleted == false,
                include:
                src => src.Include(ta => ta.Attachments)
                    .Include(ta => ta.TakenAction)
                    .Include(p => p.RequestPendingOn)
                    .Include(P => P.Request));
            var taskDtos = _mapper.Map<IEnumerable<Task>, IEnumerable<TaskDetailDto>>(pendingTasks).ToList();
            return GetResponse(taskDtos.OrderBy(x => x.CompletionDate).ToList());
        }

        /// <summary>
        ///         Get Addtional Form Data From Task
        /// </summary>
        /// <param name="dto"></param>
        /// <returns></returns>
        public async Task<object> GetAddtionalFormDataFromTask(GetAddtionalFormDataFromTaskDto Dto)
        {
            string level = string.IsNullOrEmpty(Dto.AdditionalDataEditableLevel) ? "" : '"' + "AdditionalDataEditableLevel" + '"' + ":" + '"' + Dto.AdditionalDataEditableLevel + '"';
            var tasks = await _taskRepository.GetAllAsync(a => a.RequestId == Dto.RequestId
            && a.TaskSubmittedRowDataJson.Contains(Dto.AddtionalFormCode)
            && (string.IsNullOrEmpty(Dto.AdditionalDataEditableLevel) ? true : a.TaskSubmittedRowDataJson.Contains(level)));
            if (!tasks.Any())
                return null;
            var task = tasks.OrderBy(c => c.CompletionDate).LastOrDefault();
            var viewAdditionalForm = JsonConvert.DeserializeObject<object>(task?.TaskSubmittedRowDataJson);
            return viewAdditionalForm;
        }



        /// <summary>
        ///         Get Addtional Form Data From Task
        /// </summary>
        /// <param name="dto"></param>
        /// <returns></returns>
        public async Task<List<object>> GetPayrollAddtionalFormDataFromTask(GetAddtionalFormDataFromTaskDto Dto)
        {

            string level = string.IsNullOrEmpty(Dto.AdditionalDataEditableLevel) ? "" : '"' + "AdditionalDataEditableLevel" + '"' + ":" + '"' + Dto.AdditionalDataEditableLevel + '"';
            var tasks = await _taskRepository.GetAllAsync(a => a.RequestId == Dto.RequestId
            && a.TaskSubmittedRowDataJson.Contains(Dto.AddtionalFormCode)
            && (string.IsNullOrEmpty(Dto.AdditionalDataEditableLevel) ? true : a.TaskSubmittedRowDataJson.Contains(level)));
            if (!tasks.Any())
                return null;
            var task = tasks.OrderByDescending(c => c.CompletionDate).Take(2);
            var viewAdditionalForm = new List<object>();
            foreach (var item in task)
            {
                var ObjectForm = JsonConvert.DeserializeObject<object>(item?.TaskSubmittedRowDataJson);
                viewAdditionalForm.Add(ObjectForm);

            }
            return viewAdditionalForm;
        }

        public async Task<ServiceOutput> ExecuteActionForRequests(ExecuteActionForRequestsDto dto, string userEmail, Language languageCode)
        {
            try
            {
                var employeeData = await GetEmployeeData(userEmail, languageCode);
                var action = await _actionRepository.FindAsync(dto.ActionId);
                var tasks = await _taskRepository.FindAllAsync(t => dto.RequestIds.Contains(t.RequestId) && !t.IsCompleted, null,
                    src => src.Include(r => r.Request));
                List<string> taskIdsFailed = new List<string>();
                foreach (var task in tasks)
                {
                    employeeData.IsOwner = task.IsOwner;
                    var result = await UpdateTask(task, action, dto.Payload, employeeData);
                    if (!result)
                        taskIdsFailed.Add(task.BpmTaskId);
                    else
                    {
                        //Fire Events when ExecuteAction
                        var (result2, messageCode) = await FireDomainEventsForExecuteAction(action, task);
                        if (!result2)
                        {
                            taskIdsFailed.Add(task.BpmTaskId);
                            return GetResponse(null, messageCode, false);
                        }
                        _domainEventManager.ClearDomainEvents();
                        if (dto.Attachments.Count > 0)
                            await AddTaskAttachment(dto.Attachments, task.Id);
                        var completeTaskBody = new CompleteTaskBody
                        {
                            TaskId = task.BpmTaskId,
                            ProcessId = task.BpmProcessId.ToString(),
                            ActionType = "Complete",
                            UserAction = action.ActionCode,
                            AssignTo = "",
                            CompletedBy = Regex.GetUserId(employeeData.CreatedByEmail),
                            UserComment = dto.UserComment
                        };
                        var bpmResult = await _bpmRepository.CompleteTask(completeTaskBody, task.Request.RequestOrder, dto.Payload);
                        if (!bpmResult)
                        {
                            taskIdsFailed.Add(task.BpmTaskId);
                            continue;
                        }
                        task.IsCompleted = true;
                        task.CompletionDate = DateTime.UtcNow;
                        await _taskRepository.UpdateAsync(task);
                        await _uow.CommitAsync();
                    }
                }
                if (action.ActionCode == Domain.Enum.Action.Reject)
                {
                    var requestIds = tasks.Where(t => !taskIdsFailed.Contains(t.BpmTaskId)).Select(t => t.Request.Id);
                    var specialCircRequests = await _adminDashboardRequestRepository.GetAllAsync(c => requestIds.Contains(c.RequestId));
                    specialCircRequests.ToList().ForEach(s => s.RejectionReason = string.IsNullOrEmpty(dto.UserComment) ? dto.Payload.Comment : dto.UserComment);
                    _adminDashboardRequestRepository.UpdateRange(specialCircRequests);
                    await _uow.CommitAsync();
                }
                if (taskIdsFailed.Count > 0)
                    return GetResponse(string.Join("/ ", taskIdsFailed), "ERR_EMS_Internal_31", false);
                return GetResponse(null, "SUCCESS_16", true);
            }
            catch (Exception ex)
            {
                return GetResponse(null, "ERR_INT_01", false);
            }

        }

        /// <summary>
        ///     Execute Action On Special Circumstances Transfer Request
        /// </summary>
        /// <param name="dto"></param>
        /// <param name="userEmail"></param>
        /// <param name="languageCode"></param>
        /// <returns></returns>
        public async Task<ServiceOutput> ExecuteActionOnSpecialCircumstancesTransferRequest(ExecuteActionDto dto, string userEmail, Language languageCode)
        {
            try
            {
                //Validation Step (Check if user or delegated from users are assigned to this task)
                var isValid = await ValidateTaskOwner(userEmail, dto.BpmTaskId);
                if (!isValid)
                {
                    throw new Exception(languageCode == Language.En
                               ? "You don't have permission to take action on this task."
                               : "ليس لديك الصلاحيه لتنفيذ هذا الطلب");
                }

                var employeeData = new CacheEmployeeDto();
                if (!String.IsNullOrEmpty(userEmail) && userEmail.ToLower() == "diwan@zatca.gov.sa")
                {
                    //employee static data
                    employeeData = GetDiwanSystemDetails();
                }
                else
                {
                    employeeData = await GetEmployeeData(userEmail, languageCode);
                }
                employeeData.IsOwner = dto.IsOwner;

                var task = await _taskRepository.FirstOrDefaultAsync(a => a.BpmTaskId == dto.BpmTaskId, null,
                                src => src.Include(ta => ta.Request).ThenInclude(ta => ta.RequestPendingOn));
                var action = await _actionRepository.GetAsync(x => x.Id == dto.ActionId);
                //var addForm = await _uow.GetEntityRepository<RequestSubmittedForms>()
                //    .GetAsync(a => a.RequestId == task.RequestId);
                //requestDto.ViewAdditionalForm = JsonConvert.DeserializeObject<object>(addForm?.SubmittedRowDataJson);
                var updateTaskResult = await UpdateTask(task, action, dto.Payload,
                    employeeData);

                /*
                 * adding new value for specia circu workflow.. as per request in call with SAG 20 DEC 2022
                 * below section need to be separated to new api
                 */
                var additionalItem = new InitiateRequestDto();
                additionalItem.id = "additionalDataEditableLevel";
                additionalItem.name = "additionalDataEditableLevel";
                additionalItem.value = new List<dynamic>();
                additionalItem.value.Add(task.AdditionalDataEditableLevel);

                var temp = dto.Payload.Payload.ToList();
                temp.Add(additionalItem);
                dto.Payload.Payload = temp.ToArray();

                var PrepareFor = PrepareForm(dto.Payload);
                var PrepareForToJson = Newtonsoft.Json.JsonConvert.SerializeObject(PrepareFor);

                if (updateTaskResult)
                {
                    //Fire Events when ExecuteAction
                    var (result, messageCode) = await FireDomainEventsForExecuteAction(action, task);
                    if (!result)
                        return GetResponse(null, messageCode, false);

                    await AddTaskAttachment(dto.Attachments, task.Id);
                    var nextApproval = await _specialCircuTransferRequestInternalServices.GetNextApproval(task.Request, action, false, dto.NextApproval);
                    var completeTaskBody = new CompleteTaskBody
                    {
                        TaskId = dto.BpmTaskId,
                        ProcessId = task.BpmProcessId.ToString(),
                        ActionType = "Complete",
                        UserAction = action.ActionCode,
                        AssignTo = "",
                        CompletedBy = Regex.GetUserId(employeeData.CreatedByEmail),
                        NextApproval = nextApproval ?? dto.NextApproval,
                        UserComment = dto.UserComment,
                        payload = PrepareForToJson
                    };
                    var bpmResult = await _bpmRepository.CompleteTask(completeTaskBody, task.Request.RequestOrder, dto.Payload);
                    if (!bpmResult)
                        throw new Exception(languageCode == Language.En
                            ? "can't execute action from bpm side'"
                            : "لا يمكن تنفيذ هذا الاجراء");

                    task.IsCompleted = true;
                    task.CompletionDate = DateTime.UtcNow;
                    await _taskRepository.UpdateAsync(task);
                    await _uow.CommitAsync();

                    if (action.ActionCode == Domain.Enum.Action.Reject)
                    {
                        var specialCircRequest = await _adminDashboardRequestRepository.GetAsync(c => c.RequestId == task.RequestId);
                        specialCircRequest.StatusId = (int)Domain.Enum.Status.Rejected;
                        specialCircRequest.RejectionReason = string.IsNullOrEmpty(dto.UserComment) ? dto.Payload.Comment : dto.UserComment;
                        await _adminDashboardRequestRepository.UpdateAsync(specialCircRequest);
                        await _uow.CommitAsync();
                    }
                    if (task?.Request?.RequestPendingOn?.PendingOnCode == PendingOn.EMSHRBusinessPartner
                           && action.ActionCode == Domain.Enum.Action.FillData)
                    {
                        var isVacant = dto.Payload.Payload.FirstOrDefault(a => a.name == "new_Vacant")?.value[0]?.key == "Vacant";
                        if (isVacant)
                        {
                            var specialCircTrnsferRequest = await _adminDashboardRequestRepository.GetAsync(r => r.RequestId == task.RequestId);
                            if (specialCircTrnsferRequest == null)
                                throw new YouxelException("Transfer Request For Special Circumstances Not Found!");

                            var positionId = dto.Payload.Payload.FirstOrDefault(a => a.name == "positionId")?.value[0];
                            specialCircTrnsferRequest.VacantPositionId = positionId;
                            await _adminDashboardRequestRepository.UpdateAsync(specialCircTrnsferRequest);
                            await _uow.CommitAsync();
                        }
                    }

                    await ExecuteTaskAction(dto.BpmTaskId);

                    return GetResponse(new
                    {
                        nextApproval = nextApproval // that is for testing
                    });
                    //return GetResponse(true);
                }

                return GetResponse(false);
            }
            catch (Exception ex)
            {
                _logger.LogError("Error At Execute Action On Special Circumstances Transfer Task", JsonConvert.SerializeObject(ex.Message));
                return GetResponse(null, "ERR_EMS_51", false);
            }            
        }

        /// <summary>
        ///     Execute Action
        /// </summary>
        /// <param name="dto"></param>
        /// <param name="userEmail"></param>
        /// <param name="languageCode"></param>
        /// <returns></returns>
        public async Task<ServiceOutput> ExecuteActionJobInternal(ExecuteActionDto dto, string userEmail, Language languageCode)
        {
            try
            {
                //Validation Step (Check if user or delegated from users are assigned to this task)
                var isValid = await ValidateTaskOwner(userEmail, dto.BpmTaskId);
                if (!isValid)
                {
                    throw new Exception(languageCode == Language.En
                               ? "You don't have permission to take action on this task."
                               : "ليس لديك الصلاحيه لتنفيذ هذا الطلب");
                }

                var employeeData = new CacheEmployeeDto();
                if (!String.IsNullOrEmpty(userEmail) && userEmail.ToLower() == "diwan@zatca.gov.sa")
                {
                    //employee static data
                    employeeData = GetDiwanSystemDetails();
                }
                else
                {
                    employeeData = await GetEmployeeData(userEmail, languageCode);
                }
                employeeData.IsOwner = dto.IsOwner;

                var task = await _taskRepository.FirstOrDefaultAsync(a => a.BpmTaskId == dto.BpmTaskId, null,
                   src => src.Include(s => s.Request).Include(r => r.RequestPendingOn));
                var action = await _actionRepository.GetAsync(x => x.Id == dto.ActionId);
                //vrefiy taken action
                var taskAction = await _taskActionRepository.FirstOrDefaultAsync(ta => ta.TaskId == task.Id && ta.ActionId == action.Id);
                if (taskAction == null)
                    throw new YouxelException(languageCode == Language.En
                            ? "This action cannot be executed'"
                            : "لا يمكن تنفيذ هذا الاجراء");

                var result = await UpdateTask(task, action, dto.Payload, employeeData);
                var job = await _jobVacancyRepository.FirstOrDefaultAsync(x => x.RequestId == task.RequestId);

                // Add Configration on Payload 
                if (action.ActionCode != "CLOSE" && dto.Payload.AdditionalDataEditableLevel == "1")
                {
                    var interviewConfig = await _interviewAssessmentWeightageConfigurations.FirstOrDefaultAsync(s => s.IsDeleted == false);
                    var generalSettingsConfig = await _generalSettingsConfigRepository.GetAsync(s => s.IsDeleted == false);
                    var config = new ConfigurationPayloadForInitiateJobApplicationRequestDTO
                    {
                        DepartmentThreshold = generalSettingsConfig.JobVacanciesInCurrnetDept,
                        ScoringEngine = await _iScoringEngineConfigService.GetScoringEngineConfig(),
                        TieBreak = await _iTieBreakCriteriaConfigService.GetScoringEngineConfig(),
                        InterviewPercentage = interviewConfig.PersonalInterviews,
                        AssessmentPercentage = interviewConfig.EvaluationsTechnicalAndBehavioral
                    };

                    job.InterviewAssessmentWeightageConfigurationsId = interviewConfig.Id;
                    job.GeneralSettingsConfigurationsId = generalSettingsConfig.Id;
                    job.TieBreakCriteriaConfigurationsId = (await _tieBreakCriteriaConfigRepository.FirstOrDefaultAsync(s => s.IsDeleted == false)).Id;
                    job.ScoringEngineConfigurationsId = (await _scoringEngineConfigRepository.FirstOrDefaultAsync(s => s.IsDeleted == false)).Id;
                    job.InterviewEvaluationTemplateConfigurationsId = (await _interviewEvaluationTemplateConfigurations.FirstOrDefaultAsync(s => s.IsDeleted == false)).Id;
                    //job.ParamAppliedDuringSmartMatchJobConfigurationsId = (await _paramAppliedDuringSmartMatchJobConfigurations.FirstOrDefaultAsync(s => s.IsDeleted == false)).Id; //added when add vacancy
                    job.SLARequirementsConfigurationsId = (await _sLARequirementsConfigurations.FirstOrDefaultAsync(s => s.IsDeleted == false)).Id;
                    job.SmartJobMatchingNotificationsConfigurationsId = (await _smartJobMatchingNotificationsConfigurations.FirstOrDefaultAsync(s => s.IsDeleted == false)).Id;

                    var conf = new List<dynamic>();
                    conf.Add(config);
                    InitiateRequestDto[] DataPayloadtemp = new InitiateRequestDto[dto.Payload.Payload.Length];
                    DataPayloadtemp = dto.Payload.Payload;
                    Array.Resize(ref DataPayloadtemp, dto.Payload.Payload.Length + 1);

                    DataPayloadtemp[DataPayloadtemp.Length - 1] = new InitiateRequestDto()
                    {
                        name = "configProperties",
                        value = conf

                    };
                    dto.Payload.Payload = DataPayloadtemp;

                    var descr = dto.Payload?.Payload.FirstOrDefault(x => x.name == "description").value[0];
                    if (!string.IsNullOrWhiteSpace(descr))
                    {
                        job.Discription = descr;
                        _jobVacancyRepository.Update(job);
                    }
                }

                /////////////////////////////////////////////

                var additionalItem = new InitiateRequestDto();
                additionalItem.id = "additionalDataEditableLevel";
                additionalItem.name = "additionalDataEditableLevel";
                additionalItem.value = new List<dynamic>();
                additionalItem.value.Add(task.AdditionalDataEditableLevel);

                var temp = dto.Payload.Payload.ToList();
                temp.Add(additionalItem);
                dto.Payload.Payload = temp.ToArray();

                var prepareForm = PrepareForm(dto.Payload);
                var prepareFormToJson = Newtonsoft.Json.JsonConvert.SerializeObject(prepareForm);

                if (result)
                {
                    await AddTaskAttachment(dto.Attachments, task.Id);
                    // var nextApproval = await _specialCircuTransferRequestInternalServices.GetNextApproval(task.Request, action, false, dto.NextApproval);
                    var completeTaskBody = new CompleteTaskBody
                    {
                        TaskId = dto.BpmTaskId,
                        ProcessId = task.BpmProcessId.ToString(),
                        ActionType = "Complete",
                        UserAction = action.ActionCode,
                        AssignTo = "",
                        CompletedBy = Regex.GetUserId(employeeData.CreatedByEmail),
                        NextApproval = dto.NextApproval ?? String.Empty,
                        UserComment = dto.UserComment,
                        payload = prepareFormToJson
                    };
                    var bpmResult = await _bpmRepository.CompleteTask(completeTaskBody, task.Request.RequestOrder, dto.Payload);
                    if (!bpmResult)
                        throw new Exception(languageCode == Language.En
                            ? "can't execute action from bpm side'"
                            : "لا يمكن تنفيذ هذا الاجراء");

                    task.IsCompleted = true;
                    task.CompletionDate = DateTime.UtcNow;
                    await _taskRepository.UpdateAsync(task);


                    var data = Newtonsoft.Json.JsonConvert.DeserializeObject<PublishJobInternalDto>(prepareFormToJson);
                    if (data != null && action.ActionCode != "CLOSE" && dto.Payload.AdditionalDataEditableLevel == "1") // for publish the job vacancy
                    {
                        job.StartDatePosting = DateTime.ParseExact(data.StartDatePosting, "dd/MM/yyyy", CultureInfo.InvariantCulture);
                        job.EndDatePosting = DateTime.ParseExact(data.EndDatePosting, "dd/MM/yyyy", CultureInfo.InvariantCulture);
                        job.Assessment = data.Assessment;
                        job.Interview = data.Interview;
                        job.Recruiter = data.Recruiter;
                        if (data.InterviewPanel != null)
                        {
                            job.InterviewPanel = string.Join(",", data.InterviewPanel.Select(x => x.mail));

                        }
                        if (action.ActionCode == Domain.Enum.Action.Publish)
                        {
                            var postingStatus = PostingStatus.FirstTime;
                            job.PostingStatusId = postingStatus.Id;
                            job.PostingStatusEN = postingStatus.PostingStatusEn;
                            job.PostingStatusAR = postingStatus.PostingStatusAr;
                        }
                        else if (action.ActionCode == Domain.Enum.Action.RePublish)
                        {
                            var postingStatus = PostingStatus.Repeated;
                            job.PostingStatusId = postingStatus.Id;
                            job.PostingStatusEN = postingStatus.PostingStatusEn;
                            job.PostingStatusAR = postingStatus.PostingStatusAr;
                        }
                        await _jobVacancyRepository.UpdateAsync(job);
                    }
                    if (action.ActionCode == Domain.Enum.Action.Close && task.RequestPendingOn?.PendingOnCode == PendingOn.EMSHRBusinessPartner)
                    {
                        job.ClosingDate = DateTime.Now;
                        await _jobVacancyRepository.UpdateAsync(job);
                    }
                    if (action.ActionCode == Domain.Enum.Action.SendBack && task.RequestPendingOn?.PendingOnCode == PendingOn.HiringManager)
                    {
                        job.RecruiterMode = Entities.Enum.RecruiterMode.Screening;
                        await _jobVacancyRepository.UpdateAsync(job);
                    }
                    if (action.ActionCode == Domain.Enum.Action.Approve && task.RequestPendingOn?.PendingOnCode == PendingOn.Recruiter)
                    {
                        var tasks = await _taskRepository.FindAllAsync(t => t.RequestId == task.RequestId & t.IsCompleted, null,
                            src => src.Include(ta => ta.RequestPendingOn).Include(ta => ta.TakenAction));
                        var lastTask = tasks.OrderByDescending(t => t.CreatedDate).FirstOrDefault();//Hiring Manager Task
                        var initiateRank = lastTask != null && lastTask.RequestPendingOn.PendingOnCode == PendingOn.HiringManager && lastTask.TakenAction.ActionCode == Domain.Enum.Action.SendBack;
                        await UpdateJobApplicationsRank(job.RequestOrder, initiateRank);
                    }
                    if ((action.ActionCode == Domain.Enum.Action.Clear || action.ActionCode == Domain.Enum.Action.NotClear) && task.RequestPendingOn?.PendingOnCode == PendingOn.SecurityUnit)
                    {
                        var firstCandidate = await _jobApplicationRepository.GetFirstJobApplication(task.Request.RequestOrder);
                        if (firstCandidate != null)
                        {
                            firstCandidate.IsClear = action.ActionCode == Domain.Enum.Action.Clear;
                            await _jobApplicationRepository.UpdateAsync(firstCandidate);
                        }
                    }
                    if (action.ActionCode == Domain.Enum.Action.Approve && task.RequestPendingOn?.PendingOnCode == PendingOn.Governor)
                    {
                        job.ToBeRecruited = false;
                        await _jobVacancyRepository.UpdateAsync(job);
                        var firstApplication = await _jobApplicationRepository.GetFirstJobApplication(job.RequestOrder);
                        firstApplication.IsApplicationAccepted = true;
                        firstApplication.HandoverDate = DateTime.Now;
                        await _jobApplicationRepository.UpdateAsync(firstApplication);

                        var employeeProfile = await _employeeProfileRepository.GetAsync(e => e.Id == firstApplication.EmployeeProfileId);
                        employeeProfile.PreviousLocationEN = employeeProfile.LocationEn;
                        employeeProfile.PreviousLocationAR = employeeProfile.LocationAr;
                        employeeProfile.PreviousSectorEN = employeeProfile.SectorEN;
                        employeeProfile.PreviousSectorAR = employeeProfile.SectorAR;
                        employeeProfile.PreviousPositionEN = employeeProfile.PositionNameEn;
                        employeeProfile.PreviousPositionAR = employeeProfile.PositionNameAr;

                        employeeProfile.LocationEn = job.LocationEN;
                        employeeProfile.LocationAr = job.LocationAR;
                        employeeProfile.LocationCode = job.LocationCode;
                        employeeProfile.SectorEN = job.SectorEN;
                        employeeProfile.SectorAR = job.SectorAR;
                        employeeProfile.SectorCode = job.SectorCode;
                        employeeProfile.PositionNameEn = job.JobTitleEN;
                        employeeProfile.PositionNameAr = job.JobTitleAR;
                        employeeProfile.PositionCode = job.Code;

                        await _employeeProfileRepository.UpdateAsync(employeeProfile);
                    }
                    await _uow.CommitAsync();

                    return GetResponse(true);
                }

                return GetResponse(false);
            }
            catch (Exception ex)
            {
                _logger.LogError("Error At Execute Action On Job Internal Task", JsonConvert.SerializeObject(ex.Message));
                return GetResponse(null, "ERR_EMS_51", false);
            }           
        }

        /// <summary>
        ///     Execute Action
        /// </summary>
        /// <param name="dto"></param>
        /// <param name="userEmail"></param>
        /// <param name="languageCode"></param>
        /// <returns></returns>
        public async Task<ServiceOutput> ExecuteActionOnJobApplicationRequest(ExecuteActionDto dto, string userEmail, Language languageCode)
        {
            try
            {
                //Validation Step (Check if user or delegated from users are assigned to this task)
                var isValid = await ValidateTaskOwner(userEmail, dto.BpmTaskId);
                if (!isValid)
                {
                    throw new Exception(languageCode == Language.En
                               ? "You don't have permission to take action on this task."
                               : "ليس لديك الصلاحيه لتنفيذ هذا الطلب");
                }

                var employeeData = new CacheEmployeeDto();
                if (!String.IsNullOrEmpty(userEmail) && userEmail.ToLower() == "diwan@zatca.gov.sa")
                {
                    //employee static data
                    employeeData = GetDiwanSystemDetails();
                }
                else
                {
                    employeeData = await GetEmployeeData(userEmail, languageCode);
                }
                employeeData.IsOwner = dto.IsOwner;

                var task = await _taskRepository.FirstOrDefaultAsync(a => a.BpmTaskId == dto.BpmTaskId, null,
                               src => src.Include(s => s.Request).Include(r => r.RequestPendingOn));
                var action = await _actionRepository.GetAsync(x => x.Id == dto.ActionId);
                var result = await UpdateTask(task, action, dto.Payload, employeeData);

                /////////////////////////////////////////////

                var additionalItem = new InitiateRequestDto();
                additionalItem.id = "additionalDataEditableLevel";
                additionalItem.name = "additionalDataEditableLevel";
                additionalItem.value = new List<dynamic>();
                additionalItem.value.Add(task.AdditionalDataEditableLevel);

                var temp = dto.Payload.Payload.ToList();
                temp.Add(additionalItem);
                dto.Payload.Payload = temp.ToArray();

                var prepareForm = PrepareForm(dto.Payload);
                var prepareFormToJson = Newtonsoft.Json.JsonConvert.SerializeObject(prepareForm);

                if (result)
                {
                    await AddTaskAttachment(dto.Attachments, task.Id);
                    var completeTaskBody = new CompleteTaskBody
                    {
                        TaskId = dto.BpmTaskId,
                        ProcessId = task.BpmProcessId.ToString(),
                        ActionType = "Complete",
                        UserAction = action.ActionCode,
                        AssignTo = "",
                        CompletedBy = Regex.GetUserId(employeeData.CreatedByEmail),
                        NextApproval = dto.NextApproval ?? String.Empty,
                        UserComment = dto.UserComment,
                        payload = prepareFormToJson
                    };
                    var bpmResult = await _bpmRepository.CompleteTask(completeTaskBody, task.Request.RequestOrder, dto.Payload);
                    if (!bpmResult)
                        throw new Exception(languageCode == Language.En
                            ? "can't execute action from bpm side'"
                            : "لا يمكن تنفيذ هذا الاجراء");

                    task.IsCompleted = true;
                    task.CompletionDate = DateTime.UtcNow;
                    await _taskRepository.UpdateAsync(task);
                    if (action.ActionCode == Domain.Enum.Action.Reject && task.RequestPendingOn?.PendingOnCode == PendingOn.DIRECTMANAGER)
                    {
                        var jobApplication = await _jobApplicationRepository.FirstOrDefaultAsync(a => a.RequestId == task.RequestId);
                        jobApplication.RejectedByNameEn = employeeData?.CreatedByNameEn;
                        jobApplication.RejectedByNameAr = employeeData?.CreatedByNameAr;
                        await _jobApplicationRepository.UpdateAsync(jobApplication);
                    }
                    if (action.ActionCode == Domain.Enum.Action.Handover && task.RequestPendingOn?.PendingOnCode == PendingOn.Employee)
                    {
                        var jobApplication = await _jobApplicationRepository.FirstOrDefaultAsync(a => a.RequestId == task.RequestId);
                        jobApplication.HandoverDate = DateTime.Now;
                        await _jobApplicationRepository.UpdateAsync(jobApplication);
                    }
                    await _uow.CommitAsync();

                    return GetResponse(true);
                }

                return GetResponse(false);
            }
            catch (Exception ex)
            {
                _logger.LogError("Error At Execute Action On Job Application Task", JsonConvert.SerializeObject(ex.Message));
                return GetResponse(null, "ERR_EMS_51", false);
            }
        }


        /// <summary>
        ///     Get Attachments Tokens
        /// </summary>
        /// <param name="attachments"></param>
        /// <returns></returns>
        private async System.Threading.Tasks.Task GetAttachmentTokens(List<TaskAttachmentDto> attachments)
        {
            var ids = attachments.Select(x => x.FileId ?? Guid.Empty).ToList();
            var tokens = await _fileRepository.GetTokens(ids);
            attachments.ForEach(e =>
            {
                var token = tokens.First(x => x.Id == e.FileId);
                e.Url = _microServicesUrls.DownloadFile + "/" + e.FileId + "?token=" + token.Token;
            });
        }

        private static string ConvertToEasternArabicNumerals(string input)
        {
            var utf8Encoder = new UTF8Encoding();
            var utf8Decoder = utf8Encoder.GetDecoder();
            var convertedChars = new StringBuilder();
            var convertedChar = new char[1];
            byte[] bytes = { 217, 160 };
            var inputCharArray = input.ToCharArray();
            foreach (var c in inputCharArray)
                if (char.IsDigit(c))
                {
                    bytes[1] = Convert.ToByte(160 + char.GetNumericValue(c));
                    utf8Decoder.GetChars(bytes, 0, 2, convertedChar, 0);
                    convertedChars.Append(convertedChar[0]);
                }
                else
                {
                    convertedChars.Append(c);
                }

            return convertedChars.ToString();
        }

        /// <summary>
        ///     Set  System Data
        /// </summary>
        /// <param name="entity"></param>
        /// <param name="system"></param>
        /// <returns></returns>
        private int SetSystemTaskData(Task entity, string system)
        {
            var isNumeric = int.TryParse(system, out var n);
            if (isNumeric)
            {
                switch (n)
                {
                    case (int)Entities.Enum.System.Diwan:
                        {
                            SetDiwanData(entity);
                            break;
                        }
                    case (int)Entities.Enum.System.Makoum:
                        {
                            SetMakoumData(entity);
                            break;
                        }
                    default:
                        {
                            SetDiwanData(entity);
                            return 0;
                        }
                }

                return n;
            }

            SetDiwanData(entity);
            return 0;
        }

        /// <summary>
        ///     Diwan Data
        /// </summary>
        /// <param name="entity"></param>
        private void SetDiwanData(Task entity)
        {
            entity.TaskOnUserDepartmentNameAr = _configuration["SystemTaskData:TaskOnUserDepartmentNameAr"];
            entity.TaskOnUserDepartmentNameEn = _configuration["SystemTaskData:TaskOnUserDepartmentNameEN"];
            entity.TaskOnUserEmail = _configuration["SystemTaskData:TaskOnUserEmail"];
            entity.TaskOnUserJobTitleAr = _configuration["SystemTaskData:TaskOnUserJobTitleAr"];
            entity.TaskOnUserJobTitleEn = _configuration["SystemTaskData:TaskOnUserJobTitleEn"];
            entity.TaskOnUserNameAr = _configuration["SystemTaskData:TaskOnUserNameAr"];
            entity.TaskOnUserNameEn = _configuration["SystemTaskData:TaskOnUserNameEn"];
            entity.TaskOnUserPersonId = _configuration["SystemTaskData:TaskOnUserPersonId"];
            entity.TaskOnUserEmployeeNumber = _configuration["SystemTaskData:TaskOnUserEmployeeNumber"];
            entity.TaskOnUserId = Regex.GetUserId(_configuration["SystemTaskData:TaskOnUserEmail"]);
        }

        /// <summary>
        ///     Makoum Data
        /// </summary>
        /// <param name="entity"></param>
        private void SetMakoumData(Task entity)
        {
            entity.TaskOnUserDepartmentNameAr = _configuration["SystemTaskMakoumData:TaskOnUserDepartmentNameAr"];
            entity.TaskOnUserDepartmentNameEn = _configuration["SystemTaskMakoumData:TaskOnUserDepartmentNameEN"];
            entity.TaskOnUserEmail = _configuration["SystemTaskMakoumData:TaskOnUserEmail"];
            entity.TaskOnUserJobTitleAr = _configuration["SystemTaskMakoumData:TaskOnUserJobTitleAr"];
            entity.TaskOnUserJobTitleEn = _configuration["SystemTaskMakoumData:TaskOnUserJobTitleEn"];
            entity.TaskOnUserNameAr = _configuration["SystemTaskMakoumData:TaskOnUserNameAr"];
            entity.TaskOnUserNameEn = _configuration["SystemTaskMakoumData:TaskOnUserNameEn"];
            entity.TaskOnUserPersonId = _configuration["SystemTaskMakoumData:TaskOnUserPersonId"];
            entity.TaskOnUserEmployeeNumber = _configuration["SystemTaskMakoumData:TaskOnUserEmployeeNumber"];
            entity.TaskOnUserId = Regex.GetUserId(_configuration["SystemTaskMakoumData:TaskOnUserEmail"]);
        }

        /// <summary>
        ///     Set Task On Department
        /// </summary>
        /// <param name="task"></param>
        private void SetTaskOnDepartment(TaskDetailDto task)
        {
            if (task.System == Entities.Enum.System.Diwan)
                task.TaskOnUserDepartmentName = _language == Language.En
                    ? _configuration["SystemTaskData:TaskOnUserDepartmentNameEN"]
                    : _configuration["SystemTaskData:TaskOnUserDepartmentNameAr"];
            else
                task.TaskOnUserDepartmentName = _language == Language.En
                    ? _configuration["SystemTaskMakoumData:TaskOnUserDepartmentNameEN"]
                    : _configuration["SystemTaskMakoumData:TaskOnUserDepartmentNameAr"];
        }

        private async Task<(bool, string)> FireDomainEventsForExceptionalTransfer(Action action, Task task)
        {
            _domainEventManager.AddDomainEvent(new SapUpdatedExceptionalTransferRequestDomainEvent
            {
                Action = action,
                Task = task,
            });
            return await _domainEventManager.DispatchDomainEvents();
        }
        private async Task<(bool, string)> FireDomainEventsForExecuteAction(Action action, Task task)
        {
            _domainEventManager.AddDomainEvent(new AdminDashboardUpdatedDomainEvent
            {
                Action = action,
                Task = task,
            });
            _domainEventManager.AddDomainEvent(new SapUpdatedInSpecialTransferRequestDomainEvent
            {
                Action = action,
                Task = task,
            });
            return await _domainEventManager.DispatchDomainEvents();
        }
        private async Task<(bool, string)> FireDomainEventsForFillVacancy(Action action, Task task)
        {
            _domainEventManager.AddDomainEvent(new SapUpdatedFillVacancyRequestDomainEvent
            {
                Action = action,
                Task = task,
            });
            return await _domainEventManager.DispatchDomainEvents();
        }
        private async Task<bool> UpdateRelatedRequest(Request request, Service service)
        {
            try
            {
                if (Enum.TryParse<ServiceRequestPrefix>(service?.ServiceRequestPrefix, true, out ServiceRequestPrefix serviceRequestPrefix))
                {
                    switch (serviceRequestPrefix)
                    {
                        case ServiceRequestPrefix.TRFSCS:
                            await _adminDashboardRequestRepository.UpdateRequestFromBPM(request);
                            UpdateSpecialCircumstancesTransferRequestDto model = new UpdateSpecialCircumstancesTransferRequestDto();
                            model.RequstOrder = request.RequestOrder;
                            model.RequestPendingOnId = (Guid)request.RequestPendingOnId;
                            model.StatusId = (int)request.StatusId;
                            await _oracleRepository.UpdateSpecialCircumstancesTransferRequest(model);
                            break;
                        case ServiceRequestPrefix.IVM:
                            await _jobVacancyRepository.UpdateRequestFromBPM(request);
                            break;
                        case ServiceRequestPrefix.JVA:
                            await _jobApplicationRepository.UpdateRequestFromBPM(request);
                            break;
                        case ServiceRequestPrefix.EMSJR:
                            await _emsRotationRequestRepository.UpdateRequestFromBPM(request);
                            break;
                    }

                    return await _uow.CommitAsync() > 0;
                }
                else
                    return false;
            }
            catch (Exception)
            {
                return false;
            }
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

        private async System.Threading.Tasks.Task UpdateJobApplicationsRank(string jobVacancyRequestOrder, bool initiateRank)
        {
            var jobApps = await _jobApplicationRepository.GetAllAsync(a => a.JobVacancyRequestOrder == jobVacancyRequestOrder &&
                    a.IsRecruiterSelected == true && !a.IsWithdrawal && a.RequestStatusId != (int)Status.Rejected && a.IsClear != false);
            if (!jobApps.Any())
                return;

            jobApps = jobApps.OrderByDescending(a => (a.InternalJobScoring ?? 0) + (a.SpecialCaseScoring ?? 0) +
                    (a.InterviewResult ?? 0) + (a.AssessmentResult ?? 0)).ThenByDescending(a => a.TieBreakScoring).ToList();

            if (initiateRank || jobApps.Any(a => a.Rank == null))//ordering by rank in the first time or hiring manager send back to recruiter
            {
                int initRank = 1, initNewRank = 1;
                jobApps.ForEach(a =>
                {
                    a.Rank = initRank++;
                    a.NewRank = initNewRank++;
                });
            }
            else //in case first candidate not clear or withdraw
            {
                var firstApplication = await _jobApplicationRepository.GetFirstJobApplication(jobVacancyRequestOrder);
                if (firstApplication == null)
                    return;

                jobApps = jobApps.Where(a => a.NewRank > firstApplication.NewRank).ToList();
                if (jobApps.Any())
                    jobApps.ForEach(a => a.NewRank = --a.NewRank);

                firstApplication.NewRank = null;
                await _jobApplicationRepository.UpdateAsync(firstApplication);

            }
            _jobApplicationRepository.UpdateRange(jobApps);
        }
        private async Task<bool> ExecuteTaskAction(string BpmTaskId)
        {
            try
            {
                var task = await _taskRepository.GetAsync(a => a.BpmTaskId == BpmTaskId, a => a.Request);
                ExecuteTaskRequest taskData = new ExecuteTaskRequest();
                taskData.BpmProcessId = (Guid)task.BpmProcessId;
                taskData.BpmTaskId = task.BpmTaskId;
                taskData.Comment = task.Comment;
                taskData.CompletionDate = task.CompletionDate;
                taskData.IsOwner = task.IsOwner;
                taskData.RequestPendingOnId = (Guid)task.TaskPendingOnId;
                taskData.RequstOrder = task.Request.RequestOrder;
                taskData.TaskSubmittedRowDataJson = task.TaskSubmittedRowDataJson;
                taskData.TakenActionId = (Guid)task.TakenActionId;
                var result = await _oracleRepository.ExecuteTaskAction(taskData);
                if (result == null)
                    return false;

                return result.Success;
            }
            catch (Exception)
            {
                return false;
            }
        }
        public async Task<ServiceOutput> ExecuteActionProcessTransfer(ExecuteActionDto dto, string userEmail, Language languageCode)
        {
            try
            {
                //Validation Step (Check if user or delegated from users are assigned to this task)
                var isValid = await ValidateTaskOwner(userEmail, dto.BpmTaskId);
                if (!isValid)
                {
                    throw new Exception(languageCode == Language.En
                               ? "You don't have permission to take action on this task."
                               : "ليس لديك الصلاحيه لتنفيذ هذا الطلب");
                }

                var employeeData = new CacheEmployeeDto();
                if (!String.IsNullOrEmpty(userEmail) && userEmail.ToLower() == "diwan@zatca.gov.sa")
                {
                    //employee static data
                    employeeData = GetDiwanSystemDetails();
                }
                else
                {
                    employeeData = await GetEmployeeData(userEmail, languageCode);
                }
                employeeData.IsOwner = dto.IsOwner;

                var task = await _taskRepository.FirstOrDefaultAsync(a => a.BpmTaskId == dto.BpmTaskId, null,
                   src => src.Include(s => s.Request).Include(r => r.RequestPendingOn));
                var action = await _actionRepository.GetAsync(x => x.Id == dto.ActionId);
                var result = await UpdateTask(task, action, dto.Payload, employeeData);
                var additionalItem = new InitiateRequestDto();
                additionalItem.id = "additionalDataEditableLevel";
                additionalItem.name = "additionalDataEditableLevel";
                additionalItem.value = new List<dynamic>();
                additionalItem.value.Add(task.AdditionalDataEditableLevel);
                var temp = dto.Payload.Payload.ToList();
                temp.Add(additionalItem);

                int additionalDataEditableLevel;
                if (int.TryParse(task.AdditionalDataEditableLevel, out additionalDataEditableLevel))
                {

                    var transferProcessRequest = await _eMSTransferProcessDashboardRepositoy.FirstOrDefaultAsync(x => x.RequestId == task.RequestId);


                    // string employeeId = dto.Payload.Payload[1].value[0]["employeeId"];
                    string sectorId = string.Empty, transferType = string.Empty;
                    if (dto.Payload?.Payload[1]?.value?.Count > 1)
                    {
                        sectorId = dto.Payload?.Payload[1]?.value[1]["sectorId"];
                        transferType = dto.Payload?.Payload[1]?.value[2]["transferType"];
                    }

                    if (additionalDataEditableLevel == (int)TransferProcessRoleLevelEnum.FutureManager_GMFutureBU)
                    {
                        transferProcessRequest.FutureManagerActionAr = action.ActionTakenLabelAr;
                        transferProcessRequest.FutureManagerActionEn = action.ActionTakenLabelEn;
                        transferProcessRequest.FutureManagerNote = dto.UserComment;
                        transferProcessRequest.FutureManagerActionDate = DateTime.Now;
                        await _eMSTransferProcessDashboardRepositoy.UpdateAsync(transferProcessRequest);
                        await _uow.CommitAsync();
                    }
                    if (additionalDataEditableLevel == (int)TransferProcessRoleLevelEnum.SecondManager)
                    {
                        transferProcessRequest.SecondManagerActionAr = action.ActionTakenLabelAr;
                        transferProcessRequest.SecondManagerActionEn = action.ActionTakenLabelEn;
                        transferProcessRequest.SecondManagerNote = dto.UserComment;
                        transferProcessRequest.SecondManagerActionDate = DateTime.Now;
                        await _eMSTransferProcessDashboardRepositoy.UpdateAsync(transferProcessRequest);
                        await _uow.CommitAsync();
                    }
                    // this need to be confirmed by Marwa and update || change from current to future
                    if (action.ActionCode.Trim() == ActionEnum.Approve && additionalDataEditableLevel == (int)TransferProcessRoleLevelEnum.HRBusinessPartner)
                    {
                        transferProcessRequest.FutureManagerId = dto.Payload.Payload[0].value.FirstOrDefault();
                        transferProcessRequest.FutureJobCode = dto.Payload?.Payload[2]?.value.FirstOrDefault();
                        await _eMSTransferProcessDashboardRepositoy.UpdateAsync(transferProcessRequest);
                        await _uow.CommitAsync();
                    }

                    if (action.ActionCode.Trim() == ActionEnum.Approve && (additionalDataEditableLevel == (int)TransferProcessRoleLevelEnum.ODDirector || (additionalDataEditableLevel == (int)TransferProcessRoleLevelEnum.SecondManager && transferType?.Trim() == "RelocateWithVacancy"))
                        || (action.ActionCode.Trim() == ActionEnum.SendBack && additionalDataEditableLevel == (int)TransferProcessRoleLevelEnum.DirectorHRBP))
                    {
                        var data = await _specialCircuTransferRequestInternalServices.GetByCriteria(
                            new MachMapReqDto
                            {
                                JobTitelId = "EMSHRBusinessPartner",
                                SectorId = sectorId
                            });
                        dto.NextApproval = data?.FocalPoint?.Id;
                    }
                    if (action.ActionCode.Trim() == ActionEnum.Approve && additionalDataEditableLevel == (int)TransferProcessRoleLevelEnum.CompensationTeam)
                    {
                        decimal oldSalary = 0;
                        decimal futureSalary = 0;
                        bool oldSalaParsed = Decimal.TryParse(dto.Payload?.Payload[33]?.value[0], out oldSalary);
                        bool futureSalaParsed = Decimal.TryParse(dto.Payload?.Payload[34]?.value[0], out futureSalary);

                        if (!oldSalaParsed || !futureSalaParsed)
                            return GetResponse(null, "EMS_TRANS_PROC_COMP_INV_INT_01", false);
                        if (transferProcessRequest != null)
                        {
                            transferProcessRequest.FinanicalImpact = oldSalary != futureSalary;
                            await _eMSTransferProcessDashboardRepositoy.UpdateAsync(transferProcessRequest);
                            await _uow.CommitAsync();
                        }
                    }
                    if (action.ActionCode.Trim() == ActionEnum.Approve && additionalDataEditableLevel >= (int)TransferProcessRoleLevelEnum.Deputy_GovernorHC)
                    {
                        temp = await AddAdditionalDataToPayloadInTransferProcess(dto, temp, additionalDataEditableLevel, task.RequestId, transferProcessRequest);
                    }
                }

                dto.Payload.Payload = temp.ToArray();

                var prepareForm = PrepareForm(dto.Payload);
                var prepareFormToJson = JsonConvert.SerializeObject(prepareForm);

                if (result)
                {
                    await AddTaskAttachment(dto.Attachments, task.Id);
                    var completeTaskBody = new CompleteTaskBody
                    {
                        TaskId = dto.BpmTaskId,
                        ProcessId = task.BpmProcessId.ToString(),
                        ActionType = "Complete",
                        UserAction = action.ActionCode,
                        AssignTo = "",
                        CompletedBy = Regex.GetUserId(employeeData.CreatedByEmail),
                        NextApproval = dto.NextApproval ?? String.Empty,
                        UserComment = dto.UserComment,
                        payload = prepareFormToJson
                    };
                    var bpmResult = await _bpmRepository.CompleteTask(completeTaskBody, task.Request.RequestOrder, dto.Payload);
                    if (!bpmResult)
                        throw new Exception(languageCode == Language.En
                            ? "can't execute action from bpm side'"
                            : "لا يمكن تنفيذ هذا الاجراء");

                    task.IsCompleted = true;
                    task.CompletionDate = DateTime.UtcNow;
                    await _taskRepository.UpdateAsync(task);

                    await _uow.CommitAsync();
                    return GetResponse(null, "SUCCESS_15", true);
                }

                return GetResponse(null, "ERR_Internal_23", false);
            }
            catch (Exception ex)
            {
                _logger.LogError("Error At Execute Action On Process Transfer Task", JsonConvert.SerializeObject(ex.Message));
                return GetResponse(null, "ERR_EMS_51", false);
            }            
        }



        private async Task<List<InitiateRequestDto>> AddAdditionalDataToPayloadInTransferProcess(ExecuteActionDto dto, List<InitiateRequestDto> temp, int additionalDataEditableLevel
            , Guid requestId, EMSTransferProcesRequestsDashboard transferProcessRequest)
        {
            try
            {
                var newSalaryCompensationList = await GetPayrollAddtionalFormDataFromTask(new GetAddtionalFormDataFromTaskDto
                {
                    AdditionalDataEditableLevel = "7",
                    AddtionalFormCode = "EMSMovingEmployeeAdditionalForm2",
                    RequestId = requestId
                });

                var newSalaryCompensation = newSalaryCompensationList?.FirstOrDefault();
                if (newSalaryCompensation != null)
                {
                    var salaryCompensation = JsonConvert.DeserializeObject<AddtionalFormDataFromTaskDto>(newSalaryCompensation.ToString());
                    var salaryCompensationPayload = salaryCompensation.Payload;


                    if (additionalDataEditableLevel >= (int)TransferProcessRoleLevelEnum.Deputy_GovernorHC)
                    {

                        string oldBasicSalary = salaryCompensationPayload.FirstOrDefault(c => c.name == "oldBasicSalary")?.value?.Count > 0 ?
                                    salaryCompensationPayload.FirstOrDefault(c => c.name == "oldBasicSalary")?.value[0] : "0";

                        string futureBasicSalary = salaryCompensationPayload.FirstOrDefault(c => c.name == "futureBasicSalary")?.value?.Count > 0 ?
                                    salaryCompensationPayload.FirstOrDefault(c => c.name == "futureBasicSalary")?.value[0] : oldBasicSalary;

                        var oldTotalSalaryPayload = salaryCompensationPayload.FirstOrDefault(c => c.name == "oldTotalSalary")?.value?.Count > 0 ?
                                    salaryCompensationPayload.FirstOrDefault(c => c.name == "oldTotalSalary")?.value[0] : "0";

                        var futureTotalSalaryPayload = salaryCompensationPayload.FirstOrDefault(c => c.name == "futureTotalSalary")?.value?.Count > 0 ?
                                    salaryCompensationPayload.FirstOrDefault(c => c.name == "futureTotalSalary")?.value[0] : "0";

                        decimal oldTotalSalary = 0;
                        decimal futureTotalSalary = 0;
                        Decimal.TryParse(oldTotalSalaryPayload, out oldTotalSalary);
                        Decimal.TryParse(futureTotalSalaryPayload, out futureTotalSalary);

                        bool hasFinancialImpact = futureTotalSalary != oldTotalSalary;
                        //salaryCompensationPayload.FirstOrDefault(c => c.name == "isTotalSaleryChange")?.value?.Count > 0 ?
                        //           Boolean.Parse(salaryCompensationPayload.FirstOrDefault(c => c.name == "isTotalSaleryChange")?.value[0]) :
                        //           (Convert.ToInt64(oldBasicSalary?.Trim()) != Convert.ToInt64(futureBasicSalary?.Trim()));


                        transferProcessRequest.FinanicalImpact = hasFinancialImpact;
                        await _eMSTransferProcessDashboardRepositoy.UpdateAsync(transferProcessRequest);
                        await _uow.CommitAsync();

                        if (additionalDataEditableLevel == (int)TransferProcessRoleLevelEnum.Deputy_GovernorHC)
                        {
                            temp.Add(new InitiateRequestDto
                            {
                                id = "hasFinancialImpact",
                                name = "hasFinancialImpact",
                                value = new List<dynamic>() { hasFinancialImpact }
                            });
                        }

                        temp.Add(new InitiateRequestDto
                        {
                            id = "basicSalary",
                            name = "basicSalary",
                            value = new List<dynamic>() { futureBasicSalary }
                        });
                        temp.Add(new InitiateRequestDto
                        {
                            id = "transportationAllowance",
                            name = "transportationAllowance",
                            value = new List<dynamic>() {
                                salaryCompensationPayload.FirstOrDefault(c => c.name == "futureTransportationAllowance")?.value?.Count>0?
                                salaryCompensationPayload.FirstOrDefault(c => c.name == "futureTransportationAllowance")?.value[0]:
                                salaryCompensationPayload.FirstOrDefault(c => c.name == "oldTransportationAllowance")?.value?.Count>0?
                                salaryCompensationPayload.FirstOrDefault(c => c.name == "oldTransportationAllowance")?.value[0]:0
                            }
                        });
                        temp.Add(new InitiateRequestDto
                        {
                            id = "domesticAllowance",
                            name = "domesticAllowance",
                            value = new List<dynamic>() {
                               salaryCompensationPayload.FirstOrDefault(c => c.name == "futureHousingAllowance")?.value?.Count>0?
                                salaryCompensationPayload.FirstOrDefault(c => c.name == "futureHousingAllowance")?.value[0]:
                                salaryCompensationPayload.FirstOrDefault(c => c.name == "oldHousingAllowance")?.value?.Count>0?
                                salaryCompensationPayload.FirstOrDefault(c => c.name == "oldHousingAllowance")?.value[0]:0
                            }
                        });
                        temp.Add(new InitiateRequestDto
                        {
                            id = "housingAllowance",
                            name = "housingAllowance",
                            value = new List<dynamic>() { salaryCompensationPayload.FirstOrDefault(c => c.name == "futureHousingAllowance")?.value[0] }
                        });
                        temp.Add(new InitiateRequestDto
                        {
                            id = "k-9",
                            name = "k-9",
                            value = new List<dynamic>() {
                                salaryCompensationPayload.FirstOrDefault(c => c.name == "futureK9")?.value?.Count>0?
                                salaryCompensationPayload.FirstOrDefault(c => c.name == "futureK9")?.value[0]:
                                salaryCompensationPayload.FirstOrDefault(c => c.name == "oldK9")?.value?.Count>0?
                                salaryCompensationPayload.FirstOrDefault(c => c.name == "oldK9")?.value[0]:0
                            }
                        });
                        temp.Add(new InitiateRequestDto
                        {
                            id = "fieldPortAllowance",
                            name = "fieldPortAllowance",
                            value = new List<dynamic>() {
                               salaryCompensationPayload.FirstOrDefault(c => c.name == "futureFieldPortAllowance")?.value?.Count>0?
                                salaryCompensationPayload.FirstOrDefault(c => c.name == "futureFieldPortAllowance")?.value[0]:
                                salaryCompensationPayload.FirstOrDefault(c => c.name == "oldFieldPortAllowance")?.value?.Count>0?
                                salaryCompensationPayload.FirstOrDefault(c => c.name == "oldFieldPortAllowance")?.value[0]:0
                            }
                        });
                        temp.Add(new InitiateRequestDto
                        {
                            id = "distantLocationAllowance",
                            name = "distantLocationAllowance",
                            value = new List<dynamic>() {
                                salaryCompensationPayload.FirstOrDefault(c => c.name == "futureDistantLocationAllowance")?.value?.Count>0?
                                salaryCompensationPayload.FirstOrDefault(c => c.name == "futureDistantLocationAllowance")?.value[0]:
                                salaryCompensationPayload.FirstOrDefault(c => c.name == "oldDistantLocationAllowance")?.value?.Count>0?
                                salaryCompensationPayload.FirstOrDefault(c => c.name == "oldDistantLocationAllowance")?.value[0]:0
                            }
                        });
                        temp.Add(new InitiateRequestDto
                        {
                            id = "totalSalary",
                            name = "totalSalary",
                            value = new List<dynamic>() { salaryCompensationPayload.FirstOrDefault(c => c.name == "futureTotalSalary")?.value[0] }
                        });

                        /////
                        var hrUpdatedDataList = await GetPayrollAddtionalFormDataFromTask(new GetAddtionalFormDataFromTaskDto
                        {
                            AdditionalDataEditableLevel = "4",
                            AddtionalFormCode = "EMSMovingEmployeeAdditionalForm1",
                            RequestId = requestId
                        });
                        var hrUpdatedData = hrUpdatedDataList?.FirstOrDefault();
                        var _hrUpdatedData = JsonConvert.DeserializeObject<AddtionalFormDataFromTaskDto>(hrUpdatedData.ToString());
                        var hrUpdatedDataPayload = _hrUpdatedData.Payload;

                        VacancyJobInfo newJobInfo = await _emsRepository.GetJobInfoByPositionId(hrUpdatedDataPayload.FirstOrDefault(c => c.name == "jobCode")?.value[0]);

                        if (newJobInfo != null)
                        {
                            temp.Add(new InitiateRequestDto
                            {
                                id = "newPosition",
                                name = "newPosition",
                                value = new List<dynamic>() { newJobInfo.PositionId }
                            });
                            temp.Add(new InitiateRequestDto
                            {
                                id = "locationId ",
                                name = "locationId ",
                                value = new List<dynamic>() { transferProcessRequest.DestinsionPortId }
                            });
                            temp.Add(new InitiateRequestDto
                            {
                                id = "businessUnitId",
                                name = "businessUnitId",
                                value = new List<dynamic>() { newJobInfo.SectorId }
                            });
                            temp.Add(new InitiateRequestDto
                            {
                                id = "divisionId",
                                name = "divisionId",
                                value = new List<dynamic>() { newJobInfo.DivisionId }
                            });
                            temp.Add(new InitiateRequestDto
                            {
                                id = "departmentId",
                                name = "departmentId",
                                value = new List<dynamic>() { newJobInfo.DepartmentId }
                            });
                            temp.Add(new InitiateRequestDto
                            {
                                id = "sectionId",
                                name = "sectionId",
                                value = new List<dynamic>() { newJobInfo.SectionId }
                            });
                            temp.Add(new InitiateRequestDto
                            {
                                id = "managerID",
                                name = "managerID",
                                value = new List<dynamic>() { transferProcessRequest.FutureManagerId }
                            });
                            temp.Add(new InitiateRequestDto
                            {
                                id = "effectiveDate",
                                name = "effectiveDate",
                                value = new List<dynamic>() { hrUpdatedDataPayload.FirstOrDefault(c => c.name == "effectiveDate")?.value[0] }
                            });
                            temp.Add(new InitiateRequestDto
                            {
                                id = "grade",
                                name = "grade",
                                value = new List<dynamic>() { newJobInfo.GradeEn }
                            });


                        }
                    }
                }
                return temp;
            }
            catch (Exception ex)
            {

                throw;
            }
        }

        private async Task<List<InitiateRequestDto>> AddAdditionalDataToPayloadInExceptionalTransfer(ExecuteActionDto dto, List<InitiateRequestDto> temp, int additionalDataEditableLevel
            , Guid requestId, EMSExceptionTransferRequestsDashboard exceptionalTransferRequest)
        {
            try
            {
                var newSalaryCompensationList = await GetPayrollAddtionalFormDataFromTask(new GetAddtionalFormDataFromTaskDto
                {
                    AdditionalDataEditableLevel = "5",
                    AddtionalFormCode = "ExceptionalTransferCompensationAdditionalForm",
                    RequestId = requestId
                });

                var newSalaryCompensation = newSalaryCompensationList?.FirstOrDefault();
                if (newSalaryCompensation != null)
                {
                    var salaryCompensation = JsonConvert.DeserializeObject<AddtionalFormDataFromTaskDto>(newSalaryCompensation.ToString());
                    var salaryCompensationPayload = salaryCompensation.Payload;


                    if (additionalDataEditableLevel >= 9)
                    {

                        string oldBasicSalary = salaryCompensationPayload.FirstOrDefault(c => c.name == "oldBasicSalary")?.value?.Count > 0 ?
                                    salaryCompensationPayload.FirstOrDefault(c => c.name == "oldBasicSalary")?.value[0] : "0";

                        string futureBasicSalary = salaryCompensationPayload.FirstOrDefault(c => c.name == "futureBasicSalary")?.value?.Count > 0 ?
                                    salaryCompensationPayload.FirstOrDefault(c => c.name == "futureBasicSalary")?.value[0] : oldBasicSalary;



                        bool hasFinancialImpact = salaryCompensationPayload.FirstOrDefault(c => c.name == "isTotalSaleryChange")?.value?.Count > 0 ?
                                       Boolean.Parse(salaryCompensationPayload.FirstOrDefault(c => c.name == "isTotalSaleryChange")?.value[0]) :
                                       (Convert.ToInt64(oldBasicSalary?.Trim()) != Convert.ToInt64(futureBasicSalary?.Trim()));


                        exceptionalTransferRequest.FinanicalImpact = hasFinancialImpact;
                        await _emsExceptionalTransferRequestsDashboardsRepository.UpdateAsync(exceptionalTransferRequest);
                        await _uow.CommitAsync();

                        if (additionalDataEditableLevel == (int)TransferProcessRoleLevelEnum.Deputy_GovernorHC)
                        {
                            temp.Add(new InitiateRequestDto
                            {
                                id = "hasFinancialImpact",
                                name = "hasFinancialImpact",
                                value = new List<dynamic>() { hasFinancialImpact }
                            });
                        }

                        temp.Add(new InitiateRequestDto
                        {
                            id = "basicSalary",
                            name = "basicSalary",
                            value = new List<dynamic>() { futureBasicSalary }
                        });
                        temp.Add(new InitiateRequestDto
                        {
                            id = "transportationAllowance",
                            name = "transportationAllowance",
                            value = new List<dynamic>() {
                                salaryCompensationPayload.FirstOrDefault(c => c.name == "futureTransportationAllowance")?.value?.Count>0?
                                salaryCompensationPayload.FirstOrDefault(c => c.name == "futureTransportationAllowance")?.value[0]:
                                salaryCompensationPayload.FirstOrDefault(c => c.name == "oldTransportationAllowance")?.value?.Count>0?
                                salaryCompensationPayload.FirstOrDefault(c => c.name == "oldTransportationAllowance")?.value[0]:0
                            }
                        });
                        temp.Add(new InitiateRequestDto
                        {
                            id = "domesticAllowance",
                            name = "domesticAllowance",
                            value = new List<dynamic>() {
                               salaryCompensationPayload.FirstOrDefault(c => c.name == "futureHousingAllowance")?.value?.Count>0?
                                salaryCompensationPayload.FirstOrDefault(c => c.name == "futureHousingAllowance")?.value[0]:
                                salaryCompensationPayload.FirstOrDefault(c => c.name == "oldHousingAllowance")?.value?.Count>0?
                                salaryCompensationPayload.FirstOrDefault(c => c.name == "oldHousingAllowance")?.value[0]:0
                            }
                        });
                        temp.Add(new InitiateRequestDto
                        {
                            id = "housingAllowance",
                            name = "housingAllowance",
                            value = new List<dynamic>() { salaryCompensationPayload.FirstOrDefault(c => c.name == "futureHousingAllowance")?.value[0] }
                        });
                        temp.Add(new InitiateRequestDto
                        {
                            id = "k-9",
                            name = "k-9",
                            value = new List<dynamic>() {
                                salaryCompensationPayload.FirstOrDefault(c => c.name == "futureK9")?.value?.Count>0?
                                salaryCompensationPayload.FirstOrDefault(c => c.name == "futureK9")?.value[0]:
                                salaryCompensationPayload.FirstOrDefault(c => c.name == "oldK9")?.value?.Count>0?
                                salaryCompensationPayload.FirstOrDefault(c => c.name == "oldK9")?.value[0]:0
                            }
                        });
                        temp.Add(new InitiateRequestDto
                        {
                            id = "fieldPortAllowance",
                            name = "fieldPortAllowance",
                            value = new List<dynamic>() {
                               salaryCompensationPayload.FirstOrDefault(c => c.name == "futureFieldPortAllowance")?.value?.Count>0?
                                salaryCompensationPayload.FirstOrDefault(c => c.name == "futureFieldPortAllowance")?.value[0]:
                                salaryCompensationPayload.FirstOrDefault(c => c.name == "oldFieldPortAllowance")?.value?.Count>0?
                                salaryCompensationPayload.FirstOrDefault(c => c.name == "oldFieldPortAllowance")?.value[0]:0
                            }
                        });
                        temp.Add(new InitiateRequestDto
                        {
                            id = "distantLocationAllowance",
                            name = "distantLocationAllowance",
                            value = new List<dynamic>() {
                                salaryCompensationPayload.FirstOrDefault(c => c.name == "futureDistantLocationAllowance")?.value?.Count>0?
                                salaryCompensationPayload.FirstOrDefault(c => c.name == "futureDistantLocationAllowance")?.value[0]:
                                salaryCompensationPayload.FirstOrDefault(c => c.name == "oldDistantLocationAllowance")?.value?.Count>0?
                                salaryCompensationPayload.FirstOrDefault(c => c.name == "oldDistantLocationAllowance")?.value[0]:0
                            }
                        });
                        temp.Add(new InitiateRequestDto
                        {
                            id = "totalSalary",
                            name = "totalSalary",
                            value = new List<dynamic>() { salaryCompensationPayload.FirstOrDefault(c => c.name == "futureTotalSalary")?.value[0] }
                        });


                    }
                }
                return temp;
            }
            catch (Exception ex)
            {

                throw;
            }
        }
        public async Task<ServiceOutput> ExecuteActionExceptionalTransfer(ExecuteActionDto dto, string userEmail, Language languageCode)
        {
            try
            {
                //Validation Step (Check if user or delegated from users are assigned to this task)
                var isValid = await ValidateTaskOwner(userEmail, dto.BpmTaskId);
                if (!isValid)
                {
                    throw new Exception(languageCode == Language.En
                               ? "You don't have permission to take action on this task."
                               : "ليس لديك الصلاحيه لتنفيذ هذا الطلب");
                }

                var employeeData = new CacheEmployeeDto();
                if (!String.IsNullOrEmpty(userEmail) && userEmail.ToLower() == "diwan@zatca.gov.sa")
                {
                    //employee static data
                    employeeData = GetDiwanSystemDetails();
                }
                else
                {
                    employeeData = await GetEmployeeData(userEmail, languageCode);
                }
                employeeData.IsOwner = dto.IsOwner;

                var task = await _taskRepository.FirstOrDefaultAsync(a => a.BpmTaskId == dto.BpmTaskId, null,
                   src => src.Include(s => s.Request).Include(r => r.RequestPendingOn));
                var action = await _actionRepository.GetAsync(x => x.Id == dto.ActionId);
                var result = await UpdateTask(task, action, dto.Payload, employeeData);


                var additionalItem = new InitiateRequestDto();
                additionalItem.id = "additionalDataEditableLevel";
                additionalItem.name = "additionalDataEditableLevel";
                additionalItem.value = new List<dynamic>();
                additionalItem.value.Add(task.AdditionalDataEditableLevel);

                var exceptionaltransferRequest = await _emsExceptionalTransferRequestsDashboardsRepository.FirstOrDefaultAsync(x => x.RequestId == task.RequestId);

                var temp = dto.Payload.Payload.ToList();
                temp.Add(additionalItem);
                int additionalDataEditableLevel;
                if (int.TryParse(task.AdditionalDataEditableLevel, out additionalDataEditableLevel))
                {
                    if (action.ActionCode.Trim() == ActionEnum.Approve && additionalDataEditableLevel >= 9)
                    {
                        try
                        {
                            temp = await AddAdditionalDataToPayloadInExceptionalTransfer(dto, temp, additionalDataEditableLevel, task.RequestId, exceptionaltransferRequest);
                        }
                        catch (Exception ex)
                        {

                        }
                    }
                    else if (action.ActionCode.Trim() == ActionEnum.Approve && additionalDataEditableLevel == 5)
                    {
                        decimal oldSalary = 0;
                        decimal futureSalary = 0;
                        bool oldSalaParsed = Decimal.TryParse(dto.Payload?.Payload[33]?.value[0], out oldSalary);
                        bool futureSalaParsed = Decimal.TryParse(dto.Payload?.Payload[34]?.value[0], out futureSalary);

                        if (!oldSalaParsed || !futureSalaParsed)
                            return GetResponse(null, "EMS_TRANS_PROC_COMP_INV_INT_01", false);

                        if (exceptionaltransferRequest != null)
                        {
                            exceptionaltransferRequest.FinanicalImpact = oldSalary != futureSalary;
                            await _emsExceptionalTransferRequestsDashboardsRepository.UpdateAsync(exceptionaltransferRequest);
                            await _uow.CommitAsync();
                        }
                    }
                }
                dto.Payload.Payload = temp.ToArray();

                var prepareForm = PrepareForm(dto.Payload);
                var prepareFormToJson = JsonConvert.SerializeObject(prepareForm);

                if (result)
                {
                    if (task.AdditionalDataEditableLevel == "10")
                    {
                        var (res, messageCode) = await FireDomainEventsForExceptionalTransfer(action, task);
                        if (!res)
                            return GetResponse(null, messageCode, false);
                    }
                    await AddTaskAttachment(dto.Attachments, task.Id);
                    var completeTaskBody = new CompleteTaskBody
                    {
                        TaskId = dto.BpmTaskId,
                        ProcessId = task.BpmProcessId.ToString(),
                        ActionType = "Complete",
                        UserAction = action.ActionCode,
                        AssignTo = "",
                        CompletedBy = Regex.GetUserId(employeeData.CreatedByEmail),
                        NextApproval = dto.NextApproval ?? String.Empty,
                        UserComment = dto.UserComment,
                        payload = prepareFormToJson
                    };
                    var bpmResult = await _bpmRepository.CompleteTask(completeTaskBody, task.Request.RequestOrder, dto.Payload);
                    if (!bpmResult)
                        throw new Exception(languageCode == Language.En
                            ? "can't execute action from bpm side'"
                            : "لا يمكن تنفيذ هذا الاجراء");

                    task.IsCompleted = true;
                    task.CompletionDate = DateTime.UtcNow;
                    await _taskRepository.UpdateAsync(task);

                    await _uow.CommitAsync();
                    return GetResponse(null, "SUCCESS_15", true);
                }

                return GetResponse(null, "ERR_EMS_Internal_31", false);
            }
            catch (Exception ex)
            {
                _logger.LogError("Error At Execute Action On Exceptional Transfer Task", JsonConvert.SerializeObject(ex.Message));
                return GetResponse(null, "ERR_EMS_51", false);
            }
        }

        public async Task<ServiceOutput> ExecuteActionFillVacancy(ExecuteActionDto dto, string userEmail, Language languageCode)
        {
            try
            {
                //Validation Step (Check if user or delegated from users are assigned to this task)
                var isValid = await ValidateTaskOwner(userEmail, dto.BpmTaskId);
                if (!isValid)
                {
                    throw new Exception(languageCode == Language.En
                               ? "You don't have permission to take action on this task."
                               : "ليس لديك الصلاحيه لتنفيذ هذا الطلب");
                }

                var employeeData = new CacheEmployeeDto();
                if (!String.IsNullOrEmpty(userEmail) && userEmail.ToLower() == "diwan@zatca.gov.sa")
                {
                    //employee static data
                    employeeData = GetDiwanSystemDetails();
                }
                else
                {
                    employeeData = await GetEmployeeData(userEmail, languageCode);
                }
                employeeData.IsOwner = dto.IsOwner;

                var task = await _taskRepository.FirstOrDefaultAsync(a => a.BpmTaskId == dto.BpmTaskId, null,
                   src => src.Include(s => s.Request).Include(r => r.RequestPendingOn));
                var action = await _actionRepository.GetAsync(x => x.Id == dto.ActionId);
                //var result = await UpdateTask(task, action, dto.Payload, employeeData);


                var additionalItem = new InitiateRequestDto();
                additionalItem.id = "additionalDataEditableLevel";
                additionalItem.name = "additionalDataEditableLevel";
                additionalItem.value = new List<dynamic>();
                additionalItem.value.Add(task.AdditionalDataEditableLevel);

                var temp = dto.Payload.Payload.ToList();
                temp.Add(additionalItem);

                int additionalDataEditableLevel;
                var compensationFocalPoint = new InitiateRequestDto(); ;
                var selectedCand = new InitiateRequestDto(); ;

                if (int.TryParse(task.AdditionalDataEditableLevel, out additionalDataEditableLevel))
                {
                    //if (action.ActionCode.Trim() == ActionEnum.Approve && additionalDataEditableLevel == (int)FillVacancyRoleLevelEnum.MobilityDirector)
                    //{
                    //    var candidateEntity = _fillVacancyCandidateRepo.GetAll(x => x.RequestOrder == task.Request.RequestOrder && x.IsSelected == true).FirstNonDefault();
                    //    if (candidateEntity != null)
                    //    {
                    //        selectedCand.id = "SelectedEmployeeId";
                    //        selectedCand.name = "SelectedEmployeeId";
                    //        selectedCand.value = new List<dynamic>();
                    //        selectedCand.value.Add(candidateEntity.EmployeeId);
                    //        temp[1].value.Add(selectedCand);

                    //        dto.Payload?.Payload[1]?.value[0]["sectorCode"]. = candidateEntity.EmployeeId;
                    //    }
                    //}

                    if ((action.ActionCode.Trim() == ActionEnum.Approve && additionalDataEditableLevel == (int)FillVacancyRoleLevelEnum.MobilityDirector)
                        || (action.ActionCode.Trim() == ActionEnum.SendBack && additionalDataEditableLevel == (int)FillVacancyRoleLevelEnum.CompensationTeam))
                    {
                        var data = await _specialCircuTransferRequestInternalServices.GetByCriteria(
                            new MachMapReqDto
                            {
                                JobTitelId = "EMSHRBusinessPartner",
                                SectorId = dto.Payload?.Payload[1]?.value[0]["sectorCode"]
                            });
                        dto.NextApproval = data?.FocalPoint?.Id;
                        //compensationFocalPoint.id = "compensationFocalPoint";
                        //compensationFocalPoint.name = "compensationFocalPoint";
                        //compensationFocalPoint.value = new List<dynamic>();
                        //compensationFocalPoint.value.Add(data?.FocalPoint?.Id);
                        //temp[1].value.Add(compensationFocalPoint);
                    }
                    if ((action.ActionCode.Trim() == ActionEnum.Approve && additionalDataEditableLevel == (int)FillVacancyRoleLevelEnum.HRBusinessPartner)
                        || (action.ActionCode.Trim() == ActionEnum.SendBack && additionalDataEditableLevel == (int)FillVacancyRoleLevelEnum.CompensationDirector))
                    {
                        var data = await _specialCircuTransferRequestInternalServices.GetByCriteria(
                            new MachMapReqDto
                            {
                                JobTitelId = "EMSCompensation",
                                SectorId = dto.Payload?.Payload[1]?.value[0]["sectorCode"]
                            });
                        dto.NextApproval = data?.FocalPoint?.Id;
                        //var HRBusinessPartnerFocalPoint = new InitiateRequestDto(); ;
                        //HRBusinessPartnerFocalPoint.id = "HRBusinessPartnerFocalPoint";
                        //HRBusinessPartnerFocalPoint.name = "HRBusinessPartnerFocalPoint";
                        //HRBusinessPartnerFocalPoint.value = new List<dynamic>();
                        //HRBusinessPartnerFocalPoint.value.Add(data?.FocalPoint?.Id);
                        //temp[1].value.Add(HRBusinessPartnerFocalPoint);
                    }

                    var fillVacancyRequest = await _fillVacancyRepo.FirstOrDefaultAsync(x => x.RequestId == task.RequestId);
                    if (action.ActionCode.Trim() == ActionEnum.Approve && additionalDataEditableLevel == (int)FillVacancyRoleLevelEnum.CompensationTeam)
                    {
                        //decimal oldSalary = 0;
                        //decimal futureSalary = 0;
                        //bool oldSalaParsed = Decimal.TryParse(dto.Payload?.Payload[2]?.value[33]?.value[0], out oldSalary);
                        //bool futureSalaParsed = Decimal.TryParse(dto.Payload?.Payload[2].value[34]?.value[0], out futureSalary);

                        fillVacancyRequest.HasFinancialImpact = dto.Payload?.Payload[2].value[0];
                        await _fillVacancyRepo.UpdateAsync(fillVacancyRequest);
                        await _uow.CommitAsync();
                    }
                }

                dto.Payload.Payload = temp.ToArray();

                var prepareForm = PrepareForm(dto.Payload);
                var prepareFormToJson = JsonConvert.SerializeObject(prepareForm);



                await AddTaskAttachment(dto.Attachments, task.Id);
                var completeTaskBody = new CompleteTaskBody
                {
                    TaskId = dto.BpmTaskId,
                    ProcessId = task.BpmProcessId.ToString(),
                    ActionType = "Complete",
                    UserAction = action.ActionCode,
                    AssignTo = "",
                    CompletedBy = Regex.GetUserId(employeeData.CreatedByEmail),
                    NextApproval = dto.NextApproval ?? String.Empty,
                    UserComment = dto.UserComment,
                    payload = prepareFormToJson
                };
                var bpmResult = await _bpmRepository.CompleteTask(completeTaskBody, task.Request.RequestOrder, dto.Payload);
                if (!bpmResult)
                    throw new Exception(languageCode == Language.En
                        ? "can't execute action from bpm side'"
                        : "لا يمكن تنفيذ هذا الاجراء");
                var result = await UpdateTask(task, action, dto.Payload, employeeData);
                if (!result)
                    return GetResponse(false);
                task.IsCompleted = true;
                task.CompletionDate = DateTime.UtcNow;
                await _taskRepository.UpdateAsync(task);

                await _uow.CommitAsync();
                if (task.AdditionalDataEditableLevel == "10")
                {
                    //var (res, messageCode) = await FireDomainEventsForFillVacancy(action, task);
                    //if (!res)
                    //    return GetResponse(null, messageCode, false);
                }
                await UpdateFillVacancyStatus(task.Request.RequestOrder, action.ActionCode.Trim(), additionalDataEditableLevel);
                return GetResponse(true);
            }
            catch (Exception ex)
            {
                _logger.LogError("Error At Execute Action On Fill Vacancy Task", JsonConvert.SerializeObject(ex.Message));
                return GetResponse(null, "ERR_EMS_51", false);
            }
        }

        private async Task<bool> UpdateFillVacancyStatus(String ReqOrder, string Action, int Level)
        {
            int StatusId = 0;
            if (Action == ActionEnum.Reject)
            {
                StatusId = (int)FillVacancyStatusEnum.Rejected;
            }
            else if (Action == ActionEnum.Withdraw)
            {
                StatusId = (int)FillVacancyStatusEnum.Withdrawn;
            }
            else if (Action == ActionEnum.Close)
            {
                StatusId = (int)FillVacancyStatusEnum.Closed;
            }
            else if (Action == ActionEnum.Approve && Level == (int)FillVacancyRoleLevelEnum.MobilityTeam)
            {
                StatusId = (int)FillVacancyStatusEnum.UnderReview;
            }
            else if (Action == ActionEnum.Approve && Level == (int)FillVacancyRoleLevelEnum.Governor)
            {
                StatusId = (int)FillVacancyStatusEnum.Completed;
            }
            else if (Action == ActionEnum.Approve && Level == (int)FillVacancyRoleLevelEnum.MobilityDirector)
            {
                StatusId = (int)FillVacancyStatusEnum.InProgress;
            }
            await _fillVacancyService.UpdateEMSFillVacancyStatus(StatusId, ReqOrder);
            //var existEntity = await _fillVacancyRepo.FirstOrDefaultAsync(x => x.RequestOrder == ReqOrder);

            //if (existEntity != null)
            //{
            //    existEntity.StatusId = StatusId;
            //    await _fillVacancyRepo.UpdateAsync(existEntity);
            //}

            //var affectedRows = await _uow.CommitAsync();
            return true;
        }
        private async Task<List<InitiateRequestDto>> AddAdditionalDataToPayloadInRotationExtentionProcess(ExecuteActionDto dto, List<InitiateRequestDto> temp, int additionalDataEditableLevel, Guid requestId)
        {
            var newSalaryCompensationList = await GetPayrollAddtionalFormDataFromTask(new GetAddtionalFormDataFromTaskDto
            {
                AdditionalDataEditableLevel = ((int)RotationExtentionRoleLevelEnum.CompensationTeam).ToString(),
                AddtionalFormCode = "EMSRotationExtensionCompensationDataAdditionalForm",
                RequestId = requestId
            });

            var newSalaryCompensation = newSalaryCompensationList?.FirstOrDefault();
            if (newSalaryCompensation != null)
            {
                var salaryCompensation = JsonConvert.DeserializeObject<AddtionalFormDataFromTaskDto>(newSalaryCompensation.ToString());
                var salaryCompensationPayload = salaryCompensation.Payload;

                var oldTotalSalaryPayload = salaryCompensationPayload.FirstOrDefault(c => c.name == "oldTotalSalary")?.value?.Count > 0 ?
                                    salaryCompensationPayload.FirstOrDefault(c => c.name == "oldTotalSalary")?.value[0] : "0";

                var futureTotalSalaryPayload = salaryCompensationPayload.FirstOrDefault(c => c.name == "futureTotalSalary")?.value?.Count > 0 ?
                            salaryCompensationPayload.FirstOrDefault(c => c.name == "futureTotalSalary")?.value[0] : "0";

                decimal oldTotalSalary = 0;
                decimal futureTotalSalary = 0;
                Decimal.TryParse(oldTotalSalaryPayload, out oldTotalSalary);
                Decimal.TryParse(futureTotalSalaryPayload, out futureTotalSalary);

                bool hasFinancialImpact = futureTotalSalary != oldTotalSalary;
                //salaryCompensationPayload.FirstOrDefault(c => c.name == "isTotalSaleryChange")?.value?.Count > 0 ?
                //           Boolean.Parse(salaryCompensationPayload.FirstOrDefault(c => c.name == "isTotalSaleryChange")?.value[0]) :
                //           (Convert.ToInt64(oldBasicSalary?.Trim()) != Convert.ToInt64(futureBasicSalary?.Trim()));


                if (additionalDataEditableLevel >= (int)RotationExtentionRoleLevelEnum.Deputy_GovernorHC)
                {
                    if (additionalDataEditableLevel == (int)RotationExtentionRoleLevelEnum.Deputy_GovernorHC)
                    {
                        temp.Add(new InitiateRequestDto
                        {
                            id = "hasFinancialChange",
                            name = "hasFinancialChange",
                            value = new List<dynamic>() { hasFinancialImpact.ToString().ToLower() }
                        });
                    }

                    temp.Add(new InitiateRequestDto
                    {
                        id = "basicSalary",
                        name = "basicSalary",
                        value = new List<dynamic>() { salaryCompensationPayload.FirstOrDefault(c => c.name == "futureBasicSalary")?.value[0] }
                    });
                    temp.Add(new InitiateRequestDto
                    {
                        id = "transportationAllowance",
                        name = "transportationAllowance",
                        value = new List<dynamic>() {
                                salaryCompensationPayload.FirstOrDefault(c => c.name == "futureTransportationAllowance")?.value?.Count>0?
                                salaryCompensationPayload.FirstOrDefault(c => c.name == "futureTransportationAllowance")?.value[0]:
                                salaryCompensationPayload.FirstOrDefault(c => c.name == "oldTransportationAllowance")?.value?.Count>0?
                                salaryCompensationPayload.FirstOrDefault(c => c.name == "oldTransportationAllowance")?.value[0]:0
                            }
                    });
                    temp.Add(new InitiateRequestDto
                    {
                        id = "domesticAllowance",
                        name = "domesticAllowance",
                        value = new List<dynamic>() {
                               salaryCompensationPayload.FirstOrDefault(c => c.name == "futureHousingAllowance")?.value?.Count>0?
                                salaryCompensationPayload.FirstOrDefault(c => c.name == "futureHousingAllowance")?.value[0]:
                                salaryCompensationPayload.FirstOrDefault(c => c.name == "oldHousingAllowance")?.value?.Count>0?
                                salaryCompensationPayload.FirstOrDefault(c => c.name == "oldHousingAllowance")?.value[0]:0
                            }
                    });
                    temp.Add(new InitiateRequestDto
                    {
                        id = "housingAllowance",
                        name = "housingAllowance",
                        value = new List<dynamic>() { salaryCompensationPayload.FirstOrDefault(c => c.name == "futureHousingAllowance")?.value[0] }
                    });
                    temp.Add(new InitiateRequestDto
                    {
                        id = "k-9",
                        name = "k-9",
                        value = new List<dynamic>() {
                                salaryCompensationPayload.FirstOrDefault(c => c.name == "futureK9")?.value?.Count>0?
                                salaryCompensationPayload.FirstOrDefault(c => c.name == "futureK9")?.value[0]:
                                salaryCompensationPayload.FirstOrDefault(c => c.name == "oldK9")?.value?.Count>0?
                                salaryCompensationPayload.FirstOrDefault(c => c.name == "oldK9")?.value[0]:0
                            }
                    });
                    temp.Add(new InitiateRequestDto
                    {
                        id = "fieldPortAllowance",
                        name = "fieldPortAllowance",
                        value = new List<dynamic>() {
                               salaryCompensationPayload.FirstOrDefault(c => c.name == "futureFieldPortAllowance")?.value?.Count>0?
                                salaryCompensationPayload.FirstOrDefault(c => c.name == "futureFieldPortAllowance")?.value[0]:
                                salaryCompensationPayload.FirstOrDefault(c => c.name == "oldFieldPortAllowance")?.value?.Count>0?
                                salaryCompensationPayload.FirstOrDefault(c => c.name == "oldFieldPortAllowance")?.value[0]:0
                            }
                    });
                    temp.Add(new InitiateRequestDto
                    {
                        id = "distantLocationAllowance",
                        name = "distantLocationAllowance",
                        value = new List<dynamic>() {
                                salaryCompensationPayload.FirstOrDefault(c => c.name == "futureDistantLocationAllowance")?.value?.Count>0?
                                salaryCompensationPayload.FirstOrDefault(c => c.name == "futureDistantLocationAllowance")?.value[0]:
                                salaryCompensationPayload.FirstOrDefault(c => c.name == "oldDistantLocationAllowance")?.value?.Count>0?
                                salaryCompensationPayload.FirstOrDefault(c => c.name == "oldDistantLocationAllowance")?.value[0]:0
                            }
                    });
                    temp.Add(new InitiateRequestDto
                    {
                        id = "totalSalary",
                        name = "totalSalary",
                        value = new List<dynamic>() { salaryCompensationPayload.FirstOrDefault(c => c.name == "futureTotalSalary")?.value[0] }
                    });

                    #region HR
                    //var hrUpdatedDataList = await GetPayrollAddtionalFormDataFromTask(new GetAddtionalFormDataFromTaskDto
                    //{
                    //    AdditionalDataEditableLevel = ((int)RotationExtentionRoleLevelEnum.HRBusinessPartner).ToString(),
                    //    AddtionalFormCode = "EMSMovingEmployeeAdditionalForm1",
                    //    RequestId = requestId
                    //});
                    //var hrUpdatedData = hrUpdatedDataList?.FirstOrDefault();
                    //var _hrUpdatedData = JsonConvert.DeserializeObject<AddtionalFormDataFromTaskDto>(hrUpdatedData.ToString());
                    //var hrUpdatedDataPayload = _hrUpdatedData.Payload;

                    //VacancyJobInfo newJobInfo = await _emsRepository.GetJobInfoByPositionId(hrUpdatedDataPayload.FirstOrDefault(c => c.name == "jobCode")?.value[0]);

                    //if (newJobInfo != null)
                    //{
                    //    temp.Add(new InitiateRequestDto
                    //    {
                    //        id = "newPosition",
                    //        name = "newPosition",
                    //        value = new List<dynamic>() { newJobInfo.PositionId }
                    //    });
                    //    temp.Add(new InitiateRequestDto
                    //    {
                    //        id = "locationId ",
                    //        name = "locationId ",
                    //        value = new List<dynamic>() { newJobInfo.LocationId }
                    //    });
                    //    temp.Add(new InitiateRequestDto
                    //    {
                    //        id = "businessUnitId",
                    //        name = "businessUnitId",
                    //        value = new List<dynamic>() { newJobInfo.SectorId }
                    //    });
                    //    temp.Add(new InitiateRequestDto
                    //    {
                    //        id = "divisionId",
                    //        name = "divisionId",
                    //        value = new List<dynamic>() { newJobInfo.DivisionId }
                    //    });
                    //    temp.Add(new InitiateRequestDto
                    //    {
                    //        id = "departmentId",
                    //        name = "departmentId",
                    //        value = new List<dynamic>() { newJobInfo.DepartmentId }
                    //    });
                    //    temp.Add(new InitiateRequestDto
                    //    {
                    //        id = "sectionId",
                    //        name = "sectionId",
                    //        value = new List<dynamic>() { newJobInfo.SectionId }
                    //    });
                    //    temp.Add(new InitiateRequestDto
                    //    {
                    //        id = "managerID",
                    //        name = "managerID",
                    //        value = new List<dynamic>() { newJobInfo.ManagerId }
                    //    });
                    //    temp.Add(new InitiateRequestDto
                    //    {
                    //        id = "effectiveDate",
                    //        name = "effectiveDate",
                    //        value = new List<dynamic>() { hrUpdatedDataPayload.FirstOrDefault(c => c.name == "effectiveDate")?.value[0] }
                    //    });
                    //    temp.Add(new InitiateRequestDto
                    //    {
                    //        id = "grade",
                    //        name = "grade",
                    //        value = new List<dynamic>() { newJobInfo.GradeEn }
                    //    });

                    //}
                    #endregion

                    _logger.LogInformation($"Rotation Extension Payload {JsonConvert.SerializeObject(temp)}");
                }
            }
            return temp;
        }

        private CacheEmployeeDto GetDiwanSystemDetails()
        {
            return new CacheEmployeeDto()
            {
                CreatedByDepartmentNameAr = _configuration["SystemTaskData:TaskOnUserDepartmentNameAr"],
                CreatedByDepartmentNameEn = _configuration["SystemTaskData:TaskOnUserDepartmentNameEN"],
                CreatedByEmail = _configuration["SystemTaskData:TaskOnUserEmail"],
                CreatedByJobTitleAr = _configuration["SystemTaskData:TaskOnUserJobTitleAr"],
                CreatedByJobTitleEn = _configuration["SystemTaskData:TaskOnUserJobTitleEn"],
                CreatedByNameAr = _configuration["SystemTaskData:TaskOnUserNameAr"],
                CreatedByNameEn = _configuration["SystemTaskData:TaskOnUserNameEn"],
                CreatedByPersonId = "diwansystem",
                CreatedByEmployeeNumber = "diwansystem",
                //IsOwner = false
            };
        }

        private bool CheckTaskUpdatedFromBpm(string personId, string employeeId)
        {
            if (!String.IsNullOrEmpty(personId) && personId == "diwansystem" && !String.IsNullOrEmpty(employeeId) && employeeId == "diwansystem")
            {
                return true;
            }

            return false;
        }
        public async Task<ServiceOutput> ExecuteActionRotationExtentionProcess(ExecuteActionDto dto, string userEmail, Language languageCode)
        {
            try
            {
                //Validation Step (Check if user or delegated from users are assigned to this task)
                var isValid = await ValidateTaskOwner(userEmail, dto.BpmTaskId);
                if (!isValid)
                {
                    throw new Exception(languageCode == Language.En
                               ? "You don't have permission to take action on this task."
                               : "ليس لديك الصلاحيه لتنفيذ هذا الطلب");
                }

                var employeeData = new CacheEmployeeDto();
                if (!String.IsNullOrEmpty(userEmail) && userEmail.ToLower() == "diwan@zatca.gov.sa")
                {
                    //employee static data
                    employeeData = GetDiwanSystemDetails();
                }
                else
                {
                    employeeData = await GetEmployeeData(userEmail, languageCode);
                }
                employeeData.IsOwner = dto.IsOwner;

                var task = await _taskRepository.FirstOrDefaultAsync(a => a.BpmTaskId == dto.BpmTaskId, null,
                   src => src.Include(s => s.Request).Include(r => r.RequestPendingOn));
                var action = await _actionRepository.GetAsync(x => x.Id == dto.ActionId);

                var additionalItem = new InitiateRequestDto();
                additionalItem.id = "additionalDataEditableLevel";
                additionalItem.name = "additionalDataEditableLevel";
                additionalItem.value = new List<dynamic>();
                additionalItem.value.Add(task.AdditionalDataEditableLevel);
                var temp = dto.Payload.Payload.ToList();
                temp.Add(additionalItem);

                int additionalDataEditableLevel;
                if (int.TryParse(task.AdditionalDataEditableLevel, out additionalDataEditableLevel))
                {
                    // string employeeId = dto.Payload.Payload[1].value[0]["employeeId"];
                    //string sectorId = string.Empty, transferType = string.Empty;
                    //if (dto.Payload?.Payload[1]?.value?.Count > 1)
                    //{
                    //    sectorId = dto.Payload?.Payload[1]?.value[1]["sectorId"];
                    //    transferType = dto.Payload?.Payload[1]?.value[2]["transferType"];
                    //}

                    //if (action.ActionCode.Trim() == ActionEnum.Approve && (additionalDataEditableLevel == (int)RotationExtentionRoleLevelEnum.ODDirector || (additionalDataEditableLevel == (int)RotationExtentionRoleLevelEnum.SecondManager && transferType?.Trim() == "RelocateWithVacancy"))
                    //    || (action.ActionCode.Trim() == ActionEnum.SendBack && additionalDataEditableLevel == (int)RotationExtentionRoleLevelEnum.DirectorHRBP))
                    //{
                    //    var data = await _specialCircuTransferRequestInternalServices.GetByCriteria(
                    //        new MachMapReqDto
                    //        {
                    //            JobTitelId = "EMSHRBusinessPartner",
                    //            SectorId = sectorId
                    //        });
                    //    //dto.NextApproval = data?.FocalPoint?.Id;
                    //}
                    if (action.ActionCode.Trim() == ActionEnum.Approve && additionalDataEditableLevel >= (int)RotationExtentionRoleLevelEnum.Deputy_GovernorHC)
                    {
                        temp = await AddAdditionalDataToPayloadInRotationExtentionProcess(dto, temp, additionalDataEditableLevel, task.RequestId);
                    }
                }

                dto.Payload.Payload = temp.ToArray();

                var result = await UpdateTask(task, action, dto.Payload, employeeData);

                var prepareForm = PrepareForm(dto.Payload);
                var prepareFormToJson = JsonConvert.SerializeObject(prepareForm);

                if (result)
                {
                    await AddTaskAttachment(dto.Attachments, task.Id);
                    var completeTaskBody = new CompleteTaskBody
                    {
                        TaskId = dto.BpmTaskId,
                        ProcessId = task.BpmProcessId.ToString(),
                        ActionType = "Complete",
                        UserAction = action.ActionCode,
                        AssignTo = "",
                        CompletedBy = Regex.GetUserId(employeeData.CreatedByEmail),
                        NextApproval = dto.NextApproval ?? String.Empty,
                        UserComment = dto.UserComment,
                        payload = prepareFormToJson
                    };
                    var bpmResult = await _bpmRepository.CompleteTask(completeTaskBody, task.Request.RequestOrder, dto.Payload);
                    if (!bpmResult)
                        throw new Exception(languageCode == Language.En
                            ? "can't execute action from bpm side'"
                            : "لا يمكن تنفيذ هذا الاجراء");

                    task.IsCompleted = true;
                    task.CompletionDate = DateTime.UtcNow;
                    await _taskRepository.UpdateAsync(task);

                    await _uow.CommitAsync();
                    return GetResponse(true);
                }

                return GetResponse(false);
            }
            catch (Exception ex)
            {
                _logger.LogError("Error At Execute Action On Rotation Extention Task", JsonConvert.SerializeObject(ex.Message));
                return GetResponse(null, "ERR_EMS_51", false);
            }            
        }

        public async Task<ServiceOutput> GetPreviousActionsForJobOffer(string FormCode, string From, string To, string Language, string RequestNUmber)
        {
            var completedTasks = await _taskRepository.FindAllAsync(x => (x.Request.FormCode == "JobOfferAcceptanceForm")
         && (!string.IsNullOrWhiteSpace(RequestNUmber) ? x.Request.RequestOrder == RequestNUmber : true)
         && (!string.IsNullOrWhiteSpace(From) ? x.Request.CreatedDate.Date >= Convert.ToDateTime(From).Date : true)
         && (!string.IsNullOrWhiteSpace(To) ? x.Request.CreatedDate.Date <= Convert.ToDateTime(To).Date : true)
         ,
              include:
              src => src.Include(ta => ta.Attachments)
                  .Include(ta => ta.TakenAction)
                  .Include(p => p.RequestPendingOn)
                  .Include(P => P.Request)
                  .Include(P => P.Request.Status));
            if (Language.ToLower() == "en")
            {
                var taskDtos = _mapper.Map<IEnumerable<Task>, IEnumerable<LogReportDto>>(completedTasks).ToList();
                foreach (var item in taskDtos)
                {
                    if (item.CreatedDate != null)
                        item.CreatedDate = item.CreatedDate.ToLocalTime();

                    if (item.CompletionDate != null)
                    {
                        if (item.CompletionDate.ToString().Contains("1/1/0001"))
                        {
                            item.CompletionDate = null;
                        }
                        else
                        {
                            item.CompletionDate = item.CompletionDate.Value.ToLocalTime();

                        }
                    }

                    if (item.TakenAction == null)
                    {
                        item.TakenAction = new ActionDto() { ActionTakenLabel = "InProgress" };
                    }
                }
                return GetResponse(taskDtos.OrderBy(x => x.CompletionDate).ToList());

            }
            else
            {
                var taskDtos = _mapper.Map<IEnumerable<Task>, IEnumerable<LogReportArDto>>(completedTasks).ToList();
                foreach (var item in taskDtos)
                {


                    if (item.CreatedDate != null)
                        item.CreatedDate = item.CreatedDate.ToLocalTime();

                    if (item.CompletionDate != null)
                    {
                        if (item.CompletionDate.ToString().Contains("1/1/0001"))
                        {
                            item.CompletionDate = null;
                        }
                        else
                        {
                            item.CompletionDate = item.CompletionDate.Value.ToLocalTime();

                        }
                    }
                    if (item.TakenAction == null)
                    {
                        item.TakenAction = new ActionDto() { ActionTakenLabel = "قيد التنفيذ" };
                    }
                }
                return GetResponse(taskDtos.OrderBy(x => x.CompletionDate).ToList());

            }
        }

        public async Task<ServiceOutput> GetBpmTasksBasedOnRequesterOrder(List<string> RequesterOrders)
        {
            var BPMTasksId = new List<string>();
            foreach (var ReqOrder in RequesterOrders)
            {
                var request = await _requestRepository.FirstOrDefaultAsync(x => x.RequestOrder == ReqOrder);
                if (request != null)
                {
                    var Task = await _taskRepository.FirstOrDefaultAsync(x => x.RequestId == request.Id && x.IsCompleted == false);
                    if (Task != null)
                    {
                        BPMTasksId.Add(Task.BpmTaskId);
                    }
                }
            }

            return GetResponse(BPMTasksId);
        }
        #endregion


        public async Task<ServiceOutput> ExecuteActionHandOver(ExecuteActionDto dto, string userEmail, Language languageCode)
        {
            try
            {
                //Validation Step (Check if user or delegated from users are assigned to this task)
                var isValid = await ValidateTaskOwner(userEmail, dto.BpmTaskId);
                if (!isValid)
                {
                    throw new Exception(languageCode == Language.En
                               ? "You don't have permission to take action on this task."
                               : "ليس لديك الصلاحيه لتنفيذ هذا الطلب");
                }

                var employeeData = new CacheEmployeeDto();
                if (!String.IsNullOrEmpty(userEmail) && userEmail.ToLower() == "diwan@zatca.gov.sa")
                {
                    //employee static data
                    employeeData = GetDiwanSystemDetails();
                }
                else
                {
                    employeeData = await GetEmployeeData(userEmail, languageCode);
                }
                employeeData.IsOwner = dto.IsOwner;

                var task = await _taskRepository.GetAsync(a => a.BpmTaskId == dto.BpmTaskId, a => a.Request);

                var action = await _actionRepository.GetAsync(x => x.Id == dto.ActionId);

                var additionalItem = new InitiateRequestDto();
                additionalItem.id = "additionalDataEditableLevel";
                additionalItem.name = "additionalDataEditableLevel";
                additionalItem.value = new List<dynamic>();
                additionalItem.value.Add(task.AdditionalDataEditableLevel);

                var temp = dto.Payload.Payload.ToList();
                temp.Add(additionalItem);

                dto.Payload.Payload = temp.ToArray();

                var prepareForm = PrepareForm(dto.Payload);
                var prepareFormToJson = JsonConvert.SerializeObject(prepareForm);
                await AddTaskAttachment(dto.Attachments, task.Id);

                var completeTaskBody = new CompleteTaskBody
                {
                    TaskId = dto.BpmTaskId,
                    ProcessId = task.BpmProcessId.ToString(),
                    ActionType = "Complete",
                    UserAction = action.ActionCode,
                    AssignTo = "",
                    CompletedBy = String.IsNullOrEmpty(employeeData.CreatedByEmail) ? "" : Regex.GetUserId(employeeData.CreatedByEmail),
                    NextApproval = dto.NextApproval,
                    UserComment = dto.Payload?.Comment,
                    payload = prepareFormToJson
                };

                var bpmResult = await _bpmRepository.CompleteTask(completeTaskBody, task.Request.RequestOrder, dto.Payload);

                if (!bpmResult)
                {
                    throw new Exception(languageCode == Language.En
                            ? "can't execute action from bpm side'"
                            : "لا يمكن تنفيذ هذا الاجراء");
                }
                else
                {
                    var result = await UpdateTask(task, action, dto.Payload, employeeData);
                    if (!result)
                        return GetResponse(false);
                }

                task.IsCompleted = true;
                task.CompletionDate = DateTime.UtcNow;
                await _taskRepository.UpdateAsync(task);
                await _uow.CommitAsync();


                return GetResponse(true);
            }
            catch (Exception ex)
            {
                _logger.LogError("Error At Execute Action On HandOver Task", JsonConvert.SerializeObject(ex.Message));
                return GetResponse(null, "ERR_EMS_51", false);
            }           
        }

    }
}
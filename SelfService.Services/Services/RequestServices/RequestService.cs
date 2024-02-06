using AutoMapper;
using DocumentFormat.OpenXml.Office2010.Excel;
using DocumentFormat.OpenXml.Spreadsheet;
using DocumentFormat.OpenXml.Wordprocessing;
using LinqKit;
using Microsoft.DotNet.PlatformAbstractions;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using RestSharp;
using SelfService.Domain.Abstraction;
using SelfService.Domain.DomainEvents;
using SelfService.Domain.DTO;
using SelfService.Domain.DTO.BpmDto.Request.RequestDtos;
using SelfService.Domain.DTO.UserDetails;
using SelfService.Domain.Enum;
using SelfService.Domain.Helpers;
using SelfService.Domain.IntegrationUrls;
using SelfService.Entities.Consts;
using SelfService.Entities.Entities;
using SelfService.Entities.Enum;
using SelfService.Integration.Helpers.RestSharp;
using SelfService.Integration.Repositories.BpmRepository;
using SelfService.Integration.Repositories.BpmRepository.Dtos.Dashboard;
using SelfService.Integration.Repositories.BpmRepository.Dtos.GetMyTasks;
using SelfService.Integration.Repositories.BpmRepository.Dtos.InitiateRequest;
using SelfService.Integration.Repositories.BpmRepository.Dtos.ReopenRequest;
using SelfService.Integration.Repositories.BpmRepository.Dtos.TerminateProcess;
using SelfService.Integration.Repositories.EMSRepository;
using SelfService.Integration.Repositories.FileRepository;
using SelfService.Integration.Repositories.FileRepository.Dtos;
using SelfService.Integration.Repositories.FormRepository;
using SelfService.Integration.Repositories.FormRepository.Dtos.FormView;
using SelfService.Integration.Repositories.OracleRepository;
using SelfService.Integration.Repositories.OracleRepository.Dtos.SpecialCircumstancesTransferRequest;
using SelfService.Integration.Repositories.NotificationRepository;
using SelfService.Integration.Repositories.UserRepository.Dtos;
using SelfService.Services.Common.Dtos;
using SelfService.Services.Helpers.DateHelper;
using SelfService.Services.InternalServices.SpecialCircuTransferRequestInternalServices;
using SelfService.Services.InternalServices.TemporaryAssignmentService;
using SelfService.Services.Helpers.InputValidators;
using SelfService.Services.Profiler.MappingProfiles;
using SelfService.Services.Services.EMS.Enum;
using SelfService.Services.Services.JobApplication.DomainEvents.JobApplicationCreated;
using SelfService.Services.Services.GSTCService;
using SelfService.Services.Services.RequestCommentsService.Dto;
using SelfService.Services.Services.RequestServices.Dto;
using SelfService.Services.Services.RequestServices.Dto.Bpm;
using SelfService.Services.Services.SelfServicesService.Dto;
using SelfService.Services.Services.SavingDeductionActionsService;
using SelfService.Services.Services.SavingDeductionService;
using SelfService.Services.Services.SavingDeductionService.Dto;
using SelfService.Services.Services.SelfServicesService.Validators;
using SelfService.Services.Services.TasksService;
using SelfService.Services.Services.TasksService.Dto;
using SelfService.Services.Services.TrainingBudgetService;
using SelfService.Services.Services.UserServices;
using SelfService.Services.Validation.SelfService;
using ServiceStack;
using System;
using System.Collections.Generic;
using System.Dynamic;
using System.Globalization;
using System.Linq;
using System.Linq.Expressions;
using System.Net;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using Youxel.BaseServices;
using Youxel.BaseServices.Models;
using Youxel.BusinessMessages;
using Youxel.Dtos;
using Youxel.Dtos.RequestAndResponse;
using Youxel.Entities;
using Youxel.EntityFramework;
using Youxel.Exceptions;
using Youxel.Helpers.Regex;
using Action = SelfService.Domain.Enum.Action;
using DashboardCategorizedResponse = SelfService.Integration.Repositories.BpmRepository.Dtos.Dashboard.DashboardCategorizedResponse;
using DashboardRequestsBody = SelfService.Integration.Repositories.BpmRepository.Dtos.Dashboard.DashboardRequestsBody;
using Task = SelfService.Entities.Entities.Task;
using System.ComponentModel.DataAnnotations;
using SelfService.Services.Services.ExternalDataSharingService;
using SelfService.Services.Services.ExternalDataSharingService.Dto;
using MoreLinq;
using SelfService.Services.Services.EMSReport;
using SelfService.Domain.DTO.EmsReport;
using SelfService.Integration.Repositories.EMSRepository.Dtos.Responses;
using SelfService.Services.Services.EMS.Dto;
using System.Runtime.Remoting;
using DocumentFormat.OpenXml.Presentation;
using SelfService.Services.Services.EMSFillVacancyService;
using SelfService.Domain.DTO.EMSFillVacancy;
using SelfService.Integration.Repositories.BpmCandidatesFillingVacancy;
using SelfService.Services.Services.SpecialCircuTransferRequestService.Dto;
using Microsoft.AspNetCore.Mvc;
using Dapper;
using Microsoft.Data.SqlClient;
using System.Data;
using DocumentFormat.OpenXml.EMMA;
using SelfService.Services.Services.EMSFillVacancy.Enum;
using SelfService.Services.InternalServices.EMSRotationRequestInternalService;
using SelfService.Services.Services.FireForgetRepositoryHandlerService;
using SelfService.Services.InternalServices.EMSRotationRequestInternalService.Dto;
using SelfService.Services.Services.EMSRotationRequestService.Dto;
using System.Net.Mail;
using SelfService.Integration.Repositories.BpmRepository.Dtos.ValidateTaskOwner;
using SelfService.Services.Services.DelegationsService;
using FluentValidation.Results;
using MediatR.Pipeline;
using SelfService.Services.Services.SeizureService;

namespace SelfService.Services.Services.RequestServices
{
    public class RequestService : ServiceResponse, IRequestService
    {
        public RequestService(IMapper mapper, IUserCacheService userCacheService, IUnitOfWork unitOfWork,
            IRequestValidationService requestValidationService,
            ILogger<RequestService> logger, IConfiguration configuration, IBpmRepository bpmRepository,
            IFormRepository formRepository, MicroServicesUrls microServicesUrls, IFileRepository fileRepository,
            ITasksService tasksService, IRestSharpContainer restSharpContainer, IRequestServiceValidator serviceValidator
            , IOracleRepository oracleRepository
            , ISpecialCircuTransferRequestInternalServices specialCircuTransferRequestInternalServices,
            IAdminDashboardRequestRepository adminDashboardRequestRepository, IJobApplicationRepository jobApplicationRepository, IEMSRepository emsRepository,
            IGeneralSettingsConfigRepository generalSettingsConfigRepository, IDomainEventManager domainEventManager, ISelfServiceValidation selfServiceValidation
            , ITrainingBudgetService trainingBudgetService, ISavingDeductionService savingDeductionService, ISavingDeductionActionService savingDeductionActionService, INotificationRepository notificationRepository, IExternalDataSharingService externalDataSharingService,
            IEMSReportService eMSReportService, IDelegationsService delegationsService,
            ITemporaryAssignmentInternalService temporaryAssignmentInternalService,
            IEMSFillVacancyService fillVacancyService, ISeizureService seizureService,
            IEMSTransferProcessDashboardRepositoy eMSTransferProcessDashboardRepositoy,
            IEMSExceptionalTransferRequestsDashboardsRepository eMSExceptionalTransferRequestsDashboardsRepository,
            IEMSRotationRequestInternalService emsRotationRequestInternalService, IGSTCService gstcService, IFireForgetRepositoryHandler fireForgetRepositoryHandler, IEMSRotationRequestRepository emsRotationRequestRepository
            , IEMSRotationCandidateDestinationRepository emsRotationCandidateDestinationRepository, IEmployeeProfileRepository employeeProfileRepository)

        {
            _uow = unitOfWork;
            this.requestValidationService = requestValidationService;
            _mapper = mapper;
            _userCacheService = userCacheService;
            _logger = logger;
            _configuration = configuration;
            _domainEventManager = domainEventManager;
            this.selfServiceValidation = selfServiceValidation;
            _serviceRepository = _uow.GetRepository<IServiceRepository>();
            _requestRepository = _uow.GetRepository<IIRequestRepository>();
            _seizureRepository = _uow.GetRepository<ISeizureRepository>();
            _requestMonitorRepository = _uow.GetRepository<IRequestMonitorRepository>();
            _taskRepository = _uow.GetRepository<ITaskRepository>();
            _statusRepository = _uow.GetRepository<IStatusRepository>();
            _pendingOnRepository = _uow.GetRepository<IPendingOnRepository>();
            _actionRepository = _uow.GetRepository<IActionRepository>();
            _jobVaccancyRepository = _uow.GetRepository<IJobVacancyRepository>();
            _bpmRepository = bpmRepository;
            _formRepository = formRepository;
            _microServicesUrls = microServicesUrls;
            _fileRepository = fileRepository;
            _tasksService = tasksService;
            _language = Thread.CurrentThread.CurrentCulture.TwoLetterISOLanguageName == "en"
                ? Language.En
                : Language.Ar;
            _restSharpContainer = restSharpContainer;
            _serviceValidator = serviceValidator;
            _trainingBudgetService = trainingBudgetService;
            _oracleRepository = oracleRepository;
            _specialCircuTransferRequestInternalServices = specialCircuTransferRequestInternalServices;
            _emsRepository = emsRepository;
            _generalSettingsConfigRepository = generalSettingsConfigRepository;
            _adminDashboardRequestRepository = _uow.GetRepository<IAdminDashboardRequestRepository>();
            _jobApplicationRepository = _uow.GetRepository<IJobApplicationRepository>(); ;
            _savingDeductionService = savingDeductionService;
            _savingDeductionActionService = savingDeductionActionService;
            _notificationRepository = notificationRepository;
            _externalDataSharingService = externalDataSharingService;
            _temporaryAssignmentInternalService = temporaryAssignmentInternalService;
            _taskActionRepository = unitOfWork.GetRepository<IRepository<TaskAction>>();
            _eMSReportService = eMSReportService;
            _fillVacancyService = fillVacancyService;
            _eMSTransferProcessDashboardRepositoy = eMSTransferProcessDashboardRepositoy;
            _eMSExceptionalTransferRequestsDashboardsRepository = eMSExceptionalTransferRequestsDashboardsRepository;
            _emsRotationRequestInternalService = emsRotationRequestInternalService;
            _gstcService = gstcService;
            _fireForgetRepositoryHandler = fireForgetRepositoryHandler;
            _emsRotationRequestRepository = emsRotationRequestRepository;
            _emsRotationCandidateDestinationRepository = emsRotationCandidateDestinationRepository;
            _employeeProfileRepository = employeeProfileRepository;
            _delegationsService = delegationsService;
            _seizureService = seizureService;
        }

        #region private fields

        private readonly ITaskRepository _taskRepository;
        private readonly IIRequestRepository _requestRepository;
        private readonly ISeizureRepository _seizureRepository;
        private readonly ISeizureService _seizureService;
        private readonly IRequestMonitorRepository _requestMonitorRepository;
        private readonly IStatusRepository _statusRepository;
        private readonly IPendingOnRepository _pendingOnRepository;
        private readonly IServiceRepository _serviceRepository;
        private readonly IActionRepository _actionRepository;
        private readonly IMapper _mapper;
        private readonly ILogger _logger;
        private readonly IUserCacheService _userCacheService;
        private readonly IUnitOfWork _uow;
        private readonly IRequestValidationService requestValidationService;
        private readonly IDomainEventManager _domainEventManager;
        private readonly ISelfServiceValidation selfServiceValidation;
        private readonly IConfiguration _configuration;
        private readonly IBpmRepository _bpmRepository;
        private readonly IFormRepository _formRepository;
        private readonly MicroServicesUrls _microServicesUrls;
        private readonly IFileRepository _fileRepository;
        private readonly Language _language;
        private readonly ITasksService _tasksService;
        private readonly IRestSharpContainer _restSharpContainer;
        private readonly IRequestServiceValidator _serviceValidator;
        private readonly ITrainingBudgetService _trainingBudgetService;
        private readonly IOracleRepository _oracleRepository;
        private readonly ISpecialCircuTransferRequestInternalServices _specialCircuTransferRequestInternalServices;
        private readonly IEMSRepository _emsRepository;
        private readonly IGeneralSettingsConfigRepository _generalSettingsConfigRepository;
        private readonly IAdminDashboardRequestRepository _adminDashboardRequestRepository;
        private readonly IJobApplicationRepository _jobApplicationRepository;
        private readonly IJobVacancyRepository _jobVaccancyRepository;
        private readonly ISavingDeductionService _savingDeductionService;
        private readonly ISavingDeductionActionService _savingDeductionActionService;
        private readonly INotificationRepository _notificationRepository;
        private readonly IExternalDataSharingService _externalDataSharingService;
        private readonly ITemporaryAssignmentInternalService _temporaryAssignmentInternalService;
        private readonly IRepository<TaskAction> _taskActionRepository;
        private readonly IEMSReportService _eMSReportService;
        private readonly IEMSFillVacancyService _fillVacancyService;
        private readonly IEMSTransferProcessDashboardRepositoy _eMSTransferProcessDashboardRepositoy;
        private readonly IEMSExceptionalTransferRequestsDashboardsRepository _eMSExceptionalTransferRequestsDashboardsRepository;
        private readonly IEMSRotationRequestInternalService _emsRotationRequestInternalService;
        private readonly IGSTCService _gstcService;
        private readonly IFireForgetRepositoryHandler _fireForgetRepositoryHandler;
        private readonly IEMSRotationRequestRepository _emsRotationRequestRepository;
        private readonly IEMSRotationCandidateDestinationRepository _emsRotationCandidateDestinationRepository;
        private readonly IEmployeeProfileRepository _employeeProfileRepository;
        private readonly IDelegationsService _delegationsService;
        #endregion


        #region Public Methods

        ///// <summary>
        /////     Get My Requests
        ///// </summary>
        ///// <param name = "filter" ></ param >
        ///// < param name="userEmail"></param>
        ///// <returns></returns>
        //public async Task<ServiceOutput> GetAllPagedAsync(BaseParam<RequestFilter> filter, string userEmail)
        //{

        //    var limit = filter.PageSize;
        //    var offset = --filter.PageNumber * filter.PageSize;
        //    //var query = await _requestRepository.FindPagedAsync(PredicateBuilderFunction(filter.Filter, userEmail),
        //    //    offset, limit, filter.OrderByValue,
        //    //    src =>
        //    //        src.Include(s => s.Status)
        //    //            .Include(p => p.RequestPendingOn)
        //    //            .Include(sr => sr.Service)
        //    //            .Include(t => t.Tasks));
        //    var isServiceParent = false;
        //    if (filter?.Filter?.ServiceId != Guid.Empty && filter?.Filter?.ServiceId != null)
        //    {
        //        var serviceObj = await _serviceRepository.FindAsync(filter.Filter.ServiceId);
        //        if (serviceObj != null && serviceObj.HasSubService)
        //        {
        //            isServiceParent = true;
        //        }
        //    }


        //    var predicate = PredicateBuilderFunction(filter.Filter, userEmail, isServiceParent);

        //    var query = await _requestRepository.FindPagedSelectAsync(x => new RequestPagedList
        //    {
        //        ItRequestId = x.ItRequestId,
        //        LeaveRequestId = x.LeaveRequestId,
        //        IsCompleted = x.IsCompleted.Value,
        //        IsRequestAgain = x.Service.IsRequestAgain,
        //        RequestId = x.RequestOrder,
        //        PageCode = x.Service.PageCode,
        //        Platform = x.Platform,
        //        CreatedDate = x.CreatedDate,
        //        ModifiedDate = x.ModifiedDate,
        //        DaysRequested = (int)(DateTime.Now - x.CreatedDate).TotalDays,
        //        ServiceName = x.Service.ParentService == null ? (Thread.CurrentThread.CurrentCulture.TwoLetterISOLanguageName ==
        //                         Language.En.ToString().ToLower()
        //               ? x.Service.NameEn
        //               : x.Service.NameAr)
        //               :
        //               (Thread.CurrentThread.CurrentCulture.TwoLetterISOLanguageName ==
        //                                Language.En.ToString().ToLower()
        //                                                       ? x.Service.ParentService.NameEn
        //               : x.Service.ParentService.NameAr)
        //               ,

        //        DisplayServiceName = x.Service.ParentService == null ? (Thread.CurrentThread.CurrentCulture.TwoLetterISOLanguageName ==
        //                                Language.En.ToString().ToLower()
        //               ? x.Service.DisplayNameEn
        //               : x.Service.DisplayNameAr)
        //                :
        //                (Thread.CurrentThread.CurrentCulture.TwoLetterISOLanguageName ==
        //                                    Language.En.ToString().ToLower()
        //                   ? x.Service.ParentService.DisplayNameEn
        //                   : x.Service.ParentService.DisplayNameAr)
        //                ,

        //        RequestPendingOn = _mapper.Map<PendingOnDto>(x.RequestPendingOn),
        //        Employee = _mapper.Map<Employee>(x),
        //        Status = _mapper.Map<StatusDto>(x.Status),
        //        ActiveBpmTaskId = x.Tasks.Where(a => !a.IsCompleted).Select(e => e.BpmTaskId).FirstOrDefault(),
        //        IsImportant = x.IsImportant,
        //    },
        //       predicate, offset, limit,
        //       filter.OrderByValue);

        //    // var data = _mapper.Map<IEnumerable<Request>, IEnumerable<RequestPagedList>>(query.Item2);
        //    foreach (var request in query.Item2)
        //    {
        //        request.Employee.Photo = _microServicesUrls.GetUserImageByMail + "/?userMail=" +
        //                                 (request.Employee.Email ?? request.Employee.Name) + "&domain=" +
        //                                 request.Employee.Domain;
        //        request.ServiceImage = _microServicesUrls.GetAttachmentById + "/" + request.ServiceImage;
        //    }

        //    return GetPaginatedResponse(query.Item2, query.Item1, Convert.ToInt32(Math.Ceiling((double)query.Item1 / limit)));
        //}

        public async Task<ServiceOutput> GetAllPagedAsync(BaseParam<RequestFilter> filter, string userEmail)
        {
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
                    parameters.Add("@statusIds", statusIdsCsv);

                    parameters.Add("@statusId", filter.Filter.StatusId);
                    parameters.Add("@page", offset);
                    parameters.Add("@limit", limit);
                    parameters.Add("@username", userId);
                    parameters.Add("@lang", lang);
                    parameters.Add("@serviceId", filter.Filter.ServiceId);
                    parameters.Add("@employeeName", filter.Filter.EmployeeName);
                    parameters.Add("@requestId", filter.Filter.RequestId);
                    parameters.Add("@fromDate", filter.Filter.From);
                    parameters.Add("@toDate", filter.Filter.To.HasValue ? filter.Filter.To.Value.ToShortDateString() + " 23:59:59" : null);
                    parameters.Add("@requestPendingOnId", filter.Filter.RequestPendingOnId);
                    parameters.Add("@employeeId", filter.Filter.EmployeeId);
                    parameters.Add("@isReceived", filter.Filter.IsReceived);
                    parameters.Add("@isServiceParent", isServiceParent);

                    await connection.OpenAsync();
                    var sqlQuery = generateSqlQuery(filter);
                    var query = await connection.QueryAsync<RequestPagedQueryList>(
                        sqlQuery, parameters,
                        commandType: CommandType.Text);

                    var sqlQueryCount = generateSqlCountQuery();
                    var countQuery = await connection.QueryAsync<RequestPagedQueryList>(
                       sqlQueryCount, parameters,
                       commandType: CommandType.Text);
                    await connection.CloseAsync();
                    var totalCount = countQuery.Count();
                    var query2 = new List<RequestPagedList>();

                    foreach (var request in query)
                    {
                        var query3 = _mapper.Map<RequestPagedList>(request);
                        query3.Employee = new Employee
                        {
                            Department = request.EmpDepartment,
                            Domain = request.EmpDomain,
                            Email = request.EmpEmail,
                            Id = request.EmpId,
                            Name = request.EmpName,
                            PersonId = request.EmpPersonId,
                            Position = request.EmpPosition,
                            Photo = _microServicesUrls.GetUserImageByMail + "/?userMail=" +
                                                 (request.EmpEmail ?? request.EmpName) + "&domain=" +
                                                 request.EmpDomain
                        };

                        query3.Status = new StatusDto
                        {
                            Id = request.StatusId,
                            NameAr = request.StatusNameAr,
                            NameEn = request.StatusNameEn,
                            StatusCode = request.StatusCode,
                            StatusColor = request.StatusColor,
                            Name = request.StatusName
                        };
                        query3.RequestPendingOn = new PendingOnDto
                        {
                            Id = request.PendingOnId,
                            Name = request.PendingOnName,
                            PendingOnCode = request.PendingOnCode
                        };
                        query3.ServiceImage = _microServicesUrls.GetAttachmentById + "/" + request.ServiceImage;
                        query2.Add(query3);
                    }
                    return GetPaginatedResponse(query2.ToList(), totalCount, Convert.ToInt32(Math.Ceiling((double)totalCount / limit)));
                }
            }
            catch (Exception ex)
            {
                // Handle the exception
                throw;
            }
        }

        private string generateSqlCountQuery()
        {

            var sqlQuery = $@"
                          SET TRANSACTION ISOLATION LEVEL READ UNCOMMITTED;
                          SELECT [t].[Id] 
                          FROM (
                              SELECT [r].[Id], 
                           [r].[ServiceId], 
                           [r].[RequestOrder], 
                           [r].[ItRequestId],
                           [r].[RequestPendingOnId], 
                           [r].[StatusId], 
                           [r].[CreatedDate], 
                           [r].[CreatedByPersonId], 
                           [r].[CreatedByNameEn],
                           [r].[CreatedByNameAr],
                           [r].[CreatedByEmail],
                           [r].[UserId]
                              FROM [Requests] AS [r]
                              WHERE
                           ((@username IS NULL OR @username='')  OR (LOWER([r].[UserId]) = @username))
                           AND ((@isServiceParent=CAST(1 AS bit) OR @serviceId IS NULL)  OR [r].[ServiceId] = CAST(@serviceId AS UNIQUEIDENTIFIER))
                           AND ((@employeeName IS NULL OR @employeeName='') OR [r].[CreatedByNameEn] =@employeeName)
                           AND ((@employeeName IS NULL OR @employeeName='') OR [r].[CreatedByNameAr] =@employeeName)
                           AND ((@requestId IS NULL OR @requestId ='') OR (LOWER([r].[RequestOrder]) LIKE '%'+LOWER(@requestId)+'%') OR (LOWER([r].[ItRequestId]) LIKE '%'+LOWER(@requestId)+'%'))
                           AND ((@statusId IS NULL OR @statusId ='') OR (LOWER([r].[StatusId]) =@statusId) )
                              AND (
                                  (@statusIds IS NULL OR @statusIds='')
                                  OR [r].[StatusId] IN (SELECT value FROM STRING_SPLIT(@statusIds, ','))
                           )
                           AND ((@fromDate IS NULL OR @fromDate ='') OR ([r].[CreatedDate] >= @fromDate))
                           AND ((@toDate IS NULL OR @toDate ='') OR ([r].[CreatedDate] <= @toDate))
                           AND ((@requestPendingOnId IS NULL) OR ([r].[RequestPendingOnId] = CAST(@requestPendingOnId AS UNIQUEIDENTIFIER)))
                           AND ((@employeeId IS NULL OR @employeeId ='') OR ([r].[CreatedByPersonId] = @employeeId))
                              AND ((@isReceived IS NULL OR @isReceived ='') OR ([r].[IsReceived] = @isReceived))
                          ) AS [t]
                          INNER JOIN [Services] AS [s] ON [t].[ServiceId] = [s].[Id]
        AND ((@isServiceParent=CAST(0 AS bit) OR @serviceId IS NULL) OR [s].[ParentId] = CAST(@serviceId AS UNIQUEIDENTIFIER)) " +
                        "SET TRANSACTION ISOLATION LEVEL READ COMMITTED;";
            return sqlQuery;
        }
        private string generateSqlQuery(BaseParam<RequestFilter> filter)
        {
            var sqlQuery = $@"
                          SET TRANSACTION ISOLATION LEVEL READ UNCOMMITTED;
                          SELECT [t].[Id] ,[t].[ItRequestId], 
                          [t].[LeaveRequestId], 
                          [t].[IsCompleted], 
                          [s].[IsRequestAgain], 
                          [t].[RequestOrder] as RequestId, 
                          [s].[PageCode], 
                          [t].[Platform], 
                          [t].[CreatedDate], 
                          [t].[ModifiedDate],DATEDIFF(DAY, [t].[CreatedDate], GETDATE()) AS DaysRequested,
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
                          [t].[CreatedByEmpId] as EmpId, 
                          [t].[CreatedByPersonId] as EmpPersonId,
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
                          [r1].[Id] as StatusId, 
                          [r1].[NameEn] as StatusNameEn, 
                          [r1].[NameAr] as StatusNameAr, 
                          CASE 
                           WHEN @lang='en' THEN  [r1].[NameEn]
                           ELSE [r1].[NameAr]
                          END as StatusName,
                          [r1].[StatusCode], 
                          [r1].[StatusColor],
                          [t].[RequestPendingOnId], [t].[RequestedBy], [t].[ServiceId], 
                          [t].[UserId], 
                           (
                              SELECT TOP(1) [t0].[BpmTaskId]
                              FROM [Tasks] AS [t0]
                              WHERE [t].[Id] = [t0].[RequestId] AND [t0].[IsCompleted] = CAST(0 AS bit)
                              ) AS ActiveBpmTaskId 
                          FROM (
                              SELECT [r].[Id], 
                           [r].[ServiceId], 
                           [r].[IsCompleted], 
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
                              ((@serviceId IS NULL ) OR [r].[ServiceId] = CAST(@serviceId AS UNIQUEIDENTIFIER))	
                           AND ((@username IS NULL OR @username='')  OR (LOWER([r].[UserId]) = @username))
                           AND ((@isServiceParent=CAST(1 AS bit) OR @serviceId IS NULL)  OR [r].[ServiceId] = CAST(@serviceId AS UNIQUEIDENTIFIER))
                           AND ((@employeeName IS NULL OR @employeeName='') OR [r].[CreatedByNameEn] =@employeeName)
                           AND ((@employeeName IS NULL OR @employeeName='') OR [r].[CreatedByNameAr] =@employeeName)
                           AND ((@requestId IS NULL OR @requestId ='') OR (LOWER([r].[RequestOrder]) LIKE '%'+LOWER(@requestId)+'%') OR (LOWER([r].[ItRequestId]) LIKE '%'+LOWER(@requestId)+'%'))
                           AND ((@statusId IS NULL OR @statusId ='') OR (LOWER([r].[StatusId]) =@statusId) )
                              AND (
                                  (@statusIds IS NULL OR @statusIds='')
                                  OR [r].[StatusId] IN (SELECT value FROM STRING_SPLIT(@statusIds, ','))
                           )
                           AND ((@fromDate IS NULL OR @fromDate ='') OR ([r].[CreatedDate] >= @fromDate))
                           AND ((@toDate IS NULL OR @toDate ='') OR ([r].[CreatedDate] <= @toDate))
                           AND ((@requestPendingOnId IS NULL) OR ([r].[RequestPendingOnId] = CAST(@requestPendingOnId AS UNIQUEIDENTIFIER)))
                           AND ((@employeeId IS NULL OR @employeeId ='') OR ([r].[CreatedByPersonId] = @employeeId))
                              AND ((@isReceived IS NULL OR @isReceived ='') OR ([r].[IsReceived] = @isReceived))
                          ) AS [t]
                          INNER JOIN [Services] AS [s] ON [t].[ServiceId] = [s].[Id]
        AND ((@isServiceParent=CAST(0 AS bit) OR @serviceId IS NULL) OR [s].[ParentId] = CAST(@serviceId AS UNIQUEIDENTIFIER))
                          LEFT JOIN [Services] AS [s0] ON [s].[ParentId] = [s0].[Id]
                          LEFT JOIN [RequestPendingOns] AS [r0] ON [t].[RequestPendingOnId] = [r0].[Id]
                          LEFT JOIN [RequestStatuses] AS [r1] ON [t].[StatusId] = [r1].[Id] ";
            if (filter.OrderByValue != null && filter.OrderByValue.Any())
                sqlQuery += @"ORDER BY " + filter.OrderByValue.FirstOrDefault().ColId + " " + filter.OrderByValue.FirstOrDefault().Sort;
            else
                sqlQuery += @"order by CreatedDate desc ";
            sqlQuery += @"  OFFSET @page ROWS FETCH NEXT @limit ROWS ONLY "
                         + "SET TRANSACTION ISOLATION LEVEL READ COMMITTED;";
            return sqlQuery;
        }

        /// <summary>
        ///     Get All Requests For Admin
        /// </summary>
        /// <param name="filter"></param>
        /// <returns></returns>
        public async Task<ServiceOutput> GetAllRequestsForAdminAsync(RequestFilter filter)

        {

            var query = await _requestRepository.FindAllAsync(PredicateBuilderFunction(filter),

                include: src =>

                    src.Include(s => s.Status)

                        .Include(p => p.RequestPendingOn)

                        .Include(sr => sr.Service));

            var data = _mapper.Map<IEnumerable<Request>, IEnumerable<RequestPagedListInExcel>>(query);

            //foreach (var request in data)

            //{

            //    request.Employee.Photo = _microServicesUrls.GetUserImageByMail + "/?userMail=" + (request.Employee.Email ?? request.Employee.Name);

            //}

            //requestPagedList.Add(data.ToList());

            //var requestsExcelSheet = ExcelGeneratorEngine.CreateExcel(requestPagedList, _language);

            //var sheet = requestsExcelSheet.ToArray();

            //var sheetBase64 = Convert.ToBase64String(sheet);

            return GetResponse(data);

        }

        /// <summary>
        ///     Get Employee Approval History
        /// </summary>
        /// <param name="filter"></param>
        /// <param name="userEmail"></param>
        /// <returns></returns>      
        //public async Task<ServiceOutput> GetAllApprovalHistoryPagedAsync(BaseParam<RequestFilter> filter,
        //    string userEmail)
        //{
        //    var userTasks = await GetUserPreviousActions(userEmail);
        //    var requestIds = userTasks.Select(x => x.RequestId).ToList();
        //    var limit = filter.PageSize == 0 ? 10 : filter.PageSize;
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


        //    var query = await _requestRepository.FindPagedAsync(
        //        PredicateApprovalBuilderFunction(filter.Filter, requestIds, isServiceParent), offset, limit, filter.OrderByValue,
        //        src =>
        //            src.Include(s => s.Status)
        //                .Include(p => p.RequestPendingOn)
        //                .Include(sr => sr.Service).ThenInclude(ps => ps.ParentService));

        //    var data = _mapper.Map<IEnumerable<Request>, IEnumerable<RequestPagedList>>(query.Item2);
        //    foreach (var request in data)
        //    {
        //        request.ServiceName = request?.ServiceDto.ParentService == null ? request?.ServiceDto?.Name : request?.ServiceDto?.ParentName;


        //        request.DisplayServiceName = request?.ServiceDto.ParentService == null ? request?.ServiceDto?.DisplayName : request?.ServiceDto?.ParentDisplayName;


        //        request.Employee.Photo = _microServicesUrls.GetUserImageByMail + "?userMail=" +
        //                                 (request.Employee.Email ?? request.Employee.Name) + "&domain=" +
        //                                 request.Employee.Domain;
        //        request.ServiceImage = _microServicesUrls.GetAttachmentById + "/" + request.ServiceImage;
        //    }

        //    return GetPaginatedResponse(data, query.Item1, Convert.ToInt32(Math.Ceiling((double)query.Item1 / limit)));
        //}

        public async Task<ServiceOutput> GetAllApprovalHistoryPagedAsync(BaseParam<RequestFilter> filter,
           string userEmail)
        {
            var requestIds = await GetUserPreviousActions(userEmail);
            if (requestIds == null)
                return GetPaginatedResponse(new List<RequestPagedList>(), 0, 0);
            requestIds = requestIds.Distinct().ToList();
            var limit = filter.PageSize == 0 ? 10 : filter.PageSize;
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
                    var parameters = new DynamicParameters();
                    string statusIdsCsv = string.Join(",", filter.Filter.StatusIds);
                    var dataTable = new DataTable();
                    dataTable.Columns.Add("ID", typeof(Guid));
                    foreach (var id in requestIds)
                    {
                        dataTable.Rows.Add(id);
                    }
                    parameters.Add("@statusIds", statusIdsCsv);
                    parameters.Add("@RequestsIds", dataTable.AsTableValuedParameter("dbo.RequestsListIdType"));
                    parameters.Add("@statusId", filter.Filter.StatusId);
                    parameters.Add("@page", offset);
                    parameters.Add("@limit", limit);
                    parameters.Add("@lang", lang);
                    parameters.Add("@serviceId", filter.Filter.ServiceId);
                    parameters.Add("@employeeName", filter.Filter.EmployeeName);
                    parameters.Add("@requestId", filter.Filter.RequestId);
                    parameters.Add("@fromDate", filter.Filter.From);
                    parameters.Add("@toDate", filter.Filter.To.HasValue ? filter.Filter.To.Value.ToShortDateString() + " 23:59:59" : null);
                    parameters.Add("@isServiceParent", isServiceParent);

                    var sqlQuery = generateApprovalHistorySqlQuery(filter);
                    var sqlQueryCount = generateApprovalHistorySqlCountQuery(filter);

                    await connection.OpenAsync();
                    var query = await connection.QueryAsync<RequestPagedQueryList>(
                        sqlQuery, parameters,
                        commandType: CommandType.Text);

                    var countQuery = await connection.QueryAsync<RequestPagedQueryList>(
                       sqlQueryCount, parameters,
                       commandType: CommandType.Text);
                    await connection.CloseAsync();

                    var totalCount = countQuery.Count();
                    var query2 = new List<RequestPagedList>();

                    foreach (var request in query)
                    {
                        var query3 = _mapper.Map<RequestPagedList>(request);
                        query3.Employee = new Employee
                        {
                            Department = request.EmpDepartment,
                            Domain = request.EmpDomain,
                            Email = request.EmpEmail,
                            Id = request.EmpId,
                            Name = request.EmpName,
                            PersonId = request.EmpPersonId,
                            Position = request.EmpPosition,
                            Photo = _microServicesUrls.GetUserImageByMail + "/?userMail=" +
                                                 (request.EmpEmail ?? request.EmpName) + "&domain=" +
                                                 request.EmpDomain
                        };

                        query3.Status = new StatusDto
                        {
                            Id = request.StatusId,
                            NameAr = request.StatusNameAr,
                            NameEn = request.StatusNameEn,
                            StatusCode = request.StatusCode,
                            StatusColor = request.StatusColor,
                            Name = request.StatusName
                        };
                        query3.RequestPendingOn = new PendingOnDto
                        {
                            Id = request.PendingOnId,
                            Name = request.PendingOnName,
                            PendingOnCode = request.PendingOnCode
                        };
                        query3.ServiceImage = _microServicesUrls.GetAttachmentById + "/" + request.ServiceImage;
                        query2.Add(query3);
                    }
                    return GetPaginatedResponse(query2.ToList(), totalCount, Convert.ToInt32(Math.Ceiling((double)totalCount / limit)));
                }
            }
            catch (Exception ex)
            {
                // Handle the exception
                throw;
            }
        }

        private string generateApprovalHistorySqlQuery(BaseParam<RequestFilter> filter)
        {
            var sqlQuery = $@"
                          SET TRANSACTION ISOLATION LEVEL READ UNCOMMITTED;
                          SELECT [t].[Id] ,[t].[ItRequestId], 
                          [t].[LeaveRequestId], 
                          [t].[IsCompleted], 
                          [s].[IsRequestAgain], 
                          [t].[RequestOrder] as RequestId, 
                          [s].[PageCode], 
                          [t].[Platform], 
                          [t].[CreatedDate], 
                          [t].[ModifiedDate],DATEDIFF(DAY, [t].[CreatedDate], GETDATE()) AS DaysRequested,    
                          [s].[ImageUrl] as ServiceImage,
                          CASE
        	WHEN [s0].[Id] IS NULL AND @lang='en' THEN [s].[NameEn]
        	WHEN [s0].[Id] IS NULL AND @lang='ar' THEN [s].[NameAr]
        	WHEN @lang='en' THEN [s0].[NameEn]
        	ELSE [s0].[NameAr]
        END as ServiceName,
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
                          [t].[CreatedByEmpId] as EmpId, 
                          [t].[CreatedByPersonId] as EmpPersonId,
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
                          [r1].[Id] as StatusId, 
                          [r1].[NameEn] as StatusNameEn, 
                          [r1].[NameAr] as StatusNameAr, 
                          CASE 
                           WHEN @lang='en' THEN  [r1].[NameEn]
                           ELSE [r1].[NameAr]
                          END as StatusName,
                          [r1].[StatusCode], 
                          [r1].[StatusColor],
                          [t].[RequestPendingOnId], [t].[RequestedBy], [t].[ServiceId], 
                          [t].[StatusId],[t].[UserId], 
                           (
                              SELECT TOP(1) [t0].[BpmTaskId]
                              FROM [Tasks] AS [t0]
                              WHERE [t].[Id] = [t0].[RequestId] AND [t0].[IsCompleted] = CAST(0 AS bit))
                          FROM (
                              SELECT [r].[Id], 
                           [r].[ServiceId], 
                           [r].[IsCompleted], 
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
                           AND ((@fromDate IS NULL OR @fromDate ='') OR ([r].[CreatedDate] >= @fromDate))
                           AND ((@toDate IS NULL OR @toDate ='') OR ([r].[CreatedDate] <= @toDate))
                          ) AS [t]
                          INNER JOIN @RequestsIds tmp ON [t].[Id] = tmp.ID                                  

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

        private string generateApprovalHistorySqlCountQuery(BaseParam<RequestFilter> filter)
        {
            var sqlQuery = $@"
                         SET TRANSACTION ISOLATION LEVEL READ UNCOMMITTED;
                          SELECT [t].[Id] 
                          FROM (
                              SELECT
                                  [r].[Id],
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
                           AND ((@fromDate IS NULL OR @fromDate ='') OR ([r].[CreatedDate] >= @fromDate))
                           AND ((@toDate IS NULL OR @toDate ='') OR ([r].[CreatedDate] <= @toDate))
                          ) AS [t]
                          INNER JOIN @RequestsIds tmp ON [t].[Id] = tmp.ID                                  

                          INNER JOIN [Services] AS [s] ON [t].[ServiceId] = [s].[Id]
        AND ((@isServiceParent=CAST(0 AS bit) OR @serviceId IS NULL) OR [s].[ParentId] = CAST(@serviceId AS UNIQUEIDENTIFIER))";
            return sqlQuery;
        }


        /// <summary>
        ///     Get Requests For Admin
        /// </summary>
        /// <param name="filter"></param>
        /// <returns></returns>
        //public async Task<ServiceOutput> GetRequestsForAdminAllPagedAsync(BaseParam<RequestFilter> filter)
        //{
        //    var limit = filter.PageSize;
        //    var offset = --filter.PageNumber * filter.PageSize;
        //    /*Query definition by example
        //    A--->ID 1
        //    AA--->ID 2  ParentID = 1    parentService = A
        //    AAA--->ID 3 ParentID = 2    parentService = AA*/


        //    filter.Filter.ServiceList = await _serviceRepository.Query()
        //        .Where(a => a.Id == filter.Filter.ServiceId || a.ParentId == filter.Filter.ServiceId ||
        //                    a.ParentService.ParentId == filter.Filter.ServiceId).Select(e => e.Id).ToListAsync();

        //    //var query = await _requestRepository.FindPagedAsync(PredicateBuilderFunction(filter.Filter), offset, limit,
        //    //    filter.OrderByValue,
        //    //    src =>
        //    //        src.Include(s => s.Status)
        //    //            .Include(p => p.RequestPendingOn)
        //    //            .Include(sr => sr.Service));

        //    var predicate = PredicateBuilderFunction(filter.Filter);
        //    var query = await _requestRepository.FindPagedSelectAsync(x => new RequestPagedList
        //    {
        //        ItRequestId = x.ItRequestId,
        //        LeaveRequestId = x.LeaveRequestId,
        //        IsCompleted = x.IsCompleted.Value,
        //        IsRequestAgain = x.Service.IsRequestAgain,
        //        RequestId = x.RequestOrder,
        //        PageCode = x.Service.PageCode,
        //        CreatedDate = x.CreatedDate,
        //        ModifiedDate = x.ModifiedDate,
        //        DaysRequested = (int)(DateTime.Now - x.CreatedDate).TotalDays,
        //        ServiceName = Thread.CurrentThread.CurrentCulture.TwoLetterISOLanguageName ==
        //                          Language.En.ToString().ToLower()
        //                ? x.Service.NameEn
        //                : x.Service.NameAr,
        //        DisplayServiceName = Thread.CurrentThread.CurrentCulture.TwoLetterISOLanguageName ==
        //                                 Language.En.ToString().ToLower()
        //                ? x.Service.DisplayNameEn
        //                : x.Service.DisplayNameAr,
        //        RequestPendingOn = _mapper.Map<PendingOnDto>(x.RequestPendingOn),
        //        Employee = _mapper.Map<Employee>(x),
        //        Status = _mapper.Map<StatusDto>(x.Status),
        //        ActiveBpmTaskId = x.Tasks.Where(a => !a.IsCompleted).Select(e => e.BpmTaskId).FirstOrDefault()
        //    },
        //        predicate, offset, limit,
        //        filter.OrderByValue);
        //    //var data = _mapper.Map<IEnumerable<Request>, IEnumerable<RequestPagedList>>(query.Item2);
        //    foreach (var request in query.Item2)
        //        request.Employee.Photo = _microServicesUrls.GetUserImageByMail + "/?userMail=" +
        //                                 (request.Employee.Email ?? request.Employee.Name ?? "zatca") + "&domain=" +
        //                                 request.Employee.Domain;
        //    return GetPaginatedResponse(query.Item2, query.Item1,
        //        Convert.ToInt32(Math.Ceiling((double)query.Item1 / limit)));
        //}


        public async Task<ServiceOutput> GetRequestsForAdminAllPagedAsync(BaseParam<RequestFilter> filter)
        {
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
                    var parameters = new DynamicParameters();
                    string statusIdsCsv = string.Join(",", filter.Filter.StatusIds);
                    parameters.Add("@statusIds", statusIdsCsv);

                    parameters.Add("@statusId", filter.Filter.StatusId);
                    parameters.Add("@page", offset);
                    parameters.Add("@limit", limit);
                    parameters.Add("@username", null);
                    parameters.Add("@email", null);
                    parameters.Add("@lang", lang);
                    parameters.Add("@serviceId", filter.Filter.ServiceId);
                    parameters.Add("@employeeName", filter.Filter.EmployeeName);
                    parameters.Add("@requestId", filter.Filter.RequestId);
                    parameters.Add("@fromDate", filter.Filter.From);
                    parameters.Add("@toDate", filter.Filter.To.HasValue ? filter.Filter.To.Value.ToShortDateString() + " 23:59:59" : null);
                    parameters.Add("@requestPendingOnId", filter.Filter.RequestPendingOnId);
                    parameters.Add("@employeeId", filter.Filter.EmployeeId);
                    parameters.Add("@isReceived", filter.Filter.IsReceived);
                    parameters.Add("@isServiceParent", isServiceParent);

                    await connection.OpenAsync();
                    var sqlQuery = generateSqlQuery(filter);
                    var query = await connection.QueryAsync<RequestPagedQueryList>(
                        sqlQuery, parameters,
                        commandType: CommandType.Text);

                    var sqlQueryCount = generateSqlCountQuery();
                    var countQuery = await connection.QueryAsync<RequestPagedQueryList>(
                       sqlQueryCount, parameters,
                       commandType: CommandType.Text);
                    await connection.CloseAsync();

                    var totalCount = countQuery.Count();
                    var query2 = new List<RequestPagedList>();

                    foreach (var request in query)
                    {
                        var query3 = _mapper.Map<RequestPagedList>(request);
                        query3.Employee = new Employee
                        {
                            Department = request.EmpDepartment,
                            Domain = request.EmpDomain,
                            Email = request.EmpEmail,
                            Id = request.EmpId,
                            Name = request.EmpName,
                            PersonId = request.EmpPersonId,
                            Position = request.EmpPosition,
                            Photo = _microServicesUrls.GetUserImageByMail + "/?userMail=" +
                                                 (request.EmpEmail ?? request.EmpName) + "&domain=" +
                                                 request.EmpDomain
                        };

                        query3.Status = new StatusDto
                        {
                            Id = request.StatusId,
                            NameAr = request.StatusNameAr,
                            NameEn = request.StatusNameEn,
                            StatusCode = request.StatusCode,
                            StatusColor = request.StatusColor,
                            Name = request.StatusName
                        };
                        query3.RequestPendingOn = new PendingOnDto
                        {
                            Id = request.PendingOnId,
                            Name = request.PendingOnName,
                            PendingOnCode = request.PendingOnCode
                        };
                        query3.ServiceImage = _microServicesUrls.GetAttachmentById + "/" + request.ServiceImage;
                        query2.Add(query3);
                    }
                    return GetPaginatedResponse(query2.ToList(), totalCount, Convert.ToInt32(Math.Ceiling((double)totalCount / limit)));
                }
            }
            catch (Exception ex)
            {
                throw;
            }
        }

        public async Task<ServiceOutput> GetRequestsAllPaged(BaseParam<RequestFilter> filter)
        {
            var limit = filter.PageSize;
            var offset = --filter.PageNumber * filter.PageSize;

            filter.Filter.ServiceList = await _serviceRepository.Query()
                .Where(a => a.Id == filter.Filter.ServiceId || a.ParentId == filter.Filter.ServiceId ||
                            a.ParentService.ParentId == filter.Filter.ServiceId).Select(e => e.Id).ToListAsync();

            var predicate = PredicateBuilderFunction(filter.Filter);
            var query = await _requestRepository.FindPagedSelectAsync(x => new RequestConsolePagedList
            {
                ItRequestId = x.ItRequestId,
                LeaveRequestId = x.LeaveRequestId,
                IsCompleted = x.IsCompleted.Value,
                IsRequestAgain = x.Service.IsRequestAgain,
                RequestId = x.RequestOrder,
                PageCode = x.Service.PageCode,
                CreatedDate = x.CreatedDate,
                ModifiedDate = x.ModifiedDate,
                DaysRequested = (int)(DateTime.Now - x.CreatedDate).TotalDays,
                ServiceName = Thread.CurrentThread.CurrentCulture.TwoLetterISOLanguageName ==
                                  Language.En.ToString().ToLower()
                        ? x.Service.NameEn
                        : x.Service.NameAr,
                ServiceId = x.ServiceId,
                DisplayServiceName = Thread.CurrentThread.CurrentCulture.TwoLetterISOLanguageName ==
                                         Language.En.ToString().ToLower()
                        ? x.Service.DisplayNameEn
                        : x.Service.DisplayNameAr,
                RequestPendingOn = _mapper.Map<PendingOnDto>(x.RequestPendingOn),
                Employee = _mapper.Map<Employee>(x),
                Status = _mapper.Map<StatusDto>(x.Status),
                ActiveBpmTaskId = x.Tasks.Where(a => !a.IsCompleted).Select(e => e.BpmTaskId).FirstOrDefault(),
                SubmittedRowDataJson = x.SubmittedRowDataJson,
            },
                predicate, offset, limit,
                filter.OrderByValue);
            //var data = _mapper.Map<IEnumerable<Request>, IEnumerable<RequestPagedList>>(query.Item2);
            foreach (var request in query.Item2)
            {
                request.Employee.Photo = _microServicesUrls.GetUserImageByMail + "/?userMail=" +
                         (request.Employee.Email ?? request.Employee.Name ?? "zatca") + "&domain=" +
                         request.Employee.Domain;
                var consoleRequests = SelfService.Domain.Lookup.ConsoleRequest.GetByConsoleServiceId(request.ServiceId);
                var consoleRequest = consoleRequests.FirstOrDefault(c => request.SubmittedRowDataJson.Contains(c.Code));
                request.Type = _language == Language.En ? consoleRequest?.NameEn : consoleRequest?.NameAr;
            }

            return GetPaginatedResponse(query.Item2, query.Item1,
                Convert.ToInt32(Math.Ceiling((double)query.Item1 / limit)));
        }

        /// <summary>
        ///     Export Excel sheet Requests ForAdmin
        /// </summary>
        /// <param name="filter"></param>
        /// <returns></returns>
        //public async Task<ServiceOutput> ExportRequestsForAdminAsync(RequestFilter filter)
        //{
        //    bool isSavingDeductionSerive = string.Equals(filter.ServiceId?.ToString(), Constants.SavingServiceId, StringComparison.InvariantCultureIgnoreCase);
        //    var requestsExcelSheet = new List<byte>();
        //    //var query = await _requestRepository.FindAllAsync(PredicateBuilderFunction(filter),
        //    //    include: src =>
        //    //        src.Include(s => s.Status)
        //    //            .Include(p => p.RequestPendingOn)
        //    //            .Include(sr => sr.Service)
        //    //            .Include(x => x.SavingDeductionAction)
        //    //            .Include(x => x.SavingDeduction));

        //    if (!isSavingDeductionSerive)
        //    {
        //        var query = await _requestRepository.FindAllSelectAsync(s => new Request
        //        {
        //            CreatedDate = s.CreatedDate,
        //            CreatedByEmail = s.CreatedByEmail,
        //            UserId = s.UserId,
        //            CreatedByNameEn = s.CreatedByNameEn,
        //            CreatedByNameAr = s.CreatedByNameAr,
        //            CreatedByEmpId = s.CreatedByEmpId,
        //            RequestOrder = s.RequestOrder,
        //            ItRequestId = s.ItRequestId,
        //            ServiceId = s.ServiceId,
        //            Service = s.Service,
        //            StatusId = s.StatusId,
        //            Status = s.Status,
        //            RequestPendingOnId = s.RequestPendingOnId,
        //            RequestPendingOn = s.RequestPendingOn,
        //            CreatedByPersonId = s.CreatedByPersonId,
        //            IsReceived = s.IsReceived,
        //            IsCompleted = s.IsCompleted,
        //            ModifiedDate = s.ModifiedDate
        //        }, PredicateBuilderFunction(filter), include: src =>
        //                src.Include(s => s.Status)
        //                .Include(p => p.RequestPendingOn)
        //                .Include(sr => sr.Service));
        //        //var data = _mapper.Map<IEnumerable<Request>, IEnumerable<RequestPagedListInExcel>>(query);
        //        var data = _mapper.Map<IEnumerable<Request>, IEnumerable<RequestPagedListInExcel>>(query);
        //        requestsExcelSheet = ExcelGeneratorEngine.CreateExcel(new List<List<RequestPagedListInExcel>>()
        //        {
        //            data.ToList()
        //        }, _language);
        //    }
        //    else
        //    {
        //        var query = await _requestRepository.FindAllSelectAsync(s => new Request
        //        {
        //            CreatedDate = s.CreatedDate,
        //            CreatedByEmail = s.CreatedByEmail,
        //            UserId = s.UserId,
        //            CreatedByNameEn = s.CreatedByNameEn,
        //            CreatedByNameAr = s.CreatedByNameAr,
        //            CreatedByEmpId = s.CreatedByEmpId,
        //            RequestOrder = s.RequestOrder,
        //            ItRequestId = s.ItRequestId,
        //            ServiceId = s.ServiceId,
        //            Service = s.Service,
        //            StatusId = s.StatusId,
        //            Status = s.Status,
        //            RequestPendingOnId = s.RequestPendingOnId,
        //            RequestPendingOn = s.RequestPendingOn,
        //            CreatedByPersonId = s.CreatedByPersonId,
        //            IsReceived = s.IsReceived,
        //            IsCompleted = s.IsCompleted,
        //            ModifiedDate = s.ModifiedDate,
        //            SavingDeduction = s.SavingDeduction,
        //            SavingDeductionAction = s.SavingDeductionAction
        //        }, PredicateBuilderFunction(filter), include: src =>
        //                src.Include(s => s.Status)
        //                .Include(p => p.RequestPendingOn)
        //                .Include(sr => sr.Service)
        //                .Include(x => x.SavingDeductionAction)
        //                .Include(x => x.SavingDeduction));
        //        var data = _mapper.Map<IEnumerable<Request>, IEnumerable<SavingDeductionRequestPagedList>>(query);

        //        requestsExcelSheet = ExcelGeneratorEngine.CreateExcel(new List<List<SavingDeductionRequestPagedList>>()
        //        {
        //            data.ToList()
        //        }, _language);
        //    }

        //    var sheet = requestsExcelSheet.ToArray();
        //    var sheetBase64 = Convert.ToBase64String(sheet);
        //    return GetResponse(sheetBase64);
        //}


        /// <summary>
        ///     Export Excel sheet Requests ForAdmin
        /// </summary>
        /// <param name="filter"></param>
        /// <returns></returns>
        public async Task<ServiceOutput> ExportRequestsForAdminAsync(RequestFilter filter)
        {
            bool isSavingDeductionSerive = string.Equals(filter.ServiceId?.ToString(), Constants.SavingServiceId, StringComparison.InvariantCultureIgnoreCase);
            try
            {
                var connectionString = _configuration["ConnectionStrings:SelfServiceDatabase"];
                using (var connection = new SqlConnection(connectionString))
                {

                    var lang = Thread.CurrentThread.CurrentCulture.TwoLetterISOLanguageName.ToLower();
                    var parameters = new DynamicParameters();
                    string statusIdsCsv = string.Join(",", filter.StatusIds);
                    parameters.Add("@statusIds", statusIdsCsv);
                    parameters.Add("@statusId", filter.StatusId);
                    parameters.Add("@lang", lang);
                    parameters.Add("@serviceId", filter.ServiceId);
                    parameters.Add("@employeeName", filter.EmployeeName);
                    parameters.Add("@requestId", filter.RequestId);
                    parameters.Add("@fromDate", filter.From);
                    parameters.Add("@toDate", filter.To.HasValue ? filter.To.Value.ToShortDateString() + " 23:59:59" : null);
                    parameters.Add("@requestPendingOnId", filter.RequestPendingOnId);
                    parameters.Add("@employeeId", filter.EmployeeId);
                    parameters.Add("@isReceived", filter.IsReceived);

                    await connection.OpenAsync();
                    var sqlQuery = generateExportRequestsSqlQuery();
                    var query = await connection.QueryAsync<SavingDeductionRequestPagedList>(
                        sqlQuery, parameters,
                        commandType: CommandType.Text);
                    await connection.CloseAsync();

                    var requestsExcelSheet = new List<byte>();

                    if (isSavingDeductionSerive)
                    {
                        var query2 = new List<SavingDeductionRequestPagedList>();


                        requestsExcelSheet = ExcelGeneratorEngine.CreateExcel(new List<List<SavingDeductionRequestPagedList>>()
                        {
                            query.ToList()
                        }, _language);
                    }
                    else
                    {
                        var query2 = new List<RequestPagedListInExcel>();

                        foreach (var request in query)
                        {
                            var query3 = _mapper.Map<RequestPagedListInExcel>(request);

                            query2.Add(query3);
                        }
                        requestsExcelSheet = ExcelGeneratorEngine.CreateExcel(new List<List<RequestPagedListInExcel>>()
                        {
                            query2
                        }, _language);
                    }

                    var sheet = requestsExcelSheet.ToArray();
                    var sheetBase64 = Convert.ToBase64String(sheet);
                    return GetResponse(sheetBase64);
                }
            }
            catch (Exception ex)
            {
                // Handle the exception
                throw;
            }
        }

        private string generateExportRequestsSqlQuery()
        {
            var sqlQuery = $@"
                        SET TRANSACTION ISOLATION LEVEL READ UNCOMMITTED;
                        SELECT 
                        [t].[ItRequestId], 
                        [t].[RequestOrder] as RequestId, 
                        [t].[CreatedDate],

                        [t].[IsCompleted], 
                        [t].[ModifiedDate],DATEDIFF(DAY, [t].[CreatedDate], GETDATE()) AS DaysRequested,
                        CASE
							WHEN @lang='en' THEN [s].[NameEn]
                            ELSE [s].[NameAr]
						END as ServiceName
                        ,
						CASE
							WHEN  @lang='en' THEN [s].[DisplayNameEn]
							ELSE [s].[DisplayNameAr]
							END as DisplayServiceName,
                        [r0].[Id] as PendingOnId, 
                        CASE 
	                        WHEN @lang='en' THEN [r0].[NameEn]
	                        ELSE [r0].[NameAr]
                        END as RequestPendingOn ,
                        [t].[CreatedByEmpId] as EmployeeId , 
                        CASE 
	                        WHEN @lang='en' THEN [t].[CreatedByNameEn]
	                        ELSE [t].[CreatedByNameAr]
                        END as Employee,
                        CASE 
	                        WHEN @lang='en' THEN  [r1].[NameEn]
	                        ELSE [r1].[NameAr]
                        END as Status,
                        CASE 
	                        WHEN [sd].[Id] IS  NULL THEN [sda].[RequestType]
	                        ELSE 'New'
                        END as SavingType ,
                        CASE 
	                        WHEN [sd].[Id] IS  NULL AND [sda].[RequestType] = 'UpdateTheRationPercentage' THEN [sda].[EffectiveDate]
	                        WHEN [sd].[Id] IS  NULL AND [sda].[RequestType] = 'ContinueTheProgram' THEN [sda].[EffectiveDate]
	                        WHEN [sd].[Id] IS  NULL AND [sda].[RequestType] = 'TemporaryStop'THEN [sda].[TemporaryStopDate]
	                        WHEN [sd].[Id] IS  NULL AND [sda].[RequestType] = 'Withdraw' THEN [sda].[WithdrawTerminationDate]
	                        ELSE [sd].[EffectiveDate]
                        END as EffectiveDate 
                        FROM (
                            SELECT [r].[Id], 
	                        [r].[ServiceId], 
	                        [r].[IsCompleted], 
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
	                        [r].[RequestedBy],
	                        [r].[UserId]
                            FROM [Requests] AS [r]
                            WHERE 
						    ((@serviceId IS NULL) OR [r].[ServiceId] = CAST(@serviceId AS UNIQUEIDENTIFIER))
	                        AND ((@employeeName IS NULL OR @employeeName='') OR ([r].[CreatedByNameEn] =@employeeName OR  @lang='ar'))
	                        AND ((@employeeName IS NULL OR @employeeName='') OR ([r].[CreatedByNameAr] =@employeeName OR  @lang='en'))
	                        AND ((@requestId IS NULL OR @requestId ='') OR (LOWER([r].[RequestOrder]) LIKE '%'+LOWER(@requestId)+'%') OR (LOWER([r].[ItRequestId]) LIKE '%'+LOWER(@requestId)+'%'))
	                        AND ((@statusId IS NULL OR @statusId ='') OR (LOWER([r].[StatusId]) =@statusId) )
                            AND (
                                (@statusIds IS NULL OR @statusIds='')
                                OR [r].[StatusId] IN (SELECT value FROM STRING_SPLIT(@statusIds, ','))
	                        )
	                        AND ((@fromDate IS NULL OR @fromDate ='') OR ([r].[CreatedDate] >= @fromDate))
	                        AND ((@toDate IS NULL OR @toDate ='') OR ([r].[CreatedDate] <= @toDate))
	                        AND ((@requestPendingOnId IS NULL) OR ([r].[RequestPendingOnId] = CAST(@requestPendingOnId AS UNIQUEIDENTIFIER)))
	                        AND ((@employeeId IS NULL OR @employeeId ='') OR ([r].[CreatedByPersonId] = @employeeId))
                            AND ((@isReceived IS NULL OR @isReceived ='') OR ([r].[IsReceived] = @isReceived))
                        ) AS [t]
                        INNER JOIN [Services] AS [s] ON [t].[ServiceId] = [s].[Id]
                        LEFT JOIN [Services] AS [s0] ON [s].[ParentId] = [s0].[Id]
                        LEFT JOIN [RequestPendingOns] AS [r0] ON [t].[RequestPendingOnId] = [r0].[Id]
                        LEFT JOIN [RequestStatuses] AS [r1] ON [t].[StatusId] = [r1].[Id]
                        LEFT JOIN [SavingDeductions] AS [sd] ON [t].[Id] = [sd].[RequestId]
                        LEFT JOIN [SavingDeductionActions] AS [sda] ON [t].[Id] = [sda].[RequestId] order by CreatedDate desc " +
                                    "SET TRANSACTION ISOLATION LEVEL READ COMMITTED;";
            return sqlQuery;
        }

        /// <summary>
        ///     Initiate Request
        /// </summary>
        /// <param name="serviceId"></param>
        /// <param name="userEmail"></param>
        /// <param name="payload"></param>
        /// <param name="languageCode"></param>
        /// <param name="leaveRequestId"></param>
        /// <returns></returns>
        public async Task<ServiceOutput> InitiateRequest(Guid serviceId, string userEmail,
            InitiateRequestDtoRoot payload, Language languageCode, string platform, string leaveRequestId = null)
        {
            try
            {
                var createdUserDetails = await _userCacheService.RestoreUserFromCache(userEmail, languageCode);
                var createdForUserDetails =
                                    ((payload.OnBehalf != null && payload.OnBehalf == true) || payload.OnBehalfType != null) && payload.CreatedForUsername != null
                                        ? await _userCacheService.RestoreUserFromCache(payload.CreatedForUsername, languageCode)
                                        : null;
                if (_configuration["EnvironmentSS:Environment"] == "NonProduction")
                {
                    FluentValidation.Results.ValidationResult validation = await requestValidationService.IsValid(serviceId, createdUserDetails, createdForUserDetails, payload, languageCode, platform);
                    if (!validation.IsValid)
                    {
                        var validationErrors = validation.Errors.Select(error => error.ErrorMessage);
                        string allErrorMessages = string.Join(", ", validationErrors);
                        throw new YouxelException(allErrorMessages);
                    }
                }
                var service = await _serviceRepository.GetAsync(a => a.Id == serviceId, x => x.VisibilityManagements);
                var validate = await _serviceValidator.Validate(service);
                string requestedBy = string.Empty;
                if (!validate.Item1)
                {
                    throw new Exception(validate.Item2);
                }
                var p = new InitiateRequestPayload
                {
                    Payload = payload.Payload
                };

                if (service.Id.ToString() == "33e4ec3a-a114-4009-a3d0-34b163274e45")
                {
                    var visibilityKeys = service?.VisibilityManagements?.ToList();
                    var isValid = selfServiceValidation.ValidateService(service, createdUserDetails, visibilityKeys);
                    if (!isValid)
                    {
                        var message = languageCode == 0 ? "You are not Authorize to resubmit this service" : "ليس لديك الصلاحية لإعادة طلب هذة الخدمة";
                        throw new YouxelException(message);
                    }
                }
                if (createdUserDetails == null)                
                    throw new Exception("Requester user is not found");
                
                /* Add validation "user can't submit more than 3 requests in a minute" */
                string userId = userEmail.Split('@')[0];
                var numberOfRequestsPerMinute = (await _requestRepository.FindAllSelectAsync(s => new
                {
                    CreatedDate = s.CreatedDate
                }, x => x.ServiceId == serviceId && x.UserId == userId && x.CreatedDate.Date == DateTime.UtcNow.Date && x.CreatedDate.Hour == DateTime.UtcNow.Hour))
                .OrderByDescending(x => x.CreatedDate).Take(3).ToList();
                if (numberOfRequestsPerMinute.Count == 3)
                {
                    var minuteDiffernace = (numberOfRequestsPerMinute[0].CreatedDate - numberOfRequestsPerMinute[2].CreatedDate).Minutes;
                    var minuteDiffernaceNow = (DateTime.UtcNow - numberOfRequestsPerMinute[0].CreatedDate).Minutes;
                    if (minuteDiffernace == 0 && minuteDiffernaceNow == 0)
                    {
                        throw new YouxelException("Requester user can't submit more than 3 requests in a minute");
                    }
                }                 
                bool isSavingDeductionSerive = string.Equals(service.BusinessServiceName, Constants.SavingServiceName, StringComparison.InvariantCultureIgnoreCase);
                bool isExternalDataSharing = false;
                if (isSavingDeductionSerive || isExternalDataSharing)
                {
                    if (!ScriptsValidator.IsSecureInput((p.Payload[1].value[0]).ToString()))
                    {
                        LogWriter.LogWrite("input contains html tags", "ExternalDataSharing", (p.Payload[1].value[0]).ToString());
                        throw new ArgumentException("Input is invalid");
                    }
                }
                SavingDeductionsFormDto savingDeductionFromDto = null;

                if (isSavingDeductionSerive)
                {
                    if (createdUserDetails.ERPEmployeeId == null)
                        throw new BusinessException(nameof(createdUserDetails.ERPEmployeeId));

                    var savingDeduction = await selfServiceValidation.ValidateServicesVisibility(createdUserDetails, new Service[] { service });
                    if (!savingDeduction.Any())
                        throw new UnauthorizedAccessException();
                    UserDataValidator userDataValidator = new UserDataValidator();
                    UserData userData = userDataValidator.Parse((p.Payload[1].value[0]).ToString());
                    savingDeductionFromDto = _savingDeductionService.PrepareSavingDeductionDto(p.Payload);

                    if (_configuration["EnvironmentSS:Environment"] == "Production")
                    {
                        if (!await _savingDeductionService.IsValidLookups(savingDeductionFromDto, languageCode))
                        {
                            return new ServiceOutput()
                            {
                                Success = false,
                            };
                        }
                        if (!await _savingDeductionService.CanSavingDeductionAsync(createdUserDetails.ERPEmployeeId, Enum.Parse<SavingDeductionRequestType>(savingDeductionFromDto.RequestType.key), savingDeductionFromDto.WithdrawTerminationDate))
                        {
                            return new ServiceOutput()
                            {
                                Success = false
                            };
                        }
                        if (!await _savingDeductionService.ValidateFormDataAsync(savingDeductionFromDto))
                        {
                            return new ServiceOutput()
                            {
                                Success = false
                            };
                        }
                    }                    
                } 

                if (isExternalDataSharing)
                {
                    ExternaldataSharingFormDto externalDataSharingFormDto = _externalDataSharingService.PrepareExternalDataSharingDto(p.Payload);

                    if (!externalDataSharingFormDto.IsModelStateValid())
                        return new ServiceOutput()
                        {
                            Success = false
                        };


                    if (!await _externalDataSharingService.IsValidLookupsAsync(externalDataSharingFormDto, languageCode))
                        return new ServiceOutput()
                        {
                            Success = false
                        };
                }

              

                if (service.Id.ToString() == "5bb23530-e291-4206-a3e7-72541f343451" && _configuration["EnvironmentSS:Environment"] == "NonProduction")
                {
                    var User_Id = userEmail.Split('@')[0];
                    var list = await GetListOfPreviousRequestsForEducationAllowance(User_Id , payload);
                    var Submited_Row = (SubmittedRowDataJsonValueDto)JsonConvert.DeserializeObject<SubmittedRowDataJsonValueDto>(payload.Payload[1].value[0].ToString());


                    var list_grouped = list.GroupBy(x => x.AcademicYear).ToList();
                    var list_grouped_keys = new List<string>();
                    list_grouped.ForEach(x => list_grouped_keys.Add(x.Key));

                    if (list_grouped_keys.Contains(Submited_Row.AcademicYear.Key))
                    {
                        var Dependent_National_IDs = new List<string>();
                        var dataForRequestedAcademicYear = list_grouped.FirstOrDefault(x => x.Key == Submited_Row.AcademicYear.Key);
                        foreach (var item in dataForRequestedAcademicYear)
                        {
                            item.DependentNames.ForEach(x => Dependent_National_IDs.Add(x.NationalId.ToString()));
                        }
                        var Dependent_Count = Dependent_National_IDs.Distinct().Count();
                        if (Dependent_Count > 3)
                        {
                            return new ServiceOutput()
                            {
                                Success = false,
                                MessageCode = "ViolatingPolicy",
                                Result = new Youxel.BaseServices.Models.Result { Data = "ViolatingPolicy" }
                            };
                        }
                    }
                }

                
                //Sent request on behalf with selected user details as a creator
                if ((payload.OnBehalfReplace != null && payload.OnBehalfReplace == true) || (payload.OnBehalf != null && payload.OnBehalf == true) || payload.OnBehalfType != null)
                {
                    requestedBy = userEmail;

                    if (payload.OnBehalfType == OnBehalfType.GSTC)
                    {
                        createdUserDetails = createdForUserDetails;
                        if (!_gstcService.IsBusinessServiceHasGSTC(service.BusinessServiceName))
                            throw new BusinessException("ERR_INV_INT_01");
                        var gstcSupervisorRoot = new
                        {
                            UserEmail = userId,
                            RoleId = _configuration["GstcSuperVisorsRoleId"]
                        };
                        var IsUserInSupervisorRole = await _restSharpContainer.SendRequest<bool>(_microServicesUrls.IsUserInRole, Method.POST, gstcSupervisorRoot);
                        if (!IsUserInSupervisorRole)
                            throw new BusinessException("ERR_INV_INT_02");
                        var gstcRoot = new
                        {
                            UserEmail = createdUserDetails.MailNickname,
                            RoleId = _configuration["GstcUsersRoleId"]
                        };
                        var IsUserInGSTCRole = await _restSharpContainer.SendRequest<bool>(_microServicesUrls.IsUserInRole, Method.POST, gstcRoot);
                        if (!IsUserInGSTCRole)
                            throw new BusinessException("ERR_INV_INT_03");
                        createdUserDetails.UserProfileInfoAd.MailNickname = userEmail.Split('@')[0];
                        createdUserDetails.Mail = userEmail;
                    }
                    else if (payload.OnBehalfType == OnBehalfType.IT)
                    {
                        // On bhalf chech service visibilty by Id
                        var obBehafService = await _serviceRepository.GetAsync(a => a.Id.ToString() == "84A6AF1D-2641-4405-840D-7C0D0C7BA049", x => x.VisibilityManagements);
                        var visibilityKeys = obBehafService?.VisibilityManagements?.ToList();
                        var isValid = selfServiceValidation.ValidateService(obBehafService, createdUserDetails, visibilityKeys);
                        if (!isValid)
                            throw new BusinessException("ERR_INV_INT_03");

                        createdUserDetails = createdForUserDetails;
                    }
                    else
                        throw new BusinessException("ERR_INV_INT_03");

                }
                var userProfileDetails = ManualMapperConfig.UserProfile(createdUserDetails);

                var employeeData = GetEmployeeData(createdUserDetails);

                /* For Training Requst Service , update payload with courseTrainingBudgetID */
                Guid courseTrainingBudgetID = Guid.NewGuid();
                if (service.BusinessServiceName == "TrainingRequest")
                {
                    payload.Payload[1].value[0].courseTrainingBudgetId.Value = courseTrainingBudgetID;
                }
                var requestDto = new AddRequestDto
                {
                    OnBehalf = payload.OnBehalf,
                    Employee = createdUserDetails,
                    CreatedByEmployee = createdForUserDetails,
                    SubmittedRowDataJson = JsonConvert.SerializeObject(payload.Payload),
                    ServiceId = serviceId,
                    OnBehalfType = payload.OnBehalfType,
                };
                var request = _mapper.Map<Request>(requestDto);
                request.FormCode = payload.FormCode;
                request.RequestOrder = service.ServiceRequestPrefix + "-" +
                                       _requestRepository.GetNextSequenceValue("RequestSequence");
                request.FormVersion = payload.FormVersion;
                request.LeaveRequestId = leaveRequestId;
                request.ServiceVersionNumber = service.VersionNumber;
                OnBehalf onGstcBehalf = null;
                if (service.BusinessServiceName == "OfficersRewards")
                {
                    SeizureRequestDto form = JsonConvert.DeserializeObject<SeizureRequestDto>(payload.Payload[1].value[0].ToString());
                    if (form == null)
                        throw new YouxelException("Input is invalid");

                    var speicalSeizureNumber =  _seizureService.SeizureMainViolationPrefix(form.MainViolationType?.key) + "-" + form.SeizureReportNumber;
                    
                    if (!(await _seizureService.CheckForSeizureNotRepeatedReport(speicalSeizureNumber)))
                        throw new YouxelException("Can't submit This seizre report again.");
                    var seizureEntity = _mapper.Map<SeizureRequest>(form);
                    seizureEntity.SeizureSpecialNumber = speicalSeizureNumber;
                    seizureEntity.status = 0;
                    seizureEntity.RequestOrder =request.RequestOrder;
                    seizureEntity = _seizureService.CalculatSeizureReward(seizureEntity);
                    seizureEntity = _seizureService.CalculatSeizureOfficersReward(seizureEntity, seizureEntity.TotalReward);
                    seizureEntity.TotalUpdatedReward = seizureEntity.TotalReward;
                    seizureEntity.RequestId = request.Id;
                    await _seizureRepository.AddAsync(seizureEntity); 

                }
                if (request.OnBehalfType != null && request.OnBehalfType == Entities.Enum.OnBehalfType.GSTC)
                { 
                    onGstcBehalf = new OnBehalf
                    {
                        RequestBy = requestedBy,
                        OnBehalfType = request.OnBehalfType.Value,
                        PendingOn = null,
                        RequestDate = request.CreatedDate,
                        RequesterName = createdForUserDetails.NameEn,
                        RequestId = request.RequestOrder,
                        RequestStatusAr = null,
                        RequestStatusEn = null,
                        ServiceName = service.NameEn,
                        SupportRepesentative = requestedBy
                    };
                }
                var dto = _bpmRepository.PrepareInitiateBpmRequestDto(p, service, userProfileDetails, languageCode, request.RequestOrder, false, requestedBy, onGstcBehalf);
                request.SubmittedProvisionServiceJson = "{\"ProvisionServiceRq\":" + JsonConvert.SerializeObject(dto) + "}";
                request.Platform = platform;
                request.RequestedBy = requestedBy;
                request.IsWithdrawal = payload.isWithdrawal == "TRUE";
                var entity = await _requestRepository.AddAsync(request);              
                var affectedRows = await _uow.CommitAsync();
                if (affectedRows <= 0) 
                    throw new YouxelException("Error Adding Request");
                if (entity == null)
                    throw new Exception("Request Not Added To Database");
                SavingDeductionResponseDto addedSavingDecution = new SavingDeductionResponseDto();
                SavingDeductionAction addedSavingDecutionAction = null;

                /* For Training Requst Service , Insert into TR_CourseTrainingRequest table */
                if (service.BusinessServiceName == "TrainingRequest")
                {
                    string courseGUID = payload.Payload[1]?.value[0]?.courseTitle?.key?.Value;
                    if (!courseGUID.IsNullOrEmpty())
                    {
                        TR_CourseTrainingBudget tR_CourseTrainingBudget = new TR_CourseTrainingBudget
                        {
                            Id = courseTrainingBudgetID,
                            CourseId = new Guid(courseGUID),
                            UserId = request.UserId,
                            RequestOrder = request.RequestOrder,
                            Status = "PendingApproval",
                            CreatedAt = DateTime.Now
                        };
                        await _trainingBudgetService.LinkEmployeeBudgetWithCourse(tR_CourseTrainingBudget);
                    }
                }
                else if (isSavingDeductionSerive)
                {
                    savingDeductionFromDto.RequestId = entity.Id;
                    savingDeductionFromDto.RequestOrder = entity.RequestOrder;
                    var savingDeductionResult = false;
                    switch (Enum.Parse<SavingDeductionRequestType>(savingDeductionFromDto.RequestType.key))
                    {
                        case SavingDeductionRequestType.New:
                            addedSavingDecution = await _savingDeductionService.AddSavingDeductionAsync(savingDeductionFromDto, createdUserDetails);
                            savingDeductionResult = addedSavingDecution.Result;
                            break;
                        case SavingDeductionRequestType.UpdateTheRationPercentage:
                        case SavingDeductionRequestType.TemporaryStop:
                        case SavingDeductionRequestType.Withdraw:
                        case SavingDeductionRequestType.ContinueTheProgram:
                            var savingDeduction = await _savingDeductionService.GetAsync(createdUserDetails.ERPEmployeeId);
                            if (savingDeduction != null)
                            {
                                savingDeductionFromDto.SavingDeductionId = savingDeduction.Id;
                                addedSavingDecutionAction = await _savingDeductionActionService.AddSavingDeductionActionAsync(savingDeductionFromDto);
                                savingDeductionResult = addedSavingDecutionAction != null;
                                addedSavingDecution.SavingDeductionDto = savingDeduction;
                            }
                            break;
                    }

                    if (savingDeductionResult)
                    {
                        var newitem = JToken.FromObject(_savingDeductionService.PrepareSavingDeductionBPMDto(addedSavingDecution.SavingDeductionDto, savingDeductionFromDto));
                        var newlist = p.Payload.ToList();
                        userProfileDetails.UserERP.EmployeeId = createdUserDetails.ERPEmployeeId;

                        newlist.Add(new InitiateRequestDto() { id = "savingsDeductionsRequest", name = "savingsDeductionsRequest", label = "savingsDeductionsRequest", @type = "customComponent", value = new List<dynamic>() { newitem } });
                        p.Payload = newlist.ToArray();
                        //Update provision
                        var dto_saving = _bpmRepository.PrepareInitiateBpmRequestDto(p, service, userProfileDetails, languageCode, request.RequestOrder, false, requestedBy, onGstcBehalf);
                        request.SubmittedProvisionServiceJson = "{\"ProvisionServiceRq\":" + JsonConvert.SerializeObject(dto_saving) + "}";
                        var entity_saving = await _requestRepository.UpdateAsync(request);
                        await _uow.CommitAsync();
                    }
                }

                var fileIds = await AddRequestSubmittedAttachment(entity.Id, payload, employeeData);

                if (service.IsBpmAttachmentRequired)
                    if (fileIds.Count > 0)
                    {
                        var attachments = await GetAttachmentsBase64(fileIds);
                        var bpmAttachments = new List<BpmInitiateAttachmentDto>();
                        attachments.ForEach(e =>
                        {
                            var att = new BpmInitiateAttachmentDto
                            {
                                FileName = e.AttachmentName,
                                FileContent = e.AttachmentContent
                            };
                            bpmAttachments.Add(att);
                        });
                        var at = p.Payload.FirstOrDefault(x => x.name == "attachments");
                        if (at != null)
                            at.value = JsonConvert.DeserializeObject<List<dynamic>>(
                                JsonConvert.SerializeObject(bpmAttachments));
                    }

                var bpmResult = await _bpmRepository.InitiateBpmRequest(service, userProfileDetails, languageCode, p,
                    entity.RequestOrder, false, requestedBy, onGstcBehalf);

                if (!bpmResult)
                {
                    await _requestMonitorRepository.AddAsync(new RequestsMonitor()
                    {
                        RequestId = entity.Id,
                        RequestOrder = entity.RequestOrder,
                        NumberOfRetry = 0,
                        Status = "1"
                    });


                    if (isSavingDeductionSerive)
                    {
                        await _savingDeductionService.RejectRequestAsync(addedSavingDecution?.SavingDeduction, addedSavingDecutionAction);

                        LogWriter.LogWrite($"Request {entity.RequestOrder} has rejected because of bpm failure", "InitiateRequest", "SavingDeductionService");
                    }
                    await _uow.CommitAsync();

                    var message = SystemMessages.GetErrorMessage("ERR_INT_06");
                    throw new YouxelException(message);
                }

                return GetResponse(request.RequestOrder);
            }
            catch (YouxelException message)
            {
                throw new YouxelException(message.Message);
            }
            catch (Exception e)
            {
                var message = SystemMessages.GetErrorMessage("ERR_INT_05");
                throw new YouxelException(message);
            }
        }

        /// <summary>
        ///   Initiate Job Vacancy Request(bpm request id)
        /// </summary>
        /// <param name="serviceId"></param>
        /// <param name="userEmail"></param>
        /// <param name="payload"></param>
        /// <param name="languageCode"></param>
        /// <param name="leaveRequestId"></param>
        /// <returns></returns>
        public async Task<ServiceOutput> InitiateJobVacancyRequest(Guid serviceId, string userEmail,
            InitiateJobVacencyDto Request, Language languageCode, string leaveRequestId = null)
        {
            //InitiateJobVaccencyDto
            try
            {
                if (await ValidateJobVacancies(Request.Payload, userEmail))
                {
                    return GetResponse(null, "ERR_EMS_Internal_Job", false);
                }

                var response = new List<InitiateJobVacancyResponseDto>();
                var service = await _serviceRepository.GetAsync(a => a.Id == serviceId);
                var createdUserDetails = await _userCacheService.RestoreUserFromCache(userEmail, languageCode);

                _logger.LogError("requester data At initiating Request" + JsonConvert.SerializeObject(createdUserDetails));
                if (createdUserDetails == null)
                {
                    throw new Exception("Requester user is not found");
                }
                var userProfileDetails = ManualMapperConfig.UserProfile(createdUserDetails);
                var employeeData = GetEmployeeData(createdUserDetails);
                var createdForUserDetails =
              Request.OnBehalf != null && Request.OnBehalf == true && Request.CreatedForUsername != null
                  ? await _userCacheService.RestoreUserFromCache(Request.CreatedForUsername, languageCode)
                  : null;

                //When using on behalf in EMS Services we Should fill this variable
                string requestedBy = "";

                foreach (var item in Request.Payload)
                {
                    var job = await _jobVaccancyRepository.FirstOrDefaultAsync(x => x.Code == item.JobCode);
                    item.Payload[1].value.Add(job);

                    //InitiateRequestDto[] payload=new InitiateRequestDto[1]; ;
                    //payload[0].name = "newInternalJobVacancy";
                    //List<dynamic> jobValue = new List<dynamic>();
                    //jobValue.Add(job);
                    //payload[0].value = jobValue;
                    var requestDto = new AddRequestDto
                    {
                        OnBehalf = Request.OnBehalf,
                        Employee = createdUserDetails,
                        CreatedByEmployee = createdUserDetails,                 //createdForUserDetails,
                        SubmittedRowDataJson = JsonConvert.SerializeObject(item.Payload),
                        ServiceId = serviceId
                    };

                    var request = _mapper.Map<Request>(requestDto);
                    request.FormCode = Request.FormCode;
                    request.RequestOrder = service.ServiceRequestPrefix + "-" +
                                           _requestRepository.GetNextSequenceValue("RequestSequence");
                    request.FormVersion = Request.FormVersion;
                    request.LeaveRequestId = leaveRequestId;
                    request.ServiceVersionNumber = service.VersionNumber;

                    var p = new InitiateRequestPayload
                    {
                        Payload = item.Payload

                    };


                    var dto = _bpmRepository.PrepareInitiateBpmRequestDto(p, service, userProfileDetails, languageCode, request.RequestOrder, false, requestedBy);
                    request.SubmittedProvisionServiceJson = "{\"ProvisionServiceRq\":" + JsonConvert.SerializeObject(dto) + "}";

                    job.JobStatusId = 2;
                    
                    var entity = await _requestRepository.AddAsync(request);


                    var affectedRows = await _uow.CommitAsync();
                    if (affectedRows <= 0) throw new YouxelException("Error Adding Request");
                    if (entity == null) throw new Exception("Request Not Added To Database");


                    var bpmResult = await _bpmRepository.InitiateBpmRequest(service, userProfileDetails, languageCode, p,
                 entity.RequestOrder, false, requestedBy);
                    if (bpmResult)
                    {
                        //request.SubmittedProvisionServiceJson = bpmResult.Item2;
                        //_requestRepository.Update(request);
                        job.RequestId = request.Id;
                        job.RequestOrder = request.RequestOrder;
                        job.HiringMangerEmail = createdUserDetails.Mail;
                        job.CreatedDate = DateTime.Now;
                        await _jobVaccancyRepository.UpdateAsync(job);
                        affectedRows = await _uow.CommitAsync();
                        if (affectedRows <= 0) throw new YouxelException("Error Updating Request With ProvisionService Json");
                    }
                    if (!bpmResult)
                    {
                        _logger.LogError(" initiating Request Response" + JsonConvert.SerializeObject(p));
                        var message = SystemMessages.GetErrorMessage("ERR_INT_06");
                        throw new YouxelException(message);
                    }
                    response.Add(new InitiateJobVacancyResponseDto() { RequestId = request.Id, RequestOrder = request.RequestOrder });
                }







                //var fileIds = await AddRequestSubmittedAttachment(entity.Id, payload, employeeData);
                //  var nextApproval = await _specialCircuTransferRequestInternalServices.GetNextApproval(request, null, true);
                //string values = Convert.ToString(payload.Payload[1].value[0]);
                //var res = values.Replace("$#nextApproval#$", nextApproval);
                //payload.Payload[1].value[0] = res;

                // payload.Payload[1].value[0]["nextApproval"] = nextApproval;


                //if (service.IsBpmAttachmentRequired)
                //    if (fileIds.Count > 0)
                //    {
                //        var attachments = await GetAttachmentsBase64(fileIds);
                //        var bpmAttachments = new List<BpmInitiateAttachmentDto>();
                //        attachments.ForEach(e =>
                //        {
                //            var att = new BpmInitiateAttachmentDto
                //            {
                //                FileName = e.AttachmentName,
                //                FileContent = e.AttachmentContent
                //            };
                //            bpmAttachments.Add(att);
                //        });
                //        var at = p.Payload.FirstOrDefault(x => x.name == "attachments");
                //        if (at != null)
                //            at.value = JsonConvert.DeserializeObject<List<dynamic>>(
                //                JsonConvert.SerializeObject(bpmAttachments));
                //    }





                return GetResponse(response);

                //    new
                //{
                //    id = request.Id,
                //    requestOrder = request.RequestOrder
                //   // nextApproval = nextApproval // that is for testing
                //});
            }
            catch (Exception e)
            {
                LogWriter.LogWrite(e.Message, "InitiateRequest", "Email:{" + userEmail + "} , stack: " + e.StackTrace);
                _logger.LogError("Error At initiating Request" + JsonConvert.SerializeObject(e.Message));
                var message = SystemMessages.GetErrorMessage("ERR_INT_05");
                throw new YouxelException(message);
            }
        }

        /// <summary>
        ///   Initiate Transfer Special Circumstances Request(bpm request id)
        /// </summary>
        /// <param name="serviceId"></param>
        /// <param name="userEmail"></param>
        /// <param name="payload"></param>
        /// <param name="languageCode"></param>
        /// <param name="leaveRequestId"></param>
        /// <returns></returns>
        public async Task<ServiceOutput> InitiateTransferSpecialCircumstancesRequest(Guid serviceId, string userEmail,
            InitiateRequestDtoRoot payload, Language languageCode, string leaveRequestId = null)
        {
            try
            {
                if (!string.IsNullOrEmpty(userEmail))
                {
                    var userId = Regex.GetUserId(userEmail).ToLower();
                    var userRequest = await _requestRepository.GetAsync(r => r.ServiceId == serviceId && r.IsCompleted != true && (r.UserId.ToLower() == userId || r.CreatedByEmail.ToLower() == userEmail.ToLower()));
                    if (userRequest != null)
                        return GetResponse(null, "ERR_EMS_Internal_39", false);
                }
                var service = await _serviceRepository.GetAsync(a => a.Id == serviceId);
                var createdUserDetails = await _userCacheService.RestoreUserFromCache(userEmail, languageCode);
                _logger.LogError("requester data At initiating Request" + JsonConvert.SerializeObject(createdUserDetails));
                if (createdUserDetails == null)
                {
                    throw new Exception("Requester user is not found");
                }
                var createdForUserDetails =
                    payload.OnBehalf != null && payload.OnBehalf == true && payload.CreatedForUsername != null
                        ? await _userCacheService.RestoreUserFromCache(payload.CreatedForUsername, languageCode)
                        : null;

                var userProfileDetails = ManualMapperConfig.UserProfile(createdUserDetails);
                var employeeData = GetEmployeeData(createdUserDetails);
                var requestDto = new AddRequestDto
                {
                    OnBehalf = payload.OnBehalf,
                    Employee = createdUserDetails,
                    CreatedByEmployee = createdForUserDetails,
                    SubmittedRowDataJson = JsonConvert.SerializeObject(payload.Payload),
                    ServiceId = serviceId
                };
                var request = _mapper.Map<Request>(requestDto);
                request.FormCode = payload.FormCode;
                request.RequestOrder = service.ServiceRequestPrefix + "-" +
                                       _requestRepository.GetNextSequenceValue("RequestSequence");
                request.FormVersion = payload.FormVersion;
                request.LeaveRequestId = leaveRequestId;
                request.ServiceVersionNumber = service.VersionNumber;

                //When using on behalf in EMS Services we Should fill this variable
                string requestedBy = "";

                var nextApproval = await _specialCircuTransferRequestInternalServices.GetNextApproval(request, null, true);
                payload.Payload[1].value[0]["nextApproval"] = nextApproval;

                var p = new InitiateRequestPayload
                {
                    Payload = payload.Payload
                };

                var dto = _bpmRepository.PrepareInitiateBpmRequestDto(p, service, userProfileDetails, languageCode, request.RequestOrder, false, requestedBy);
                request.SubmittedProvisionServiceJson = "{\"ProvisionServiceRq\":" + JsonConvert.SerializeObject(dto) + "}";

                var entity = await _requestRepository.AddAsync(request);
                var affectedRows = await _uow.CommitAsync();
                if (affectedRows <= 0) throw new YouxelException("Error Adding Request");
                if (entity == null) throw new Exception("Request Not Added To Database");

                //_logger.LogError("request committed to selfservice db  " + entity.RequestOrder);

                var fileIds = await AddRequestSubmittedAttachment(entity.Id, payload, employeeData);
                //string values = Convert.ToString(payload.Payload[1].value[0]);
                //var res = values.Replace("$#nextApproval#$", nextApproval);
                //payload.Payload[1].value[0] = res;





                if (service.IsBpmAttachmentRequired)
                    if (fileIds.Count > 0)
                    {
                        var attachments = await GetAttachmentsBase64(fileIds);
                        var bpmAttachments = new List<BpmInitiateAttachmentDto>();
                        attachments.ForEach(e =>
                        {
                            var att = new BpmInitiateAttachmentDto
                            {
                                FileName = e.AttachmentName,
                                FileContent = e.AttachmentContent
                            };
                            bpmAttachments.Add(att);
                        });
                        var at = p.Payload.FirstOrDefault(x => x.name == "attachments");
                        if (at != null)
                            at.value = JsonConvert.DeserializeObject<List<dynamic>>(
                                JsonConvert.SerializeObject(bpmAttachments));
                    }

                //_logger.LogError("Before send bpm request " + entity.RequestOrder);

                var bpmResult = await _bpmRepository.InitiateEmsBpmRequest(service, userProfileDetails, languageCode, p,
                    entity.RequestOrder, false, requestedBy);

                //_logger.LogError("after receive bpm response " + entity.RequestOrder );
                //if (bpmResult)
                //{
                //    //request.SubmittedProvisionServiceJson = bpmResult.Item2;
                //    //_requestRepository.Update(request);
                //    affectedRows = await _uow.CommitAsync();
                //    if (affectedRows <= 0) throw new YouxelException("Error Updating Request With ProvisionService Json");
                //}

                if (!bpmResult)
                {
                    _logger.LogError(" initiating Request Response" + JsonConvert.SerializeObject(p));
                    var message = SystemMessages.GetErrorMessage("ERR_INT_06");
                    throw new YouxelException(message);
                }

                return GetResponse(new
                {
                    id = request.Id,
                    requestOrder = request.RequestOrder,
                    nextApproval = nextApproval // that is for testing
                });
            }
            catch (Exception e)
            {
                _logger.LogError("Error At initiating Request" + JsonConvert.SerializeObject(e.Message));
                var message = SystemMessages.GetErrorMessage("ERR_INT_05");
                throw new YouxelException(message);
            }
        }

        /// <summary>
        ///     Initiate Job Application Request
        /// </summary>
        /// <param name="serviceId"></param>
        /// <param name="userEmail"></param>
        /// <param name="payload"></param>
        /// <param name="languageCode"></param>
        /// <param name="leaveRequestId"></param>
        /// <returns></returns>
        public async Task<ServiceOutput> InitiateJobApplicationRequest(Guid serviceId, string userEmail,
            InitiateJobApplicationRequestDtoRoot payload, Language languageCode, string platform, string leaveRequestId = null)
        {
            try
            {
                var service = await _serviceRepository.GetAsync(a => a.Id == serviceId);
                if (service == null)
                    throw new Exception("Service Not Found!");
                var validate = await _serviceValidator.Validate(service);
                if (!validate.Item1)
                    throw new Exception(validate.Item2);

                #region IsAvailableForApplyingToVacancy
                var userId = Regex.GetUserId(userEmail).ToLower();
                var employeeProfile = await _employeeProfileRepository.GetAsync(e => e.EmployeeEmail == userEmail);
                if (employeeProfile == null)
                    return GetResponse(null, "ERR_EMS_Internal_42", false);

                int days = Math.Abs((DateTime.Now - employeeProfile.PositionStartDate).Days);
                double years = days / 365.25;
                if (years < 1)
                    return GetResponse(null, "ERR_EMS_Internal_45", false);

                var jobApplications = await _jobApplicationRepository.GetAllAsync(j => j.CreatedByUserId.ToLower() == userId);
                if (jobApplications.Any())
                {
                    var settingsConfiguration = await _generalSettingsConfigRepository.GetAsync(s => s.IsDeleted == false);
                    if (settingsConfiguration == null)
                        return GetResponse(null, "ERR_INT_01", false);

                    var applicationsInLastYear = jobApplications.Where(j => j.CreatedDate > DateTime.Now.AddYears(-1));
                    if (applicationsInLastYear.Count() >= settingsConfiguration.AllowedNumOfJobApplication)
                        return GetResponse(null, "ERR_EMS_Internal_43", false);

                    var openApplications = jobApplications.Where(j => j.RequestStatusId == (int)Domain.Enum.Status.InProgress);
                    if (openApplications.Count() >= settingsConfiguration.NumOfActiveApplicationAtTime)
                        return GetResponse(null, "ERR_EMS_Internal_44", false);

                    var applicationInSameJobVacancy = jobApplications.FirstOrDefault(j => j.JobVacancyId == payload.JobVacancyRequestId);
                    if (applicationInSameJobVacancy != null)
                        return GetResponse(null, "ERR_EMS_Internal_46", false);
                }        
                #endregion

                var jobVacancy = await _jobVaccancyRepository.GetAsync(c => c.Id == payload.JobVacancyRequestId);
                if (jobVacancy == null) throw new YouxelException("Job Vacancy Not Found!");
                var newPayload = payload.Payload.FirstOrDefault(r => r.name.ToString().Contains("new"));
                newPayload.value[0]["jobVacancyRequestId"] = jobVacancy.RequestOrder;
                var p = new InitiateRequestPayload
                {
                    Payload = payload.Payload
                };

                var createdUserDetails = await _userCacheService.RestoreUserFromCache(userEmail, languageCode);
                _logger.LogError("requester data At initiating Request" + JsonConvert.SerializeObject(createdUserDetails));
                if (createdUserDetails == null)
                    throw new Exception("Requester user is not found");

                var createdForUserDetails =
                    payload.OnBehalf != null && payload.OnBehalf == true && payload.CreatedForUsername != null
                        ? await _userCacheService.RestoreUserFromCache(payload.CreatedForUsername, languageCode)
                        : null;
                string requestedBy = string.Empty;
                //Sent request on behalf with selected user details as a creator
                if ((payload.OnBehalfReplace != null && payload.OnBehalfReplace == true) && (payload.OnBehalf != null && payload.OnBehalf == true))
                {
                    createdUserDetails = createdForUserDetails;
                    requestedBy = userEmail;
                }
                var userProfileDetails = ManualMapperConfig.UserProfile(createdUserDetails);
                var employeeData = GetEmployeeData(createdUserDetails);
                var requestDto = new AddRequestDto
                {
                    OnBehalf = payload.OnBehalf,
                    Employee = createdUserDetails,
                    CreatedByEmployee = createdForUserDetails,
                    SubmittedRowDataJson = JsonConvert.SerializeObject(payload.Payload),
                    ServiceId = serviceId
                };
                var request = _mapper.Map<Request>(requestDto);
                request.FormCode = payload.FormCode;
                request.RequestOrder = service.ServiceRequestPrefix + "-" +
                                       _requestRepository.GetNextSequenceValue("RequestSequence");
                request.FormVersion = payload.FormVersion;
                request.LeaveRequestId = leaveRequestId;
                request.ServiceVersionNumber = service.VersionNumber;
                var dto = _bpmRepository.PrepareInitiateBpmRequestDto(p, service, userProfileDetails, languageCode, request.RequestOrder, false, requestedBy);

                request.SubmittedProvisionServiceJson = "{\"ProvisionServiceRq\":" + JsonConvert.SerializeObject(dto) + "}";
                request.Platform = platform;
                request.RequestedBy = requestedBy;
                var entity = await _requestRepository.AddAsync(request);
                var affectedRows = await _uow.CommitAsync();
                if (affectedRows <= 0) throw new YouxelException("Error Adding Request");
                if (entity == null) throw new Exception("Request Not Added To Database");

                var fileIds = await AddRequestSubmittedAttachment(entity.Id, payload, employeeData);
                if (service.IsBpmAttachmentRequired)
                    if (fileIds.Count > 0)
                    {
                        var attachments = await GetAttachmentsBase64(fileIds);
                        var bpmAttachments = new List<BpmInitiateAttachmentDto>();
                        attachments.ForEach(e =>
                        {
                            var att = new BpmInitiateAttachmentDto
                            {
                                FileName = e.AttachmentName,
                                FileContent = e.AttachmentContent
                            };
                            bpmAttachments.Add(att);
                        });
                        var at = p.Payload.FirstOrDefault(x => x.name == "attachments");
                        if (at != null)
                            at.value = JsonConvert.DeserializeObject<List<dynamic>>(
                                JsonConvert.SerializeObject(bpmAttachments));
                    }
                var bpmResult = await _bpmRepository.InitiateBpmRequest(service, userProfileDetails, languageCode, p,
                    entity.RequestOrder, false, requestedBy);
                if (!bpmResult)
                {
                    await _requestMonitorRepository.AddAsync(new RequestsMonitor()
                    {
                        RequestId = entity.Id,
                        RequestOrder = entity.RequestOrder,
                        NumberOfRetry = 0,
                        Status = "1"
                    });
                    await _uow.CommitAsync();
                    _logger.LogError(" initiating Request Response" + JsonConvert.SerializeObject(p));
                    var message = SystemMessages.GetErrorMessage("ERR_INT_06");
                    throw new YouxelException(message);
                }
                //fire event to create new job application
                var (result, messageCode) = await FireDomainEventsForInitiateJobApplicationRequest(jobVacancy, entity);
                if (!result)
                    throw new Exception(messageCode);

                return GetResponse(request.RequestOrder);
            }
            catch (Exception e)
            {
                _logger.LogError("Error At initiating Request" + JsonConvert.SerializeObject(e.Message));
                var message = SystemMessages.GetErrorMessage("ERR_INT_05");
                throw new YouxelException(message);
            }
        }

        /// <summary>
        ///   Initiate Consultation Request(bpm request id)
        /// </summary>
        /// <param name="serviceId"></param>
        /// <param name="userEmail"></param>
        /// <param name="payload"></param>
        /// <param name="languageCode"></param>
        /// <param name="leaveRequestId"></param>
        /// <returns></returns>
        public async Task<ServiceOutput> InitiateConsultationRequest(Guid serviceId, string userEmail,
            InitiateRequestDtoRoot payload, Language languageCode, string leaveRequestId = null)
        {
            try
            {
                var service = await _serviceRepository.GetAsync(a => a.Id == serviceId);
                var createdUserDetails = await _userCacheService.RestoreUserFromCache(userEmail, languageCode);
                _logger.LogError("requester data At initiating Request" + JsonConvert.SerializeObject(createdUserDetails));
                if (createdUserDetails == null)
                {
                    throw new Exception("Requester user is not found");
                }
                var createdForUserDetails =
                    payload.OnBehalf != null && payload.OnBehalf == true && payload.CreatedForUsername != null
                        ? await _userCacheService.RestoreUserFromCache(payload.CreatedForUsername, languageCode)
                        : null;

                var userProfileDetails = ManualMapperConfig.UserProfile(createdUserDetails);
                var employeeData = GetEmployeeData(createdUserDetails);
                var requestDto = new AddRequestDto
                {
                    OnBehalf = payload.OnBehalf,
                    Employee = createdUserDetails,
                    CreatedByEmployee = createdForUserDetails,
                    SubmittedRowDataJson = JsonConvert.SerializeObject(payload.Payload),
                    ServiceId = serviceId
                };
                var request = _mapper.Map<Request>(requestDto);
                request.FormCode = payload.FormCode;
                request.RequestOrder = service.ServiceRequestPrefix + "-" +
                                       _requestRepository.GetNextSequenceValue("RequestSequence");
                request.FormVersion = payload.FormVersion;
                request.LeaveRequestId = leaveRequestId;
                request.ServiceVersionNumber = service.VersionNumber;

                //When using on behalf in EMS Services we Should fill this variable
                string requestedBy = "";

                var p = new InitiateRequestPayload
                {
                    Payload = payload.Payload
                };

                var dto = _bpmRepository.PrepareInitiateBpmRequestDto(p, service, userProfileDetails, languageCode, request.RequestOrder, false, requestedBy);
                request.SubmittedProvisionServiceJson = "{\"ProvisionServiceRq\":" + JsonConvert.SerializeObject(dto) + "}";

                var entity = await _requestRepository.AddAsync(request);
                var affectedRows = await _uow.CommitAsync();
                if (affectedRows <= 0) throw new YouxelException("Error Adding Request");
                if (entity == null) throw new Exception("Request Not Added To Database");

                var fileIds = await AddRequestSubmittedAttachment(entity.Id, payload, employeeData);
                if (service.IsBpmAttachmentRequired)
                    if (fileIds.Count > 0)
                    {
                        var attachments = await GetAttachmentsBase64(fileIds);
                        var bpmAttachments = new List<BpmInitiateAttachmentDto>();
                        attachments.ForEach(e =>
                        {
                            var att = new BpmInitiateAttachmentDto
                            {
                                FileName = e.AttachmentName,
                                FileContent = e.AttachmentContent
                            };
                            bpmAttachments.Add(att);
                        });
                        var at = p.Payload.FirstOrDefault(x => x.name == "attachments");
                        if (at != null)
                            at.value = JsonConvert.DeserializeObject<List<dynamic>>(
                                JsonConvert.SerializeObject(bpmAttachments));
                    }

                var bpmResult = await _bpmRepository.InitiateEmsBpmRequest(service, userProfileDetails, languageCode, p,
                    entity.RequestOrder, false, requestedBy);

                if (!bpmResult)
                {
                    _logger.LogError(" initiating Request Response" + JsonConvert.SerializeObject(p));
                    var message = SystemMessages.GetErrorMessage("ERR_INT_06");
                    throw new YouxelException(message);
                }

                return GetResponse(request.RequestOrder);
            }
            catch (Exception e)
            {
                _logger.LogError("Error At initiating Request" + JsonConvert.SerializeObject(e.Message));
                var message = SystemMessages.GetErrorMessage("ERR_INT_05");
                throw new YouxelException(message);
            }
        }

        /// <summary>
        ///     Get Request Details For View
        /// </summary>
        /// <param name="id"></param>
        /// <param name="lang"></param>
        /// <param name="userEmail"></param>
        /// <returns></returns>
        public async Task<ServiceOutput> GetAsync(string id, string platform, Language lang, string userEmail,bool isAdmin)
        {
            if (_configuration["EnvironmentSS:Environment"] == "NonProduction")
            {                
                if (!isAdmin && !(await ValidateUser(id, userEmail?.Split('@').FirstOrDefault())))
                    throw new YouxelException(_language == Language.En
                                                  ? "You don't have permission to retrive this request comments."
                                                  : "ليس لديك الصلاحيه لتنفيذ هذا الطلب");
            }
            var connectionString = _configuration["ConnectionStrings:SelfServiceDatabase"];
            bool isLanguageEn = Thread.CurrentThread.CurrentCulture.TwoLetterISOLanguageName == Language.En.ToString().ToLower();
            using (var connection = new SqlConnection(connectionString))
            {
                await connection.OpenAsync();

                string commentsQuery = @"SET TRANSACTION ISOLATION LEVEL READ UNCOMMITTED;
                                         select * from RequestComments WHERE RequestId=@requestId;
                                         SET TRANSACTION ISOLATION LEVEL READ COMMITTED";
                string taskQuery = @"SET TRANSACTION ISOLATION LEVEL READ UNCOMMITTED;
                                         Select * from tasks WHERE RequestId=@requestId AND AdditionalDataEditableLevel IS NOT NULL ;
                                         SET TRANSACTION ISOLATION LEVEL READ COMMITTED";
                var basicResult = await connection.QueryAsync<RequestDetailDto>(BuildGetWithTaskAsyncQuery(), new { requesOrder = id });

                var requestDto = basicResult.FirstOrDefault();
                if (requestDto == null)
                    throw new BusinessException("ERR_Internal_031");

                var commentsResult = await connection.QueryAsync<RequestComment>(commentsQuery, new { requestId = requestDto.RequestId });
                var taskResult = await connection.QueryAsync<Task>(taskQuery, new { requestId = requestDto.RequestId });
                await connection.CloseAsync();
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


                var task = taskResult.FirstOrDefault();
                if (task != null)
                {
                    requestDto.AdditionalDataEditableLevel = task.AdditionalDataEditableLevel;
                    requestDto.ActionsMobileVisibility = task.ActionsMobileVisibility;

                }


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
                        .GetAsync(a => a.RequestId == requestDto.RequestId);
                    requestDto.ViewAdditionalForm = JsonConvert.DeserializeObject<object>(addForm?.SubmittedRowDataJson);
                }

                // get view form data from form builder
                requestDto.ViewForm = await _formRepository.GetViewForm(viewRequest);

                requestDto.Employee.Photo = _microServicesUrls.GetUserImageByMail + "?userMail=" +
                                            (requestDto.Employee.Email ?? requestDto.Employee.Name) + "&domain=" +
                                            requestDto.Employee.Domain;

                //condition to force mobile edit false "Devices CR"
                if (platform.ToLower() != "web" && requestDto.IsEditable == true && requestDto.IsMobileEditable.HasValue)
                    requestDto.IsEditable = requestDto.IsMobileEditable;

                await GetPreviousActions(requestDto, userEmail);
                return GetResponse(requestDto);
            }
        }
        private string BuildGetWithTaskAsyncQuery()
        {
            string query = string.Empty;
            query += $@"SET TRANSACTION ISOLATION LEVEL READ UNCOMMITTED;
                        SELECT 
                        T.*,
                        R.*,
                        SF.SubmittedRowDataJson ViewAdditionalForm,
                        S.AdditionalFormCode AdditionalFormCode,
                        S.ViewFromMobile ViewFromMobile,
                        R.Id RequestId,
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
                        FROM  
                        Requests AS R LEFT JOIN Tasks AS T  ON T.RequestId = R.Id 
                        LEFT JOIN RequestPendingOns AS RP ON R.RequestPendingOnId = RP.Id 
                        LEFT JOIN Services AS S ON R.ServiceId = S.Id 
                        LEFT JOIN RequestSubmittedForms AS SF ON R.Id = SF.RequestId 
                        LEFT JOIN RequestStatuses AS ST ON R.StatusId = ST.Id 
                        LEFT JOIN RequestComments AS C ON R.Id = C.RequestId 
                        WHERE R.RequestOrder =@requesOrder;
                        SET TRANSACTION ISOLATION LEVEL READ COMMITTED;";

            return query;
        }




        //public async Task<ServiceOutput> GetAsync(string id, string platform, Language lang, string userEmail)
        //{
        //    var entity = await _requestRepository.FirstOrDefaultAsync(x => x.RequestOrder == id,
        //        include: src => src.Include(s => s.Service)
        //            .Include(st => st.Status)
        //            .Include(st => st.SubmittedForm)
        //            .Include(st => st.RequestPendingOn)
        //            .Include(c => c.Comments));

        //    if (entity == null) throw new BusinessException("ERR_Internal_031");
        //    var requestDto = _mapper.Map<Request, RequestDetailDto>(entity);


        //    var task = await _taskRepository.FirstOrDefaultAsync(t => t.RequestId == requestDto.RequestId && t.AdditionalDataEditableLevel != null);
        //    if (task != null)
        //    {
        //        requestDto.AdditionalDataEditableLevel = task.AdditionalDataEditableLevel;
        //    }


        //    var request = new ViewFormRequest
        //    {
        //        FormCode = entity.FormCode,
        //        Version = entity.FormVersion,
        //        Values = JsonConvert.DeserializeObject<List<ViewValue>>(requestDto.ViewForm.ToString())
        //    };


        //    if (entity.SubmittedForm != null)
        //    {
        //        var requestSubmittedForm = new ViewFormRequest
        //        {
        //            FormCode = entity.AdditionalFormCode,
        //            Version = entity.AdditionalFormVersion,
        //            Values = JsonConvert.DeserializeObject<List<ViewValue>>(requestDto.ViewAdditionalForm.ToString())
        //        };
        //        //requestDto.ViewAdditionalForm = await _formRepository.GetViewForm(requestSubmittedForm);
        //        var addForm = await _uow.GetEntityRepository<RequestSubmittedForms>()
        //            .GetAsync(a => a.RequestId == entity.Id);
        //        requestDto.ViewAdditionalForm = JsonConvert.DeserializeObject<object>(addForm?.SubmittedRowDataJson);
        //        // requestDto.ViewAdditionalForm = await _formRepository.GetViewForm(requestSubmittedForm);
        //    }


        //    // get view form data from form builder
        //    requestDto.ViewForm = await _formRepository.GetViewForm(request);

        //    requestDto.Employee.Photo = _microServicesUrls.GetUserImageByMail + "?userMail=" +
        //                                (requestDto.Employee.Email ?? requestDto.Employee.Name) + "&domain=" +
        //                                requestDto.Employee.Domain;
        //    //requestDto.PreviousActions = _microServicesUrls.GetUserImageByMail + "?userMail=" +
        //    //                         (requestDto.Employee.Email ?? requestDto.Employee.Name) + "&domain=" +
        //    //                         requestDto.Employee.Domain; ;


        //    //condition to force mobile edit false "Devices CR"
        //    if (platform.ToLower() != "web" && requestDto.IsEditable == true && entity.IsMobileEditable.HasValue)
        //        requestDto.IsEditable = entity.IsMobileEditable;

        //    // get previous actions
        //    await GetPreviousActions(requestDto, userEmail);

        //    requestDto.ManipulatePreviousActions();

        //    return GetResponse(requestDto);
        //}

        public async Task<ServiceOutput> GetRequestDetailsAsync(string id)
        {
            var entity = await _requestRepository.FirstOrDefaultAsync(x => x.RequestOrder == id,
                include: src => src.Include(s => s.Service)
                    .Include(st => st.Status)
                    .Include(st => st.SubmittedForm)
                    .Include(st => st.RequestPendingOn)
                    .Include(c => c.Comments));

            if (entity == null) throw new BusinessException("ERR_Internal_031");
            var requestDto = _mapper.Map<Request, RequestDetailDto>(entity);
            await GetPreviousActions(requestDto);
            return GetResponse(requestDto);
        }

        /// <summary>
        /// Get all Request Details and additional form For BPM
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public async Task<ServiceOutput> GetAllRequestDetailsAsync(string id)
        {
            var entity = await _requestRepository.FirstOrDefaultAsync(x => x.RequestOrder == id,
                include: src => src.Include(st => st.SubmittedForm));

            if (entity == null) throw new BusinessException("ERR_Internal_031");
            var requestDto = _mapper.Map<Request, RequestDetailDto>(entity);
            await GetPreviousActions(requestDto);
            if (entity.SubmittedForm == null) return GetResponse(requestDto);
            var addForm = await _uow.GetEntityRepository<RequestSubmittedForms>()
                .GetAsync(a => a.RequestId == entity.Id);

            var res = JsonConvert.DeserializeObject<InitiateRequestDto[]>(addForm?.SubmittedRowDataJson);
            if (res.Length == 0) return GetResponse(requestDto);
            if (res[1]?.name == "newGovernorOvertimeApprovalAdditional")
            {
                requestDto.ViewAdditionalForm = res[1].value[0];
                return GetResponse(requestDto);
            }
            requestDto.ViewAdditionalForm = PrepareForm(JsonConvert.DeserializeObject<InitiateRequestDto[]>(JsonConvert.SerializeObject(res[1]?.value)));
            return GetResponse(requestDto);
        }


        //public async Task<ServiceOutput> GetById(Guid id, Language lang, string userEmail)
        //{
        //    var entity = await _requestRepository.FirstOrDefaultAsync(x => x.Id == id,
        //        include: src => src.Include(s => s.Service)
        //            .Include(st => st.Status)
        //            .Include(st => st.SubmittedForm)
        //            .Include(st => st.RequestPendingOn)
        //            .Include(c => c.Comments));

        //    if (entity == null) throw new BusinessException("ERR_Internal_031");
        //    var requestDto = _mapper.Map<Request, RequestDetailDto>(entity);
        //    var request = new ViewFormRequest
        //    {
        //        FormCode = entity.FormCode,
        //        Version = entity.FormVersion,
        //        Values = JsonConvert.DeserializeObject<List<ViewValue>>(requestDto.ViewForm.ToString())
        //    };


        //    if (entity.SubmittedForm != null)
        //    {
        //        var requestSubmittedForm = new ViewFormRequest
        //        {
        //            FormCode = entity.AdditionalFormCode,
        //            Version = entity.AdditionalFormVersion,
        //            Values = JsonConvert.DeserializeObject<List<ViewValue>>(requestDto.ViewAdditionalForm.ToString())
        //        };
        //        //requestDto.ViewAdditionalForm = await _formRepository.GetViewForm(requestSubmittedForm);
        //        var addForm = await _uow.GetEntityRepository<RequestSubmittedForms>()
        //            .GetAsync(a => a.RequestId == entity.Id);
        //        requestDto.ViewAdditionalForm = JsonConvert.DeserializeObject<object>(addForm?.SubmittedRowDataJson);
        //    }


        //    // get view form data from form builder
        //    requestDto.ViewForm = await _formRepository.GetViewForm(request);

        //    requestDto.Employee.Photo = _microServicesUrls.GetUserImageByMail + "?userMail=" +
        //                                (requestDto.Employee.Email ?? requestDto.Employee.Name) + "&domain=" +
        //                                requestDto.Employee.Domain;
        //    // get previous actions
        //    await GetPreviousActions(requestDto);
        //    return GetResponse(requestDto);
        //}


        public async Task<ServiceOutput> GetById(Guid id, Language lang, string userEmail)
        {
            var connectionString = _configuration["ConnectionStrings:SelfServiceDatabase"];
            bool isLanguageEn = Thread.CurrentThread.CurrentCulture.TwoLetterISOLanguageName == Language.En.ToString().ToLower();
            using (var connection = new SqlConnection(connectionString))
            {
                await connection.OpenAsync();

                string commentsquery = @"SET TRANSACTION ISOLATION LEVEL READ UNCOMMITTED;
                                        Select * from RequestComments WHERE RequestId=@requestId;
                                        SET TRANSACTION ISOLATION LEVEL READ COMMITTED;";
                var basicResult = await connection.QueryAsync<RequestDetailDto>(BuildGetAsyncQuery(), new { requestId = id });
                var commentsResult = await connection.QueryAsync<RequestComment>(commentsquery, new { requestId = basicResult.FirstOrDefault().RequestId });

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
                    var addForm = await _uow.GetEntityRepository<RequestSubmittedForms>()
                        .GetAsync(a => a.RequestId == id);
                    requestDto.ViewAdditionalForm = JsonConvert.DeserializeObject<object>(addForm?.SubmittedRowDataJson);
                }

                // get view form data from form builder
                requestDto.ViewForm = await _formRepository.GetViewForm(viewRequest);

                requestDto.Employee.Photo = _microServicesUrls.GetUserImageByMail + "?userMail=" +
                                            (requestDto.Employee.Email ?? requestDto.Employee.Name) + "&domain=" +
                                            requestDto.Employee.Domain;
                await GetPreviousActions(requestDto, userEmail);
                return GetResponse(requestDto);
            }
        }
        private string BuildGetAsyncQuery()
        {
            string query = string.Empty;
            query += $@"SET TRANSACTION ISOLATION LEVEL READ UNCOMMITTED;
                        SELECT 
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
                        LEFT JOIN RequestSubmittedForms AS SF ON R.Id = SF.RequestId 
                        LEFT JOIN RequestStatuses AS ST ON R.StatusId = ST.Id 
                        LEFT JOIN RequestComments AS C ON R.Id = C.RequestId 
                      
                        WHERE R.Id =@requestId;
                        SET TRANSACTION ISOLATION LEVEL READ COMMITTED;
                        ";

            return query;
        }
        public async Task<ServiceOutput> GetDelegationRequestsNoAsync(string userEmail)
        {
            var delegationServiceId = _configuration["DelegationServiceId"];
            var requests = await _requestRepository.GetAllAsync(
                a => a.CreatedByEmail == userEmail && a.ServiceId == Guid.Parse($"{delegationServiceId}"),
                a => a.RequestOrder, OrderingType.Descending);

            var requestsNo = requests.Select(x => new OptionDto
            {
                Key = x.RequestOrder,
                Text = x.RequestOrder,
                Icon = string.Empty
            }).ToList();


            return GetResponse(requestsNo);
        }
        
      
        public async Task<ServiceOutput> GetChangeHRPolicyRequestsAsync(int pageNum, int pagesize, string keyWord)
        {
            var changeHRPolicyServiceId = _configuration["ChangeHRPolicyServiceId"];

            var limit = pagesize;

            var offset = --pageNum * pagesize;

            var orderByValue = new[] { new SortModel { ColId = "CreatedDate", Sort = "desc" } };

            var query = await _requestRepository.FindAllAsync(
                a => a.ServiceId == Guid.Parse($"{changeHRPolicyServiceId}") && a.StatusId == 4, orderByValue);

            var requests = _mapper.Map<IEnumerable<Request>, IEnumerable<ChangeHRPolicyRequestPagedList>>(query);

            var requestsDto = new List<ChangeHRPolicyRequestsDto>();

            foreach (var req in requests)
            {
                req.Controls = JsonConvert.DeserializeObject<ChangeHRPolicyValuesDto>(req.ViewForm.ToString());

                var values = req.Controls[1];

                requestsDto.Add(new ChangeHRPolicyRequestsDto
                {
                    Id = req.Id,
                    RequestId = req.RequestId,
                    EmployeeName = req.Employee.Name,
                    EmployeePosition = req.Employee.Position,
                    EmployeePhoto = _microServicesUrls.GetUserImageByMail + "/?userMail=" +
                                    (req.Employee.Email ?? req.Employee.Name) + "&domain=" + req.Employee.Domain,
                    CreatedDate = req.CreatedDate,
                    ApprovalDate = values.value[0].approvalDate,
                    VersionNumber = values.value[0].versionNumber,
                    PolicySection = values.value[0]?.selectedPolicy?.text ?? values.value[0].policyName,
                    PolicyKey = values.value[0]?.selectedPolicy?.key ?? values.value[0].policyName.Trim()
                });
            }

            var groupByList = new List<ChangeHRPolicyRequestsPortalListDto>();

            if (keyWord is null) keyWord = string.Empty;


            groupByList = requestsDto.GroupBy(a => a.PolicyKey).Select(a => new ChangeHRPolicyRequestsPortalListDto
            {
                PolicyKey = a.Key,
                Requests = a.OrderByDescending(p => p.CreatedDate).ToList()
            }).ToList();


            var filteredList = groupByList
                .Where(p => p.Requests.Any(p => p.PolicySection.ToLower().Contains(keyWord.ToLower()))).ToList();

            var totalCount = filteredList.Count();
            var QuerableRequsts = filteredList.AsEnumerable();
            QuerableRequsts = QuerableRequsts.Skip(offset).Take(limit);

            return GetPaginatedResponse(QuerableRequsts.ToList(), totalCount,
                Convert.ToInt32(Math.Ceiling((double)totalCount / limit)));
        }

        public async Task<ServiceOutput> GetChangeHRPolicyRequestsDetailsAsync(string key)
        {
            var changeHRPolicyServiceId = _configuration["ChangeHRPolicyServiceId"];

            var orderByValue = new[] { new SortModel { ColId = "CreatedDate", Sort = "desc" } };

            var query = await _requestRepository.FindAllAsync(
                a => a.ServiceId == Guid.Parse($"{changeHRPolicyServiceId}") && a.StatusId == 4, orderByValue);

            var requests = _mapper.Map<IEnumerable<Request>, IEnumerable<ChangeHRPolicyRequestPagedList>>(query);

            var requestsDto = new List<ChangeHRPolicyRequestsDto>();

            foreach (var req in requests)
            {
                req.Controls = JsonConvert.DeserializeObject<ChangeHRPolicyValuesDto>(req.ViewForm.ToString());

                var values = req.Controls[1];

                requestsDto.Add(new ChangeHRPolicyRequestsDto
                {
                    Id = req.Id,
                    RequestId = req.RequestId,
                    EmployeeName = req.Employee.Name,
                    EmployeePosition = req.Employee.Position,
                    EmployeePhoto = _microServicesUrls.GetUserImageByMail + "/?userMail=" +
                                    (req.Employee.Email ?? req.Employee.Name) + "&domain=" + req.Employee.Domain,
                    CreatedDate = req.CreatedDate,
                    ApprovalDate = values.value[0].approvalDate,
                    VersionNumber = values.value[0].versionNumber,
                    PolicySection = values.value[0]?.selectedPolicy?.text ?? values.value[0].policyName,
                    PolicyKey = values.value[0]?.selectedPolicy?.key ?? values.value[0].policyName.Trim()
                });
            }

            var groupByList = new List<ChangeHRPolicyRequestsPortalListDto>();

            if (key is null) key = string.Empty;


            groupByList = requestsDto.GroupBy(a => a.PolicyKey).Select(a => new ChangeHRPolicyRequestsPortalListDto
            {
                PolicyKey = a.Key,
                Requests = a.OrderByDescending(p => p.CreatedDate).ToList()
            }).ToList();


            var filteredList = groupByList.Where(p => p.PolicyKey == key).ToList();

            var totalCount = filteredList.Count();

            return GetResponse(filteredList);
        }

        /// <summary>
        ///     Get Request For Template Service
        /// </summary>
        /// <param name="requestOrder"></param>
        /// <returns></returns>
        public async Task<ServiceOutput> GetRequestForTemplate(string requestOrder)
        {
            var request = await _requestRepository.FirstOrDefaultAsync(x => x.RequestOrder == requestOrder,
                include: src => src.Include(s => s.Status)
                    .Include(sr => sr.Service)
                    .ThenInclude(c => c.Category)
                    .ThenInclude(s => s.ServiceCategory)
                    .Include(c => c.Service)
                    .ThenInclude(c => c.Category.Parent)
                    .ThenInclude(c => c.ServiceCategory)
                    .Include(pe => pe.RequestPendingOn));
            var data = _mapper.Map<Request, RequestTemplateDto>(request);

            if (request.FormCode == "RFPInitiationForm")
            {
                var res = JsonConvert.DeserializeObject<InitiateRequestDto[]>(request?.SubmittedRowDataJson);
                var deserilized = JsonConvert.DeserializeObject<RFPDto[]>(JsonConvert.SerializeObject(res[1].value));

                if (deserilized.Count() > 0)
                    data.ProjectName = deserilized[0].ProjectName;

            }

            var createdUserDetails = await _userCacheService.RestoreUserFromCache(request?.CreatedByEmail, Language.En);
            var userProfileDetails = ManualMapperConfig.UserProfile(createdUserDetails);
            //var employeeData = GetEmployeeData(createdUserDetails);

            //data.FullNameAr = employeeData.FullNameAr;
            //data.FullNameEn = employeeData.FullNameEn;
            data.FirstNameAr = userProfileDetails?.UserERP?.FullNameAR; //userProfileDetails?.UserAD?.FullNameAR;
            data.FirstNameEn = userProfileDetails?.UserERP?.FullNameEN;  // userProfileDetails?.UserAD?.FullNameEN;
                                                                         //data.BusinessUnit = userProfileDetails?.UserERP?.BusinessUnitName;

            if (request?.Service?.Category?.ParentId == null)
            {
                data.BusinessUnitEn = request?.Service?.Category?.ServiceCategory?.NameEn;
                data.BusinessUnitAr = request?.Service?.Category?.ServiceCategory?.NameAr;
            }
            else
            {
                data.BusinessUnitEn = request?.Service?.Category?.Parent.ServiceCategory?.NameEn;
                data.BusinessUnitAr = request?.Service?.Category?.Parent.ServiceCategory?.NameAr;
            }



            data.RequestDateEn = request.CreatedDate.ToString("yyyy MMMM dd");

            var arabicDate = request.CreatedDate.ToString("yyyy MMMM dd");
            data.RequestDateAr = DateHelper.ConvertToArabic(Convert.ToDateTime(arabicDate));

            data.RequestDateAr = data.RequestDateAr.Substring(0, data.RequestDateAr.Length - 8); // remove time and year from arabic date
            data.RequestDateAr = data.RequestDateAr + ToPersianNumber(request.CreatedDate.Year.ToString()); // add full year with arabic numbers to Arabic date

            data.RequestUrl = _configuration["FrontendUrl"] + request.RequestOrder;
            data.RequestId = request.Id;
            return GetResponse(data);
        }

        /// <summary>
        ///     Update Request From Bpm
        /// </summary>
        /// <param name="dto"></param>
        /// <returns></returns>   
        public async Task<bool> UpdateRequestStatus(BpmUpdateRequestStatusDto dto)
        {
            //_logger.LogInformation($"-----Bpm Update Request Body -------- : {JsonConvert.SerializeObject(dto)}");
            var statusEntity = await _statusRepository.GetAsync(status => status.StatusCode == dto.statusCode);
            if (statusEntity == null) throw new YouxelException("Status Not Found In Db");
            var requestEntity = await _requestRepository.GetAsync(request => request.RequestOrder == dto.requestId, includes: c => c.Service);
            if (requestEntity == null) throw new YouxelException("Request Not Found In Db");

            requestEntity.StatusId = statusEntity.Id;

            await _requestRepository.UpdateAsync(requestEntity);
            var affectedRows = await _uow.CommitAsync();

            // Update Request Status in Report Micro-Service
            UpdateRequestInReport(requestEntity, statusEntity);

            // UpdateRelatedRequestStatus
            if (affectedRows > 0)
                await UpdateRelatedRequestStatus(requestEntity.RequestOrder);

            return affectedRows > 0;
        }

        /// <summary>
        ///     Update Request From Bpm
        /// </summary>
        /// <param name="dto"></param>
        /// <param name="languageCode"></param>
        /// <returns></returns>         
        public async Task<bool> UpdateRequest(BpmUpdateRequestDto dto, Language languageCode)
        {
            try
            {
                var connectionString = _configuration["ConnectionStrings:SelfServiceDatabase"];
                var statusEntity = new RequestStatus();
                var pendingOnEntity = new RequestPendingOn();
                var requestEntity = new Request();
                using (var connection = new SqlConnection(connectionString))
                {
                    var parameters = new DynamicParameters();
                    parameters.Add("@statusCode", dto.StatusCode);
                    await connection.OpenAsync();
                    var sqlQuery = "SET TRANSACTION ISOLATION LEVEL READ UNCOMMITTED; " +
                        "SELECT * from [RequestStatuses] where StatusCode=@statusCode " +
                        "SET TRANSACTION ISOLATION LEVEL READ COMMITTED; ";
                    statusEntity = await connection.QueryFirstOrDefaultAsync<RequestStatus>(
                        sqlQuery, parameters,
                        commandType: CommandType.Text);
                    if (statusEntity == null) throw new YouxelException("Status Not Found In Db");


                    parameters.Add("@pendingOnCode", dto.PendingOn);
                    sqlQuery = "SET TRANSACTION ISOLATION LEVEL READ UNCOMMITTED; " +
                       "SELECT * from [RequestPendingOns] where [PendingOnCode]=@pendingOnCode " +
                       "SET TRANSACTION ISOLATION LEVEL READ COMMITTED; ";
                    pendingOnEntity = await connection.QueryFirstOrDefaultAsync<RequestPendingOn>(
                        sqlQuery, parameters,
                        commandType: CommandType.Text);
                    if (pendingOnEntity == null) throw new YouxelException("Pending On Not Found In Db");


                    parameters.Add("@requestOrder", dto.RequestId);
                    sqlQuery = "SET TRANSACTION ISOLATION LEVEL READ UNCOMMITTED; " +
                       "SELECT * FROM [Requests] where [RequestOrder]=@requestOrder " +
                       "SET TRANSACTION ISOLATION LEVEL READ COMMITTED; ";
                    requestEntity = await connection.QueryFirstOrDefaultAsync<Request>(
                        sqlQuery, parameters,
                        commandType: CommandType.Text);
                    if (requestEntity.Id == null || requestEntity.Id == Guid.Empty) throw new YouxelException("Request Not Found In Db");


                    var serviceSqlQuery = "SET TRANSACTION ISOLATION LEVEL READ UNCOMMITTED; " +
                        "SELECT * FROM [Services] where [Id]=@serviceId " +
                        "SET TRANSACTION ISOLATION LEVEL READ COMMITTED; ";
                    parameters.Add("@serviceId", requestEntity.ServiceId);

                    requestEntity.Service = await connection.QueryFirstOrDefaultAsync<Service>(
                        serviceSqlQuery, parameters,
                        commandType: CommandType.Text);

                    //Update request
                    parameters.Add("@IsReceived", true);
                    parameters.Add("@bpmProcessId", dto.BpmProcessId);
                    parameters.Add("@ApproverLevelName", dto.ApproverLevelName);
                    parameters.Add("@StatusId", statusEntity.Id);
                    parameters.Add("@RequestPendingOnId", pendingOnEntity.Id);
                    parameters.Add("@IsCompleted", dto.IsRequestCompleted == "TRUE");
                    parameters.Add("@IsEditable", dto.IsEditable == "TRUE");
                    parameters.Add("@IsAssignUser", dto.IsAssignUser == null || dto.IsAssignUser == "TRUE");
                    parameters.Add("@IsWithdrawal", dto.IsWithdrawal == "TRUE");
                    parameters.Add("@IsAdditionalDataEditable", dto.IsAdditionalDataEditable == null || dto.IsAdditionalDataEditable == "TRUE");
                    parameters.Add("@IsAdditionalDataView", dto.IsAdditionalDataView == null || dto.IsAdditionalDataView == "TRUE");
                    parameters.Add("@IsReopenAllowed", dto.IsReopenAllowed == "TRUE");
                    parameters.Add("@ModifiedDate", DateTime.UtcNow);
                    parameters.Add("@ItRequestId", string.IsNullOrEmpty(dto.ItRequestId) ? requestEntity.ItRequestId : dto.ItRequestId);
                    parameters.Add("@IsPrintable", dto.IsPrintable);
                    parameters.Add("@AdditionalDataEditableLevel", dto.AdditionalDataEditableLevel);
                    parameters.Add("@IsMobileEditable", dto.IsMobileEditable != "FALSE");
                    parameters.Add("@RequestCompletedDate", DateTime.UtcNow);
                    parameters.Add("@Id", requestEntity.Id);

                    var updateQuery = @"UPDATE Requests SET IsReceived = @isReceived, BpmProcessId = @bpmProcessId,
                       ApproverLevelName = @approverLevelName,StatusId = @statusId, IsAssignUser = @isAssignUser,IsWithdrawal = @isWithdrawal,
                       IsAdditionalDataEditable = @isAdditionalDataEditable, IsAdditionalDataView = @isAdditionalDataView ,IsReopenAllowed = @isReopenAllowed
                        ,ModifiedDate = @modifiedDate, RequestPendingOnId= @requestPendingOnId, IsCompleted = @isCompleted ,IsEditable = @isEditable,
                       ItRequestId = @itRequestId, IsPrintable = @isPrintable,AdditionalDataEditableLevel = @additionalDataEditableLevel                       
                    ";

                    if (!string.IsNullOrEmpty(dto.IsMobileEditable))
                        updateQuery += ",IsMobileEditable = @isMobileEditable ";

                    if (dto.IsRequestCompleted == "TRUE")
                        updateQuery += ",RequestCompletedDate = @requestCompletedDate ";

                    updateQuery += " where Id = @id ";

                    var affectedRows = await connection.ExecuteAsync(updateQuery, parameters, commandType: CommandType.Text);
                    await connection.CloseAsync();

                    if (affectedRows > 0)
                        UpdateRequestInReport(requestEntity, statusEntity, dto.PendingOn);

                    // UpdateRelatedRequestStatus
                    if (affectedRows > 0)
                        await UpdateRelatedRequest(requestEntity.RequestOrder);

                    ////////////////////////
                    return affectedRows > 0;

                }
                //_logger.LogInformation($"-----Bpm Update Request Body -------- : {JsonConvert.SerializeObject(dto)}");
                //var statusEntity = await _statusRepository.GetAsync(status => status.StatusCode == dto.StatusCode);

                //var pendingOnEntity =
                //    await _pendingOnRepository.GetAsync(pending => pending.PendingOnCode == dto.PendingOn);
                //var requestEntity = await _requestRepository.FirstOrDefaultAsync(request => request.RequestOrder == dto.RequestId, include: c => c.Include(e=>e.Service));

                //if (requestEntity.Id == null || requestEntity.Id == Guid.Empty) throw new YouxelException("Request Not Found In Db");
                //requestEntity.IsReceived = true;
                //requestEntity.BpmProcessId = dto.BpmProcessId;
                //requestEntity.ApproverLevelName = dto.ApproverLevelName;
                //requestEntity.StatusId = statusEntity.Id;
                //requestEntity.RequestPendingOnId = pendingOnEntity.Id;
                //requestEntity.IsCompleted = dto.IsRequestCompleted == "TRUE";
                //requestEntity.IsEditable = dto.IsEditable == "TRUE";
                //if (!string.IsNullOrEmpty(dto.IsMobileEditable))
                //    requestEntity.IsMobileEditable = dto.IsMobileEditable != "FALSE";
                //requestEntity.IsAssignUser = dto.IsAssignUser == null || dto.IsAssignUser == "TRUE";
                //requestEntity.IsWithdrawal = dto.IsWithdrawal == "TRUE";
                //requestEntity.IsAdditionalDataEditable =
                //    dto.IsAdditionalDataEditable == null || dto.IsAdditionalDataEditable == "TRUE";
                //requestEntity.IsAdditionalDataView = dto.IsAdditionalDataView == null || dto.IsAdditionalDataView == "TRUE";
                //requestEntity.IsReopenAllowed = dto.IsReopenAllowed == "TRUE";
                //requestEntity.ModifiedDate = DateTime.UtcNow;
                //requestEntity.ItRequestId =
                //    string.IsNullOrEmpty(dto.ItRequestId) ? requestEntity.ItRequestId : dto.ItRequestId;
                //requestEntity.IsPrintable = dto.IsPrintable;
                //requestEntity.AdditionalDataEditableLevel = dto.AdditionalDataEditableLevel;
                //if (dto.IsRequestCompleted == "TRUE") requestEntity.RequestCompletedDate = DateTime.UtcNow;
                //await _requestRepository.UpdateAsync(requestEntity);
                //var affectedRows = await _uow.CommitAsync();
                //// Update Request Status in Report Micro-Service

                //if (affectedRows > 0)
                //    UpdateRequestInReport(requestEntity, statusEntity, dto.PendingOn);

                //// UpdateRelatedRequestStatus
                //if (affectedRows > 0)
                //    await UpdateRelatedRequestStatus(requestEntity?.Service, requestEntity);

                //////////////////////////
                //return affectedRows > 0;
            }
            catch (Exception ex)
            {
                return false;
            }
        }


        public async Task<ServiceOutput> UpdateRequestAction(BpmUpdateRequestActionDto dto)
        {
            try
            {
                if (String.IsNullOrEmpty(dto.ServiceName))
                    return GetResponse("ServiceName is empty.", success: false);

                if (String.IsNullOrEmpty(dto.RequestId))
                    return GetResponse("RequestId is empty.", success: false);

                var pendingOn = await _pendingOnRepository.GetAsync(p => p.PendingOnCode == dto.PenidngOnCode);

                if (pendingOn == null)
                    return GetResponse("Invalid PendingOn Code.", success: false);

                var action = await _actionRepository.GetAsync(p => p.ActionCode == dto.ActionCode);

                if (action == null)
                    return GetResponse("Invalid Action Code.", success: false);

                var status = await _statusRepository.GetAsync(p => p.StatusCode == dto.StatusCode);

                var payload = new
                {
                    dto.ServiceName,
                    dto.RequestId,
                    Action = new { action.ActionCode, ActionEn = action.LabelEn, ActionAr = action.LabelAr },
                    PendingOn = new { pendingOn.PendingOnCode, PendingOnEn = pendingOn.NameEn, PendingOnAr = pendingOn.NameAr },
                    Status = status != null ? new { status.StatusCode, StatusEn = status.NameEn, StatusAr = status.NameAr } : null
                };

                var serviceUrl = _microServicesUrls.UpdateRequestAction + "?reportType=" + dto.ServiceName;
                var result = await _restSharpContainer.SendBasicRequest<GenericGlobalResponse<bool>>(serviceUrl, Method.PUT, payload);
                return GetResponse(result?.Result?.Data, success: result?.Success ?? false);
            }
            catch (Exception e)
            {
                _logger.LogError("Error at UpdateRequestAction", JsonConvert.SerializeObject(e.Message));
                throw;
            }

        }

        /// <summary>
        ///     Update Request From Bpm
        /// </summary>
        /// <param name="dto"></param>
        /// <param name="languageCode"></param>
        /// <returns></returns>         
        //public async Task<bool> UpdateJobInternalRequest(BpmUpdateRequestDto dto, Language languageCode)
        //{
        //    var statusEntity = await _statusRepository.GetAsync(status => status.StatusCode == dto.StatusCode);
        //    if (statusEntity == null) throw new YouxelException("Status Not Found In Db");
        //    var pendingOnEntity =
        //        await _pendingOnRepository.GetAsync(pending => pending.PendingOnCode == dto.PendingOn);
        //    if (pendingOnEntity == null) throw new YouxelException("Pending On Not Found In Db");

        // var job=  await _jobVaccancyRepository.GetAsync(x => x.RequestOrder == dto.RequestId);
        //    if (job == null) throw new YouxelException("job On Not Found In Db");

        //    var requestEntity = await CallUpdateRequest(dto, statusEntity, pendingOnEntity);

        //    job.RequestPendingOnId = pendingOnEntity.Id;
        //    job.RequestStatusId = statusEntity.Id;
        //    await _jobVaccancyRepository.UpdateAsync(job);
        //    var affectedRows = await _uow.CommitAsync();
        //    // Update Request Status in Report Micro-Service

        //    var root = new UpdateRequestStatusDto
        //    {
        //        RequestOrder = requestEntity.RequestOrder,
        //        StatusAr = statusEntity.NameAr,
        //        StatusEn = statusEntity.NameEn
        //    };

        //    var url = _microServicesUrls.UpdateRequest + "?reportType=" + requestEntity.Service.BusinessServiceName;

        //    var requestDetails = _restSharpContainer.SendBasicRequest<GenericGlobalResponse<bool>>(url, Method.PUT, root).Result;

        //    ////////////////////////
        //    return affectedRows > 0;
        //}

        /// <summary>
        ///     Update It Request Id From Bpm
        /// </summary>
        /// <param name="dto"></param>
        /// <returns></returns>
        public async Task<ServiceOutput> UpdateRequestIt(BpmUpdateRequestDto dto)
        {
            var request = await _requestRepository.GetAsync(x => x.RequestOrder == dto.RequestId);
            if (request == null) throw new EntityNotFoundException(dto.RequestId);
            request.ItRequestId = dto.ItRequestId;
            request.ModifiedDate = DateTime.UtcNow;
            await _requestRepository.UpdateAsync(request);
            var affectedRows = await _uow.CommitAsync();
            return GetResponse(affectedRows > 0);
        }

        /// <summary>
        ///     Update Request In Report
        /// </summary>
        /// <param name="dto"></param>
        /// <returns></returns>
        private void UpdateRequestInReport(Request requestEntity, RequestStatus statusEntity, string pendingOn = "")
        {
            var root = new UpdateRequestStatusDto
            {
                RequestOrder = requestEntity.RequestOrder,
                StatusAr = statusEntity.NameAr,
                StatusEn = statusEntity.NameEn,
                RequesterName = requestEntity.UserId,
                RequesterRoleEn = requestEntity.CreatedByJobTitleEn,
                RequesterRoleAr = requestEntity.CreatedByJobTitleAr
            };
            if (!string.IsNullOrEmpty(pendingOn))
                root.PendingOn = pendingOn;

            var url = _microServicesUrls.UpdateRequest + "?reportType=" + requestEntity.Service.BusinessServiceName;

            _ = _restSharpContainer.SendBasicRequest<GenericGlobalResponse<bool>>(url, Method.PUT, root).Result;
            if (requestEntity.Service.BusinessServiceName == "RFPInitiation")
            {
                var initiateNewProjectRequestLogURL = _microServicesUrls.UpdateRequest + "?reportType=InitiateNewProjectRequestLog";

                _ = _restSharpContainer.SendBasicRequest<GenericGlobalResponse<bool>>(initiateNewProjectRequestLogURL, Method.PUT, root).Result;

                var initiateNewProjectURL = _microServicesUrls.UpdateRequest + "?reportType=InitiateNewProject";

                _ = _restSharpContainer.SendBasicRequest<GenericGlobalResponse<bool>>(initiateNewProjectURL, Method.PUT, root).Result;
            }

            if (requestEntity.Service.BusinessServiceName == "SpecializedWorkshopRequest")
            {
                var initiateNewProjectURL = _microServicesUrls.UpdateRequest + "?reportType=LegalEnforcementworkshop";

                _ = _restSharpContainer.SendBasicRequest<GenericGlobalResponse<bool>>(initiateNewProjectURL, Method.PUT, root).Result;
            }
            if (requestEntity.Service.BusinessServiceName == "ProcessDocumentationRequest")
            {
                var initiateNewProjectURL = _microServicesUrls.UpdateRequest + "?reportType=Organizationalexcellencedocumentationservicerequest";

                _ = _restSharpContainer.SendBasicRequest<GenericGlobalResponse<bool>>(initiateNewProjectURL, Method.PUT, root).Result;
            }

            if (requestEntity.Service.BusinessServiceName == "DependentsServices")
            {
                var initiateNewProjectURL = _microServicesUrls.UpdateRequest + "?reportType=Dependents";

                _ = _restSharpContainer.SendBasicRequest<GenericGlobalResponse<bool>>(initiateNewProjectURL, Method.PUT, root).Result;
            }

            if (_gstcService.IsBusinessServiceHasGSTC(requestEntity.Service.BusinessServiceName))
            {
                var initiateNewProjectURL = _microServicesUrls.UpdateRequest + "?reportType=GSTCSupportReport";

                _ = _restSharpContainer.SendBasicRequest<GenericGlobalResponse<bool>>(initiateNewProjectURL, Method.PUT, root).Result;
            }

            if (requestEntity.Service.BusinessServiceName == "OvertimeRequest")
            {
                var initiateNewProjectURL = _microServicesUrls.UpdateRequest + "?reportType=OvertimeRequest";

                _ = _restSharpContainer.SendBasicRequest<GenericGlobalResponse<bool>>(initiateNewProjectURL, Method.PUT, root).Result;
            }
            if (requestEntity.Service.BusinessServiceName == "CreateCancelCustomsInvoice")
            {
                root.Comment = DateTime.UtcNow.ToString();
                var initiateNewProjectURL = _microServicesUrls.UpdateRequest + "?reportType=Create/CancelCustomInvoicesreport";

                _ = _restSharpContainer.SendBasicRequest<GenericGlobalResponse<bool>>(initiateNewProjectURL, Method.PUT, root).Result;
            }
        }

        /// <summary>
        ///     Reopen Request
        /// </summary>
        /// <param name="dto"></param>
        /// <param name="userEmail"></param>
        /// <returns></returns>
        public async Task<ServiceOutput> ReopenRequest(ReopenRequestDto dto, string userEmail)
        {
            var entity = await _requestRepository.FirstOrDefaultAsync(x => x.RequestOrder == dto.RequestId
            , include: src => src.Include(c => c.Service).ThenInclude(c => c.Category.Parent));
            if (entity == null) throw new EntityNotFoundException(dto.RequestId);

            if (_configuration["EnvironmentSS:Environment"] == "NonProduction")
            {
                if ((entity.Service.CategoryId == new Guid("f2322ff4-c1ff-4f29-3596-08daa527dfa3") || entity.Service.Category.ParentId == new Guid("2a5e474f-b319-4f00-8908-6ea092668778"))
              && entity.RequestCompletedDate.HasValue && (DateTime.Now - entity.RequestCompletedDate.Value).TotalMinutes > 15) throw new YouxelException((_language == Language.En) ? "Cann't reopen this request after 15 minutes from completion date " : "لا يمكن فتح هذا الطلب بعد 15 دقيقة من تاريخ الإغلاق");
            }
            else
            {
                if ((entity.Service.CategoryId == new Guid("f2322ff4-c1ff-4f29-3596-08daa527dfa3") || entity.Service.Category.ParentId == new Guid("2a5e474f-b319-4f00-8908-6ea092668778"))
              && entity.RequestCompletedDate.HasValue && (DateTime.Now - entity.RequestCompletedDate.Value).TotalDays > 3) throw new YouxelException((_language == Language.En) ? "Cann't reopen this request after 3 days from completion date " : "لا يمكن فتح هذا الطلب بعد 3 أيام من تاريخ الإغلاق");
            }

            var employee = await GetEmployeeData(userEmail);
            await AddRequestComment(entity, dto.Comment, employee);
            entity.IsReopenAllowed = false;
            entity.ModifiedDate = DateTime.UtcNow;
            await _requestRepository.UpdateAsync(entity);
            await _uow.CommitAsync();

            var reopenBodyDto = new ReopenRequestBody
            {
                //NewRemedy = entity.CreatedDate.Year >= 2022,
                ItRequestId = entity.ItRequestId,
                Comment = dto.Comment,
                BpmProcessId = entity.BpmProcessId.ToString()
            };

            var bpmResult = false;

            try
            {
                bpmResult = await _bpmRepository.ReopenRequest(reopenBodyDto, entity.RequestOrder);
            }

            catch (Exception ex)
            {
                entity.IsReopenAllowed = true;
                await _requestRepository.UpdateAsync(entity);
                await _uow.CommitAsync();
                throw new YouxelException("Bpm-Error : Error Opening Request In Bpm");
            }

            if (!bpmResult)

                // for mobile to hide reopen section

                await AddSystemTask(entity, employee, dto.Comment, Action.Reopen);

            return GetResponse(true, "SUCCESS_03");
        }

        /// <summary>
        ///     Resubmit Request
        /// </summary>
        /// <param name="userEmail"></param>
        /// <param name="payload"></param>
        /// <param name="entity"></param>
        /// <returns></returns>
        public async Task<ServiceOutput> ResubmitRequest(string userEmail,
            InitiateRequestDtoRoot payload, Request entity = null)
        {
            var service = await _serviceRepository.GetAsync(a => a.FormCode == payload.FormCode);
            if (service == null)
                throw new Exception("Service Not Found!");
            var validate = await _serviceValidator.Validate(service);
            if (entity is null)
            {
                entity = await _requestRepository.GetAsync(x => x.RequestOrder == payload.RequestId, sr => sr.Service);
                if (entity == null) throw new EntityNotFoundException(payload.RequestId);
            }
            if (_configuration["EnvironmentSS:Environment"] == "NonProduction")
            { 
                if(userEmail?.ToLower() != entity.CreatedByEmail?.ToLower())
                    throw new YouxelException(_language == Language.En
                                                     ? "You don't have permission to resubmit this request comments."
                                                     : "ليس لديك الصلاحيه لإعادة إرسال هذا الطلب");
            }
        
            var createdUserDetails = await _userCacheService.RestoreUserFromCache(userEmail, _language);

           /* Add validation "user can't Resubmit more than 1 requests in a minute per service" */
            string userId = userEmail.Split('@')[0];
            var lastRequest = await _requestRepository.FirstOrDefaultAsync(x => x.ServiceId == service.Id && x.UserId == userId && x.ModifiedDate.Date == DateTime.UtcNow.Date && x.ModifiedDate.Hour == DateTime.UtcNow.Hour, a=>a.OrderByDescending(a=>a.ModifiedDate));
            if (lastRequest != null)
            {
                var minuteDiffernaceNow = (DateTime.UtcNow - lastRequest.ModifiedDate).Minutes;
                if (minuteDiffernaceNow == 0)
                {
                    throw new YouxelException("Can't Resubmit more than 1 request in a minute");
                }
            }
            if (service.Id.ToString() == "33e4ec3a-a114-4009-a3d0-34b163274e45")
            {
                var visibilityKeys = service?.VisibilityManagements?.ToList();
                var isValid = selfServiceValidation.ValidateService(service, createdUserDetails, visibilityKeys);
                if (!isValid)
                {
                    var message = "You are not Authorize to resubmit this service";
                    throw new YouxelException(message);
                }
            }
            if (service.Id.ToString() == "5bb23530-e291-4206-a3e7-72541f343451" && _configuration["EnvironmentSS:Environment"] == "NonProduction")
            {
                var User_Id = userEmail.Split('@')[0];
                var list = await GetListOfPreviousRequestsForEducationAllowance(User_Id, payload);
                var Submited_Row = (SubmittedRowDataJsonValueDto)JsonConvert.DeserializeObject<SubmittedRowDataJsonValueDto>(payload.Payload[1].value[0].ToString());


                var list_grouped = list.GroupBy(x => x.AcademicYear).ToList();
                var list_grouped_keys = new List<string>();
                list_grouped.ForEach(x => list_grouped_keys.Add(x.Key));

                if (list_grouped_keys.Contains(Submited_Row.AcademicYear.Key))
                {
                    var Dependent_National_IDs = new List<string>();
                    var dataForRequestedAcademicYear = list_grouped.FirstOrDefault(x => x.Key == Submited_Row.AcademicYear.Key);
                    foreach (var item in dataForRequestedAcademicYear)
                    {
                        item.DependentNames.ForEach(x => Dependent_National_IDs.Add(x.NationalId.ToString()));
                    }
                    var Dependent_Count = Dependent_National_IDs.Distinct().Count();
                    if (Dependent_Count > 3)
                    {
                        return new ServiceOutput()
                        {
                            Success = false,
                            MessageCode = "ViolatingPolicy",
                            Result = new Youxel.BaseServices.Models.Result { Data = "ViolatingPolicy" }
                        };
                    }
                }
            }

            var userProfileDetails = ManualMapperConfig.UserProfile(createdUserDetails);
            var employee = GetEmployeeData(createdUserDetails);

            var p = new InitiateRequestPayload
            {
                Payload = payload.Payload
            };

            entity.SubmittedRowDataJson = JsonConvert.SerializeObject(payload.Payload);
            entity.ModifiedDate = DateTime.UtcNow;

            var dto = _bpmRepository.PrepareInitiateBpmRequestDto(p, entity.Service, userProfileDetails, _language, entity.RequestOrder, false, string.Empty);

            entity.SubmittedProvisionServiceJson = "{\"ProvisionServiceRq\":" + JsonConvert.SerializeObject(dto) + "}";
            await _requestRepository.UpdateAsync(entity);
            var affectedRows = await _uow.CommitAsync();
            if (affectedRows <= 0) throw new YouxelException("Error Updating Request");

            await RemoveOldAttachments(entity.Id);
            var fileIds = await AddRequestSubmittedAttachment(entity.Id, payload, employee);

            if (entity.Service.IsBpmAttachmentRequired)
                if (fileIds.Count > 0)
                {
                    var attachments = await GetAttachmentsBase64(fileIds);
                    var bpmAttachments = new List<BpmInitiateAttachmentDto>();
                    attachments.ForEach(e =>
                    {
                        var att = new BpmInitiateAttachmentDto
                        {
                            FileName = e.AttachmentName,
                            FileContent = e.AttachmentContent
                        };
                        bpmAttachments.Add(att);
                    });
                    var at = p.Payload.FirstOrDefault(x => x.name == "attachments");
                    if (at != null)
                        at.value = JsonConvert.DeserializeObject<List<dynamic>>(
                            JsonConvert.SerializeObject(bpmAttachments));
                }

            var oldTasks = await _taskRepository.GetAllAsync(x => x.RequestId == entity.Id);
            if (!payload.UpdateBpm.HasValue || payload.UpdateBpm.Value)
            {
                var bpmResult = await _bpmRepository.InitiateBpmRequest(entity.Service, userProfileDetails, _language, p,
                  entity.RequestOrder, true, userEmail);

                if (!bpmResult)
                {
                    var message = SystemMessages.GetErrorMessage("ERR_INT_06");
                    throw new YouxelException(message);
                }
            }

            foreach (var item in oldTasks)
            {
                item.IsCompleted = true;
            }
            _taskRepository.UpdateRange(oldTasks);
            await _uow.CommitAsync();
            if (payload.ControllersNamesAr.Count > 0 || payload.ControllersNamesEn.Count > 0)
            {
                var controllersNamesAr = string.Empty;
                var controllersNamesEn = string.Empty;

                if (payload.ControllersNamesAr.Count > 0)
                    controllersNamesAr = payload.ControllersNamesAr.Aggregate(controllersNamesAr,
                        (current, name) => current + " ' " + name + " ' ");
                if (payload.ControllersNamesEn.Count > 0)
                    controllersNamesEn = payload.ControllersNamesEn.Aggregate(controllersNamesEn,
                        (current, name) => current + " ' " + name + " ' ");

                await AddSystemTask(entity, employee,
                    "Request modified (" + controllersNamesEn + " )| (" + controllersNamesAr + " ) تم تعديل الطلب",
                    Action.Updated);
            }
            else
            {
                await AddSystemTask(entity, employee, "Request modified | تم تعديل الطلب", Action.Updated);
            }

            return GetResponse(entity.RequestOrder, "SUCCESS_08");
        }


        /// <summary>
        /// Resubmit Multiple Requests
        /// </summary>
        /// <param name="userEmail"></param>
        /// <param name="payload"></param>
        /// <param name="entity"></param>
        /// <returns></returns>
        public async Task<ServiceOutput> SubmitMultipleActions(string userEmail, List<InitiateRequestDtoRoot> payload)
        {
            var updatedRequestsResponse = new ResubmitMultipleRequestsResponseDto();
            updatedRequestsResponse.UpdatedRequestsOrders = new List<string>();
            var formCode = payload.FirstOrDefault().FormCode;
            var service = await _serviceRepository.GetAsync(a => a.FormCode == formCode);
            if (service == null)
                throw new Exception("Service Not Found!");

            var createdUserDetails = await _userCacheService.RestoreUserFromCache(userEmail, _language);
            var userProfileDetails = ManualMapperConfig.UserProfile(createdUserDetails);
            var employee = GetEmployeeData(createdUserDetails);

            foreach (var item in payload)
            {
                var entity = await _requestRepository.GetAsync(x => x.RequestOrder == item.RequestId);

                if (entity == null)
                {
                    ++updatedRequestsResponse.NonUpdatedRequestsCount;
                    continue;
                }

                string comment = "Request modified {0} | {1} تم تعديل الطلب";
                string pendingOnCode = "REQUESTER", pendingOnUserEmail = String.Empty, commentEn = String.Empty, commentAr = String.Empty;

                if (item.AdditionalInfo != null)
                {
                    if (item.AdditionalInfo.ContainsKey("pendingOnCode"))
                        pendingOnCode = item.AdditionalInfo["pendingOnCode"];

                    if (item.AdditionalInfo.ContainsKey("pendingOnUserEmail"))
                        pendingOnUserEmail = item.AdditionalInfo["pendingOnUserEmail"];

                    if (item.AdditionalInfo.ContainsKey("commentEn"))
                        commentEn = item.AdditionalInfo["commentEn"];

                    if (item.AdditionalInfo.ContainsKey("commentAr"))
                        commentAr = item.AdditionalInfo["commentAr"];
                }

                await AddSystemTask(entity, String.IsNullOrEmpty(pendingOnUserEmail) ? employee : new CacheEmployeeDto { CreatedByEmail = pendingOnUserEmail }, String.Format(comment, commentEn, commentAr), Action.Updated, pendingOnCode);
                ++updatedRequestsResponse.UpdatedRequestsCount;
                updatedRequestsResponse.UpdatedRequestsOrders.Add(entity.RequestOrder);
            }
            return GetResponse(updatedRequestsResponse, "SUCCESS_08");
        }

        public async Task<ServiceOutput> ResubmitRequest(string userEmail, string requestOrder, Language language)
        {
            var request = await _requestRepository.GetAsync(a => a.RequestOrder == requestOrder, includes: c => c.Service);
            if (request == null)
                return GetResponse(false);
            var p = new InitiateRequestPayload
            {
                Payload = JsonConvert.DeserializeObject<InitiateRequestDto[]>(request?.SubmittedRowDataJson)
            };



            var createdUserDetails = await _userCacheService.RestoreUserFromCache(request.CreatedByEmail, language);

            var createdForUserDetails = await _userCacheService.RestoreUserFromCache(request.CreatedByEmail, language);
           
            var userProfileDetails = ManualMapperConfig.UserProfile(createdUserDetails);
            var dto = _bpmRepository.PrepareInitiateBpmRequestDto(p, request.Service, userProfileDetails, _language, request.RequestOrder, false, string.Empty);

            request.SubmittedProvisionServiceJson = "{\"ProvisionServiceRq\":" + JsonConvert.SerializeObject(dto) + "}";

            await _requestRepository.UpdateAsync(request);

            var affectedRows = await _uow.CommitAsync();

            if (affectedRows <= 0) throw new YouxelException("Error Adding Request");
            var bpmResult = await _bpmRepository.InitiateBpmRequest(request?.Service, userProfileDetails, language, p, requestOrder, false, string.Empty);

            if (!bpmResult)
            {
                _logger.LogError(" initiating Request Response" + JsonConvert.SerializeObject(p));
                var message = SystemMessages.GetErrorMessage("ERR_INT_06");
                throw new YouxelException(message);
            }

            return GetResponse(request.RequestOrder);
        }
        /// <summary>
        ///     Resend Request
        /// </summary>
        /// <param name="dto"></param>
        /// <param name="userEmail"></param>
        /// <param name="payload"></param>
        /// <param name="entity"></param>
        /// <returns></returns>
        public async Task<ServiceOutput> ResendRequestAsync(ExecuteActionDto dto, string userEmail,
            InitiateRequestDtoRoot payload, Request entity = null)
        {
            if (entity is null)
            {
                entity = await _requestRepository.GetAsync(x => x.RequestOrder == payload.RequestId, sr => sr.Service);
                if (entity == null) throw new EntityNotFoundException(payload.RequestId);
            }

            var createdUserDetails = await _userCacheService.RestoreUserFromCache(userEmail, _language);
            var userProfileDetails = ManualMapperConfig.UserProfile(createdUserDetails);
            var employee = GetEmployeeData(createdUserDetails);

            var p = new InitiateRequestPayload
            {
                Payload = payload.Payload
            };

            entity.SubmittedRowDataJson = JsonConvert.SerializeObject(payload.Payload);
            entity.ModifiedDate = DateTime.UtcNow;
            await _requestRepository.UpdateAsync(entity);
            var affectedRows = await _uow.CommitAsync();

            if (affectedRows <= 0) throw new YouxelException("Error Updating Request");

            await RemoveOldAttachments(entity.Id);
            var fileIds = await AddRequestSubmittedAttachment(entity.Id, payload, employee);

            if (entity.Service.IsBpmAttachmentRequired)
                if (fileIds.Count > 0)
                {
                    var attachments = await GetAttachmentsBase64(fileIds);
                    var bpmAttachments = new List<BpmInitiateAttachmentDto>();
                    attachments.ForEach(e =>
                    {
                        var att = new BpmInitiateAttachmentDto
                        {
                            FileName = e.AttachmentName,
                            FileContent = e.AttachmentContent
                        };
                        bpmAttachments.Add(att);
                    });
                    var at = p.Payload.FirstOrDefault(x => x.name == "attachments");
                    if (at != null)
                        at.value = JsonConvert.DeserializeObject<List<dynamic>>(
                            JsonConvert.SerializeObject(bpmAttachments));
                }


            await AddSystemTask(entity, employee, "Request modified | تم تعديل الطلب", Action.Updated);

            await _tasksService.ExecuteAction(dto, userEmail, _language);

            return GetResponse(entity.RequestOrder, "SUCCESS_08");
        }

        /// <summary>
        ///     Withdraw Request 
        /// </summary>
        /// <param name="dto"></param>
        /// <param name="email"></param>
        /// <returns></returns>
        public async Task<ServiceOutput> WithdrawRequest(WithdrawRequestDto dto, string email)
        {
            var entity = await _requestRepository.GetAsync(x => x.RequestOrder == dto.RequestId, i => i.Service);
            if (entity == null) throw new EntityNotFoundException(dto.RequestId);
            var employee = await GetEmployeeData(email);
            await AddRequestComment(entity, "Request Withdrawn | تم إلغاء الطلب", employee);

            var reopenBodyDto = new TerminateProcessBody
            {
                ProcessId = entity.BpmProcessId.ToString(),
                ActionType = Action.Withdraw
            };
            var oldTasks = await _taskRepository.GetAllAsync(x => x.RequestId == entity.Id);
            //if request is sent back no need to withdrawn form bpm side
            var sentBackState = await _statusRepository.GetAsync(x => x.StatusCode == StatusCode.SentBack);
            if (entity.StatusId != sentBackState.Id)
            {
                var bpmResult = await _bpmRepository.TerminateProcess(reopenBodyDto, entity.RequestOrder);
                if (!bpmResult) throw new YouxelException("Bpm-Error : Error Withdraw Request In Bpm");
            }
            foreach (var item in oldTasks)
            {
                item.IsCompleted = true;
            }
            _taskRepository.UpdateRange(oldTasks);
            var pendingOnEntity =
                await _pendingOnRepository.GetAsync(pending => pending.PendingOnCode == "NONE");
            var status = await _statusRepository.GetAsync(x => x.StatusCode == StatusCode.Withdrawn);
            // for mobile to hide reopen section
            entity.IsWithdrawal = false;
            entity.IsCompleted = true;
            entity.StatusId = status.Id;
            entity.RequestPendingOnId = pendingOnEntity.Id;
            entity.ModifiedDate = DateTime.UtcNow;
            await _requestRepository.UpdateAsync(entity);
            await _uow.CommitAsync();
            var root = new UpdateRequestStatusDto
            {
                RequestOrder = entity.RequestOrder,
                StatusAr = status.NameAr,
                StatusEn = status.NameEn
            };

            var url = _microServicesUrls.UpdateRequest + "?reportType=" + entity.Service.BusinessServiceName;

            var requestDetails = _restSharpContainer.SendBasicRequest<GenericGlobalResponse<bool>>(url, Method.PUT, root).Result;

            if (_gstcService.IsBusinessServiceHasGSTC(entity.Service.BusinessServiceName))
            {
                var initiateNewProjectURL = _microServicesUrls.UpdateRequest + "?reportType=GSTCSupportReport";
                _ = _restSharpContainer.SendBasicRequest<GenericGlobalResponse<bool>>(initiateNewProjectURL, Method.PUT, root).Result;
            }

            await AddSystemTask(entity, employee, dto.Comment, Action.Withdraw);

            return GetResponse(true, "SUCCESS_05");
        }

        //// <summary>
        ///     Withdraw Job Application Request By Business Service Name (EMS)
        /// </summary>
        /// <param name="dto"></param>
        /// <param name="email"></param>
        /// <returns></returns>
        public async Task<ServiceOutput> WithdrawJobApplicationRequest(WithdrawRequestDto dto, string email)
        {
            var entity = await _requestRepository.GetAsync(x => x.RequestOrder == dto.RequestId, r => r.Service);
            if (entity == null) throw new EntityNotFoundException(dto.RequestId);

            var application = await _jobApplicationRepository.GetAsync(c => c.RequestId == entity.Id);
            if (application == null) throw new EntityNotFoundException(dto.RequestId);

            if (application.CreatedByUserId != Regex.GetUserId(email))
            {
                var errorMessage = SystemMessages.GetErrorMessage("ERR_EMS_Internal_54");
                throw new UnAuthorizedResourceAccessException(errorMessage);
            }

            if (application.IsWithdrawal)
                return GetResponse(null, "ERR_EMS_Internal_50", false);

            if (application.RequestStatusId == (int?)Domain.Enum.Status.Rejected)
                return GetResponse(null, "ERR_EMS_Internal_51", false);

            if (application.RequestStatusId == (int?)Domain.Enum.Status.Completed || entity.IsCompleted == true)
                return GetResponse(null, "ERR_EMS_Internal_52", false);

            var employee = await GetEmployeeData(email);
            await AddRequestComment(entity, "Request Withdrawn | تم إلغاء الطلب", employee);

            var reopenBodyDto = new TerminateProcessBody
            {
                ProcessId = entity.BpmProcessId.ToString(),
                ActionType = Action.Withdraw
            };
            var bpmResult = await _emsRepository.WithdrawRequest(reopenBodyDto, entity.RequestOrder, entity.Service.BusinessServiceName);
            if (!bpmResult) throw new YouxelException("Bpm-Error : Error Withdraw Request In Bpm");
            var pendingOnEntity =
                await _pendingOnRepository.GetAsync(pending => pending.PendingOnCode == "NONE");
            var status = await _statusRepository.GetAsync(x => x.StatusCode == StatusCode.Withdrawn);
            // for mobile to hide reopen section
            entity.IsWithdrawal = false;
            entity.StatusId = status.Id;
            entity.RequestPendingOnId = pendingOnEntity.Id;
            entity.ModifiedDate = DateTime.UtcNow;
            await _requestRepository.UpdateAsync(entity);
            await _uow.CommitAsync();
            await AddSystemTask(entity, employee, dto.Comment, Action.Withdraw);

            //update job application           
            application.IsWithdrawal = true;
            application.RequestStatusId = status.Id;
            application.RequestPendingOnId = pendingOnEntity.Id;
            application.ModifiedDate = DateTime.UtcNow;
            await _jobApplicationRepository.UpdateAsync(application);
            await _uow.CommitAsync();

            var firstApp = await _jobApplicationRepository.GetFirstJobApplication(application.JobVacancyRequestOrder);
            if (firstApp != null )
            {
                //update ranks if the application is not the first
                if( application.Id != firstApp.Id)
                {
                    var jobApps = await _jobApplicationRepository.GetAllAsync(a => a.JobVacancyRequestOrder == application.JobVacancyRequestOrder
                            && a.IsRecruiterSelected == true && !a.IsWithdrawal && a.RequestStatusId != (int)Domain.Enum.Status.Rejected && a.IsClear != false
                            && a.NewRank > application.NewRank);
                    if (jobApps.Any())
                    {
                        jobApps.ForEach(a => a.NewRank = --a.NewRank);
                        _jobApplicationRepository.UpdateRange(jobApps);
                        await _uow.CommitAsync();
                    }
                }
                //update task actions if the application is the first
                var jobVacancy = await _jobVaccancyRepository.FirstOrDefaultAsync(x => x.RequestOrder == firstApp.JobVacancyRequestOrder);
                if (jobVacancy != null && application.Id == firstApp.Id)
                {
                    var task = await _taskRepository.FirstOrDefaultAsync(t => t.RequestId == jobVacancy.RequestId && !t.IsCompleted &&
                        t.RequestPendingOn.PendingOnCode != PendingOn.EMSHRBusinessPartner && t.RequestPendingOn.PendingOnCode != PendingOn.Recruiter && t.RequestPendingOn.PendingOnCode != PendingOn.HiringManager,
                        include: src => src.Include(t => t.RequestPendingOn));
                    if (task != null)
                    {
                        var taskactions = await _taskActionRepository.FindAllAsync(a => a.TaskId == task.Id);
                        if (taskactions.Any())
                        {
                            _taskActionRepository.DeleteRange(taskactions);
                            var action = await _actionRepository.FirstOrDefaultAsync(a => a.ActionCode == Action.SendBackToRecruiter);
                            if (action != null)
                            {
                                var taskAction = new TaskAction
                                {
                                    Id = Guid.NewGuid(),
                                    TaskId = task.Id,
                                    ActionId = action.Id
                                };
                                await _taskActionRepository.AddAsync(taskAction);
                                await _uow.CommitAsync();
                            }
                        }
                    }
                }
            }

            return GetResponse(true, "SUCCESS_05");
        }

        /// <summary>
        ///     Submit Request Additional Form
        /// </summary>
        /// <param name="payload"></param>
        /// <returns></returns>
        public async Task<ServiceOutput> SubmitRequestAdditionalForm(InitiateRequestDtoRoot payload, string userEmail)
        {
            if (payload == null) return GetResponse(false, "ERR_Internal_23");
            var request = await _requestRepository.GetAsync(x => x.RequestOrder == payload.RequestId);
            if (request == null) throw new EntityNotFoundException(payload.RequestId);
            var connectionString = _configuration["ConnectionStrings:SelfServiceDatabase"];
            using (var connection = new SqlConnection(connectionString))
            {
                var requestTasksSqlQuery = "SET TRANSACTION ISOLATION LEVEL READ UNCOMMITTED; " +
                    "SELECT Id FROM [Tasks] where [RequestId] =@requestId and [BpmTaskId] = @bpmTaskId and [IsCompleted] = 0 order by CreatedDate desc " +
                    "SET TRANSACTION ISOLATION LEVEL READ COMMITTED; ";
                
                await connection.OpenAsync();
                var taskId = await connection.QueryFirstOrDefaultAsync<Guid>(
                  requestTasksSqlQuery, new { requestId = request.Id , bpmTaskId = payload.TaskId },
                  commandType: CommandType.Text);
                await connection.CloseAsync();
                if (taskId == null || taskId == Guid.Empty) throw new EntityNotFoundException(payload.TaskId);

                var isValid = await ValidateTaskOwner(userEmail , payload.TaskId);
                if (!isValid)
                    throw new YouxelException(_language == Language.En
                                              ? "You don't have permission to submit this request form."
                                              : "ليس لديك الصلاحيه لتنفيذ هذا الطلب");
            }
            var requestSubmittedForm = await _uow.GetEntityRepository<RequestSubmittedForms>()
                .GetAsync(x => x.RequestId == request.Id) ?? new RequestSubmittedForms();
            requestSubmittedForm.RequestId = request.Id;
            requestSubmittedForm.SubmittedRowDataJson = JsonConvert.SerializeObject(payload.Payload);
            await _uow.GetEntityRepository<RequestSubmittedForms>().UpdateAsync(requestSubmittedForm);
            request.ModifiedDate = DateTime.UtcNow;
            request.AdditionalFormVersion = payload.FormVersion;
            request.AdditionalFormCode = payload.FormCode;
            await _requestRepository.UpdateAsync(request);
            var affectedRows = await _uow.CommitAsync();

            //var addForm = await _uow.GetEntityRepository<RequestSubmittedForms>()
            //    .GetAsync(a => a.RequestId == request.Id);

            if (request.FormCode == "RFPInitiationForm")
            {
                var res = JsonConvert.DeserializeObject<InitiateRequestDto[]>(requestSubmittedForm.SubmittedRowDataJson);
                var deserilized = PrepareForm(JsonConvert.DeserializeObject<InitiateRequestDto[]>(JsonConvert.SerializeObject(res[1].value)));


                var url = _microServicesUrls.SetAdditionalFormData + "/" + "RFPInitiation" + "/" + payload.RequestId;

                var requestDetails = _restSharpContainer.SendBasicRequest<GenericGlobalResponse<bool>>(url, Method.PUT, deserilized).Result;
            }
            if (request.FormCode == "DevicesForm" || request.FormCode == "NewDevicesForm")
            {
                var res = JsonConvert.DeserializeObject<InitiateRequestDto[]>(requestSubmittedForm.SubmittedRowDataJson);
                var deserilized = PrepareForm(JsonConvert.DeserializeObject<InitiateRequestDto[]>(JsonConvert.SerializeObject(res[1].value)), userEmail);


                var url = _microServicesUrls.SetAdditionalFormData + "/" + "DevicesRequest" + "/" + payload.RequestId;

                var requestDetails = _restSharpContainer.SendBasicRequest<GenericGlobalResponse<bool>>(url, Method.PUT, deserilized).Result;
            }
            if (request.FormCode == "EducationalAllowanceForm")
            {
                var res = JsonConvert.DeserializeObject<InitiateRequestDto[]>(requestSubmittedForm.SubmittedRowDataJson);
                var deserilized = PrepareForm(JsonConvert.DeserializeObject<InitiateRequestDto[]>(JsonConvert.SerializeObject(res[1].value)), userEmail);


                var url = _microServicesUrls.SetAdditionalFormData + "/" + "EducationalAllowance" + "/" + payload.RequestId;

                var requestDetails = _restSharpContainer.SendBasicRequest<GenericGlobalResponse<bool>>(url, Method.PUT, deserilized).Result;
            }
            if (request.FormCode == "TransferRequestForSpecialCircumstancesForm")
            {
                var res = JsonConvert.DeserializeObject<InitiateRequestDto[]>(requestSubmittedForm.SubmittedRowDataJson);
                var deserilized = PrepareForm(JsonConvert.DeserializeObject<InitiateRequestDto[]>(JsonConvert.SerializeObject(res[1].value)));


                var url = _microServicesUrls.SetAdditionalFormData + "/" + "TransferRequestForSpecialCircumstances" + "/" + payload.RequestId;

                var requestDetails = _restSharpContainer.SendBasicRequest<GenericGlobalResponse<bool>>(url, Method.PUT, deserilized).Result;
            }

            //if (request.FormCode == "newCreateOrCancelCustomsInvoiceForm")
            //{
            //    var res = JsonConvert.DeserializeObject<InitiateRequestDto[]>(requestSubmittedForm.SubmittedRowDataJson);
            //    var deserilized = PrepareForm(JsonConvert.DeserializeObject<InitiateRequestDto[]>(JsonConvert.SerializeObject(res[1].value)));


            //    var url = _microServicesUrls.SetAdditionalFormData + "/" + "CreateCancelCustomsInvoice" + "/" + payload.RequestId;

            //    var requestDetails = _restSharpContainer.SendBasicRequest<GenericGlobalResponse<bool>>(url, Method.PUT, deserilized).Result;
            //}

            if (request.FormCode == "TrainingRequestForm")
            {
                var res = JsonConvert.DeserializeObject<InitiateRequestDto[]>(requestSubmittedForm.SubmittedRowDataJson);
                var deserilized = PrepareForm(JsonConvert.DeserializeObject<InitiateRequestDto[]>(JsonConvert.SerializeObject(res[1].value)));


                var url = _microServicesUrls.SetAdditionalFormData + "/" + "TrainingRequest" + "/" + payload.RequestId;

                var requestDetails = _restSharpContainer.SendBasicRequest<GenericGlobalResponse<bool>>(url, Method.PUT, deserilized).Result;

                /* save trip esimated amount in course training budget */
                var trainingRequestPayload = JsonConvert.DeserializeObject<InitiateRequestDto[]>(request.SubmittedRowDataJson);
                string courseTrainingBudgetId = trainingRequestPayload[1]?.value[0]?.courseTrainingBudgetId;
                string tripEstimatedPrice = res[1]?.value[0].value[0];
                await _trainingBudgetService.AddTripEstimatedPrice(courseTrainingBudgetId, tripEstimatedPrice);
            }
            if (request.FormCode == "LegalEnforcementWorkshopForm")
            {
                var res = JsonConvert.DeserializeObject<InitiateRequestDto[]>(requestSubmittedForm.SubmittedRowDataJson);
                var deserilized = PrepareForm(JsonConvert.DeserializeObject<InitiateRequestDto[]>(JsonConvert.SerializeObject(res[1].value)), userEmail);


                var url = _microServicesUrls.SetAdditionalFormData + "/" + "LegalEnforcementworkshop" + "/" + payload.RequestId;

                var requestDetails = _restSharpContainer.SendBasicRequest<GenericGlobalResponse<bool>>(url, Method.PUT, deserilized).Result;
            }


            if (request.FormCode == "JobVaccencyInternalForm")
            {
                return affectedRows > 0 ? GetResponse(true) : GetResponse(false, "ERR_Internal_23");


            }
            if (request.AdditionalFormCode == "TransferRequestHRFormAdditionalForm")
            {
                var res = JsonConvert.DeserializeObject<InitiateRequestDto[]>(requestSubmittedForm.SubmittedRowDataJson);
                var deserilized = PrepareForm(JsonConvert.DeserializeObject<InitiateRequestDto[]>(JsonConvert.SerializeObject(res[1].value)));

                var url = _microServicesUrls.SetAdditionalFormData + "/" + "TransferRequest" + "/" + payload.RequestId;

                var requestDetails = _restSharpContainer.SendBasicRequest<GenericGlobalResponse<bool>>(url, Method.PUT, deserilized).Result;
            }
            if (request.AdditionalFormCode == "ResignationAditional" || request.AdditionalFormCode == "NonRenewalOfAContractAditional" || request.AdditionalFormCode == "WithdrawalFromCompetencyProgramAditional")
            {
                var res = JsonConvert.DeserializeObject<InitiateRequestDto[]>(requestSubmittedForm.SubmittedRowDataJson);
                var deserilized = PrepareForm(JsonConvert.DeserializeObject<InitiateRequestDto[]>(JsonConvert.SerializeObject(res[1].value)));

                var url = _microServicesUrls.SetAdditionalFormData + "/" + "EndOfService" + "/" + payload.RequestId;

                var requestDetails = _restSharpContainer.SendBasicRequest<GenericGlobalResponse<bool>>(url, Method.PUT, deserilized).Result;
            }


            return affectedRows > 0 ? GetResponse(true, "SUCCESS_07") : GetResponse(false, "ERR_Internal_23");
        }

        /// <summary>
        ///     Add Request Attachments
        /// </summary>
        /// <param name="requestId"></param>
        /// <param name="payload"></param>
        /// <param name="employee"></param>
        /// <returns></returns>
        public async Task<List<Guid>> AddRequestSubmittedAttachment(Guid requestId, InitiateRequestDtoRoot payload,
            CacheEmployeeDto employee)
        {
            var fileIds = new List<Guid>();
            var payloadData =
                JsonConvert.DeserializeObject<List<dynamic>>(JsonConvert.SerializeObject(payload.Payload));
            var dynamicAttachments = GetAttachments();


            if (dynamicAttachments != null && dynamicAttachments.value != null)
            {
                var x = JsonConvert.SerializeObject(dynamicAttachments.value);

                var attachments = JsonConvert.DeserializeObject<List<AddRequestAttachmentDto>>(x);
                List<AddRequestAttachmentWithEmployeeDto> attachmentWithEmployees =
                    _mapper.Map<List<AddRequestAttachmentDto>, List<AddRequestAttachmentWithEmployeeDto>>(attachments);
                attachmentWithEmployees.ForEach(e => e.Employee = employee);
                var entities =
                    _mapper.Map<List<AddRequestAttachmentWithEmployeeDto>, List<RequestAttachment>>(
                        attachmentWithEmployees);
                entities.ForEach(e =>
                {
                    e.RequestId = requestId;
                    fileIds.Add(e.FileId);
                });
                await _uow.GetEntityRepository<RequestAttachment>().AddRangeAsync(entities);
                await _uow.CommitAsync();
            }




            return fileIds;

            //************************************************************************************************************************************************
            //*********************************************************Private local Methods******************************************************************
            //************************************************************************************************************************************************
            dynamic GetAttachments()
            {
                if (payloadData.All(x => x.type == "customComponent"))
                {
                    var newPayload = payloadData.FirstOrDefault(x => !x.name.ToString().Contains("old"));
                    if (newPayload != null && newPayload.value[0] != null && newPayload.value[0].attachments != null)
                        return newPayload.value[0].attachments;
                    return null;
                }

                return payloadData.FirstOrDefault(x => x.name == "attachments");
            }
        }
        /// <summary>
        ///     Add System By BPM
        /// </summary>
        /// <param name="requestOrder"></param>
        /// <param name="employeeEmail"></param>
        /// <param name="comment"></param>
        /// <param name="actionCode"></param>
        /// <returns></returns>
        public async Task<ServiceOutput> AddPreviousAction(AddPreviousActionDto taskDto)
        {
            if (!string.IsNullOrEmpty(taskDto.OldBpmTaskId))
            {
                var oldTask = await _taskRepository.GetAsync(x => x.BpmTaskId == taskDto.OldBpmTaskId);
                if (oldTask != null)
                {
                    if (!String.IsNullOrEmpty(oldTask.System.ToString()) && oldTask.System == Entities.Enum.System.Bpm)
                        return GetResponse(true);
                    oldTask.IsCompleted = true;
                    oldTask.TakenActionId = (await _actionRepository.GetAsync(x => x.ActionCode == "COMPLETE_ATTACHMENT"))?.Id;
                    oldTask.CompletionDate = DateTime.UtcNow;
                    await _taskRepository.UpdateAsync(oldTask);
                }
            }

            var entity = await _requestRepository.GetAsync(x => x.RequestOrder == taskDto.requestId);
            if (entity == null) throw new EntityNotFoundException(taskDto.requestId);
            //var employee = await GetEmployeeData(taskDto.userEmail);
            var pendingOnEntity =
                await _pendingOnRepository.GetAsync(pending => pending.PendingOnCode.Trim() == taskDto.pendingOnCode);

            if (pendingOnEntity == null) throw new EntityNotFoundException(taskDto.pendingOnCode);

            var action = await _actionRepository.GetAsync(x => x.ActionCode == taskDto.actionCode);

            if (action == null) throw new EntityNotFoundException(taskDto.actionCode);

            var task = new Task
            {
                Id = Guid.NewGuid(),
                BpmTaskId = null,
                TakenActionId = action.Id,
                RequestId = entity.Id,
                BpmProcessId = Guid.NewGuid(),
                CreatedDate = DateTime.UtcNow,
                CompletionDate = DateTime.UtcNow,
                IsQuickAction = false,
                Comment = taskDto.comment,
                IsTaskDataAvailableNextTasks = false,
                IsCompleted = true,
                IsCompletedByUser = true,
                TaskPendingOnId = pendingOnEntity.Id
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
            //var system = SetSystemTaskData(task, dto.System);
            //task.System = system == 0 ? Entities.Enum.System.Diwan : (Entities.Enum.System)system;
            // SetUserData(task, employee);
            if (!String.IsNullOrEmpty(taskDto.userEmail) && taskDto.userEmail.ToLower() == "diwan")
            {
                task.TaskOnUserDepartmentNameAr = _configuration["SystemTaskData:TaskOnUserDepartmentNameAr"];
                task.TaskOnUserDepartmentNameEn = _configuration["SystemTaskData:TaskOnUserDepartmentNameEN"];
                task.TaskOnUserEmail = _configuration["SystemTaskData:TaskOnUserEmail"];
                task.TaskOnUserJobTitleAr = _configuration["SystemTaskData:TaskOnUserJobTitleAr"];
                task.TaskOnUserJobTitleEn = _configuration["SystemTaskData:TaskOnUserJobTitleEn"];
                task.TaskOnUserNameAr = _configuration["SystemTaskData:TaskOnUserNameAr"];
                task.TaskOnUserNameEn = _configuration["SystemTaskData:TaskOnUserNameEn"];
                task.TaskOnUserPersonId = "0";
                task.TaskOnUserEmployeeNumber = "0";
                task.TaskOnUserId = "0";
            }
            else
            {
                task.TaskOnUserDepartmentNameAr = taskDto.userEmail;
                task.TaskOnUserDepartmentNameEn = taskDto.userEmail;
                task.TaskOnUserEmail = taskDto.userEmail;
                task.TaskOnUserJobTitleAr = taskDto.userEmail;
                task.TaskOnUserJobTitleEn = taskDto.userEmail;
                task.TaskOnUserNameAr = taskDto.userEmail;
                task.TaskOnUserNameEn = taskDto.userEmail;
                task.TaskOnUserPersonId = taskDto.userEmail;
                task.TaskOnUserEmployeeNumber = taskDto.userEmail;
                task.TaskOnUserId = taskDto.userEmail;
            }

            await _taskRepository.AddAsync(task);
            var affectedRows = await _uow.CommitAsync();
            if (affectedRows > 0) return GetResponse(true);
            else return GetResponse(false);
        }


        /// <summary>
        ///     Mark Request Important Or Not
        /// </summary>
        /// <param name="dto"></param>
        /// <returns></returns>
        public async Task<ServiceOutput> UpdateRequestImportance(UpdateRequestImportanceDto dto)
        {
            var request = await _requestRepository.GetAsync(c => c.RequestOrder == dto.Id);
            if (request == null)
                return GetResponse(null, "ERR_Internal_23", false);

            request.IsImportant = dto.IsImportant;
            await _requestRepository.UpdateAsync(request);
            var affectedRows = await _uow.CommitAsync();
            if (affectedRows == 0)
                return GetResponse(null, "ERR_Internal_23", false);

            return GetResponse(true);
        }

        //Dashboard
        public async Task<ServiceOutput> GetAllMyDashboardRequestsAsync(string dateFrom, string dateTo, string userId)
        {
            try
            {
                if (String.IsNullOrEmpty(dateFrom) && String.IsNullOrEmpty(dateTo))
                {
                    dateFrom = DateTime.Now.AddYears(-5).ToString("yyyy-MM-dd");
                    dateTo = DateTime.Now.ToString("yyyy-MM-dd");
                }
                var requestsBody = new DashboardRequestsBody()
                {
                    users = userId,
                    fromDate = dateFrom,
                    toDate = dateTo
                };

                var bpmResult = await _bpmRepository.GetRequestsStatusesCounts(requestsBody);
                var result = (from b in bpmResult.Dashboard_Output
                              select new DashboardRequestDto
                              {
                                  Count = Int32.Parse(b.Count),
                                  StatusId = b.StatusEn == "In Progress" ? 2 : b.StatusEn == "Completed" || b.StatusEn == "Auto Approved" ? 4 : b.StatusEn == "Rejected" || b.StatusEn == "Auto Rejected" ? 5 : 0,
                                  Id = b.StatusEn == "In Progress" ? 2 : b.StatusEn == "Completed" || b.StatusEn == "Auto Approved" ? 4 : b.StatusEn == "Rejected" || b.StatusEn == "Auto Rejected" ? 5 : 0,
                                  StatusName = b.Status

                              }).ToList();
                return GetResponse(result);
            }
            catch (Exception)
            {
                return new ServiceOutput();
            }
            //IEnumerable<Request> entity = new List<Request>();
            //if (dateFrom.HasValue && dateTo.HasValue)
            //{
            //    entity = await _requestRepository.FindAllAsync(x => (x.UserId == userId)
            //    && (x.StatusId == 2 || x.StatusId == 4 || x.StatusId == 5)
            //    && (dateFrom.HasValue && dateTo.HasValue) ? (x.CreatedDate >= dateFrom.Value && x.CreatedDate <= dateTo.Value) : false,
            //   include: res => res.Include(e => e.Status));
            //}
            //else
            //{
            //    entity = await _requestRepository.FindAllAsync(x => (x.UserId == userId)
            //     && (x.StatusId == 2 || x.StatusId == 4 || x.StatusId == 5),
            //   include: res => res.Include(e => e.Status));
            //}

            //var entity = await _requestRepository.FindAllAsync(x => (x.UserId == userId)
            //    && (x.StatusId == 2 || x.StatusId == 4 || x.StatusId == 5)
            //    && (dateFrom.HasValue && dateTo.HasValue) ? (x.CreatedDate >= dateFrom.Value && x.CreatedDate <= dateTo.Value) : false,
            //   include: res => res.Include(e => e.Status));

            //// if (entity == null) throw new BusinessException("ERR_Internal_031");
            //var grouped = entity.GroupBy(e => e.StatusId).AsEnumerable();

            //var output = new List<DashboardRequestDto>();
            //foreach (var item in grouped)
            //{
            //    var key = item.Key;
            //    if (key != null)
            //    {
            //        var value = item.FirstOrDefault();
            //        output.Add(new DashboardRequestDto()
            //        {
            //            Id = key.HasValue ? key.Value : 0,
            //            Count = item.Count(),
            //            StatusId = key.HasValue ? key.Value : 0,
            //            StatusName = (_language == Language.En) ? value.Status.NameEn : value.Status.NameAr,
            //        });
            //    }
            //}
            //return GetResponse(output);
        }

        public async Task<ServiceOutput> GetDashboardServicesReqsByDateAsync(string? dateFrom, string? dateTo, string userId)
        {
            var bpmResult = new DashboardCategorizedResponse();
            try
            {
                var requestsBody = new DashboardRequestsBody()
                {
                    users = userId,
                    fromDate = dateFrom,
                    toDate = dateTo
                };

                bpmResult = await _bpmRepository.GetUsersRequestsCategorized(requestsBody);

                if (bpmResult == null)
                {
                    return new ServiceOutput();
                }

            }
            catch (Exception)
            {
                return new ServiceOutput();
            }
            return GetResponse(bpmResult);
            //IEnumerable<Request> entity = new List<Request>();
            //if (dateFrom.HasValue && dateTo.HasValue)
            //{
            //    entity = await _requestRepository.FindAllAsync(x => (x.UserId == userId)
            //    && (dateFrom.HasValue && dateTo.HasValue) ? (x.CreatedDate >= dateFrom.Value && x.CreatedDate <= dateTo.Value) : false,
            //   include: res => res.Include(e => e.Service).ThenInclude(c => c.Category).ThenInclude(e => e.Parent));
            //}
            //else
            //{
            //    entity = await _requestRepository.FindAllAsync(x => (x.UserId == userId),
            //   include: res => res.Include(e => e.Service).ThenInclude(c => c.Category).ThenInclude(e => e.Parent));
            //}

            //var entity = await _requestRepository.FindAllAsync(x => (x.UserId == userId)
            //    && (dateFrom.HasValue && dateTo.HasValue) ? (x.CreatedDate >= dateFrom.Value && x.CreatedDate <= dateTo.Value) : false,
            //   include: res => res.Include(e => e.Service).ThenInclude(c => c.Category).ThenInclude(e => e.Parent));
            ////if (entity == null) throw new BusinessException("ERR_Internal_031");
            //var grouped = entity.GroupBy(c => c.Service?.Category?.ParentId).AsEnumerable();

            //var output = new List<CategoryRequestsDto>();
            //foreach (var item in grouped)
            //{
            //    var key = item.Key;
            //    if (key != null)
            //    {
            //        var value = item.FirstOrDefault();
            //        if (value.Service?.Category?.Parent != null)
            //        {
            //            output.Add(new CategoryRequestsDto()
            //            {
            //                Count = item.Count(),
            //                CategoryName = (_language == Language.En) ? value.Service.Category.Parent.NameEn : value.Service.Category.Parent.NameAr,
            //                Ratio = Math.Round(((Convert.ToDouble(item.Count()) / Convert.ToDouble(entity.Count())) * 100), 2).ToString() + "%",
            //            });
            //        }
            //    }
            //}
            //return GetResponse(output);
        }

        public async Task<ServiceOutput> teamCategorizedRequests(string dateFrom, string dateTo, string userName)
        {
            var bpmResult = new DashboardCategorizedResponse();
            var userNames = await GetTeamUserNames(userName);
            if (userNames == "")
            {
                return new ServiceOutput();
            }
            try
            {
                var requestsBody = new DashboardRequestsBody()
                {
                    users = userNames,
                    fromDate = dateFrom,
                    toDate = dateTo
                };

                bpmResult = await _bpmRepository.GetUsersRequestsCategorized(requestsBody);

                if (bpmResult == null)
                {
                    return new ServiceOutput();
                }

            }
            catch (Exception)
            {
                return new ServiceOutput();
            }
            return GetResponse(bpmResult);
        }
        public async Task<ServiceOutput> GetRequestsStatusesCounts(string dateFrom, string dateTo, string userName)
        {
            var userNames = await GetTeamUserNames(userName);
            if (userNames == "")
            {
                return new ServiceOutput();
            }
            try
            {
                var requestsBody = new DashboardRequestsBody()
                {
                    users = userNames,
                    fromDate = dateFrom,
                    toDate = dateTo
                };

                var bpmResult = await _bpmRepository.GetRequestsStatusesCounts(requestsBody);

                if (bpmResult == null)
                {
                    return new ServiceOutput();
                }
                var total = 0;
                var completed = 0;
                var Pending = 0;
                var Rejected = 0;
                var Other = 0;

                for (int i = 0; i < bpmResult.Dashboard_Output.Count; i++)
                {
                    var status = bpmResult.Dashboard_Output[i];
                    int count = Int32.Parse(status.Count);
                    total = total + count;
                    if (status.StatusEn == "In Progress")
                    {
                        Pending = count;
                    }
                    else if (status.StatusEn == "Completed" || status.StatusEn == "Auto Approved")
                    {
                        completed += count;
                    }
                    else if (status.StatusEn == "Rejected" || status.StatusEn == "Auto Rejected")
                    {
                        Rejected += count;
                    }
                    else
                    {
                        Other += count;
                    }

                }
                var result = new DashboardService.Dto.MainServiceSummaryResponseDto()
                {
                    Completed = completed,
                    Pending = Pending,
                    Rejected = Rejected,
                    TotalRequests = total,
                    Other = Other
                };

                return GetResponse(result);
            }
            catch (Exception e)
            {
                _logger.LogError("Error At Get from Bpm RequestsCounts" + JsonConvert.SerializeObject(e.Message));
                var message = SystemMessages.GetErrorMessage("ERR_INT_05");
                throw new YouxelException(message);
            }
        }

        public async Task<ServiceOutput> GetMyTeamRequestsWithStatus(string statusIDs, string dateFrom, string dateTo, string userName)
        {
            var userNames = await GetTeamUserNames(userName);
            if (userNames == "")
            {
                return new ServiceOutput();
            }
            try
            {
                var requestsBodyWithStatusId = new DashboardRequestsBodyWithStatusId()
                {
                    users = userNames,
                    fromDate = dateFrom,
                    toDate = dateTo,
                    statusIds = statusIDs
                };

                var bpmResult = await _bpmRepository.GetMyTeamRequestsWithStatus(requestsBodyWithStatusId);

                if (bpmResult == null)
                {
                    return new ServiceOutput();
                }

                return GetResponse(bpmResult);
            }
            catch (Exception e)
            {
                return new ServiceOutput();
            }
        }

        public async Task<string> GetTeamUserNames(string userId)
        {
            var UserInfo = _microServicesUrls.GetUserInfo + $"/{userId}";
            var headers = new Dictionary<string, string>()
                        {
                {"languageCode",_language.ToString()},
                            {"platForm","Web"}
                        };

            var result = await _restSharpContainer.SendRequest<GenericGlobalResponse<UserInfoResponse>>(UserInfo, Method.GET, null, null, headers);
            var Id = "";

            if (result.Result.Data != null && result.Result != null)
            { Id = result.Result.Data.Id; }
            else
            {
                return "";
            }

            var UsersInfo = _microServicesUrls.GetAllMyTeamInfo + $"/{Id}";

            var result2 = await _restSharpContainer.SendRequest<GenericGlobalResponse<List<UserInfoResponse>>>(UsersInfo, Method.GET, null, null, headers);

            string usersNames = "";
            if (result2.Result != null && result.Result.Data != null)
            {
                foreach (var emp in result2.Result.Data)
                {
                    usersNames = usersNames + emp.Username.ToString() + ",";
                }
            }
            else
            {
                var message = "This user isn't manager";
                //throw new YouxelException(message);
            }

            usersNames = usersNames.Substring(0, usersNames.Length - 1);
            return usersNames;
        }
        /// <summary>
        ///     Resubmit Transfer Special Circumstances Request
        /// </summary>
        /// <param name="userEmail"></param>
        /// <param name="payload"></param>
        /// <param name="entity"></param>
        /// <returns></returns>
        public async Task<ServiceOutput> ResubmitTemporaryAssignmentRequest(string userEmail, InitiateRequestDtoRoot payload)
        {
            try
            {
                var request = await _requestRepository.GetAsync(x => x.RequestOrder == payload.RequestId, sr => sr.Service);
                if (request == null) throw new EntityNotFoundException(payload.RequestId);
                var createdUserDetails = await _userCacheService.RestoreUserFromCache(userEmail, _language);
                var userProfileDetails = ManualMapperConfig.UserProfile(createdUserDetails);
                var employee = GetEmployeeData(createdUserDetails);

                string startdate = payload.Payload[1].value[0]["fromDate"];
                string enddate = payload.Payload[1].value[0]["toDate"];
                var countofdayscheck = await _temporaryAssignmentInternalService.CheckCountOfWorkingDays(DateTime.ParseExact(startdate, "dd/MM/yyyy", CultureInfo.InvariantCulture), DateTime.ParseExact(enddate, "dd/MM/yyyy", CultureInfo.InvariantCulture));
                if (!countofdayscheck)
                {
                    var message = SystemMessages.GetErrorMessage("ERR_INT_57");
                    throw new YouxelException(message);
                }
                string foremplyeeId = payload.Payload[1].value[0]["emplyeeId"];
                //var oldrequest = await _requestRepository.FirstOrDefaultAsync(x => x.CreatedForEmpId == foremplyeeId && x.FormCode == "TemporaryAssignmentForm" && x.StatusId == (int)Domain.Enum.Status.InProgress);
                //if (oldrequest != null)
                //{
                //    var message = SystemMessages.GetErrorMessage("ERR_INT_56");
                //    throw new YouxelException(message);
                //}
                var numberofrequestforEmployee = await _temporaryAssignmentInternalService.CheckOnEmpolyeeNumberOfTransfer(foremplyeeId);
                if (!numberofrequestforEmployee)
                {
                    var message = SystemMessages.GetErrorMessage("ERR_INT_58");
                    throw new YouxelException(message);
                }
                var p = new InitiateRequestPayload
                {
                    Payload = payload.Payload
                };
                request.SubmittedRowDataJson = JsonConvert.SerializeObject(payload.Payload);
                request.ModifiedDate = DateTime.UtcNow;
                var dto = _bpmRepository.PrepareInitiateBpmRequestDto(p, request.Service, userProfileDetails, _language, request.RequestOrder, false, string.Empty);

                request.SubmittedProvisionServiceJson = "{\"ProvisionServiceRq\":" + JsonConvert.SerializeObject(dto) + "}";
                await _requestRepository.UpdateAsync(request);
                var affectedRows = await _uow.CommitAsync();
                if (affectedRows <= 0) throw new YouxelException("Error Updating Request");

                await RemoveOldAttachments(request.Id);
                var fileIds = await AddRequestSubmittedAttachment(request.Id, payload, employee);

                if (request.Service.IsBpmAttachmentRequired)
                    if (fileIds.Count > 0)
                    {
                        var attachments = await GetAttachmentsBase64(fileIds);
                        var bpmAttachments = new List<BpmInitiateAttachmentDto>();
                        attachments.ForEach(e =>
                        {
                            var att = new BpmInitiateAttachmentDto
                            {
                                FileName = e.AttachmentName,
                                FileContent = e.AttachmentContent
                            };
                            bpmAttachments.Add(att);
                        });
                        var at = p.Payload.FirstOrDefault(x => x.name == "attachments");
                        if (at != null)
                            at.value = JsonConvert.DeserializeObject<List<dynamic>>(
                                JsonConvert.SerializeObject(bpmAttachments));
                    }

                var oldTasks = await _taskRepository.GetAllAsync(x => x.RequestId == request.Id);
                if (!payload.UpdateBpm.HasValue || payload.UpdateBpm.Value)
                {
                    var bpmResult = await _bpmRepository.InitiateEmsBpmRequest(request.Service, userProfileDetails, _language, p,
                      request.RequestOrder, true, userEmail);

                    if (!bpmResult)
                    {
                        var message = SystemMessages.GetErrorMessage("ERR_INT_06");
                        throw new YouxelException(message);
                    }
                }

                foreach (var item in oldTasks)
                {
                    item.IsCompleted = true;
                }
                _taskRepository.UpdateRange(oldTasks);
                await _uow.CommitAsync();
                if (payload.ControllersNamesAr.Count > 0 || payload.ControllersNamesEn.Count > 0)
                {
                    var controllersNamesAr = string.Empty;
                    var controllersNamesEn = string.Empty;

                    if (payload.ControllersNamesAr.Count > 0)
                        controllersNamesAr = payload.ControllersNamesAr.Aggregate(controllersNamesAr,
                            (current, name) => current + " ' " + name + " ' ");
                    if (payload.ControllersNamesEn.Count > 0)
                        controllersNamesEn = payload.ControllersNamesEn.Aggregate(controllersNamesEn,
                            (current, name) => current + " ' " + name + " ' ");

                    await AddSystemTask(request, employee,
                        "Request modified (" + controllersNamesEn + " )| (" + controllersNamesAr + " ) تم تعديل الطلب",
                        Action.Updated);
                }
                else
                {
                    await AddSystemTask(request, employee, "Request modified | تم تعديل الطلب", Action.Updated);
                }

                return GetResponse(new
                {
                    id = request.Id,
                    requestOrder = request.RequestOrder,

                });
            }
            catch (Exception e)
            {
                _logger.LogError("Error At initiating Request" + JsonConvert.SerializeObject(e.Message));
                //var message = SystemMessages.GetErrorMessage("ERR_INT_05");
                throw new YouxelException(e.Message);
            }

            //return GetResponse(request.RequestOrder, "SUCCESS_08");
        }
        /// <summary>
        ///     Resubmit Transfer Special Circumstances Request
        /// </summary>
        /// <param name="userEmail"></param>
        /// <param name="payload"></param>
        /// <param name="entity"></param>
        /// <returns></returns>
        public async Task<ServiceOutput> ResubmitTransferSpecialCircumstancesRequest(string userEmail, InitiateRequestDtoRoot payload)
        {
            var request = await _requestRepository.GetAsync(x => x.RequestOrder == payload.RequestId, sr => sr.Service);
            if (request == null) throw new EntityNotFoundException(payload.RequestId);
            var createdUserDetails = await _userCacheService.RestoreUserFromCache(userEmail, _language);
            var userProfileDetails = ManualMapperConfig.UserProfile(createdUserDetails);
            var employee = GetEmployeeData(createdUserDetails);

            var nextApproval = await _specialCircuTransferRequestInternalServices.GetNextApproval(request, null, true);
            payload.Payload[1].value[0]["nextApproval"] = nextApproval;
            var p = new InitiateRequestPayload
            {
                Payload = payload.Payload
            };
            request.SubmittedRowDataJson = JsonConvert.SerializeObject(payload.Payload);
            request.ModifiedDate = DateTime.UtcNow;
            var dto = _bpmRepository.PrepareInitiateBpmRequestDto(p, request.Service, userProfileDetails, _language, request.RequestOrder, false, string.Empty);

            request.SubmittedProvisionServiceJson = "{\"ProvisionServiceRq\":" + JsonConvert.SerializeObject(dto) + "}";
            await _requestRepository.UpdateAsync(request);
            var affectedRows = await _uow.CommitAsync();
            if (affectedRows <= 0) throw new YouxelException("Error Updating Request");

            await RemoveOldAttachments(request.Id);
            var fileIds = await AddRequestSubmittedAttachment(request.Id, payload, employee);

            if (request.Service.IsBpmAttachmentRequired)
                if (fileIds.Count > 0)
                {
                    var attachments = await GetAttachmentsBase64(fileIds);
                    var bpmAttachments = new List<BpmInitiateAttachmentDto>();
                    attachments.ForEach(e =>
                    {
                        var att = new BpmInitiateAttachmentDto
                        {
                            FileName = e.AttachmentName,
                            FileContent = e.AttachmentContent
                        };
                        bpmAttachments.Add(att);
                    });
                    var at = p.Payload.FirstOrDefault(x => x.name == "attachments");
                    if (at != null)
                        at.value = JsonConvert.DeserializeObject<List<dynamic>>(
                            JsonConvert.SerializeObject(bpmAttachments));
                }

            var oldTasks = await _taskRepository.GetAllAsync(x => x.RequestId == request.Id);
            if (!payload.UpdateBpm.HasValue || payload.UpdateBpm.Value)
            {
                var bpmResult = await _bpmRepository.InitiateEmsBpmRequest(request.Service, userProfileDetails, _language, p,
                  request.RequestOrder, true, userEmail);

                if (!bpmResult)
                {
                    var message = SystemMessages.GetErrorMessage("ERR_INT_06");
                    throw new YouxelException(message);
                }
            }

            foreach (var item in oldTasks)
            {
                item.IsCompleted = true;
            }
            _taskRepository.UpdateRange(oldTasks);
            await _uow.CommitAsync();
            if (payload.ControllersNamesAr.Count > 0 || payload.ControllersNamesEn.Count > 0)
            {
                var controllersNamesAr = string.Empty;
                var controllersNamesEn = string.Empty;

                if (payload.ControllersNamesAr.Count > 0)
                    controllersNamesAr = payload.ControllersNamesAr.Aggregate(controllersNamesAr,
                        (current, name) => current + " ' " + name + " ' ");
                if (payload.ControllersNamesEn.Count > 0)
                    controllersNamesEn = payload.ControllersNamesEn.Aggregate(controllersNamesEn,
                        (current, name) => current + " ' " + name + " ' ");

                await AddSystemTask(request, employee,
                    "Request modified (" + controllersNamesEn + " )| (" + controllersNamesAr + " ) تم تعديل الطلب",
                    Action.Updated);
            }
            else
            {
                await AddSystemTask(request, employee, "Request modified | تم تعديل الطلب", Action.Updated);
            }

            return GetResponse(new
            {
                id = request.Id,
                requestOrder = request.RequestOrder,
                nextApproval = nextApproval // that is for testing
            });
            //return GetResponse(request.RequestOrder, "SUCCESS_08");
        }
        /// <summary>
        ///   Initiate Transfer Special Circumstances Request(bpm request id)
        /// </summary>
        /// <param name="serviceId"></param>
        /// <param name="userEmail"></param>
        /// <param name="payload"></param>
        /// <param name="languageCode"></param>
        /// <param name="leaveRequestId"></param>
        /// <returns></returns>
        public async Task<ServiceOutput> InitiateTemporaryAssignmentRequest(Guid serviceId, string userEmail,
            InitiateRequestDtoRoot payload, Language languageCode, string leaveRequestId = null)
        {
            try
            {
                //TODO Validation
                //temporary assignment validation 
                //current user must be manager of empolyeeID
                //current location must equal future location
                if (!string.IsNullOrEmpty(userEmail))
                {
                    //var userId = Regex.GetUserId(userEmail).ToLower();
                    //var userRequest = await _requestRepository.GetAsync(r => r.ServiceId == serviceId && r.IsCompleted != true && (r.UserId.ToLower() == userId || r.CreatedByEmail.ToLower() == userEmail.ToLower()));
                    //if (userRequest != null)
                    //    return GetResponse(null, "ERR_EMS_Internal_39", false);
                }
                string startdate = payload.Payload[1].value[0]["fromDate"];
                string enddate = payload.Payload[1].value[0]["toDate"];
                var countofdayscheck = await _temporaryAssignmentInternalService.CheckCountOfWorkingDays(DateTime.ParseExact(startdate, "dd/MM/yyyy", CultureInfo.InvariantCulture), DateTime.ParseExact(enddate, "dd/MM/yyyy", CultureInfo.InvariantCulture));
                if (!countofdayscheck)
                {
                    var message = SystemMessages.GetErrorMessage("ERR_INT_57");
                    throw new YouxelException(message);
                }
                string foremplyeeId = payload.Payload[1].value[0]["emplyeeId"];
                var oldrequest = await _requestRepository.FirstOrDefaultAsync(x => x.CreatedForEmpId == foremplyeeId && x.FormCode == "TemporaryAssignmentForm" && x.StatusId == (int)Domain.Enum.Status.InProgress);
                if (oldrequest != null)
                {
                    var message = SystemMessages.GetErrorMessage("ERR_INT_56");
                    throw new YouxelException(message);
                }
                var numberofrequestforEmployee = await _temporaryAssignmentInternalService.CheckOnEmpolyeeNumberOfTransfer(foremplyeeId);
                if (!numberofrequestforEmployee)
                {
                    var message = SystemMessages.GetErrorMessage("ERR_INT_58");
                    throw new YouxelException(message);
                }

                var service = await _serviceRepository.GetAsync(a => a.Id == serviceId);
                var createdUserDetails = await _userCacheService.RestoreUserFromCache(userEmail, languageCode);
                _logger.LogError("requester data At initiating Request" + JsonConvert.SerializeObject(createdUserDetails));
                if (createdUserDetails == null)
                {
                    throw new Exception("Requester user is not found");
                }
                string emplyeeManager = payload.Payload[1].value[0]["cjobIdManager"];
                if (createdUserDetails.EmployeeId != emplyeeManager)
                {
                    var message = SystemMessages.GetErrorMessage("ERR_INT_05");
                    throw new YouxelException(message);
                }
                string departmentId = payload.Payload[1].value[0]["departmentId"];
                string sectorId = payload.Payload[1].value[0]["sectorId"];
                string generalDepartmentId = payload.Payload[1].value[0]["generalDepartmentId"];
                string divisionId = payload.Payload[1].value[0]["divisionId"];
                var hrbp = await _specialCircuTransferRequestInternalServices.GetByCriteria(new MachMapReqDto()
                {
                    DepartmentId = departmentId,
                    DivisionId = divisionId,
                    GeneralDepId = generalDepartmentId,
                    SectorId = sectorId,
                    JobTitelId = PendingOn.EMSHRBusinessPartner
                });
                payload.Payload[1].value[0]["HRBusinessPartnerUser"] = null;
                if (hrbp != null) payload.Payload[1].value[0]["HRBusinessPartnerUser"] = hrbp.FocalPoint.Id;
                //string currentport = payload.Payload[1].value[0]["cSector/Deputyship"];
                //string futurePort = payload.Payload[1].value[0]["fSector/Deputy"];
                //if (currentport != futurePort)
                //{
                //    var message = SystemMessages.GetErrorMessage("ERR_INT_05");
                //    throw new YouxelException(message);
                //}
                var createdForUserDetails =
                    payload.OnBehalf != null && payload.OnBehalf == true && payload.CreatedForUsername != null
                        ? await _userCacheService.RestoreUserFromCache(payload.CreatedForUsername, languageCode)
                        : null;

                var userProfileDetails = ManualMapperConfig.UserProfile(createdUserDetails);
                var employeeData = GetEmployeeData(createdUserDetails);
                var requestDto = new AddRequestDto
                {
                    OnBehalf = payload.OnBehalf,
                    Employee = createdUserDetails,
                    CreatedByEmployee = createdForUserDetails,
                    SubmittedRowDataJson = JsonConvert.SerializeObject(payload.Payload),
                    ServiceId = serviceId
                };
                var request = _mapper.Map<Request>(requestDto);
                request.FormCode = payload.FormCode;
                request.RequestOrder = service.ServiceRequestPrefix + "-" +
                                       _requestRepository.GetNextSequenceValue("RequestSequence");
                request.FormVersion = payload.FormVersion;
                request.LeaveRequestId = leaveRequestId;
                request.ServiceVersionNumber = service.VersionNumber;
                request.CreatedForEmpId = foremplyeeId;
                request.CreatedForPersonId = foremplyeeId;
                request.IsWithdrawal = true;
                //var propertyInfo = payload.Payload[1].value.First();
                //var empolyeeId = propertyInfo.GetValue(payload.Payload[1].value, null);
                //request.CreatedByPersonId = empolyeeId.ToString();
                //When using on behalf in EMS Services we Should fill this variable
                string requestedBy = "";

                //TODO Next Approval Func Must be there
                //var nextApproval = await _specialCircuTransferRequestInternalServices.GetNextApproval(request, null, true);
                //payload.Payload[1].value[0]["nextApproval"] = nextApproval;

                var p = new InitiateRequestPayload
                {
                    Payload = payload.Payload
                };

                var dto = _bpmRepository.PrepareInitiateBpmRequestDto(p, service, userProfileDetails, languageCode, request.RequestOrder, false, requestedBy);
                request.SubmittedProvisionServiceJson = "{\"ProvisionServiceRq\":" + JsonConvert.SerializeObject(dto) + "}";

                var entity = await _requestRepository.AddAsync(request);
                var affectedRows = await _uow.CommitAsync();
                if (affectedRows <= 0) throw new YouxelException("Error Adding Request");
                if (entity == null) throw new Exception("Request Not Added To Database");

                //_logger.LogError("request committed to selfservice db  " + entity.RequestOrder);

                var fileIds = await AddRequestSubmittedAttachment(entity.Id, payload, employeeData);
                //string values = Convert.ToString(payload.Payload[1].value[0]);
                //var res = values.Replace("$#nextApproval#$", nextApproval);
                //payload.Payload[1].value[0] = res;





                if (service.IsBpmAttachmentRequired)
                    if (fileIds.Count > 0)
                    {
                        var attachments = await GetAttachmentsBase64(fileIds);
                        var bpmAttachments = new List<BpmInitiateAttachmentDto>();
                        attachments.ForEach(e =>
                        {
                            var att = new BpmInitiateAttachmentDto
                            {
                                FileName = e.AttachmentName,
                                FileContent = e.AttachmentContent
                            };
                            bpmAttachments.Add(att);
                        });
                        var at = p.Payload.FirstOrDefault(x => x.name == "attachments");
                        if (at != null)
                            at.value = JsonConvert.DeserializeObject<List<dynamic>>(
                                JsonConvert.SerializeObject(bpmAttachments));
                    }

                //_logger.LogError("Before send bpm request " + entity.RequestOrder);

                var bpmResult = await _bpmRepository.InitiateEmsBpmRequest(service, userProfileDetails, languageCode, p,
                    entity.RequestOrder, false, requestedBy);

                //_logger.LogError("after receive bpm response " + entity.RequestOrder );
                if (bpmResult)
                {
                    //request.SubmittedProvisionServiceJson = bpmResult.Item2;
                    _requestRepository.Update(request);
                    var reportDto = GetEmsTemAssignReportDto(payload.Payload[1].value, request.Id, request.RequestOrder, request.StatusId);
                    affectedRows = await _uow.CommitAsync();
                    await _eMSReportService.AddTempAssignRequestAsync(reportDto);
                    if (affectedRows <= 0) throw new YouxelException("Error Updating Request With ProvisionService Json");
                }

                if (!bpmResult)
                {
                    _logger.LogError(" initiating Request Response" + JsonConvert.SerializeObject(p));
                    var message = SystemMessages.GetErrorMessage("ERR_INT_06");
                    throw new YouxelException(message);
                }

                return GetResponse(new
                {
                    id = request.Id,
                    requestOrder = request.RequestOrder,
                    //nextApproval = new Guid() // that is for testing
                });
            }
            catch (Exception e)
            {
                _logger.LogError("Error At initiating Request" + JsonConvert.SerializeObject(e.Message));
                //var message = SystemMessages.GetErrorMessage("ERR_INT_05");
                //throw new YouxelException(e.Message);
                return GetResponse(null, "ERR_EMS_51", false);
            }
        }

        /// <summary>
        ///   Initiate Exceptional Transfer Request(bpm request id)
        /// </summary>
        /// <param name="serviceId"></param>
        /// <param name="userEmail"></param>
        /// <param name="payload"></param>
        /// <param name="languageCode"></param>
        /// <param name="leaveRequestId"></param>
        /// <returns></returns>
        public async Task<ServiceOutput> InitiateExceptionalTransferRequest(Guid serviceId, string userEmail,
            InitiateRequestDtoRoot payload, Language languageCode, string leaveRequestId = null)
        {
            try
            {
                var service = await _serviceRepository.GetAsync(a => a.Id == serviceId, x => x.VisibilityManagements);
                var validate = await _serviceValidator.Validate(service);
                string requestedBy = string.Empty;
                if (!validate.Item1)
                {
                    throw new Exception(validate.Item2);
                }
                var p = new InitiateRequestPayload
                {
                    Payload = payload.Payload
                };

                var createdUserDetails = await _userCacheService.RestoreUserFromCache(userEmail, languageCode);

                _logger.LogError("requester data At initiating Request" + JsonConvert.SerializeObject(createdUserDetails));
                if (createdUserDetails == null)
                {
                    throw new Exception("Requester user is not found");
                }

                /* Add validation "user can't submit more than 3 requests in a minute" */
                string userId = userEmail.Split('@')[0];
                var numberOfRequestsPerMinute = (await _requestRepository.FindAllSelectAsync(s => new
                {
                    CreatedDate = s.CreatedDate
                }, x => x.ServiceId == serviceId && x.UserId == userId && x.CreatedDate.Date == DateTime.UtcNow.Date && x.CreatedDate.Hour == DateTime.UtcNow.Hour))
                .OrderByDescending(x => x.CreatedDate).Take(3).ToList();
                if (numberOfRequestsPerMinute.Count == 3)
                {
                    var minuteDiffernace = (numberOfRequestsPerMinute[0].CreatedDate - numberOfRequestsPerMinute[2].CreatedDate).Minutes;
                    var minuteDiffernaceNow = (DateTime.UtcNow - numberOfRequestsPerMinute[0].CreatedDate).Minutes;
                    if (minuteDiffernace == 0 && minuteDiffernaceNow == 0)
                    {
                        throw new YouxelException("Requester user can't submit more than 3 requests in a minute");
                    }
                }
                string foremplyeeId = payload.Payload[1].value[0]["employeeId"];
                var allrequest = await _requestRepository.GetAllAsync(x => x.CreatedForEmpId == foremplyeeId
                && x.FormCode == "ExceptionalTransferRequestForm" && x.StatusId == (int)Domain.Enum.Status.InProgress);

                int numberOfRequest = allrequest.Count();
                if (numberOfRequest > 0)
                {
                    var message = SystemMessages.GetErrorMessage("ERR_EMS_Internal_53");
                    throw new YouxelException(message);
                }
                var createdForUserDetails =
                payload.OnBehalf != null && payload.OnBehalf == true && payload.CreatedForUsername != null
                    ? await _userCacheService.RestoreUserFromCache(payload.CreatedForUsername, languageCode)
                    : null;
                //Sent request on behalf with selected user details as a creator
                if ((payload.OnBehalfReplace != null && payload.OnBehalfReplace == true) && (payload.OnBehalf != null && payload.OnBehalf == true))
                {
                    createdUserDetails = createdForUserDetails;
                    requestedBy = userEmail;
                }
                var userProfileDetails = ManualMapperConfig.UserProfile(createdUserDetails);

                var employeeData = GetEmployeeData(createdUserDetails);


                var requestDto = new AddRequestDto
                {
                    OnBehalf = payload.OnBehalf,
                    Employee = createdUserDetails,
                    CreatedByEmployee = createdForUserDetails,
                    SubmittedRowDataJson = JsonConvert.SerializeObject(payload.Payload),
                    ServiceId = serviceId
                };
                var request = _mapper.Map<Request>(requestDto);
                request.FormCode = payload.FormCode;
                request.RequestOrder = service.ServiceRequestPrefix + "-" +
                                       _requestRepository.GetNextSequenceValue("RequestSequence");
                request.FormVersion = payload.FormVersion;
                request.LeaveRequestId = leaveRequestId;
                request.ServiceVersionNumber = service.VersionNumber;

                request.CreatedForEmpId = foremplyeeId;
                request.CreatedForPersonId = foremplyeeId;
                var dto = _bpmRepository.PrepareInitiateBpmRequestDto(p, service, userProfileDetails, languageCode, request.RequestOrder, false, requestedBy);

                request.SubmittedProvisionServiceJson = "{\"ProvisionServiceRq\":" + JsonConvert.SerializeObject(dto) + "}";

                request.IsWithdrawal = payload.isWithdrawal == "TRUE";
                var entity = await _requestRepository.AddAsync(request);

                var affectedRows = await _uow.CommitAsync();

                if (affectedRows <= 0) throw new YouxelException("Error Adding Request");

                if (entity == null) throw new Exception("Request Not Added To Database");



                var fileIds = await AddRequestSubmittedAttachment(entity.Id, payload, employeeData);


                if (service.IsBpmAttachmentRequired)
                    if (fileIds.Count > 0)
                    {
                        var attachments = await GetAttachmentsBase64(fileIds);
                        var bpmAttachments = new List<BpmInitiateAttachmentDto>();
                        attachments.ForEach(e =>
                        {
                            var att = new BpmInitiateAttachmentDto
                            {
                                FileName = e.AttachmentName,
                                FileContent = e.AttachmentContent
                            };
                            bpmAttachments.Add(att);
                        });
                        var at = p.Payload.FirstOrDefault(x => x.name == "attachments");
                        if (at != null)
                            at.value = JsonConvert.DeserializeObject<List<dynamic>>(
                                JsonConvert.SerializeObject(bpmAttachments));
                    }

                var bpmResult = await _bpmRepository.InitiateEmsBpmRequest(service, userProfileDetails, languageCode, p,
                    entity.RequestOrder, false, requestedBy);

                if (!bpmResult)
                {
                    await _requestMonitorRepository.AddAsync(new RequestsMonitor()
                    {
                        RequestId = entity.Id,
                        RequestOrder = entity.RequestOrder,
                        NumberOfRetry = 0,
                        Status = "1"
                    });
                    await _uow.CommitAsync();
                    _logger.LogError(" initiating Request Response" + JsonConvert.SerializeObject(p));
                    var message = SystemMessages.GetErrorMessage("ERR_INT_06");
                    throw new YouxelException(message);
                }
                await AddExceptionalTransferRequest(payload.Payload, entity);
                return GetResponse(request.RequestOrder);
            }
            catch (YouxelException message)
            {
                throw new YouxelException(message.Message);
            }
            catch (Exception e)
            {
                _logger.LogError("Error At initiating Request" + JsonConvert.SerializeObject(e.Message));
                var message = SystemMessages.GetErrorMessage("ERR_INT_05");
                //throw new YouxelException(message);
                return GetResponse(null, "ERR_EMS_51", false);
            }
        }
        /// <summary>
        ///   Initiate Transfer Special Circumstances Request(bpm request id)
        /// </summary>
        /// <param name="serviceId"></param>
        /// <param name="userEmail"></param>
        /// <param name="payload"></param>
        /// <param name="languageCode"></param>
        /// <param name="leaveRequestId"></param>
        /// <returns></returns>
        public async Task<ServiceOutput> InitiateRotationExtentionRequest(Guid serviceId, string userEmail,
            InitiateRequestDtoRoot payload, Language languageCode, string leaveRequestId = null)
        {
            try
            {
                //TODO Validation
                //temporary assignment validation 
                //current user must be manager of empolyeeID
                //current location must equal future location
                if (!string.IsNullOrEmpty(userEmail))
                {
                    //var userId = Regex.GetUserId(userEmail).ToLower();
                    //var userRequest = await _requestRepository.GetAsync(r => r.ServiceId == serviceId && r.IsCompleted != true && (r.UserId.ToLower() == userId || r.CreatedByEmail.ToLower() == userEmail.ToLower()));
                    //if (userRequest != null)
                    //    return GetResponse(null, "ERR_EMS_Internal_39", false);
                }


                var service = await _serviceRepository.GetAsync(a => a.Id == serviceId);
                var createdUserDetails = await _userCacheService.RestoreUserFromCache(userEmail, languageCode);
                _logger.LogError("requester data At initiating Request" + JsonConvert.SerializeObject(createdUserDetails));
                if (createdUserDetails == null)
                {
                    throw new Exception("Requester user is not found");
                }

                var createdForUserDetails =
                    payload.OnBehalf != null && payload.OnBehalf == true && payload.CreatedForUsername != null
                        ? await _userCacheService.RestoreUserFromCache(payload.CreatedForUsername, languageCode)
                        : null;

                var userProfileDetails = ManualMapperConfig.UserProfile(createdUserDetails);
                var employeeData = GetEmployeeData(createdUserDetails);
                var requestDto = new AddRequestDto
                {
                    OnBehalf = payload.OnBehalf,
                    Employee = createdUserDetails,
                    CreatedByEmployee = createdForUserDetails,
                    SubmittedRowDataJson = JsonConvert.SerializeObject(payload.Payload),
                    ServiceId = serviceId
                };
                var request = _mapper.Map<Request>(requestDto);
                request.FormCode = payload.FormCode;
                request.RequestOrder = service.ServiceRequestPrefix + "-" +
                                       _requestRepository.GetNextSequenceValue("RequestSequence");
                request.FormVersion = payload.FormVersion;
                request.LeaveRequestId = leaveRequestId;
                request.ServiceVersionNumber = service.VersionNumber;
                request.IsWithdrawal = true;
                //request.CreatedForEmpId = foremplyeeId;
                //request.CreatedForPersonId = foremplyeeId;
                //var propertyInfo = payload.Payload[1].value.First();
                //var empolyeeId = propertyInfo.GetValue(payload.Payload[1].value, null);
                //request.CreatedByPersonId = empolyeeId.ToString();
                //When using on behalf in EMS Services we Should fill this variable
                string requestedBy = "";

                //TODO Next Approval Func Must be there
                //var nextApproval = await _specialCircuTransferRequestInternalServices.GetNextApproval(request, null, true);
                //payload.Payload[1].value[0]["nextApproval"] = nextApproval;

                var p = new InitiateRequestPayload
                {
                    Payload = payload.Payload
                };

                var dto = _bpmRepository.PrepareInitiateBpmRequestDto(p, service, userProfileDetails, languageCode, request.RequestOrder, false, requestedBy);
                request.SubmittedProvisionServiceJson = "{\"ProvisionServiceRq\":" + JsonConvert.SerializeObject(dto) + "}";

                var entity = await _requestRepository.AddAsync(request);
                var affectedRows = await _uow.CommitAsync();
                if (affectedRows <= 0) throw new YouxelException("Error Adding Request");
                if (entity == null) throw new Exception("Request Not Added To Database");

                //_logger.LogError("request committed to selfservice db  " + entity.RequestOrder);

                var fileIds = await AddRequestSubmittedAttachment(entity.Id, payload, employeeData);
                //string values = Convert.ToString(payload.Payload[1].value[0]);
                //var res = values.Replace("$#nextApproval#$", nextApproval);
                //payload.Payload[1].value[0] = res;





                if (service.IsBpmAttachmentRequired)
                    if (fileIds.Count > 0)
                    {
                        var attachments = await GetAttachmentsBase64(fileIds);
                        var bpmAttachments = new List<BpmInitiateAttachmentDto>();
                        attachments.ForEach(e =>
                        {
                            var att = new BpmInitiateAttachmentDto
                            {
                                FileName = e.AttachmentName,
                                FileContent = e.AttachmentContent
                            };
                            bpmAttachments.Add(att);
                        });
                        var at = p.Payload.FirstOrDefault(x => x.name == "attachments");
                        if (at != null)
                            at.value = JsonConvert.DeserializeObject<List<dynamic>>(
                                JsonConvert.SerializeObject(bpmAttachments));
                    }

                //_logger.LogError("Before send bpm request " + entity.RequestOrder);

                var bpmResult = await _bpmRepository.InitiateEmsBpmRequest(service, userProfileDetails, languageCode, p,
                    entity.RequestOrder, false, requestedBy);


                if (bpmResult)
                {
                    //request.SubmittedProvisionServiceJson = bpmResult.Item2;
                    _requestRepository.Update(request);
                    affectedRows = await _uow.CommitAsync();
                    var reportDto = GetEmsRotationExtentionDto(payload.Payload[1].value, request.Id, request.RequestOrder, request.StatusId);
                    await _eMSReportService.AddRotationExtentionAsync(reportDto);
                    if (affectedRows <= 0) throw new YouxelException("Error Updating Request With ProvisionService Json");
                }

                if (!bpmResult)
                {
                    _logger.LogError(" initiating Request Response" + JsonConvert.SerializeObject(p));
                    var message = SystemMessages.GetErrorMessage("ERR_INT_06");
                    throw new YouxelException(message);
                }

                return GetResponse(new
                {
                    id = request.Id,
                    requestOrder = request.RequestOrder,
                    //nextApproval = new Guid() // that is for testing
                });
            }
            catch (Exception e)
            {
                _logger.LogError("Error At initiating Request" + JsonConvert.SerializeObject(e.Message));
                var message = SystemMessages.GetErrorMessage("ERR_INT_05");
                //throw new YouxelException(message);
                return GetResponse(null, "ERR_EMS_51", false);
            }
        }

        public async Task<ServiceOutput> ResubmitExceptionalTransferRequest(string userEmail,
           InitiateRequestDtoRoot payload, Request entity = null)
        {
            var service = await _serviceRepository.GetAsync(a => a.FormCode == payload.FormCode);
            if (service == null)
                throw new Exception("Service Not Found!");
            var validate = await _serviceValidator.Validate(service);
            if (entity is null)
            {
                entity = await _requestRepository.GetAsync(x => x.RequestOrder == payload.RequestId, sr => sr.Service);
                if (entity == null) throw new EntityNotFoundException(payload.RequestId);
            }
            var createdUserDetails = await _userCacheService.RestoreUserFromCache(userEmail, _language);

            var userProfileDetails = ManualMapperConfig.UserProfile(createdUserDetails);
            var employee = GetEmployeeData(createdUserDetails);

            var p = new InitiateRequestPayload
            {
                Payload = payload.Payload
            };

            entity.SubmittedRowDataJson = JsonConvert.SerializeObject(payload.Payload);
            entity.ModifiedDate = DateTime.UtcNow;

            var dto = _bpmRepository.PrepareInitiateBpmRequestDto(p, entity.Service, userProfileDetails, _language, entity.RequestOrder, false, string.Empty);

            entity.SubmittedProvisionServiceJson = "{\"ProvisionServiceRq\":" + JsonConvert.SerializeObject(dto) + "}";
            await _requestRepository.UpdateAsync(entity);
            var affectedRows = await _uow.CommitAsync();
            if (affectedRows <= 0) throw new YouxelException("Error Updating Request");

            await RemoveOldAttachments(entity.Id);
            var fileIds = await AddRequestSubmittedAttachment(entity.Id, payload, employee);

            if (entity.Service.IsBpmAttachmentRequired)
                if (fileIds.Count > 0)
                {
                    var attachments = await GetAttachmentsBase64(fileIds);
                    var bpmAttachments = new List<BpmInitiateAttachmentDto>();
                    attachments.ForEach(e =>
                    {
                        var att = new BpmInitiateAttachmentDto
                        {
                            FileName = e.AttachmentName,
                            FileContent = e.AttachmentContent
                        };
                        bpmAttachments.Add(att);
                    });
                    var at = p.Payload.FirstOrDefault(x => x.name == "attachments");
                    if (at != null)
                        at.value = JsonConvert.DeserializeObject<List<dynamic>>(
                            JsonConvert.SerializeObject(bpmAttachments));
                }

            var oldTasks = await _taskRepository.GetAllAsync(x => x.RequestId == entity.Id);
            if (!payload.UpdateBpm.HasValue || payload.UpdateBpm.Value)
            {
                var bpmResult = await _bpmRepository.InitiateBpmRequest(entity.Service, userProfileDetails, _language, p,
                  entity.RequestOrder, true, userEmail);

                if (!bpmResult)
                {
                    var message = SystemMessages.GetErrorMessage("ERR_INT_06");
                    throw new YouxelException(message);
                }
            }

            foreach (var item in oldTasks)
            {
                item.IsCompleted = true;
            }
            _taskRepository.UpdateRange(oldTasks);
            await _uow.CommitAsync();
            if (payload.ControllersNamesAr.Count > 0 || payload.ControllersNamesEn.Count > 0)
            {
                var controllersNamesAr = string.Empty;
                var controllersNamesEn = string.Empty;

                if (payload.ControllersNamesAr.Count > 0)
                    controllersNamesAr = payload.ControllersNamesAr.Aggregate(controllersNamesAr,
                        (current, name) => current + " ' " + name + " ' ");
                if (payload.ControllersNamesEn.Count > 0)
                    controllersNamesEn = payload.ControllersNamesEn.Aggregate(controllersNamesEn,
                        (current, name) => current + " ' " + name + " ' ");

                await AddSystemTask(entity, employee,
                    "Request modified (" + controllersNamesEn + " )| (" + controllersNamesAr + " ) تم تعديل الطلب",
                    Action.Updated);
            }
            else
            {
                await AddSystemTask(entity, employee, "Request modified | تم تعديل الطلب", Action.Updated);
            }

            return GetResponse(entity.RequestOrder, "SUCCESS_08");
        }

        /// <summary>
        ///   Initiate Rotation Request(bpm request id)
        /// </summary>
        /// <param name="serviceId"></param>
        /// <param name="userEmail"></param>
        /// <param name="payload"></param>
        /// <param name="languageCode"></param>
        /// <param name="leaveRequestId"></param>
        /// <returns></returns>
        public async Task<ServiceOutput> InitiateRotationRequest(Guid serviceId, string userEmail,
            InitiateRequestDtoRoot payload, Language languageCode, string platform, string leaveRequestId = null)
        {
            try
            {
                var service = await _serviceRepository.GetAsync(a => a.Id == serviceId, x => x.VisibilityManagements);
                var validate = await _serviceValidator.Validate(service);
                string requestedBy = string.Empty;
                if (!validate.Item1)
                {
                    throw new Exception(validate.Item2);
                }

                var createdUserDetails = await _userCacheService.RestoreUserFromCache(userEmail, languageCode);

                _logger.LogError("requester data At initiating Request" + JsonConvert.SerializeObject(createdUserDetails));

                if (createdUserDetails == null)
                {
                    throw new Exception("Requester user is not found");
                }

                var createdForUserDetails =
                    ((payload.OnBehalf != null && payload.OnBehalf == true) || payload.OnBehalfType != null) && payload.CreatedForUsername != null
                        ? await _userCacheService.RestoreUserFromCache(payload.CreatedForUsername, languageCode)
                        : null;

                var userProfileDetails = ManualMapperConfig.UserProfile(createdUserDetails);

                var employeeData = GetEmployeeData(createdUserDetails);

                var requestDto = new AddRequestDto
                {
                    OnBehalf = payload.OnBehalf,
                    Employee = createdUserDetails,
                    CreatedByEmployee = createdForUserDetails,
                    SubmittedRowDataJson = JsonConvert.SerializeObject(payload.Payload),
                    ServiceId = serviceId,
                    OnBehalfType = payload.OnBehalfType
                };
                var request = _mapper.Map<Request>(requestDto);
                request.FormCode = payload.FormCode;
                request.RequestOrder = service.ServiceRequestPrefix + "-" +
                                       _requestRepository.GetNextSequenceValue("RequestSequence");
                request.FormVersion = payload.FormVersion;
                request.LeaveRequestId = leaveRequestId;
                request.ServiceVersionNumber = service.VersionNumber;

                request.Platform = platform;
                request.RequestedBy = requestedBy;
                request.IsEditable = true;
                request.IsWithdrawal = true;
                //request.IsWithdrawal = payload.isWithdrawal == "TRUE";
                var entity = await _requestRepository.AddAsync(request);

                var affectedRows = await _uow.CommitAsync();

                if (affectedRows <= 0) throw new YouxelException("Error Adding Request");

                if (entity == null) throw new Exception("Request Not Added To Database");


                #region uncomment this region if IsBpmAttachmentRequired = true & then it must be tested
                //var fileIds = await AddRequestSubmittedAttachment(entity.Id, payload, employeeData);
                //if (service.IsBpmAttachmentRequired)
                //    if (fileIds.Count > 0)
                //    {
                //        var attachments = await GetAttachmentsBase64(fileIds);
                //        var bpmAttachments = new List<BpmInitiateAttachmentDto>();
                //        attachments.ForEach(e =>
                //        {
                //            var att = new BpmInitiateAttachmentDto
                //            {
                //                FileName = e.AttachmentName,
                //                FileContent = e.AttachmentContent
                //            };
                //            bpmAttachments.Add(att);
                //        });
                //        var at = p.Payload.FirstOrDefault(x => x.name == "attachments");
                //        if (at != null)
                //            at.value = JsonConvert.DeserializeObject<List<dynamic>>(
                //                JsonConvert.SerializeObject(bpmAttachments));
                //    }
                #endregion

                _fireForgetRepositoryHandler.ExecuteRotationRequest(async (emsRotationRequestInternalService, restSharpContainer, microServicesUrls, bpmRepository, unitOfWork, fileRepository,
                    emsRotationPlanPreparationRepository, emsRotationRequestRepository, emsRotationCandidateRepository, emsRotationCandidateDestinationRepository,
                    specialCircuTransferRequestInternalServices, taskRepository, pendingOnRepository, actionRepository, emsScoreCriteriaEmployeeConfigurationRepository) =>
                {
                    try
                    {
                        var result = await emsRotationRequestInternalService.AddRotationRequest(entity);
                        if (!result)
                            return;

                        var rotationRequestFocalPoints = await emsRotationRequestInternalService.GetRotationRequestFocalPoints(entity.RequestOrder);
                        var newPayload = payload.Payload.FirstOrDefault(p => p.name.ToLower().StartsWith("new"));
                        newPayload.value[0]["HRBusinessPartnersList"] = JArray.FromObject(rotationRequestFocalPoints.HRBPFocalPoints);
                        newPayload.value[0]["compensationTeamList"] = JArray.FromObject(rotationRequestFocalPoints.CompensationFocalPoints);

                        var p = new InitiateRequestPayload
                        {
                            Payload = payload.Payload
                        };

                        var dto = bpmRepository.PrepareInitiateBpmRequestDto(p, service, userProfileDetails, languageCode, request.RequestOrder, false, requestedBy);
                        //request.SubmittedProvisionServiceJson = "{\"ProvisionServiceRq\":" + JsonConvert.SerializeObject(dto) + "}";
                        //await requestRepository.UpdateAsync(request);

                        var bpmResult = await bpmRepository.InitiateEmsBpmRequest(service, userProfileDetails, languageCode, p,
                            entity.RequestOrder, false, requestedBy);
                        if (!bpmResult)
                        {
                            //LogWriter.LogWrite(" initiating Request Response" + JsonConvert.SerializeObject(p), "InitiateRequest uow", "Email:{" + userEmail + "}");
                            //_logger.LogError(" initiating Request Response" + JsonConvert.SerializeObject(p));
                            var message = SystemMessages.GetErrorMessage("ERR_INT_06");
                            throw new YouxelException(message);
                        }

                        //var affectedRows = await unitOfWork.CommitAsync();
                        //if (affectedRows <= 0)
                        //    throw new YouxelException("Error Adding Rotation Request");
                    }
                    catch (Exception ex)
                    {
                        throw new YouxelException(ex.Message);
                    }
                });

                return GetResponse(request.RequestOrder);
            }
            catch (Exception e)
            {
                _logger.LogError("Error At initiating Rotation Request" + JsonConvert.SerializeObject(e.Message));
                var message = SystemMessages.GetErrorMessage("ERR_INT_05");
                //throw new YouxelException(message);
                return GetResponse(null, "ERR_EMS_51", false);
            }
        }

        /// <summary>
        ///     Resubmit Rotation Request
        /// </summary>
        /// <param name="userEmail"></param>
        /// <param name="payload"></param>
        /// <param name="entity"></param>
        /// <returns></returns>
        public async Task<ServiceOutput> ResubmitRotationRequest(string userEmail,
            InitiateRequestDtoRoot payload, Request entity = null)
        {
            var service = await _serviceRepository.GetAsync(a => a.FormCode == payload.FormCode);
            if (service == null)
                throw new Exception("Service Not Found!");
            var validate = await _serviceValidator.Validate(service);
            if (entity is null)
            {
                entity = await _requestRepository.GetAsync(x => x.RequestOrder == payload.RequestId, sr => sr.Service);
                if (entity == null) throw new EntityNotFoundException(payload.RequestId);
            }
            var createdUserDetails = await _userCacheService.RestoreUserFromCache(userEmail, _language);
            var userProfileDetails = ManualMapperConfig.UserProfile(createdUserDetails);
            var employee = GetEmployeeData(createdUserDetails);

            var p = new InitiateRequestPayload
            {
                Payload = payload.Payload
            };

            entity.SubmittedRowDataJson = JsonConvert.SerializeObject(payload.Payload);
            entity.ModifiedDate = DateTime.UtcNow;

            await _requestRepository.UpdateAsync(entity);
            var affectedRows = await _uow.CommitAsync();
            if (affectedRows <= 0) throw new YouxelException("Error Updating Request");

            #region uncomment this region if IsBpmAttachmentRequired = true
            //await RemoveOldAttachments(entity.Id);
            //var fileIds = await AddRequestSubmittedAttachment(entity.Id, payload, employee);

            //if (entity.Service.IsBpmAttachmentRequired)
            //    if (fileIds.Count > 0)
            //    {
            //        var attachments = await GetAttachmentsBase64(fileIds);
            //        var bpmAttachments = new List<BpmInitiateAttachmentDto>();
            //        attachments.ForEach(e =>
            //        {
            //            var att = new BpmInitiateAttachmentDto
            //            {
            //                FileName = e.AttachmentName,
            //                FileContent = e.AttachmentContent
            //            };
            //            bpmAttachments.Add(att);
            //        });
            //        var at = p.Payload.FirstOrDefault(x => x.name == "attachments");
            //        if (at != null)
            //            at.value = JsonConvert.DeserializeObject<List<dynamic>>(
            //                JsonConvert.SerializeObject(bpmAttachments));
            //    }
            #endregion

            _fireForgetRepositoryHandler.ExecuteRotationRequest(async (emsRotationRequestInternalService, restSharpContainer, microServicesUrls, bpmRepository, unitOfWork, fileRepository,
                    emsRotationPlanPreparationRepository, emsRotationRequestRepository, emsRotationCandidateRepository, emsRotationCandidateDestinationRepository,
                    specialCircuTransferRequestInternalServices, taskRepository, pendingOnRepository, actionRepository, emsScoreCriteriaEmployeeConfigurationRepository) =>
            {
                try
                {
                    var result = await emsRotationRequestInternalService.AddRotationRequest(entity);
                    if (!result)
                        return;

                    var rotationRequestFocalPoints = await emsRotationRequestInternalService.GetRotationRequestFocalPoints(entity.RequestOrder);
                    var newPayload = payload.Payload.FirstOrDefault(p => p.name.ToLower().StartsWith("new"));
                    newPayload.value[0]["HRBusinessPartnersList"] = JArray.FromObject(rotationRequestFocalPoints.HRBPFocalPoints);
                    newPayload.value[0]["compensationTeamList"] = JArray.FromObject(rotationRequestFocalPoints.CompensationFocalPoints);

                    var p = new InitiateRequestPayload
                    {
                        Payload = payload.Payload
                    };

                    var dto = _bpmRepository.PrepareInitiateBpmRequestDto(p, entity.Service, userProfileDetails, _language, entity.RequestOrder, false, string.Empty);
                    //entity.SubmittedProvisionServiceJson = "{\"ProvisionServiceRq\":" + JsonConvert.SerializeObject(dto) + "}";
                    //entity.ModifiedDate = DateTime.UtcNow;
                    //await requestRepository.UpdateAsync(entity);

                    var oldTasks = await taskRepository.GetAllAsync(x => x.RequestId == entity.Id);

                    var bpmResult = await bpmRepository.InitiateEmsBpmRequest(entity.Service, userProfileDetails, _language, p,
                          entity.RequestOrder, true, userEmail);
                    if (!bpmResult)
                    {
                        var message = SystemMessages.GetErrorMessage("ERR_INT_06");
                        throw new YouxelException(message);
                    }

                    foreach (var item in oldTasks)
                    {
                        item.IsCompleted = true;
                    }
                    taskRepository.UpdateRange(oldTasks);

                    #region add system task
                    var pendingOnEntity = await pendingOnRepository.GetAsync(pending => pending.PendingOnCode.Trim() == "REQUESTER");
                    var action = await actionRepository.GetAsync(x => x.ActionCode == Action.Updated);
                    var task = new Task
                    {
                        Id = Guid.NewGuid(),
                        BpmTaskId = null,
                        TakenActionId = action.Id,
                        RequestId = entity.Id,
                        BpmProcessId = Guid.NewGuid(),
                        CreatedDate = DateTime.UtcNow,
                        CompletionDate = DateTime.UtcNow,
                        IsQuickAction = false,
                        Comment = "Request modified | تم تعديل الطلب",
                        IsTaskDataAvailableNextTasks = false,
                        IsCompleted = true,
                        IsCompletedByUser = true,
                        TaskPendingOnId = pendingOnEntity.Id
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
                    SetUserData(task, employee);
                    await taskRepository.AddAsync(task);
                    #endregion

                    var affectedRows = await unitOfWork.CommitAsync();
                    if (affectedRows <= 0)
                        throw new YouxelException("Error Updating Rotation Request");
                }
                catch (Exception ex)
                {
                    throw new YouxelException(ex.Message);
                }
            });

            return GetResponse(entity.RequestOrder, "SUCCESS_08");
        }

        #region Admin Services
        public async Task<ServiceOutput> GetByIdForAdminAsync(string id)
        {
            try
            {
                var connectionString = _configuration["ConnectionStrings:SelfServiceDatabase"];
                using (var connection = new SqlConnection(connectionString))
                {
                    var statusSqlQuery = @"SET TRANSACTION ISOLATION LEVEL READ UNCOMMITTED;
                                           Select * from RequestStatuses where Id = @statusId ;
                                           SET TRANSACTION ISOLATION LEVEL READ COMMITTED";

                    var requestSqlQuery = @"SET TRANSACTION ISOLATION LEVEL READ UNCOMMITTED;
                                            Select * from requests where RequestOrder = @requestOrder ;
                                            SET TRANSACTION ISOLATION LEVEL READ COMMITTED";

                    var serviceSqlQuery = @"SET TRANSACTION ISOLATION LEVEL READ UNCOMMITTED;
                                            Select * from services where Id = @serviceId ;
                                            SET TRANSACTION ISOLATION LEVEL READ COMMITTED";

                    var submittedFormSqlQuery = @"SET TRANSACTION ISOLATION LEVEL READ UNCOMMITTED;
                                            Select * from RequestSubmittedForms where [RequestId] = @requestId ;
                                            SET TRANSACTION ISOLATION LEVEL READ COMMITTED";

                    var requestCommentsSqlQuery = @"SET TRANSACTION ISOLATION LEVEL READ UNCOMMITTED;
                                            Select * from RequestComments where [RequestId] = @requestId ;
                                            SET TRANSACTION ISOLATION LEVEL READ COMMITTED";

                    await connection.OpenAsync();
                    var requestEntity = await connection.QueryFirstOrDefaultAsync<Request>(requestSqlQuery, new { requestOrder = id });
                    if (requestEntity == null) throw new YouxelException("Request Not Found In Db");

                    requestEntity.Status = await connection.QueryFirstOrDefaultAsync<RequestStatus>(statusSqlQuery, new { statusId = requestEntity.StatusId });


                    requestEntity.Service = await connection.QueryFirstOrDefaultAsync<Service>(serviceSqlQuery, new { serviceId = requestEntity.ServiceId });

                    requestEntity.SubmittedForm = await connection.QueryFirstOrDefaultAsync<RequestSubmittedForms>(submittedFormSqlQuery, new { requestId = requestEntity.Id });

                    var requestCommentsFormQuery = await connection.QueryAsync<RequestComment>(requestCommentsSqlQuery, new { requestId = requestEntity.Id });
                    requestEntity.Comments = requestCommentsFormQuery.ToList();
                    await connection.CloseAsync();


                    var requestDto = _mapper.Map<Request, RequestDetailDto>(requestEntity);
                    var request = new ViewFormRequest
                    {
                        FormCode = requestEntity.FormCode,
                        Version = requestEntity.FormVersion,
                        Values = JsonConvert.DeserializeObject<List<ViewValue>>(requestDto.ViewForm.ToString())
                    };

                    if (requestEntity.SubmittedForm != null)
                    {
                        var requestSubmittedForm = new ViewFormRequest
                        {
                            FormCode = requestEntity.AdditionalFormCode,
                            Version = requestEntity.AdditionalFormVersion,
                            Values = JsonConvert.DeserializeObject<List<ViewValue>>(requestDto.ViewAdditionalForm.ToString())
                        };
                        requestDto.ViewAdditionalForm = await _formRepository.GetViewForm(requestSubmittedForm);
                    }

                    // get view form data from form builder
                    requestDto.ViewForm = await _formRepository.GetViewForm(request);
                    requestDto.Employee.Photo = _microServicesUrls.GetUserImageByMail + "?userMail=" +
                                                (requestDto.Employee.Email ?? requestDto.Employee.Name) + "&domain=" +
                                                requestDto.Employee.Domain;
                    // get previous actions
                    await GetPreviousActions(requestDto);
                    return GetResponse(requestDto);
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        //public async Task<ServiceOutput> GetByIdForAdminAsync(string id)
        //{
        //    var entity = await _requestRepository.FirstOrDefaultAsync(x => x.RequestOrder == id,
        //        include: src => src.Include(s => s.Service)
        //            .Include(st => st.Status)
        //            .Include(st => st.SubmittedForm)
        //            .Include(c => c.Comments));

        //    if (entity == null) throw new BusinessException("ERR_Internal_031");
        //    var requestDto = _mapper.Map<Request, RequestDetailDto>(entity);
        //    var request = new ViewFormRequest
        //    {
        //        FormCode = entity.FormCode,
        //        Version = entity.FormVersion,
        //        Values = JsonConvert.DeserializeObject<List<ViewValue>>(requestDto.ViewForm.ToString())
        //    };

        //    if (entity.SubmittedForm != null)
        //    {
        //        var requestSubmittedForm = new ViewFormRequest
        //        {
        //            FormCode = entity.AdditionalFormCode,
        //            Version = entity.AdditionalFormVersion,
        //            Values = JsonConvert.DeserializeObject<List<ViewValue>>(requestDto.ViewAdditionalForm.ToString())
        //        };
        //        requestDto.ViewAdditionalForm = await _formRepository.GetViewForm(requestSubmittedForm);
        //    }

        //    // get view form data from form builder
        //    requestDto.ViewForm = await _formRepository.GetViewForm(request);
        //    requestDto.Employee.Photo = _microServicesUrls.GetUserImageByMail + "?userMail=" +
        //                                (requestDto.Employee.Email ?? requestDto.Employee.Name) + "&domain=" +
        //                                requestDto.Employee.Domain;
        //    // get previous actions
        //    await GetPreviousActions(requestDto);
        //    return GetResponse(requestDto);
        //}

        #endregion

        #region GetPreviousRequest
        //public async Task<ServiceOutput> GetPreviousRequestsForEducationAllowance(Guid ServiceId, string UserId)
        //{
        //    var entities = await _requestRepository.GetAllAsync(x => x.ServiceId == ServiceId && x.CreatedByNameEn == UserId);
        //    if (entities.Count() == 0) throw new BusinessException("ERR_Internal_031");

        //    var list = new List<EducationAllowanceDto>();
        //    foreach (var item in entities)
        //    {
        //        var row = JsonConvert.DeserializeObject<List<SubmittedRowDataJsonDto>>(item.SubmittedRowDataJson.ToString());
        //        list.Add(new EducationAllowanceDto
        //        {
        //            RequestDate = item.CreatedDate,
        //            RequestOrder = item.RequestOrder,
        //            AcademicTerm = row[1].Value.FirstNonDefault().AcademicTerm?.Text,
        //            AcademicYear = row[1].Value.FirstNonDefault().AcademicYear?.Text,
        //            //DependentNumber = row[1].Value.Count(a=>a.DependentName),
        //            TotalAmount = row[1].Value.FirstNonDefault().Amount

        //        });
        //    }
        //    return GetResponse(list);
        //}

        public async Task<ServiceOutput> GetPreviousRequestsForEducationAllowance(string RequestID, string UserId)
        {
            var entities = await _requestRepository.GetAllAsync(x => x.RequestOrder != RequestID && x.ServiceId == new Guid("5bb23530-e291-4206-a3e7-72541f343451")
            && x.UserId == UserId && x.IsCompleted == true && x.StatusId == 4);
            if (entities.Count() == 0) return new ServiceOutput();

            var list = new List<EducationAllowanceDto>();
            foreach (var item in entities)
            {
                var dependentNumber = 1;
                int? totalAmount = 0;
                
                var DependentNames = new List<DependentNameDto>();

                var row = JsonConvert.DeserializeObject<List<SubmittedRowDataJsonDto>>(item.SubmittedRowDataJson.ToString());
                
                DependentNames.Add(row[1].Value.FirstNonDefault().DependentName);

                if (row[1].Value.FirstNonDefault().DependentName2 != null)
                {
                    dependentNumber = 2;
                    DependentNames.Add(row[1].Value.FirstNonDefault().DependentName2);
                }
                    
                if (row[1].Value.FirstNonDefault().DependentName3 != null)
                {
                    dependentNumber = 3;
                    DependentNames.Add(row[1].Value.FirstNonDefault().DependentName3);
                }

                var RequestSubmittedForm = await _uow.GetEntityRepository<RequestSubmittedForms>()
                    .GetAsync(a => a.RequestId == item.Id);
                if (RequestSubmittedForm != null)
                {
                    var additonalData = JsonConvert.DeserializeObject<List<SubmittedAdditonalDataJsonDto>>(RequestSubmittedForm.SubmittedRowDataJson.ToString());


                    if (additonalData[1].Value.FirstOrDefault(a => a.Name == "ApprovedAmount2").Value.Count() == 0)
                    {
                        additonalData[1].Value.FirstOrDefault(a => a.Name == "ApprovedAmount2").Value.Add(0);
                    }

                    if (additonalData[1].Value.FirstOrDefault(a => a.Name == "ApprovedAmount3").Value.Count() == 0)
                    {
                        additonalData[1].Value.FirstOrDefault(a => a.Name == "ApprovedAmount3").Value.Add(0);
                    }

                    totalAmount = additonalData[1].Value.FirstOrDefault(a => a.Name == "ApprovedAmount1").Value[0]
                        + additonalData[1].Value.FirstOrDefault(a => a.Name == "ApprovedAmount2").Value[0]
                        + additonalData[1].Value.FirstOrDefault(a => a.Name == "ApprovedAmount3").Value[0];
                }
                else
                {
                    var amount1 = 0;
                    var amount2 = 0;
                    var amount3 = 0;
                    //if (row[1].Value.FirstNonDefault().Amount[0] != null)
                    //{
                    //    amount1 = int.Parse(row[1].Value.FirstNonDefault().Amount[0]);
                    //}
                    //else
                    //{
                    //    amount1 = int.Parse(row[1].Value.FirstNonDefault().Amount);
                    //}

                    // if (row[1].Value.FirstNonDefault().Amount2[0] != null)
                    // {
                    //     row[1].Value.FirstNonDefault().Amount2 = row[1].Value.FirstNonDefault().Amount2[0];
                    // }

                    if (row[1].Value.FirstNonDefault().Amount2 == null)
                    {
                        row[1].Value.FirstNonDefault().Amount2 = 0;
                    }
                    // else
                    // {
                    //     row[1].Value.FirstNonDefault().Amount2 = int.Parse(row[1].Value.FirstNonDefault().Amount2);
                    // }


                    //if (row[1].Value.FirstNonDefault().Amount3[0] != null)
                    //{
                    //    row[1].Value.FirstNonDefault().Amount3 = row[1].Value.FirstNonDefault().Amount3[0];
                    //}

                    if (row[1].Value.FirstNonDefault().Amount3 == null)
                    {
                        row[1].Value.FirstNonDefault().Amount3 = 0;
                    }
                    //else
                    //{
                    //    row[1].Value.FirstNonDefault().Amount3 =int.Parse( row[1].Value.FirstNonDefault().Amount3);
                    //}
                    totalAmount = row[1].Value.FirstNonDefault().Amount + row[1].Value.FirstNonDefault().Amount2 + row[1].Value.FirstNonDefault().Amount3;

                }


                list.Add(new EducationAllowanceDto
                {
                    RequestDate = item.CreatedDate,
                    RequestOrder = item.RequestOrder,
                    AcademicTerm = row[1].Value.FirstNonDefault().AcademicTerm?.Text,
                    AcademicTermKey = row[1].Value.FirstNonDefault().AcademicTerm?.Key,
                    AcademicYear = row[1].Value.FirstNonDefault().AcademicYear?.Text,
                    DependentNumber = dependentNumber,
                    TotalAmount = totalAmount.ToString(),
                    DependentNames = DependentNames
                });
            }
            return GetResponse(list);
        }
        
        public async Task<List<EducationAllowanceDto>> GetListOfPreviousRequestsForEducationAllowance(string UserId , InitiateRequestDtoRoot payload)
        {

            var entities = await _requestRepository.GetAllAsync(x => x.RequestOrder != null && x.ServiceId == new Guid("5bb23530-e291-4206-a3e7-72541f343451")
                                                                        && x.UserId == UserId && x.IsCompleted == true && x.StatusId == 4);
            if (entities.Count() == 0) return new List<EducationAllowanceDto>();

            var entities_List = entities.ToList();
            entities_List.Add(new Request { SubmittedRowDataJson = JsonConvert.SerializeObject(payload.Payload) });

            var list = new List<EducationAllowanceDto>();
            foreach (var item in entities_List)
            {
                var dependentNumber = 1;
                int? totalAmount = 0;

                var DependentNames = new List<DependentNameDto>();

                var row = JsonConvert.DeserializeObject<List<SubmittedRowDataJsonDto>>(item.SubmittedRowDataJson.ToString());

                DependentNames.Add(row[1].Value.FirstNonDefault().DependentName);

                if (row[1].Value.FirstNonDefault().DependentName2 != null)
                {
                    dependentNumber = 2;
                    DependentNames.Add(row[1].Value.FirstNonDefault().DependentName2);
                }

                if (row[1].Value.FirstNonDefault().DependentName3 != null)
                {
                    dependentNumber = 3;
                    DependentNames.Add(row[1].Value.FirstNonDefault().DependentName3);
                }

                var RequestSubmittedForm = await _uow.GetEntityRepository<RequestSubmittedForms>()
                    .GetAsync(a => a.RequestId == item.Id);
                if (RequestSubmittedForm != null)
                {
                    var additonalData = JsonConvert.DeserializeObject<List<SubmittedAdditonalDataJsonDto>>(RequestSubmittedForm.SubmittedRowDataJson.ToString());


                    if (additonalData[1].Value.FirstOrDefault(a => a.Name == "ApprovedAmount2").Value.Count() == 0)
                    {
                        additonalData[1].Value.FirstOrDefault(a => a.Name == "ApprovedAmount2").Value.Add(0);
                    }

                    if (additonalData[1].Value.FirstOrDefault(a => a.Name == "ApprovedAmount3").Value.Count() == 0)
                    {
                        additonalData[1].Value.FirstOrDefault(a => a.Name == "ApprovedAmount3").Value.Add(0);
                    }

                    totalAmount = additonalData[1].Value.FirstOrDefault(a => a.Name == "ApprovedAmount1").Value[0]
                        + additonalData[1].Value.FirstOrDefault(a => a.Name == "ApprovedAmount2").Value[0]
                        + additonalData[1].Value.FirstOrDefault(a => a.Name == "ApprovedAmount3").Value[0];
                }
                else
                {
                    var amount1 = 0;
                    var amount2 = 0;
                    var amount3 = 0;

                    if (row[1].Value.FirstNonDefault().Amount2 == null)
                    {
                        row[1].Value.FirstNonDefault().Amount2 = 0;
                    }
                   
                    if (row[1].Value.FirstNonDefault().Amount3 == null)
                    {
                        row[1].Value.FirstNonDefault().Amount3 = 0;
                    }
                  
                    totalAmount = row[1].Value.FirstNonDefault().Amount + row[1].Value.FirstNonDefault().Amount2 + row[1].Value.FirstNonDefault().Amount3;

                }


                list.Add(new EducationAllowanceDto
                {
                    RequestDate = item.CreatedDate,
                    RequestOrder = item.RequestOrder,
                    AcademicTerm = row[1].Value.FirstNonDefault().AcademicTerm?.Text,
                    AcademicTermKey = row[1].Value.FirstNonDefault().AcademicTerm?.Key,
                    AcademicYear = row[1].Value.FirstNonDefault().AcademicYear?.Text,
                    DependentNumber = dependentNumber,
                    TotalAmount = totalAmount.ToString(),
                    DependentNames = DependentNames
                });
            }

            return list;

        }



        #endregion

        #endregion

        #region Private Methods
        private async Task<Request> CallUpdateRequest(BpmUpdateRequestDto dto, RequestStatus statusEntity, RequestPendingOn pendingOnEntity)
        {
            var requestEntity = await _requestRepository.GetAsync(request => request.RequestOrder == dto.RequestId, includes: c => c.Service);
            if (requestEntity == null) throw new YouxelException("Request Not Found In Db");
            requestEntity.IsReceived = true;
            requestEntity.BpmProcessId = dto.BpmProcessId;
            requestEntity.StatusId = statusEntity.Id;
            requestEntity.RequestPendingOnId = pendingOnEntity.Id;
            requestEntity.IsCompleted = dto.IsRequestCompleted == "TRUE";
            requestEntity.IsEditable = dto.IsEditable == "TRUE";
            requestEntity.IsAssignUser = dto.IsAssignUser == null || dto.IsAssignUser == "TRUE";
            requestEntity.IsWithdrawal = dto.IsWithdrawal == "TRUE";
            requestEntity.IsAdditionalDataEditable =
                dto.IsAdditionalDataEditable == null || dto.IsAdditionalDataEditable == "TRUE";
            requestEntity.IsAdditionalDataView = dto.IsAdditionalDataView == null || dto.IsAdditionalDataView == "TRUE";
            requestEntity.IsReopenAllowed = dto.IsReopenAllowed == "TRUE";
            requestEntity.ModifiedDate = DateTime.UtcNow;
            requestEntity.ItRequestId =
                string.IsNullOrEmpty(dto.ItRequestId) ? requestEntity.ItRequestId : dto.ItRequestId;
            requestEntity.IsPrintable = dto.IsPrintable;
            requestEntity.AdditionalDataEditableLevel = dto.AdditionalDataEditableLevel;
            if (dto.IsRequestCompleted == "TRUE") requestEntity.RequestCompletedDate = DateTime.UtcNow;
            await _requestRepository.UpdateAsync(requestEntity);

            return requestEntity;
        }

        private string ToPersianNumber(string input)
        {
            string[] persian = new string[10] { "۰", "۱", "۲", "۳", "۴", "۵", "۶", "۷", "۸", "۹" };

            for (int j = 0; j < persian.Length; j++)
                input = input.Replace(j.ToString(), persian[j]);

            return input;
        }

        ///// <summary>
        /////     Get User Previous Actions
        ///// </summary>
        ///// <param name="userEmail"></param>
        ///// <returns></returns>
        ////private async Task<IEnumerable<Task>> GetUserPreviousActions(string userEmail)
        ////{
        ////    var userTasks = await _taskRepository.FindAllAsync(
        ////        x => x.IsCompleted && x.TaskOnUserId == Regex.GetUserId(userEmail) && !x.IsHidden &&
        ////             x.TakenAction.ActionCode != Action.Reopen && x.TakenAction.ActionCode != Action.Updated && x.TakenAction.ActionCode != Action.Withdraw, include: src => src.Include(ta => ta.TakenAction));
        ////    return userTasks;
        ////}

        /// <summary>
        ///     Get User Previous Actions
        /// </summary>
        /// <param name="userEmail"></param>
        /// <returns></returns>
        private async Task<IEnumerable<Guid>> GetUserPreviousActions(string userEmail)
        {
            try
            {
                var connectionString = _configuration["ConnectionStrings:SelfServiceDatabase"];
                using (var connection = new SqlConnection(connectionString))
                {
                    var parameters = new DynamicParameters();
                    parameters.Add("@userId", Regex.GetUserId(userEmail));


                    var sqlQuery = @"SET TRANSACTION ISOLATION LEVEL READ UNCOMMITTED;
                                     Select RequestId from tasks where IsCompleted = 1 and TaskOnUserId = @userId and IsHidden = 0 and
                                     TakenActionId not in (
                                     '98B286C1-44C6-424E-87A0-01AC2E1838D9'," + /*Reopen*/
                                     "'A585C16D-5D98-4DA0-A57D-842958FFB7D3'," + /*Updated*/
                                     "'0F098953-4B91-4F0F-A71F-4A0B9BB0C263') "; /*Withdraw*/

                    await connection.OpenAsync();
                    var query = await connection.QueryAsync<Guid>(
                        sqlQuery, parameters,
                        commandType: CommandType.Text);
                    await connection.CloseAsync();

                    var userTasks = query.ToList();

                    return userTasks;
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }


        /// <summary>
        ///     Predicate Builder For My Requests
        /// </summary>
        /// <param name="filter"></param>
        /// <param name="email"></param>
        /// <returns></returns>
        private static Expression<Func<Request, bool>> PredicateBuilderFunction(RequestFilter filter,
            string email = null, bool isServiceParent = false)
        {
            var predicate = PredicateBuilder.New<Request>(true);

            // in case of admin requests will be null so we get all employees requests
            if (!string.IsNullOrEmpty(email))
            {
                var userName = Regex.GetUserId(email).ToLower();
                predicate = predicate.And(b =>
                    b.UserId.ToLower() == userName ||
                    b.CreatedByEmail == email);
            }

            if (!string.IsNullOrWhiteSpace(filter?.EmployeeName))
                predicate = predicate.And(b => b.CreatedByNameEn.ToLower().Contains(filter.EmployeeName.ToLower()));
            if (!string.IsNullOrWhiteSpace(filter?.EmployeeName))
                predicate = predicate.And(b => b.CreatedByNameAr.ToLower().Contains(filter.EmployeeName.ToLower()));
            if (!string.IsNullOrWhiteSpace(filter?.RequestId))
                predicate = predicate.And(b =>
                    b.RequestOrder.ToLower().Contains(filter.RequestId.ToLower()) || b.ItRequestId != null &&
                    b.ItRequestId.ToLower().Contains(filter.RequestId.ToLower()));


            if (isServiceParent == false)
            {
                if (filter?.ServiceId != Guid.Empty && filter?.ServiceId != null)
                    predicate = predicate.And(e => e.ServiceId == filter.ServiceId);

            }
            else
            {
                if (filter?.ServiceId != Guid.Empty && filter?.ServiceId != null)
                    predicate = predicate.And(e => e.Service.ParentId == filter.ServiceId);
            }


            //if (filter?.ServiceList?.Count > 0)
            //    predicate = predicate.And(e => filter.ServiceList.Contains(e.ServiceId));

            if (filter?.StatusId != 0 && filter?.StatusId != null)
                predicate = predicate.And(b => b.StatusId == filter.StatusId);

            if (filter?.StatusIds?.Any() == true)
                predicate = predicate.And(b => filter.StatusIds.Contains(b.StatusId.Value));


            if (filter?.From != null) predicate = predicate.And(e => e.CreatedDate.Date >= filter.From.Value.Date);

            if (filter?.To != null) predicate = predicate.And(e => e.CreatedDate.Date <= filter.To.Value.Date);

            if (filter?.RequestPendingOnId != null)
                predicate = predicate.And(e => e.RequestPendingOnId == filter.RequestPendingOnId);

            if (filter?.EmployeeId != null) predicate = predicate.And(e => e.CreatedByPersonId == filter.EmployeeId);

            if (filter?.IsReceived != null) predicate = predicate.And(x => x.IsReceived == filter.IsReceived);


            return predicate;
        }

        /// <summary>
        ///     Predicate Builder Function
        /// </summary>
        /// <param name="filter"></param>
        /// <param name="requestIds"></param>
        /// <returns></returns>
        private static Expression<Func<Request, bool>> PredicateApprovalBuilderFunction(RequestFilter filter,
            List<Guid> requestIds, bool isServiceParent = false)
        {
            var predicate = PredicateBuilder.New<Request>(true);

            predicate.And(x => requestIds.Contains(x.Id));
            if (!string.IsNullOrWhiteSpace(filter?.EmployeeName))
                predicate = predicate.And(b => b.CreatedByNameAr.ToLower().Contains(filter.EmployeeName.ToLower()));
            if (!string.IsNullOrWhiteSpace(filter?.RequestId))
                predicate = predicate.And(b => b.RequestOrder.ToLower().Contains(filter.RequestId.ToLower()) ||
                                               b.ItRequestId != null &&
                                               b.ItRequestId.ToLower().Contains(filter.RequestId.ToLower()));


            if (isServiceParent == false)
            {
                if (filter?.ServiceId != Guid.Empty && filter?.ServiceId != null)
                    predicate = predicate.And(e => e.ServiceId == filter.ServiceId);
            }
            else
            {
                if (filter?.ServiceId != Guid.Empty && filter?.ServiceId != null)
                    predicate = predicate.And(e => e.Service.ParentId == filter.ServiceId);
            }


            if (filter?.StatusId != 0 && filter?.StatusId != null)
                predicate = predicate.And(b => b.StatusId == filter.StatusId);

            if (filter?.StatusIds?.Any() == true)
                predicate = predicate.And(b => filter.StatusIds.Contains(b.StatusId.Value));


            if (filter?.From != null) predicate = predicate.And(e => e.CreatedDate.Date >= filter.From.Value.Date);

            if (filter?.To != null) predicate = predicate.And(e => e.CreatedDate.Date <= filter.To.Value.Date);

            return predicate;
        }

        /// <summary>
        ///     Get Previous Action
        /// </summary>
        /// <param name="dto"></param>
        /// <returns></returns>
        private async System.Threading.Tasks.Task GetPreviousActions(RequestDetailDto dto, string userEmail = null)
        {
            var completedTasks = (await _taskRepository.FindAllAsync(x => x.RequestId == dto.RequestId && x.IsCompleted && x.TakenAction != null && x.TaskOnUserEmail != null,
                include:
                src => src.Include(ta => ta.Attachments)
                    .Include(ta => ta.TakenAction)
                    .Include(p => p.RequestPendingOn))).ToList();
            var dtos = _mapper.Map<IEnumerable<Task>, IEnumerable<TaskDetailDto>>(completedTasks).ToList();
            foreach (var task in dtos)
            {
                task.TaskOnUserPhoto = _microServicesUrls.GetUserImageByMail + "?userMail=" + (task.TaskOnUserEmail ?? task.TaskOnUserName) + "&domain=" + task.TaskOnUserDomain;
                if (dto.CreatedByEmail == userEmail && task.IsCommentPrivate)
                    task.Comment = "";
                if (task.BpmTaskId == null && string.IsNullOrEmpty(task.TaskOnUserDepartmentName))
                {
                    var taskEntity = completedTasks.First(x => x.Id == task.Id);
                    task.TaskOnUserDepartmentName = _language == Language.En
                        ? taskEntity.TaskOnUserDepartmentNameEn
                        : taskEntity.TaskOnUserDepartmentNameAr;
                }
                else
                {
                    var isValid = Guid.TryParse(task.BpmTaskId, out _);
                    if (isValid) SetTaskOnDepartment(task);
                }

                if (task.TaskSubmittedRowDataJson != null)
                    task.TaskSubmittedRowDataJsonValue = JsonConvert.DeserializeObject<TaskSubmittedRowDataJsonDto>(task.TaskSubmittedRowDataJson);

                if (task.Attachments.Count > 0) await GetAttachmentTokens(task.Attachments);
            }

            dto.PreviousActions = dtos.OrderBy(x => x.CompletionDate).ToList();
            // add current status "requested by tamer" 
            if (dto.Status.Id == 2)
            {
                var currentTask = (await _taskRepository.FindAllAsync(x => x.RequestId == dto.RequestId && !x.IsCompleted))?.OrderByDescending(x => x.CreatedDate).FirstOrDefault();
                bool isParallel = currentTask != null ? currentTask.IsParallel : false;
                RequestPendingOn taskPendingOnName = new RequestPendingOn();
                if (!String.IsNullOrEmpty(currentTask?.TaskPendingOnId.ToString()))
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

                        var emailcount = employeeEmails.Emails.Count();
                        if (employeeEmails != null && employeeEmails.Emails != null)
                            foreach (var item in employeeEmails.Emails)
                            {
                                var createdUserDetails = await _userCacheService.RestoreUserFromCache(item, _language);
                                if (createdUserDetails != null)
                                {
                                    if (string.IsNullOrWhiteSpace(usersAssignee))
                                    {
                                        usersAssignee += createdUserDetails.Name;
                                        email = item;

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
                                        usersAssignee += ", " + createdUserDetails.Name;

                                }
                            }
                        if (employeeEmails != null && employeeEmails.Emails != null && string.IsNullOrWhiteSpace(usersAssignee))
                            foreach (var item in employeeEmails.Emails)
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
                                BpmTaskId = currentTask.BpmTaskId,
                                TakenAction = new ActionDto()
                                {
                                    ActionCode = "InProgress",
                                    ActionTakenLabel = (_language == Language.En) ? "In Progress" : "قيد التنفيذ",
                                    ButtonStyleCode = "PRIMARY",
                                    Label = (_language == Language.En) ? "In Progress" : "قيد التنفيذ",
                                    Name = "InProgress",
                                    StyleCode = "ORANGE",


                                },

                                TaskOnUserPhoto = _microServicesUrls.GetUserImageByMail + "?userMail=" + email + "&domain=" + currentTask.TaskOnUserDomain,

                                CompletionDate = currentTask.CreatedDate,
                                TaskOnUserDepartmentName = isParallel ?
                                ((_language == Language.En) ? taskPendingOnName?.NameEn : taskPendingOnName?.NameAr) :
                                (_language == Language.En) ? dto.RequestPendingOnNameEn : dto.RequestPendingOnNameAr,

                                TaskOnUserName = usersAssignee
                            };
                        }
                        else
                        {
                            return new TaskDetailDto()
                            {

                                BpmTaskId = currentTask.BpmTaskId,
                                TakenAction = new ActionDto()
                                {
                                    ActionCode = "InProgress",
                                    ActionTakenLabel = (_language == Language.En) ? "In Progress" : "قيد التنفيذ",
                                    ButtonStyleCode = "PRIMARY",
                                    Label = (_language == Language.En) ? "In Progress" : "قيد التنفيذ",
                                    Name = "InProgress",
                                    StyleCode = "ORANGE",
                                },

                                TaskOnUserPhoto = _microServicesUrls.GetUserImageByMail + "?userMail=" + "diwandemoa@zatca.gov.sa" + "&domain=" + currentTask.TaskOnUserDomain,

                                CompletionDate = currentTask.CreatedDate,
                                TaskOnUserDepartmentName = isParallel ?
                                ((_language == Language.En) ? taskPendingOnName?.NameEn : taskPendingOnName?.NameAr) :
                                (_language == Language.En) ? dto.RequestPendingOnNameEn : dto.RequestPendingOnNameAr,
                                TaskOnUserName = usersAssignee
                            };

                        }

                    }
                }
            }
        }

        /// <summary>
        ///     Get Attachment Tokens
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

        /// <summary>
        ///     Set Task On Department Name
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

        /// <summary>
        ///     Add Request Comment
        /// </summary>
        /// <param name="entity"></param>
        /// <param name="comment"></param>
        /// <param name="employee"></param>
        /// <returns></returns>
        private async System.Threading.Tasks.Task AddRequestComment(Request entity, string comment,
            CacheEmployeeDto employee)
        {
            var commentDto = new AddRequestCommentWithEmployeeDto
            {
                RequestId = entity.Id,
                Comment = comment,
                Employee = employee
            };
            var commentEntity = _mapper.Map<AddRequestCommentWithEmployeeDto, RequestComment>(commentDto);
            await _uow.GetEntityRepository<RequestComment>().AddAsync(commentEntity);
            entity.ModifiedDate = DateTime.UtcNow;
            await _uow.GetEntityRepository<Request>().UpdateAsync(entity);
            await _uow.CommitAsync();
        }


        /// <summary>
        ///     Get Employee Data
        /// </summary>
        /// <param name="fullProfile"></param>
        /// <returns></returns>
        private CacheEmployeeDto GetEmployeeData(EmployeeInfoDto fullProfile)
        {
            //var requestEmployeeDto = _mapper.Map<CacheEmployeeDto>(userDetails);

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
                CreatedByEmpDomain = fullProfile?.Domain,
                FullNameAr = fullProfile?.UserProfileInfoErp?.data?.genericProfile?.personalInfo?.nameArabic?.fullName,
                FullNameEn = fullProfile?.UserProfileInfoErp?.data?.genericProfile?.personalInfo?.name?.fullName
            };

            return requestEmployeeDto;
        }

        /// <summary>
        ///     Get Employee Data
        /// </summary>
        /// <param name="userEmail"></param>
        /// <returns></returns>
        private async Task<CacheEmployeeDto> GetEmployeeData(string userEmail)
        {
            var fullProfile = await _userCacheService.RestoreUserFromCache(userEmail, Language.En);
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

        /// <summary>
        ///     Get Attachments As Base 64
        /// </summary>
        /// <param name="fileIds"></param>
        /// <returns></returns>
        private async Task<List<Base64ResponseDto>> GetAttachmentsBase64(List<Guid> fileIds)
        {
            var tokens = await _fileRepository.GetTokens(fileIds);
            var fileTokenDtos = new List<FileTokenDto>();
            fileIds.ForEach(e =>
            {
                var dto = new FileTokenDto
                {
                    FileId = e,
                    Token = tokens.First(x => x.Id == e).Token
                };
                fileTokenDtos.Add(dto);
            });
            var attachments = await _fileRepository.GetBase64ByFileIds(fileTokenDtos);
            return attachments;
        }

        /// <summary>
        ///     Add System Task After Withdraw or Resubmit or Reopen Action
        /// </summary>
        /// <param name="request"></param>
        /// <param name="employee"></param>
        /// <param name="comment"></param>
        /// <param name="actionCode"></param>
        /// <returns></returns>
        private async System.Threading.Tasks.Task AddSystemTask(Request request, CacheEmployeeDto employee,
            string comment,
            string actionCode, string pendingOnCode = "REQUESTER")
        {

            var pendingOnEntity =
                await _pendingOnRepository.GetAsync(pending => pending.PendingOnCode.Trim() == pendingOnCode);

            var action = await _actionRepository.GetAsync(x => x.ActionCode == actionCode);
            var task = new Task
            {
                Id = Guid.NewGuid(),
                BpmTaskId = null,
                TakenActionId = action.Id,
                RequestId = request.Id,
                BpmProcessId = Guid.NewGuid(),
                CreatedDate = DateTime.UtcNow,
                CompletionDate = DateTime.UtcNow,
                IsQuickAction = false,
                Comment = comment,
                IsTaskDataAvailableNextTasks = false,
                IsCompleted = true,
                IsCompletedByUser = true,
                TaskPendingOnId = pendingOnEntity.Id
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
            //var system = SetSystemTaskData(task, dto.System);
            //task.System = system == 0 ? Entities.Enum.System.Diwan : (Entities.Enum.System)system;
            SetUserData(task, employee);
            await _taskRepository.AddAsync(task);
            await _uow.CommitAsync();

        }



        private void SetUserData(Task entity, CacheEmployeeDto employee)
        {
            entity.TaskOnUserDepartmentNameAr =
                employee.CreatedForDepartmentNameAr ?? employee.CreatedByDepartmentNameEn;
            entity.TaskOnUserDepartmentNameEn = employee.CreatedByDepartmentNameEn;
            entity.TaskOnUserEmail = employee.CreatedByEmail;
            entity.TaskOnUserJobTitleAr = employee.CreatedByJobTitleAr;
            entity.TaskOnUserJobTitleEn = employee.CreatedByJobTitleEn;
            entity.TaskOnUserNameAr = employee.CreatedByNameAr;
            entity.TaskOnUserNameEn = employee.CreatedByNameEn;
            entity.TaskOnUserPersonId = employee.CreatedByPersonId;
            entity.TaskOnUserEmployeeNumber = employee.CreatedByEmpId;
            entity.TaskOnUserId = Regex.GetUserId(employee.CreatedByEmail);
        }

        /// <summary>
        ///     Remove Old Request Attachment in Case Of Resubmit
        /// </summary>
        /// <param name="requestId"></param>
        /// <returns></returns>
        private async System.Threading.Tasks.Task RemoveOldAttachments(Guid requestId)
        {
            var entities = (await _uow.GetRepositoryInstance<RequestAttachment>()
                .FindAllAsync(x => x.RequestId == requestId)).ToList();
            entities.ForEach(e => { e.IsDeleted = true; });
            _uow.GetRepositoryInstance<RequestAttachment>().UpdateRange(entities);
            await _uow.CommitAsync();
        }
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

        public Task<ServiceOutput> GetAllMyDashboardRequestsAsync(DateTime? date, string userEmail)
        {
            throw new NotImplementedException();
        }

        public Task<ServiceOutput> GetDashboardServicesReqsByDateAsync(DateTime? date, string userEmail)
        {
            throw new NotImplementedException();
        }

        public async Task<ServiceOutput> GetPendingOnDataByCode(string pendingOnCode)
        {
            var pendingOn = await _pendingOnRepository.FirstOrDefaultAsync(i => i.PendingOnCode == pendingOnCode);
            return GetResponse(pendingOn);
        }

        private async Task<bool> UpdateRelatedRequest(string requestOrder)
        {
            try
            {
                var request = await _requestRepository.FirstOrDefaultAsync(r => r.RequestOrder == requestOrder, include: src => src.Include(r => r.Service));
                if (request is null)
                    throw new EntityNotFoundException($"request entity with request order {requestOrder} not found!");

                if (Enum.TryParse<ServiceRequestPrefix>(request.Service.ServiceRequestPrefix, true, out ServiceRequestPrefix serviceRequestPrefix))
                {
                    switch (serviceRequestPrefix)
                    {
                        case ServiceRequestPrefix.TRFSCS:
                            await _adminDashboardRequestRepository.UpdateRequestFromBPM(request);
                            var model = new UpdateSpecialCircumstancesTransferRequestDto()
                            {
                                RequstOrder = request.RequestOrder,
                                RequestPendingOnId = (Guid)request.RequestPendingOnId,
                                StatusId = (int)request.StatusId,
                            };
                            await _oracleRepository.UpdateSpecialCircumstancesTransferRequest(model);
                            break;
                        case ServiceRequestPrefix.IVM:
                            await _jobVaccancyRepository.UpdateRequestFromBPM(request);
                            break;
                        case ServiceRequestPrefix.JVA:
                            await _jobApplicationRepository.UpdateRequestFromBPM(request);
                            break;
                        case ServiceRequestPrefix.EMSJR:
                            await _emsRotationRequestRepository.UpdateRequestFromBPM(request);
                            break;
                    }

                    var affectedRows = await _uow.CommitAsync();
                    return affectedRows > 0;
                }
                else
                    return false;
            }
            catch (Exception)
            {
                return false;
            }
        }

        private async Task<bool> UpdateRelatedRequestStatus(string requestOrder)
        {
            try
            {
                var request = await _requestRepository.FirstOrDefaultAsync(r => r.RequestOrder == requestOrder, include: src => src.Include(r => r.Service));
                if (request is null)
                    throw new EntityNotFoundException($"request entity with request order {requestOrder} not found!");

                if (Enum.TryParse<ServiceRequestPrefix>(request.Service.ServiceRequestPrefix, true, out ServiceRequestPrefix serviceRequestPrefix))
                {
                    switch (serviceRequestPrefix)
                    {
                        case ServiceRequestPrefix.TRFSCS:
                            await _adminDashboardRequestRepository.UpdateRequestStatusFromBPM(request);
                            var model = new UpdateSpecialCircumstancesTransferRequestStatusDto()
                            {
                                RequestOrder = request.RequestOrder,
                                StatusId = (int)request.StatusId
                            };
                            await _oracleRepository.UpdateSpecialCircumstancesTransferRequestStatus(model);
                            break;
                        case ServiceRequestPrefix.IVM:
                            await _jobVaccancyRepository.UpdateRequestStatusFromBPM(request);
                            break;
                        case ServiceRequestPrefix.JVA:
                            await _jobApplicationRepository.UpdateRequestStatusFromBPM(request);
                            break;
                        case ServiceRequestPrefix.EMSJR:
                            await _emsRotationRequestRepository.UpdateRequestStatusFromBPM(request);
                            break;
                    }

                    var affectedRows = await _uow.CommitAsync();
                    return affectedRows > 0;
                }
                else
                    return false;
            }
            catch (Exception)
            {
                return false;
            }
        }
        #endregion

        #region DomainEvents
        private async Task<(bool, string)> FireDomainEventsForInitiateJobApplicationRequest(JobVacancy jobVacancy, Request request)
        {
            _domainEventManager.AddDomainEvent(new JobApplicationCreatedDomainEvent
            {
                JobVacancy = jobVacancy,
                Request = request,
            });
            return await _domainEventManager.DispatchDomainEvents();
        }
        #endregion

        public async Task<ServiceOutput> SendSavingDeductionEmailAsync(string requestOrder, bool isArrabic)
        {
            //TODO: Get Actions, pass it to notificationService as parameter 
            string Status = isArrabic ? "الحالة" : "Status";
            string ProcessDate = isArrabic ? "تاريخ العملية" : "Process Date";
            var entity = await _requestRepository.FirstOrDefaultAsync(x => x.RequestOrder == requestOrder,
               include: src => src.Include(s => s.Service)
                   .Include(st => st.Status)
                   .Include(st => st.SubmittedForm)
                   .Include(st => st.RequestPendingOn)
                   .Include(c => c.Comments));

            if (entity == null) throw new BusinessException("ERR_Internal_031");
            var requestDto = _mapper.Map<Request, RequestDetailDto>(entity);
            await GetPreviousActions(requestDto);
            string headerAr = isArrabic ? @$"<div>طلبك رقم <b class=""text-blue"">{requestOrder}</b> قد تم ارساله وسنعاود الاتصال بك قريبا</div>" : @$"<div>Your Request number <b class=""text-blue"">{requestOrder}</b> has been submitted and we will get back to you soon</div>";
            string headerEn = !isArrabic ? @$"<div>طلبك رقم <b class=""text-blue"">{requestOrder}</b> قد تم ارساله وسنعاود الاتصال بك قريبا</div>" : @$"<div>Your Request number <b class=""text-blue"">{requestOrder}</b> has been submitted and we will get back to you soon</div>";
            if (requestDto.Status.StatusCode == StatusCode.AutoReject)
            {
                headerAr = isArrabic ? @$"<div>عذراً, حدث مشكلة تقنية للطلب <b class=""text-blue"">{requestOrder}</b>الرجاء المحاولة مجدداً</div>" : @$"<div>Sorry a technical issue occurred for <b class=""text-blue"">{requestOrder}</b>, please try again.</div>";
                headerEn = !isArrabic ? @$"<div>عذراً, حدث مشكلة تقنية للطلب <b class=""text-blue"">{requestOrder}</b>الرجاء المحاولة مجدداً</div>" : @$"<div>Sorry a technical issue occurred for <b class=""text-blue"">{requestOrder}</b>, please try again.</div>";
            }

            var parameters = new Dictionary<string, object>()// pass actions here
            {
                //{"Request_Order",requestOrder },
                //{"Request_Introduction",header },
                //{"Request_CreateDate",requestDto.CreatedDate.ToString("dd MMMM yyyy H:m") },
                //{"Requester_Name",isArrabic? requestDto.CreatedByNameAr:requestDto.CreatedByNameEn },
                //{"Requester_JobTitle",isArrabic? entity.CreatedByJobTitleAr :entity.CreatedByJobTitleEn},
                //{"Requester_Department",isArrabic? entity.CreatedByDepartmentNameAr:entity.CreatedByDepartmentNameEn},
                {"bodyContentAr",headerAr},
                {"bodyContentEn",headerEn},

                  };

            List<string> keyList = new List<string>();
            foreach (var key in parameters.Keys)
            {
                if (parameters[key] == null)
                    keyList.Add(key);// = string.Empty;
            }
            foreach (var key in keyList)
            {
                parameters[key] = string.Empty;
            }
            await _notificationRepository.SendGenericEmailAsync(new Integration.Repositories.NotificationRepository.Dto.SendGenericEmailDto()
            {
                EmailList = new List<string>() { requestDto.Employee.Email },// "tkaekaty@innovationteam.com", "aeskef@innovationteam.com", "aeskef-c@zatca.gov.sa", "tawfeek987@gmail.com", "tawfeek987@hotmail.com", "hamza.nouh97@gmail.com", "hamzanouh197@hotmail.com" },// get useremail
                Parameters = parameters,
                TemplateCode = Constants.SavingDeductionEmailTemplateCode + "1",
                Subject = "Saving Deduction Notification"//pass subject
            });
            //throw new NotImplementedException();
            return GetResponse(true);

        }

        public async Task<ServiceOutput> SendSavingDeductionEmailAsync1(string requestOrder, bool isArrabic)
        {
            //TODO: Get Actions, pass it to notificationService as parameter 
            string Status = isArrabic ? "الحالة" : "Status";
            string ProcessDate = isArrabic ? "تاريخ العملية" : "Process Date";
            var entity = await _requestRepository.FirstOrDefaultAsync(x => x.RequestOrder == requestOrder,
               include: src => src.Include(s => s.Service)
                   .Include(st => st.Status)
                   .Include(st => st.SubmittedForm)
                   .Include(st => st.RequestPendingOn)
                   .Include(c => c.Comments));

            if (entity == null) throw new BusinessException("ERR_Internal_031");
            var requestDto = _mapper.Map<Request, RequestDetailDto>(entity);
            await GetPreviousActions(requestDto);
            string header = isArrabic ? @$"<div>طلبك رقم <b class=""text-blue"">{requestOrder}</b> قد تم ارساله وسنعاود الاتصال بك قريبا</div>" : @$"<div>Your Request number <b class=""text-blue"">{requestOrder}</b> has been submitted and we will get back to you soon</div>";
            if (requestDto.Status.StatusCode == StatusCode.AutoReject)
            {
                header = isArrabic ? @$"<div>عذراً, حدث مشكلة تقنية للطلب <b class=""text-blue"">{requestOrder}</b>الرجاء المحاولة مجدداً</div>" : @$"<div>Sorry a technical issue occurred for <b class=""text-blue"">{requestOrder}</b>, please try again.</div>";
            }
            var parameters = new Dictionary<string, object>()// pass actions here
            {
                {"Request_Order",requestOrder },
                {"Request_Introduction",header },
                {"Request_CreateDate",requestDto.CreatedDate.ToString("dd MMMM yyyy H:m") },
                {"Requester_Name",isArrabic? requestDto.CreatedByNameAr:requestDto.CreatedByNameEn },
                {"Requester_JobTitle",isArrabic? entity.CreatedByJobTitleAr :entity.CreatedByJobTitleEn},
                {"Requester_Department",isArrabic? entity.CreatedByDepartmentNameAr:entity.CreatedByDepartmentNameEn},


//{"banner","data:image/jpeg;base64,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"},

//{"text-dark-blue","data:image/png;base64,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"},


//{"clock","data:image/png;base64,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"},


//{"job_title_img","data:image/png;base64,iVBORw0KGgoAAAANSUhEUgAAADMAAAAzCAIAAAC1w6d9AAAACXBIWXMAABYlAAAWJQFJUiTwAAADnUlEQVRYhe2ZP2gaURzHX71oLjV3OdCmQcEoLRgoMUtSCsGAgaYZaqRLoaBjGkqyZkpXlzo2UJKMOrVToEssVDBkabLEUNChNLEoqdX2ojE1BmsxJ8er3r33zpOYgt9FvHu897n3+/vublSrVYDTh+TpVvIUO4xQjyz9Dy392LF4smCcX4ik2oUlaM1l9o1w6DEa7CyhBN9GJvI58WSdUo+idV9NDjmMdMuos5uH5IOVkTmM9JRJrxypFV1fa157Pzs5r+znSuLVMQM90EtdGUQsW+LLlYbVewSsmc3DA4hs1ECHPdargWvOl6yO2n92t0Y2H0nBWACAg1xpPpJ6O2vBzru8cxzLliRvBQgCOZouNqfxfLkSTp4Ke/an4R6ro16OD2Kxnn9MIXLmzOZh2GNFw02Z9F47JzlJY9ZYGb8FAHDbWDV5S1C+XNnPlrDzrE+bHUb65LwSTZ9tp4vyZBP4rYInRZQakuIoaMlhqP3uZlBkSrU+bRb42i58PltyGFhdLUi9dk5lAVhz1Z/Ba8fvJX7P3DYm7LEGE3xgckgNFgBANC6JlYms6TDSAaMEVnMihCXpZ4Sep7Y6IbAAAAuRVDDeem+niqweUzJiddSYitTTaM2bbz43XHlsYzZcZslKJZhGLmsgakAwzi/vHOehWokna9b7r4Wn59+2PFbJu74Rjtx1RCySgwWRNbfTxSiUA1VqNZYjmYA004biPDqZiZ3MMKMbZrRyw6LpIiJoUGRnL+7Biz1496VOluBXJgblloQNxOooRCEPQdHqtXNw/fDvZvx7P8S/KGs6jLQT2qdQ/JfksIZOJl+uJTnJkUeFCzhc0KGN8TO4jLyO/ZQcI3Qy8BW5agE/m9OkR7chGD/zjXD+vUyycCFsRjDOS0ai2Mlc7nSf28ZIzgY/G7Z04iPAZ+dE86/GcnI5Am0awRfFBGZhtG14eyD2GkIX3nL6gJMF9jGIyAZ6qTnIOqGWSiGcLFgd5WtLFyQ0umJMhRL80aXbKdJRoSwOn7MxJKcyIrJhRus06cVWeFtdPSBs6El7DRLPIJHTpEdUiFbI3DZmUTXcqIEmb4wVnFACk0NTJn0s+7s1rIHemuOTn/uVnZ3cNkYui7Zd3bdUytUlU64umXJ1yZTr//mG4t/NdIgERNNn8N8mMuhc1VlpLmvttbNpv1ZTY9pwmUcNat8Xt1FeO/fkDlv/8lqqVD99/8fMnRJNae7f7gMA/AWQtV0aCPFmkAAAAABJRU5ErkJggg=="},

//{"dept_img","data:image/png;base64,iVBORw0KGgoAAAANSUhEUgAAADgAAAAoCAIAAAAkMq7SAAAACXBIWXMAABYlAAAWJQFJUiTwAAADo0lEQVRYhe2ZP0waURzHERCvJSANaIhExDLI4g2NhiZEEx0oDoZ00C44YgdmuthRJmaTqltxKU5UB+OgiS1JDSyFoWBC+JNAUCQ9vGCPf9rgg/NKj7sHd2ps+p0el3f3Pvf9vfu+d0fPxx8/U3hZAKfveaJQuoLszCxUhSgkQsjONsMz8VYU+5Ip8jJ2R+po0CmNFPaeHlxiEsA2phiR9TLz3HPpPVEshVdAmwJqUEwPSXmB4EtHmUsS9NGU/j8o3/q3QF2BsyO+szaJV5z+LHx/MWuPo0zRFcwJgjkHqnw/MdDfJ+JGWNdOHLcfpC/KNYVEuDI5CHMKu6POr437Xgvljdsx7tY6/dk3e6mLcq1eq2Au2QwgrqCbs5pxJQLaKbxi8SWc/myhVOsCMYlXjN7YWigPfsolok8WLesqAwuKqpDjRf3KxAB5pDtrd+K40RsL5wnwc1xZv+z8qAzydOHpZRW0yAatViYHvy3oW6x1Bc4gh6GWWyAQOFDl8aKe1Usqm/D0FxQorbWuYM7ojYXOCYazaMvtNqkh7k5AZes4R1usDeeJl9uxdtZyLDdV3QQ+pLXdlZtPUCAGa7mUu53YA59BqArZt+pWgzmSyRXMfY7jSbxCGjmuRLxzsBnEIK5rfX+fyG1S71l12iZKOE/wVW6q+NmUTA9Jjxf0DlRJHuGl3FTBgnoi2PJBmqED1VqYp/soU3zlS8CvcFBzdCeOvz1Mg6fEaxlm2JcAa1k3Lp4IBi7o9Gc3ZjUwDOyOhs4Je9PLJMQXAJjtVaiZrFtRlkKRYgENnRNmXwI8HHKJyGvR8rLNc5vUtjEFyeqJYJxAC6Ua2DUCyn2rDlUh3ClJVjKD3x6mWVnbghZKNbMvQa5+bpOaR0owQ/atOior856hLaj9ME1Srs9olgwKHimB+vtE3jmtXNKYS2ZfgoGVHnT5IL0bx0HbgSrvghJoRNa7b9UB1otybXEv1S6waEBdgbOtaGPG2MYUPIY2rVAVstlMqBReMbcJ11ZQTwSrv8rdaGpIChlyHDU/KlufaQwUzhP2Q5rA+gOUDPbGZsIyfA+UQEsGBbkC78bxv8P1dmXKFKurgYaX2pupw0tkwsttUhdKNTDrtqJYS8jcOvohnOc92DvVBuWN950/W6ld04ASN0d5D/ZORQ3Xy+rtt9jWTYn6qbijLy13IUTcIxb2VK+uqdduBT3BSidY6WFBafV4vuG/fi6PFWD/vnkovRh48huj/N+KHcvCDwAAAABJRU5ErkJggg=="},

//{"footer-banner","data:image/jpeg;base64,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"},

//{"bg-logo","data:image/png;base64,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"},


            };

            //string div1 = @$"<div class=""line-item line-item-startnext-is-true"">
            //    <div class=""d-flex align-items-start"">
            //        <img class=""icon"" src=""data:image/png;base64,iVBORw0KGgoAAAANSUhEUgAAADMAAAAzCAIAAAC1w6d9AAAACXBIWXMAABYlAAAWJQFJUiTwAAADgklEQVRYhe2ZP2wSURzHnz2Bs3hAetRSGq8QY3HhWOqfBGlih4pJazcnXGuMdaRLHdtFRnGwa1mKE9GlDjXB3GDaxetgSW0KTaDYgoGeNMB51lQSQo87+t7jjw58N969u/u89+X3e7/37sLJyQloWj/F36FY7luufFnT89TZN9B7sflntoBseSvn59JHZanaMj/aP8vSRh3xz8j4TNHPpT+lCvWXGEoTcA9O2alOk+VL0sLG4Ws+27ibx6pfGh8apjQdIqu3ryKfwxRNFfYEUdaOZy4amZp9Hqs+4LawZjJfkoJ8dnHjUNYBw1xYMjX7DFoi4LY8vmGqbUwI4sxaUnEA8OZCkanZ94ylX4z2q9n0blfwc/vY5p5D1sA+yNEvrh+84n/IRgVjbiOyIJ+d49KyRox/TEIQ/dz++11B1j5pp8JeBpksX5IcoW3ZWBsYkRDEhFAGAIxZ9YoPjKYKM2tJmbkrXkZtkKpk0VTBG4lXf07aqYB7UNE+WXA4aTJw16LGF+SzC+uH1QF7rPrVaZtizx7FVpk8Vn3YyyhiLW/lHKHt2pjdzBa9kfjMWjJfkkcMAGCWpZ+zfTAvhSJTFJ8p3o/En3xM1scsACAUOyUOnrdItJgsX5L8XPrO2x1ZzDJnJ/WoLM1x6dvhnajSwtoWMj+XlqVcg5Z46bZs+Ua++kY8Z/9hFXMTdVmt9WQJQQzFcrUtk3Yq5rs+y9IAgGFKszptW/EysvlbXD9AfRFyiVdJDRUZtET4wdX6MJyyU2PW3toFtBNzViuXmVTLDkYdMX/zSjMPb4qsreqSoaupTc6Xv8n2fyQ7KkuK25OWCNlNF006aRL1LoxNCjKZUUd8mLYhwTGUppKHkYTjplFHfH50DeNGJHWzBrowY7NaW8PIRZMYZxw4ZHymOBGJKxaMivI5TEvjQ6hvwamCkLAq9S1GFYRMNkxpHiKe8DhpskNZY2l8qHKEAdkf7ywNMwIw5gBV3XyGLhw38yVpIhLfzBYh+zOUJuxlWDNaHYA8Z6hYAIA9QVzYaH/WMOoIF+LoT3dTNgPqLZhZw6gj+AzstPkcJtmhJIwws0bAbcG7EV7drIGuLhm6oCIgIZQxyhg1RVPHMN2gyPYEsf6zSLul6qZJ29Q3QEg1WLJUyVgz+eYecomMJJ/D1CAvnvMNJZYrfT/+1Q4skui5NXBJ7SoA4A9pLqSv7pEIAgAAAABJRU5ErkJggg=="">
            //        <div>
            //            <div>{(isArrabic ? "طلبك رقم " : "Your Request number ")}<b style=""color:#0996D4"">{requestOrder}</b> {(isArrabic ? "تم ارساله" : "submitted")}</div>

            //        </div>
            //    </div>

            //    <div>
            //        <div><b style=""color:#0996D4"">{ProcessDate}</b></div>
            //        <div>07 November2022 12:40 PM </div>
            //    </div>

            //    <div class=""status"">
            //        <div><b style=""color:#0996D4"">{Status}</b></div>
            //        <div class=""status-badge status-badge-active"">{(isArrabic ? "ارسال" : "Open")} </div>
            //    </div>
            //</div>";

            StringBuilder stringBuilder = new StringBuilder();
            foreach (var item in requestDto.PreviousActions)
            {
                //if (requestDto.PreviousActions.IndexOf(item) == requestDto.PreviousActions.Count - 1)
                //{
                //    nextIsTrue = "line-item-progress";
                //}
                //    string div = @$"<div class=""line-item {nextIsTrue}"">
                //    <div>
                //        <div class=""text-bold"">{item.TaskOnUserName}</div>
                //        <div>{item.TaskOnUserDepartmentName}</div>
                //    </div>

                //    <div>
                //        <div><b style=""color:#0996D4"">{ProcessDate}</b></div>
                //        <div>{(item.CompletionDate.HasValue ? item.CompletionDate.Value.ToString("dd MMMM yyyy H:m") : "")} </div>
                //    </div>

                //    <div class=""status"">
                //        <div><b style=""color:#0996D4"">{Status}</b></div>
                //        <div class=""status-badge {item.TakenAction.StyleCode}""> {item.TakenAction.ActionTakenLabel}</div>
                //    </div>
                //</div>";
                string div = $@"  <tr class=""line-item next-is-true"">
                    <td
                        style=""padding-bottom: 95px; border-left: 1px solid #0996D4; padding-left: 20px; position: relative;"">
                        <div>
                            <div class=""text-bold"">{item.TaskOnUserName}</div>
                            <div>{item.TaskOnUserDepartmentName}</div>
                        </div>
                    </td>
                    <td>
                        <div><b style=""color:#0996D4"">{ProcessDate}</b></div>
                        <div>{(item.CompletionDate.HasValue ? item.CompletionDate.Value.ToString("dd MMMM yyyy H:m") : "")}</div>
                    </td>
                    <td class=""status"">
                        <div><b style=""color:#0996D4"">{Status}</b></div>
                        <div class=""status-badge ORANGE"" style=""color: #F5BF58;    border: 1px solid #ccc;
            border-radius: 15px;
            padding: 2px 20px;
            display: table;
            font-size: 14px;
            font-weight: bold;
            margin-top: 5px;"">{item.TakenAction.ActionTakenLabel}</div>
                    </td>
                </tr>
               ";
                stringBuilder.Append(div);
            }


            string action_table = @$"<table class=""lines"" style=""transform: translateY(-200px);    padding: 0 40px;
    width: 100%;"">
                <tr class=""line-item line-item-startnext-is-true"">
                    <td
                        style=""padding-bottom: 95px; border-left: 1px solid #0996D4; padding-left: 20px; position: relative;"">
                        <div style=""display: flex; align-items: center;"">
                            <img class=""icon"" style=""object-fit: contain; width: 30px; padding-right: 10px;""
                                src=""data:image/png;base64,iVBORw0KGgoAAAANSUhEUgAAADMAAAAzCAIAAAC1w6d9AAAACXBIWXMAABYlAAAWJQFJUiTwAAADgklEQVRYhe2ZP2wSURzHnz2Bs3hAetRSGq8QY3HhWOqfBGlih4pJazcnXGuMdaRLHdtFRnGwa1mKE9GlDjXB3GDaxetgSW0KTaDYgoGeNMB51lQSQo87+t7jjw58N969u/u89+X3e7/37sLJyQloWj/F36FY7luufFnT89TZN9B7sflntoBseSvn59JHZanaMj/aP8vSRh3xz8j4TNHPpT+lCvWXGEoTcA9O2alOk+VL0sLG4Ws+27ibx6pfGh8apjQdIqu3ryKfwxRNFfYEUdaOZy4amZp9Hqs+4LawZjJfkoJ8dnHjUNYBw1xYMjX7DFoi4LY8vmGqbUwI4sxaUnEA8OZCkanZ94ylX4z2q9n0blfwc/vY5p5D1sA+yNEvrh+84n/IRgVjbiOyIJ+d49KyRox/TEIQ/dz++11B1j5pp8JeBpksX5IcoW3ZWBsYkRDEhFAGAIxZ9YoPjKYKM2tJmbkrXkZtkKpk0VTBG4lXf07aqYB7UNE+WXA4aTJw16LGF+SzC+uH1QF7rPrVaZtizx7FVpk8Vn3YyyhiLW/lHKHt2pjdzBa9kfjMWjJfkkcMAGCWpZ+zfTAvhSJTFJ8p3o/En3xM1scsACAUOyUOnrdItJgsX5L8XPrO2x1ZzDJnJ/WoLM1x6dvhnajSwtoWMj+XlqVcg5Z46bZs+Ua++kY8Z/9hFXMTdVmt9WQJQQzFcrUtk3Yq5rs+y9IAgGFKszptW/EysvlbXD9AfRFyiVdJDRUZtET4wdX6MJyyU2PW3toFtBNzViuXmVTLDkYdMX/zSjMPb4qsreqSoaupTc6Xv8n2fyQ7KkuK25OWCNlNF006aRL1LoxNCjKZUUd8mLYhwTGUppKHkYTjplFHfH50DeNGJHWzBrowY7NaW8PIRZMYZxw4ZHymOBGJKxaMivI5TEvjQ6hvwamCkLAq9S1GFYRMNkxpHiKe8DhpskNZY2l8qHKEAdkf7ywNMwIw5gBV3XyGLhw38yVpIhLfzBYh+zOUJuxlWDNaHYA8Z6hYAIA9QVzYaH/WMOoIF+LoT3dTNgPqLZhZw6gj+AzstPkcJtmhJIwws0bAbcG7EV7drIGuLhm6oCIgIZQxyhg1RVPHMN2gyPYEsf6zSLul6qZJ29Q3QEg1WLJUyVgz+eYecomMJJ/D1CAvnvMNJZYrfT/+1Q4skui5NXBJ7SoA4A9pLqSv7pEIAgAAAABJRU5ErkJggg=="">
                            <div>
                                                        <div>{(isArrabic ? "طلبك رقم " : "Your Request number ")}<b style=""color:#0996D4"">{requestOrder}</b> {(isArrabic ? "تم ارساله" : "submitted")}</div>

                            </div>
                        </div>
                    </td>
                    <td>
                        <div><b style=""color:#0996D4"">{ProcessDate}</b></div>
                        <div>{requestDto.CreatedDate.ToString("dd MMMM yyyy H:m")}</div>
                    </td>
                    <td class=""status"">
                        <div><b style=""color:#0996D4"">{Status}</b></div>
                        <div class=""status-badge status-badge-active"" style=""
                border: 1px solid #ccc;
            border-radius: 15px;
            padding: 2px 20px;
            display: table;
            font-size: 14px;
            font-weight: bold;
            color:#0996D4;
            margin-top: 5px;"">{(isArrabic ? "ارسال" : "Open")}</div>
                    </td>
                </tr>
              {stringBuilder.ToString()}
            </table>";


            //   parameters.Add("action_table", action_table);

            List<string> keyList = new List<string>();
            foreach (var key in parameters.Keys)
            {
                if (parameters[key] == null)
                    keyList.Add(key);// = string.Empty;
            }
            foreach (var key in keyList)
            {
                parameters[key] = string.Empty;
            }
            await _notificationRepository.SendGenericEmailAsync(new Integration.Repositories.NotificationRepository.Dto.SendGenericEmailDto()
            {
                EmailList = new List<string>() { requestDto.Employee.Email, "tkaekaty@innovationteam.com", "aeskef@innovationteam.com", "aeskef-c@zatca.gov.sa", "tawfeek987@gmail.com", "tawfeek987@hotmail.com", "hamza.nouh97@gmail.com", "hamzanouh197@hotmail.com" },// get useremail
                Parameters = parameters,
                TemplateCode = Constants.SavingDeductionEmailTemplateCode,
                Subject = "Saving Deduction Notification"//pass subject
            });
            //throw new NotImplementedException();
            return GetResponse(true);

        }

        public async System.Threading.Tasks.Task SendTempStopWithdrawReminderEmailAsync(bool isArrabic)
        {
            var savingDeductions = await _savingDeductionService.GetPendingTempstopRequests();

            if (savingDeductions != null)
            {
                SavingDeductionAction lastAction;
                var firstReminderDate = DateTime.Today.AddDays(3);
                var secondReminderDate = DateTime.Today.AddDays(7);
                bool sendEmail;
                foreach (var savingDeduction in savingDeductions)
                {
                    sendEmail = false;
                    lastAction = savingDeduction.SavingDeductionActions.First();
                    if (lastAction.TemporaryStopdeductionEndDate.Value <= secondReminderDate)
                    {
                        if (lastAction.TempStopEndSecondReminder == null)
                        {
                            sendEmail = true;
                        }
                        else if (lastAction.TempStopEndSecondReminder <= secondReminderDate && lastAction.TempStopEndSecondReminder.Value.Date != DateTime.Today)
                        {
                            sendEmail = true;
                        }
                        if (sendEmail)
                        {
                            //await SendSavingDeductionEmailAsync(lastAction.RequestOrder, isArrabic);
                            lastAction.TempStopEndSecondReminder = DateTime.Now;
                        }
                    }
                    else if (lastAction.TemporaryStopdeductionEndDate.Value <= firstReminderDate)
                    {
                        if (lastAction.TempStopEndFirstReminder == null)
                        {
                            sendEmail = true;
                        }
                        else if (lastAction.TempStopEndFirstReminder <= secondReminderDate && lastAction.TempStopEndFirstReminder.Value.Date != DateTime.Today)
                        {
                            sendEmail = true;
                        }
                        if (sendEmail)
                        {
                            //await SendSavingDeductionEmailAsync(lastAction.RequestOrder, isArrabic);
                            lastAction.TempStopEndFirstReminder = DateTime.Now;
                        }
                    }
                }
            }
        }


        /// <summary>
        ///     Initiate Transfer Process Request
        /// </summary>
        /// <param name="serviceId"></param>
        /// <param name="userEmail"></param>
        /// <param name="payload"></param>
        /// <param name="languageCode"></param>
        /// <param name="leaveRequestId"></param>
        /// <returns></returns>
        public async Task<ServiceOutput> InitiateTransferProcessRequest(Guid serviceId, string userEmail,
            InitiateRequestDtoRoot payload, Language languageCode, string platform, string leaveRequestId = null)
        {
            try
            {
                var service = await _serviceRepository.GetAsync(a => a.Id == serviceId, x => x.VisibilityManagements);
                var validate = await _serviceValidator.Validate(service);
                string requestedBy = string.Empty;
                if (!validate.Item1)
                {
                    throw new Exception(validate.Item2);
                }
                var p = new InitiateRequestPayload
                {
                    Payload = payload.Payload
                };

                var createdUserDetails = await _userCacheService.RestoreUserFromCache(userEmail, languageCode);

                _logger.LogError("requester data At initiating Request" + JsonConvert.SerializeObject(createdUserDetails));
                if (createdUserDetails == null)
                {
                    throw new Exception("Requester user is not found");
                }

                /* Add validation "user can't submit more than 3 requests in a minute" */
                string userId = userEmail.Split('@')[0];
                var numberOfRequestsPerMinute = (await _requestRepository.FindAllSelectAsync(s => new
                {
                    CreatedDate = s.CreatedDate
                }, x => x.ServiceId == serviceId && x.UserId == userId && x.CreatedDate.Date == DateTime.UtcNow.Date && x.CreatedDate.Hour == DateTime.UtcNow.Hour))
                .OrderByDescending(x => x.CreatedDate).Take(3).ToList();
                if (numberOfRequestsPerMinute.Count == 3)
                {
                    var minuteDiffernace = (numberOfRequestsPerMinute[0].CreatedDate - numberOfRequestsPerMinute[2].CreatedDate).Minutes;
                    var minuteDiffernaceNow = (DateTime.UtcNow - numberOfRequestsPerMinute[0].CreatedDate).Minutes;
                    if (minuteDiffernace == 0 && minuteDiffernaceNow == 0)
                    {
                        throw new YouxelException("Requester user can't submit more than 3 requests in a minute");
                    }
                }

                var createdForUserDetails =
                    payload.OnBehalf != null && payload.OnBehalf == true && payload.CreatedForUsername != null
                        ? await _userCacheService.RestoreUserFromCache(payload.CreatedForUsername, languageCode)
                        : null;
                //Sent request on behalf with selected user details as a creator
                if ((payload.OnBehalfReplace != null && payload.OnBehalfReplace == true) && (payload.OnBehalf != null && payload.OnBehalf == true))
                {
                    createdUserDetails = createdForUserDetails;
                    requestedBy = userEmail;
                }
                var userProfileDetails = ManualMapperConfig.UserProfile(createdUserDetails);

                var employeeData = GetEmployeeData(createdUserDetails);

                var requestDto = new AddRequestDto
                {
                    OnBehalf = payload.OnBehalf,
                    Employee = createdUserDetails,
                    CreatedByEmployee = createdForUserDetails,
                    SubmittedRowDataJson = JsonConvert.SerializeObject(payload.Payload),
                    ServiceId = serviceId
                };
                var request = _mapper.Map<Request>(requestDto);
                request.FormCode = payload.FormCode;
                request.RequestOrder = service.ServiceRequestPrefix + "-" +
                                       _requestRepository.GetNextSequenceValue("RequestSequence");
                request.FormVersion = payload.FormVersion;
                request.LeaveRequestId = leaveRequestId;
                request.ServiceVersionNumber = service.VersionNumber;
                var dto = _bpmRepository.PrepareInitiateBpmRequestDto(p, service, userProfileDetails, languageCode, request.RequestOrder, false, requestedBy);

                request.SubmittedProvisionServiceJson = "{\"ProvisionServiceRq\":" + JsonConvert.SerializeObject(dto) + "}";
                request.Platform = platform;
                request.RequestedBy = requestedBy;
                request.IsWithdrawal = payload.isWithdrawal == "TRUE";
                var entity = await _requestRepository.AddAsync(request);


                var affectedRows = await _uow.CommitAsync();

                if (affectedRows <= 0) throw new YouxelException("Error Adding Request");

                if (entity == null) throw new Exception("Request Not Added To Database");

                var fileIds = await AddRequestSubmittedAttachment(entity.Id, payload, employeeData);

                await AddIntoTransferProcesRequests(entity.Id, payload.Payload, (int)entity.StatusId, entity.RequestOrder);

                if (service.IsBpmAttachmentRequired)
                    if (fileIds.Count > 0)
                    {
                        var attachments = await GetAttachmentsBase64(fileIds);
                        var bpmAttachments = new List<BpmInitiateAttachmentDto>();
                        attachments.ForEach(e =>
                        {
                            var att = new BpmInitiateAttachmentDto
                            {
                                FileName = e.AttachmentName,
                                FileContent = e.AttachmentContent
                            };
                            bpmAttachments.Add(att);
                        });
                        var at = p.Payload.FirstOrDefault(x => x.name == "attachments");
                        if (at != null)
                            at.value = JsonConvert.DeserializeObject<List<dynamic>>(
                                JsonConvert.SerializeObject(bpmAttachments));
                    }

                var bpmResult = await _bpmRepository.InitiateEmsBpmRequest(service, userProfileDetails, languageCode, p,
                    entity.RequestOrder, false, requestedBy);

                if (!bpmResult)
                {
                    await _requestMonitorRepository.AddAsync(new RequestsMonitor()
                    {
                        RequestId = entity.Id,
                        RequestOrder = entity.RequestOrder,
                        NumberOfRetry = 0,
                        Status = "1"
                    });
                    await _uow.CommitAsync();
                    _logger.LogError(" initiating Request Response" + JsonConvert.SerializeObject(p));
                    var message = SystemMessages.GetErrorMessage("ERR_INT_06");
                    throw new YouxelException(message);
                }
                return GetResponse(new
                {
                    id = request.Id,
                    requestOrder = request.RequestOrder,
                });
            }
            catch (YouxelException message)
            {
                throw new YouxelException(message.Message);
            }
            catch (Exception e)
            {
                _logger.LogError("Error At initiating Request" + JsonConvert.SerializeObject(e.Message));
                var message = SystemMessages.GetErrorMessage("ERR_INT_05");
                //throw new YouxelException(message);
                return GetResponse(null, "ERR_EMS_51", false);
            }
        }

        public async Task<ServiceOutput> InitiateFillVacancyRequest(Guid serviceId, string userEmail,
           InitiateRequestDtoRoot payload, Language languageCode, bool fetchCandidate)
        {
            try
            {

                var data = await _specialCircuTransferRequestInternalServices.GetByCriteria(
                        new MachMapReqDto
                        {
                            JobTitelId = "EMSHRBusinessPartner",
                            SectorId = payload.Payload[1].value[0]["sectorCode"]
                        });
                payload.Payload[1].value[0]["HRBusinessPartnerFocalPoint"] = data?.FocalPoint?.Id;

                data = await _specialCircuTransferRequestInternalServices.GetByCriteria(
                        new MachMapReqDto
                        {
                            JobTitelId = "EMSCompensation",
                            SectorId = payload.Payload[1].value[0]["sectorCode"]
                        });
                payload.Payload[1].value[0]["compensationFocalPoint"] = data?.FocalPoint?.Id;
                //if(data?.FocalPoint?.Id)
                var service = await _serviceRepository.GetAsync(a => a.Id == serviceId, x => x.VisibilityManagements);
                var validate = await _serviceValidator.Validate(service);
                string requestedBy = string.Empty;
                if (!validate.Item1)
                {
                    throw new Exception(validate.Item2);
                }
                var p = new InitiateRequestPayload
                {
                    Payload = payload.Payload
                };

                var createdUserDetails = await _userCacheService.RestoreUserFromCache(userEmail, languageCode);

                _logger.LogError("requester data At initiating Request" + JsonConvert.SerializeObject(createdUserDetails));
                if (createdUserDetails == null)
                {
                    throw new Exception("Requester user is not found");
                }

                /* Add validation "user can't submit more than 3 requests in a minute" */
                string userId = userEmail.Split('@')[0];
                var numberOfRequestsPerMinute = (await _requestRepository.FindAllSelectAsync(s => new
                {
                    CreatedDate = s.CreatedDate
                }, x => x.ServiceId == serviceId && x.UserId == userId && x.CreatedDate.Date == DateTime.UtcNow.Date && x.CreatedDate.Hour == DateTime.UtcNow.Hour))
                .OrderByDescending(x => x.CreatedDate).Take(3).ToList();
                if (numberOfRequestsPerMinute.Count == 3)
                {
                    var minuteDiffernace = (numberOfRequestsPerMinute[0].CreatedDate - numberOfRequestsPerMinute[2].CreatedDate).Minutes;
                    var minuteDiffernaceNow = (DateTime.UtcNow - numberOfRequestsPerMinute[0].CreatedDate).Minutes;
                    if (minuteDiffernace == 0 && minuteDiffernaceNow == 0)
                    {
                        throw new YouxelException("Requester user can't submit more than 3 requests in a minute");
                    }
                }

                var createdForUserDetails =
                payload.OnBehalf != null && payload.OnBehalf == true && payload.CreatedForUsername != null
                    ? await _userCacheService.RestoreUserFromCache(payload.CreatedForUsername, languageCode)
                    : null;
                //Sent request on behalf with selected user details as a creator
                if ((payload.OnBehalfReplace != null && payload.OnBehalfReplace == true) && (payload.OnBehalf != null && payload.OnBehalf == true))
                {
                    createdUserDetails = createdForUserDetails;
                    requestedBy = userEmail;
                }
                var userProfileDetails = ManualMapperConfig.UserProfile(createdUserDetails);

                var employeeData = GetEmployeeData(createdUserDetails);

                string code = payload.Payload[1].value[0]["jobCode"];
                var vacancyJobInfo = await _jobVaccancyRepository.GetAsync(x => x.Code == code);
                userProfileDetails.UserAD.LineMangerEmail = vacancyJobInfo.HiringMangerEmail;

                var requestDto = new AddRequestDto
                {
                    OnBehalf = payload.OnBehalf,
                    Employee = createdUserDetails,
                    CreatedByEmployee = createdForUserDetails,
                    SubmittedRowDataJson = JsonConvert.SerializeObject(payload.Payload),
                    ServiceId = serviceId
                };
                var request = _mapper.Map<Request>(requestDto);
                request.FormCode = payload.FormCode;
                request.RequestOrder = service.ServiceRequestPrefix + "-" +
                                       _requestRepository.GetNextSequenceValue("RequestSequence");
                request.FormVersion = payload.FormVersion;
                //request.LeaveRequestId = leaveRequestId;
                request.ServiceVersionNumber = service.VersionNumber;
                request.IsWithdrawal = true;

                var dto = _bpmRepository.PrepareInitiateBpmRequestDto(p, service, userProfileDetails, languageCode, request.RequestOrder, false, requestedBy);

                request.SubmittedProvisionServiceJson = "{\"ProvisionServiceRq\":" + JsonConvert.SerializeObject(dto) + "}";

                var entity = await _requestRepository.AddAsync(request);

                var affectedRows = await _uow.CommitAsync();

                if (affectedRows <= 0) throw new YouxelException("Error Adding Request");

                if (entity == null) throw new Exception("Request Not Added To Database");



                var fileIds = await AddRequestSubmittedAttachment(entity.Id, payload, employeeData);


                var bpmResult = await _bpmRepository.InitiateEmsBpmRequest(service, userProfileDetails, languageCode, p,
                    entity.RequestOrder, false, requestedBy);

                if (!bpmResult)
                {
                    await _requestMonitorRepository.AddAsync(new RequestsMonitor()
                    {
                        RequestId = entity.Id,
                        RequestOrder = entity.RequestOrder,
                        NumberOfRetry = 0,
                        Status = "1"
                    });
                    await _uow.CommitAsync();
                    _logger.LogError(" initiating Request Response" + JsonConvert.SerializeObject(p));
                    var message = SystemMessages.GetErrorMessage("ERR_INT_06");
                    throw new YouxelException(message);
                }

                await AddFillVacancyRequest(p.Payload[1], entity);
                var fetchDto = new BpmCandidatesFillingVacancyReq
                {
                    RequestId = entity.RequestOrder,
                    Id = entity.Id,
                    RequestStatusId = entity.StatusId,
                    RequestDate = entity.CreatedDate,
                    PositionCode = payload.Payload[1].value[0]["jobCode"] //"Code19875"
                };
                if (fetchCandidate == true)
                {
                    await _fillVacancyService.BpmFetchVacancyCandidates(fetchDto);
                    _fillVacancyService.UpdateCadidateVacancy(entity.RequestOrder);

                }
                //else await AddFillVacancyRequest(p.Payload[1], entity);
                return GetResponse(new
                {
                    id = request.Id,
                    requestOrder = request.RequestOrder,
                });
            }
            catch (YouxelException message)
            {
                //throw new YouxelException(message.Message);
                return GetResponse(null, "ERR_EMS_51", false);
            }
            catch (Exception e)
            {
                _logger.LogError("Error At initiating Request" + JsonConvert.SerializeObject(e.Message));
                var message = SystemMessages.GetErrorMessage("ERR_INT_05");
                //throw new YouxelException(message);
                return GetResponse(null, "ERR_EMS_51", false);
            }
        }
        private async Task<ServiceOutput> AddFillVacancyRequest(InitiateRequestDto payload, Request request)
        {
            string code = payload.value[0]["jobCode"];
            //var JobVac = await _jobVaccancyRepository.FirstOrDefaultAsync(x => x.Code == code);
            var vacancyJobInfo = await _jobVaccancyRepository.GetAsync(x => x.Code == code);
            var fillVacancyReqeust = new FillVacancyRequestDto
            {
                RequestOrder = request.RequestOrder,
                RequestId = request.Id,
                StatusId = request.StatusId,
                VacancyCode = code,
                VacancyGrade = vacancyJobInfo.PayGradCode,
                VacancyJobTitleCode = vacancyJobInfo.Code,
                VacancyJobTitleEN = vacancyJobInfo.JobTitleEN,
                VacancyJobTitleAR = vacancyJobInfo.JobTitleAR,
                RequestPendingOnId = request.RequestPendingOnId,
                RequestDate = request.CreatedDate,
                RequesterName = request.RequestedBy,
                SectorCode = vacancyJobInfo.SectorCode,
                SectorEN = vacancyJobInfo.SectorEN,
                SectorAR = vacancyJobInfo.SectorAR,
                LocationCode = vacancyJobInfo.LocationCode,
                LocationAR = vacancyJobInfo.LocationEN,
                LocationEN = vacancyJobInfo.LocationAR,
            };
            return await _fillVacancyService.CreateFillVacancyRequest(fillVacancyReqeust);
        }
        private async Task<ServiceOutput> AddExceptionalTransferRequest(InitiateRequestDto[] payload, Request request)
        {
            try
            {
                var existEntity = await _eMSExceptionalTransferRequestsDashboardsRepository.FirstOrDefaultAsync(x => x.RequestOrder == request.RequestOrder);

                if (existEntity == null)
                {
                    string empId = payload[1].value[0]["employeeId"];
                    var employeeInfo = await _emsRepository.GetEmployeeInfoById(empId);

                    DateTime outEnrolldate = DateTime.Now;
                    DateTime outMovingDate = DateTime.Now;
                    string movingDate = payload[1].value[0]["expectedMovingDate"];

                    var d1 = DateTime.TryParse(employeeInfo.HiringDate, out outEnrolldate);
                    var d2 = DateTime.TryParseExact(movingDate, "dd/mm/yyyy", CultureInfo.InvariantCulture, DateTimeStyles.None, out outMovingDate);

                    if (employeeInfo != null)
                    {

                        var entity = new EMSExceptionTransferRequestsDashboard
                        {
                            RequestId = request.Id,
                            RequestOrder = request.RequestOrder,
                            CreatedDate = request.CreatedDate,
                            statusId = request.StatusId,
                            EmployeeId = payload[1].value[0]["employeeId"],
                            EmployeeName = payload[1].value[0]["employeeName"],
                            EnrollDate = outEnrolldate,
                            GradeAr = employeeInfo.GradeEn,
                            GradeEn = employeeInfo.GradeEn,
                            CurrentJobTitle = employeeInfo.JobTitleEn,
                            CurrentJobCode = employeeInfo.PositionId,
                            CurrentSectorId = employeeInfo.SectorId,
                            CurrentSectorAr = employeeInfo.SectorEn,
                            CurrentSectorEn = employeeInfo.SectorEn,
                            CurrentGeneralDepartmentEn = employeeInfo.GeneralDepartmentEn,
                            CurrentGeneralDepartmentAr = employeeInfo.GeneralDepartmentEn,
                            CurrentLineManager = payload[1].value[0]["employeeId"],
                            CurrentLocationAr = employeeInfo.LocationEn,
                            CurrentLocationEn = employeeInfo.LocationEn,
                            CurrentLocationId = employeeInfo.LocationId,
                            FutureSectorId = payload[1].value[0]["fSector"],
                            FutureSectorAr = payload[1].value[0]["fSector"],
                            FutureSectorEn = payload[1].value[0]["fSector"],
                            FutureLocationId = payload[1].value[0]["newJobLocation"]["key"],
                            FutureLocationEn = payload[1].value[0]["newJobLocation"]["text"],
                            FutureLocationAr = payload[1].value[0]["newJobLocation"]["text"],
                            FutureJobTitleEn = payload[1].value[0]["jobTitle"] != null ? payload[1].value[0]["jobTitle"] : employeeInfo.JobTitleEn,
                            FutureJobTitleAr = payload[1].value[0]["jobTitle"] != null ? payload[1].value[0]["jobTitle"] : employeeInfo.JobTitleEn,
                            FutureJobCode = payload[1].value[0]["jobCode"] != null ? payload[1].value[0]["jobCode"] : payload[1].value[0]["cjobCode"],
                            Justification = payload[1].value[0]["justification"],
                            MovingDate = outMovingDate
                        };
                        await _eMSExceptionalTransferRequestsDashboardsRepository.AddAsync(entity);
                    }
                }

                var affectedRows = await _uow.CommitAsync();
                if (affectedRows <= 0)
                {
                    return GetResponse(null, "ERR_Internal_23", false);
                }

                return GetResponse(null, "SUCCESS_09");
            }
            catch (Exception ex)
            {
                return GetResponse(null, "ERR_Internal_23", false);
            }
        }

        public async Task<ServiceOutput> ResubmitFillVacancyRequest(string userEmail,
           InitiateRequestDtoRoot payload, Request entity = null)
        {
            var service = await _serviceRepository.GetAsync(a => a.FormCode == payload.FormCode);
            if (service == null)
                throw new Exception("Service Not Found!");
            var validate = await _serviceValidator.Validate(service);
            if (entity is null)
            {
                entity = await _requestRepository.GetAsync(x => x.RequestOrder == payload.RequestId, sr => sr.Service);
                if (entity == null) throw new EntityNotFoundException(payload.RequestId);
            }
            var createdUserDetails = await _userCacheService.RestoreUserFromCache(userEmail, _language);

            var userProfileDetails = ManualMapperConfig.UserProfile(createdUserDetails);
            var employee = GetEmployeeData(createdUserDetails);

            var p = new InitiateRequestPayload
            {
                Payload = payload.Payload
            };

            entity.SubmittedRowDataJson = JsonConvert.SerializeObject(payload.Payload);
            entity.ModifiedDate = DateTime.UtcNow;

            var dto = _bpmRepository.PrepareInitiateBpmRequestDto(p, entity.Service, userProfileDetails, _language, entity.RequestOrder, false, string.Empty);

            entity.SubmittedProvisionServiceJson = "{\"ProvisionServiceRq\":" + JsonConvert.SerializeObject(dto) + "}";
            await _requestRepository.UpdateAsync(entity);
            var affectedRows = await _uow.CommitAsync();
            if (affectedRows <= 0) throw new YouxelException("Error Updating Request");


            var oldTasks = await _taskRepository.GetAllAsync(x => x.RequestId == entity.Id);
            if (!payload.UpdateBpm.HasValue || payload.UpdateBpm.Value)
            {
                var bpmResult = await _bpmRepository.InitiateBpmRequest(entity.Service, userProfileDetails, _language, p,
                  entity.RequestOrder, true, userEmail);

                if (!bpmResult)
                {
                    var message = SystemMessages.GetErrorMessage("ERR_INT_06");
                    throw new YouxelException(message);
                }
            }

            foreach (var item in oldTasks)
            {
                item.IsCompleted = true;
            }
            _taskRepository.UpdateRange(oldTasks);
            await _uow.CommitAsync();
            if (payload.ControllersNamesAr.Count > 0 || payload.ControllersNamesEn.Count > 0)
            {
                var controllersNamesAr = string.Empty;
                var controllersNamesEn = string.Empty;

                if (payload.ControllersNamesAr.Count > 0)
                    controllersNamesAr = payload.ControllersNamesAr.Aggregate(controllersNamesAr,
                        (current, name) => current + " ' " + name + " ' ");
                if (payload.ControllersNamesEn.Count > 0)
                    controllersNamesEn = payload.ControllersNamesEn.Aggregate(controllersNamesEn,
                        (current, name) => current + " ' " + name + " ' ");

                await AddSystemTask(entity, employee,
                    "Request modified (" + controllersNamesEn + " )| (" + controllersNamesAr + " ) تم تعديل الطلب",
                    Action.Updated);
            }
            else
            {
                await AddSystemTask(entity, employee, "Request modified | تم تعديل الطلب", Action.Updated);
            }

            return GetResponse(entity.RequestOrder, "SUCCESS_08");
        }

        private async System.Threading.Tasks.Task AddIntoTransferProcesRequests(Guid requestId, InitiateRequestDto[] payload, int StatusId, string RequestOrder)
        {
            string employeeId = payload[1].value[0]["employeeId"];
            string newSector = string.Empty;
            string newLocation = string.Empty;
            try
            {
                newSector = payload[1].value[0]["newSector"]["text"];
            }
            catch
            {
                newSector = payload[1].value[0]["newSector"];
            }
            try
            {
                newLocation = payload[1].value[0]["newJobLocation"]["text"];
            }
            catch
            {
                newLocation = payload[1].value[0]["newJobLocation"];
            }

            var employeeInfo = await _emsRepository.GetEmployeeInfoById(employeeId);
            if (employeeInfo != null)
            {
                var request = new EMSTransferProcesRequestsDashboard()
                {
                    Id = Guid.NewGuid(),
                    RequestId = requestId,
                    StatusId = StatusId,
                    EmployeeId = employeeId,
                    EmployeeName = employeeInfo.NameEn,
                    EnrollDate = Convert.ToDateTime(employeeInfo.HiringDate),
                    GradeAr = employeeInfo.GradeAr,
                    GradeEn = employeeInfo.GradeEn,
                    JobTitle = employeeInfo.JobTitleEn,
                    CurrentJobCode = employeeInfo.JobCode,
                    CurrentSectorAr = employeeInfo.SectorAr,
                    CurrentSectorEn = employeeInfo.SectorEn,
                    CurrentGeneralDepartmentEn = employeeInfo.GeneralDepartmentEn,
                    CurrentGeneralDepartmentAr = employeeInfo.GeneralDepartmentEn,
                    CurrentDepartmentAr = employeeInfo.DepartmentAr,
                    CurrentDepartmentEn = employeeInfo.DepartmentEn,
                    CurrentDivisionAr = employeeInfo.DivisionAr,
                    CurrentDivisionEn = employeeInfo.DivisionEn,
                    CurrentSectionEn = employeeInfo.SectionEn,
                    CurrentSectionAr = employeeInfo.SectionAr,
                    CurrentUnitEn = employeeInfo.UnitEn,
                    CurrentUnitAr = employeeInfo.UnitAr,
                    FutureManagerId = payload[1].value[0]["managerId"],
                    SourcePortAr = employeeInfo.LocationAr,
                    SourcePortEn = employeeInfo.LocationEn,
                    SourcePortId = employeeInfo.LocationId,
                    Justification = payload[1].value[0]["justification"],
                    UpComingGeneralDepartmentEn = payload[1].value[0]["newGeneralDepartment"]["text"],
                    UpComingGeneralDepartmentAr = payload[1].value[0]["newGeneralDepartment"]["text"],
                    UpComingDepartmentAr = payload[1].value[0]["newDepartment"]["text"],
                    UpComingDepartmentEn = payload[1].value[0]["newDepartment"]["text"],
                    UpComingDivisionAr = payload[1].value[0]["newDivision"] != null ? payload[1].value[0]["newDivision"]["text"] : null,
                    UpComingDivisionEn = payload[1].value[0]["newDivision"] != null ? payload[1].value[0]["newDivision"]["text"] : null,
                    UpComingSectionAr = payload[1].value[0]["newSection"] != null ? payload[1].value[0]["newSection"]["text"] : null,
                    UpComingSectionEn = payload[1].value[0]["newSection"] != null ? payload[1].value[0]["newSection"]["text"] : null,
                    UpComingUnitEn = payload[1].value[0]["newUnit"] != null ? payload[1].value[0]["newUnit"]["text"] : null,
                    UpComingUnitAr = payload[1].value[0]["newUnit"] != null ? payload[1].value[0]["newUnit"]["text"] : null,
                    UpComingSectorAr = newSector,
                    UpComingSectorEn = newSector,
                    DestinsionPortEn = newLocation,
                    DestinsionPortAr = newLocation,
                    IsDeleted = false,
                    RequestOrder = RequestOrder

                };

                await _eMSTransferProcessDashboardRepositoy.AddAsync(request);
                await _uow.CommitAsync();
            }
        }




        /// <summary>
        ///     Resubmit Transfer Special Circumstances Request
        /// </summary>
        /// <param name="userEmail"></param>
        /// <param name="payload"></param>
        /// <param name="entity"></param>
        /// <returns></returns>
        public async Task<ServiceOutput> ResubmitRotationExtentionRequest(string userEmail, InitiateRequestDtoRoot payload)
        {
            var request = await _requestRepository.GetAsync(x => x.RequestOrder == payload.RequestId, sr => sr.Service);
            if (request == null) throw new EntityNotFoundException(payload.RequestId);
            var createdUserDetails = await _userCacheService.RestoreUserFromCache(userEmail, _language);
            var userProfileDetails = ManualMapperConfig.UserProfile(createdUserDetails);
            var employee = GetEmployeeData(createdUserDetails);


            var p = new InitiateRequestPayload
            {
                Payload = payload.Payload
            };
            request.SubmittedRowDataJson = JsonConvert.SerializeObject(payload.Payload);
            request.ModifiedDate = DateTime.UtcNow;
            var dto = _bpmRepository.PrepareInitiateBpmRequestDto(p, request.Service, userProfileDetails, _language, request.RequestOrder, false, string.Empty);

            request.SubmittedProvisionServiceJson = "{\"ProvisionServiceRq\":" + JsonConvert.SerializeObject(dto) + "}";
            await _requestRepository.UpdateAsync(request);
            var affectedRows = await _uow.CommitAsync();
            if (affectedRows <= 0) throw new YouxelException("Error Updating Request");

            await RemoveOldAttachments(request.Id);
            var fileIds = await AddRequestSubmittedAttachment(request.Id, payload, employee);

            if (request.Service.IsBpmAttachmentRequired)
                if (fileIds.Count > 0)
                {
                    var attachments = await GetAttachmentsBase64(fileIds);
                    var bpmAttachments = new List<BpmInitiateAttachmentDto>();
                    attachments.ForEach(e =>
                    {
                        var att = new BpmInitiateAttachmentDto
                        {
                            FileName = e.AttachmentName,
                            FileContent = e.AttachmentContent
                        };
                        bpmAttachments.Add(att);
                    });
                    var at = p.Payload.FirstOrDefault(x => x.name == "attachments");
                    if (at != null)
                        at.value = JsonConvert.DeserializeObject<List<dynamic>>(
                            JsonConvert.SerializeObject(bpmAttachments));
                }

            var oldTasks = await _taskRepository.GetAllAsync(x => x.RequestId == request.Id);
            if (!payload.UpdateBpm.HasValue || payload.UpdateBpm.Value)
            {
                var bpmResult = await _bpmRepository.InitiateEmsBpmRequest(request.Service, userProfileDetails, _language, p,
                  request.RequestOrder, true, userEmail);

                if (!bpmResult)
                {
                    var message = SystemMessages.GetErrorMessage("ERR_INT_06");
                    throw new YouxelException(message);
                }
            }

            foreach (var item in oldTasks)
            {
                item.IsCompleted = true;
            }
            _taskRepository.UpdateRange(oldTasks);
            await _uow.CommitAsync();
            if (payload.ControllersNamesAr.Count > 0 || payload.ControllersNamesEn.Count > 0)
            {
                var controllersNamesAr = string.Empty;
                var controllersNamesEn = string.Empty;

                if (payload.ControllersNamesAr.Count > 0)
                    controllersNamesAr = payload.ControllersNamesAr.Aggregate(controllersNamesAr,
                        (current, name) => current + " ' " + name + " ' ");
                if (payload.ControllersNamesEn.Count > 0)
                    controllersNamesEn = payload.ControllersNamesEn.Aggregate(controllersNamesEn,
                        (current, name) => current + " ' " + name + " ' ");

                await AddSystemTask(request, employee,
                    "Request modified (" + controllersNamesEn + " )| (" + controllersNamesAr + " ) تم تعديل الطلب",
                    Action.Updated);
            }
            else
            {
                await AddSystemTask(request, employee, "Request modified | تم تعديل الطلب", Action.Updated);
            }

            return GetResponse(new
            {
                id = request.Id,
                requestOrder = request.RequestOrder,

            });
            //return GetResponse(request.RequestOrder, "SUCCESS_08");
        }


        private SelfService.Domain.DTO.EmsReport.EMSTempAssignReportDto GetEmsTemAssignReportDto(List<dynamic> list, Guid requestId, string requestOrder, int? statusId)
        {
            string startdate = list[0]["fromDate"];
            string enddate = list[0]["toDate"];
            string enrolldate = list[0]["enrollDate"];

            DateTime outEnrolldate = DateTime.Now;
            DateTime outStartdate = DateTime.Now;
            DateTime outEnddate = DateTime.Now;

            var d1 = DateTime.TryParse(enrolldate, out outEnrolldate);
            var d2 = DateTime.TryParse(startdate, out outStartdate);
            var d3 = DateTime.TryParse(enddate, out outEnddate);

            SelfService.Domain.DTO.EmsReport.EMSTempAssignReportDto dto = new SelfService.Domain.DTO.EmsReport.EMSTempAssignReportDto
            {
                RequestId = requestId,
                EmployeeId = list[0]["emplyeeId"],
                EmployeeName = list[0]["emplyeeName"],
                EnrollDate = outEnrolldate,//DateTime.ParseExact(enrolldate, "dd-MM-yyyy", CultureInfo.InvariantCulture),
                CurrentDepartmentAr = list[0]["cDepartment"],
                CurrentDepartmentEn = list[0]["cDepartment"],
                CurrentJobCode = list[0]["cjobCode"],
                CurrentLineManager = list[0]["cjobIdManager"],
                CurrentLocationAr = list[0]["cCurrentLocation"],
                CurrentLocationEn = list[0]["cCurrentLocation"],
                CurrentSectionAr = list[0]["cSection"],
                CurrentSectionEn = list[0]["cSection"],
                UpComingDepartmentAr = list[0]["fDepartment"],
                UpComingDepartmentEn = list[0]["fDepartment"],
                UpComingSectionAr = list[0]["fSection"],
                UpComingSectionEn = list[0]["fSection"],
                Justification = list[0]["justification"],
                MovingFromDate = outStartdate,//DateTime.ParseExact(startdate, "dd/MM/yyyy", CultureInfo.InvariantCulture),
                MovingToDate = outEnddate,//DateTime.ParseExact(enddate, "dd/MM/yyyy", CultureInfo.InvariantCulture),
                RequestOrder = requestOrder,
                statusId = statusId.Value,
                GradeAr = list[0]["grade"],
                GradeEn = list[0]["grade"],
                JobTitle = list[0]["jobTitle"],
                SectorId = list[0]["cSector/Deputyship"],
                SectorAr = list[0]["cSector/Deputyship"],
                SectorEn = list[0]["cSector/Deputyship"]
            };

            return dto;
        }

        /// <summary>
        ///     Withdraw Request  for rotation
        /// </summary>
        /// <param name="dto"></param>
        /// <param name="email"></param>
        /// <returns></returns>
        public async Task<ServiceOutput> RotationWithdrawRequest(WithdrawRequestDto dto, string email)
        {
            var entity = await _requestRepository.GetAsync(x => x.RequestOrder == dto.RequestId, i => i.Service);
            if (entity == null) throw new EntityNotFoundException(dto.RequestId);
            var employee = await GetEmployeeData(email);
            await AddRequestComment(entity, "Request Withdrawn | تم إلغاء الطلب", employee);

            var reopenBodyDto = new TerminateProcessBody
            {
                ProcessId = entity.BpmProcessId.ToString(),
                ActionType = Action.Withdraw
            };
            var oldTasks = await _taskRepository.GetAllAsync(x => x.RequestId == entity.Id);
            //if request is sent back no need to withdrawn form bpm side
            var sentBackState = await _statusRepository.GetAsync(x => x.StatusCode == StatusCode.SentBack);
            if (entity.StatusId != sentBackState.Id)
            {
                var bpmResult = await _bpmRepository.TerminateProcess(reopenBodyDto, entity.RequestOrder);
                if (!bpmResult) throw new YouxelException("Bpm-Error : Error Withdraw Request In Bpm");
            }
            foreach (var item in oldTasks)
            {
                item.IsCompleted = true;
            }
            _taskRepository.UpdateRange(oldTasks);
            await _uow.CommitAsync();
            //var pendingOnEntity =
            //    await _pendingOnRepository.GetAsync(pending => pending.PendingOnCode == "NONE");
            //var status = await _statusRepository.GetAsync(x => x.StatusCode == StatusCode.Withdrawn);
            //// for mobile to hide reopen section
            //entity.IsWithdrawal = false;
            //entity.IsCompleted = true;
            //entity.IsEditable = false;
            //entity.StatusId = status.Id;
            //entity.RequestPendingOnId = pendingOnEntity.Id;
            //entity.ModifiedDate = DateTime.UtcNow;
            //await _requestRepository.UpdateAsync(entity);
            //await _uow.CommitAsync();
            //var root = new UpdateRequestStatusDto
            //{
            //    RequestOrder = entity.RequestOrder,
            //    StatusAr = status.NameAr,
            //    StatusEn = status.NameEn
            //};

            // var url = _microServicesUrls.UpdateRequest + "?reportType=" + entity.Service.BusinessServiceName;

            // var requestDetails = _restSharpContainer.SendBasicRequest<GenericGlobalResponse<bool>>(url, Method.PUT, root).Result;

            await AddSystemTask(entity, employee, dto.Comment, Action.Withdraw);
            if (entity.ServiceId == Guid.Parse("76ef4a3f-6b67-4575-be39-a36bf3e1f3e2"))
            {
                await _fillVacancyService.UpdateEMSFillVacancyStatus((int)FillVacancyStatusEnum.Withdrawn, entity.RequestOrder);
            }
            return GetResponse(true, "SUCCESS_05");
        }

        private SelfService.Domain.DTO.EmsReport.EMSReportRotationExtentionDashDto GetEmsRotationExtentionDto(List<dynamic> list, Guid requestId, string requestOrder, int? statusId)
        {
            SelfService.Domain.DTO.EmsReport.EMSReportRotationExtentionDashDto dto = new SelfService.Domain.DTO.EmsReport.EMSReportRotationExtentionDashDto
            {
                Id = Guid.NewGuid(),
                RequestId = requestId,
                EmployeeId = list[0]["emplyeeId"],
                EmployeeName = list[0]["emplyeeName"],
                EnrollDate = ConvertDate((string)list[0]["enrollDate"]),
                CurrentJobCode = list[0]["CurrentjobCode"],
                CurrentLineManager = list[0]["CurrentLineManagerId"],
                CurrentLocationAr = list[0]["CurrentLocation"],
                CurrentLocationEn = list[0]["CurrentLocation"],
                CurrentSectorAr = list[0]["sector"],
                CurrentSectorEn = list[0]["sector"],
                RequestOrder = requestOrder,
                ExtensionDate = ConvertDate((string)list[0]["ExtentionEndDate"]),
                CurrentGradeId = list[0]["grade"],
                CurrentGradeAr = list[0]["grade"],
                CurrentGradeEn = list[0]["grade"],
                StatusId = 1,
                CurrentSectorId = list[0]["sectorId"],
                CurrentJobNameAr = list[0]["jobTitle"],
                CurrentJobNameEn = list[0]["jobTitle"],
            };

            return dto;

            DateTime? ConvertDate(string dateStg)
            {
                DateTime date;
                var isValidDate = DateTime.TryParseExact(dateStg, "MM/dd/yyyy", CultureInfo.InvariantCulture, DateTimeStyles.None, out date);
                if (isValidDate) return date;

                isValidDate = DateTime.TryParseExact(dateStg, "dd/MM/yyyy", CultureInfo.InvariantCulture, DateTimeStyles.None, out date);
                if (isValidDate) return date;

                return null;
            }
        }


        /// <summary>
        ///     Initiate Handover Request
        /// </summary>
        /// <param name="serviceId"></param>
        /// <param name="userEmail"></param>
        /// <param name="payload"></param>
        /// <param name="languageCode"></param>
        /// <param name="leaveRequestId"></param>
        /// <returns></returns>
        public async Task<ServiceOutput> InitiateHandoverRequest(Guid serviceId, string userEmail,
            InitiateRequestDtoRoot payload, Language languageCode, string platform, string leaveRequestId = null)
        {
            try
            {
                if (!string.IsNullOrEmpty(userEmail))
                {
                    var userId = Regex.GetUserId(userEmail).ToLower();
                    var userRequest = await _requestRepository.GetAsync(r => r.ServiceId == serviceId && r.IsCompleted != true && (r.UserId.ToLower() == userId || r.CreatedByEmail.ToLower() == userEmail.ToLower()));
                    if (userRequest != null)
                        return GetResponse(null, "ERR_EMS_Internal_39", false);
                }

                var service = await _serviceRepository.GetAsync(a => a.Id == serviceId, x => x.VisibilityManagements);
                var validate = await _serviceValidator.Validate(service);
                string requestedBy = string.Empty;
                if (!validate.Item1)
                {
                    throw new Exception(validate.Item2);
                }

                payload.Payload[1].value[0]["futureManager"] = JObject.FromObject(new BpmHandoverManager
                {
                    Id = payload.Payload[1].value[0]["futureManager"].id,
                    ManagerName = payload.Payload[1].value[0]["futureManager"].name,
                    Email = payload.Payload[1].value[0]["futureManager"].email
                });

                var p = new InitiateRequestPayload
                {
                    Payload = payload.Payload
                };

                var createdUserDetails = await _userCacheService.RestoreUserFromCache(userEmail, languageCode);

                _logger.LogError("requester data At initiating Request" + JsonConvert.SerializeObject(createdUserDetails));

                if (createdUserDetails == null)
                {
                    throw new Exception("Requester user is not found");
                }

                var createdForUserDetails =
                    ((payload.OnBehalf != null && payload.OnBehalf == true) || payload.OnBehalfType != null) && payload.CreatedForUsername != null
                        ? await _userCacheService.RestoreUserFromCache(payload.CreatedForUsername, languageCode)
                        : null;

                var userProfileDetails = ManualMapperConfig.UserProfile(createdUserDetails);

                var employeeData = GetEmployeeData(createdUserDetails);

                var requestDto = new AddRequestDto
                {
                    OnBehalf = payload.OnBehalf,
                    Employee = createdUserDetails,
                    CreatedByEmployee = createdForUserDetails,
                    SubmittedRowDataJson = JsonConvert.SerializeObject(payload.Payload),
                    ServiceId = serviceId,
                    OnBehalfType = payload.OnBehalfType
                };

                var request = _mapper.Map<Request>(requestDto);
                request.FormCode = payload.FormCode;
                request.RequestOrder = service.ServiceRequestPrefix + "-" +
                                       _requestRepository.GetNextSequenceValue("RequestSequence");
                request.FormVersion = payload.FormVersion;
                request.LeaveRequestId = leaveRequestId;
                request.ServiceVersionNumber = service.VersionNumber;

                var dto = _bpmRepository.PrepareInitiateBpmRequestDto(p, service, userProfileDetails, languageCode, request.RequestOrder, false, requestedBy);
                request.SubmittedProvisionServiceJson = "{\"ProvisionServiceRq\":" + JsonConvert.SerializeObject(dto) + "}";
                request.Platform = platform;
                request.RequestedBy = requestedBy;
                request.IsWithdrawal = payload.isWithdrawal == "TRUE";
                var entity = await _requestRepository.AddAsync(request);

                var affectedRows = await _uow.CommitAsync();

                if (affectedRows <= 0) throw new YouxelException("Error Adding Request");

                if (entity == null) throw new Exception("Request Not Added To Database");


                var fileIds = await AddRequestSubmittedAttachment(entity.Id, payload, employeeData);

                if (service.IsBpmAttachmentRequired)
                    if (fileIds.Count > 0)
                    {
                        var attachments = await GetAttachmentsBase64(fileIds);
                        var bpmAttachments = new List<BpmInitiateAttachmentDto>();
                        attachments.ForEach(e =>
                        {
                            var att = new BpmInitiateAttachmentDto
                            {
                                FileName = e.AttachmentName,
                                FileContent = e.AttachmentContent
                            };
                            bpmAttachments.Add(att);
                        });
                        var at = p.Payload.FirstOrDefault(x => x.name == "attachments");
                        if (at != null)
                            at.value = JsonConvert.DeserializeObject<List<dynamic>>(
                                JsonConvert.SerializeObject(bpmAttachments));
                    }

                var bpmResult = await _bpmRepository.InitiateEmsBpmRequest(service, userProfileDetails, languageCode, p,
                    entity.RequestOrder, false, requestedBy);

                if (!bpmResult)
                {
                    await _requestMonitorRepository.AddAsync(new RequestsMonitor()
                    {
                        RequestId = entity.Id,
                        RequestOrder = entity.RequestOrder,
                        NumberOfRetry = 0,
                        Status = "1"
                    });

                    await _uow.CommitAsync();

                    LogWriter.LogWrite(" initiating Request Response" + JsonConvert.SerializeObject(p), "InitiateRequest uow", "Email:{" + userEmail + "}");
                    _logger.LogError(" initiating Request Response" + JsonConvert.SerializeObject(p));
                    var message = SystemMessages.GetErrorMessage("ERR_INT_06");
                    throw new YouxelException(message);
                }

                return GetResponse(request.RequestOrder);
            }
            catch (YouxelException message)
            {
                throw new YouxelException(message.Message);
            }
            catch (Exception e)
            {
                _logger.LogError("Error At initiating Request" + JsonConvert.SerializeObject(e.Message));
                var message = SystemMessages.GetErrorMessage("ERR_INT_05");
                throw new YouxelException(message);
            }
        }

        private async Task<bool> ValidateUser(string requestId, string userName)
        {
            var connectionString = _configuration["ConnectionStrings:SelfServiceDatabase"];
            using (var connection = new SqlConnection(connectionString))
            {
                var sqlQuery = "SET TRANSACTION ISOLATION LEVEL READ UNCOMMITTED; " +
                    "SELECT * FROM [Requests] where [RequestOrder]=@requestOrder  " +
                    "SET TRANSACTION ISOLATION LEVEL READ COMMITTED; ";
                var requestTasksSqlQuery = "SET TRANSACTION ISOLATION LEVEL READ UNCOMMITTED; " +
                    "SELECT * FROM [Tasks] where [RequestId] =@requestId order by CreatedDate desc " +
                    "SET TRANSACTION ISOLATION LEVEL READ COMMITTED; ";
                await connection.OpenAsync();
                var entity = await connection.QueryFirstOrDefaultAsync<Request>(
                  sqlQuery, new { requestOrder = requestId },
                  commandType: CommandType.Text);
                await connection.CloseAsync();
                if (entity == null)
                    throw new EntityNotFoundException(requestId);
                if (entity.UserId?.ToLower() == userName?.ToLower())
                    return true;
                await connection.OpenAsync();
                var tasks = await connection.QueryAsync<Entities.Entities.Task>(
                  requestTasksSqlQuery, new { requestId = entity.Id },
                  commandType: CommandType.Text);
                await connection.CloseAsync();
                if (tasks == null || !tasks.Any())
                    return false;
                if (tasks.Any(a => a.TaskOnUserId?.ToLower() == userName?.ToLower()))
                    return true;                            
            }
            return false;
        }

        private async Task<bool> ValidateTaskOwner(string userEmail, string BpmTaskId)
        {
            //Get Delegated Tasks
            var delegationsUsers = await _delegationsService.GetUsersDelegateUSerAsync(userEmail + _configuration["MailDomainName"]);
            List<string> userList = new List<string>();
            userList.Add(userEmail);
            userList.AddRange(delegationsUsers.Select(e => e.UserName));
            //Check BPM for users validity
            ValidateTaskOwnerBody input = new ValidateTaskOwnerBody()
            {
                UserEmails = userList,
                TaskId = BpmTaskId
            };
            var result = await _bpmRepository.ValidateTaskOwner(input);
            return result;
        }
        private async Task<bool> ValidateJobVacancies(List<InitiateJobVacencyRequestDto> listOfPaloads, string userEmail)
        {
            var emp = _employeeProfileRepository.Get(x => x.EmployeeEmail == userEmail);
            var listOfJobCods = listOfPaloads.Select(i => i.JobCode);

            var listOfInitVac = await _jobVaccancyRepository.FindAllAsync(job => listOfJobCods.Contains(job.Code));

            var jobListHasError = listOfInitVac.Where(job => !string.IsNullOrWhiteSpace(job.RequestOrder) ||
                !(
                    (job.SectorCode != null && emp.SectorCode != null && job.SectorCode == emp.SectorCode) && // end sector condition 

                    ((job.GeneralDepartmentCode != null && emp.GeneralDepartmentCode != null && job.GeneralDepartmentCode == emp.GeneralDepartmentCode) ||
                    (job.GeneralDepartmentCode == null && emp.GeneralDepartmentCode == null) ||
                    (job.GeneralDepartmentCode != null && emp.GeneralDepartmentCode == null)) &&  //end general department conditions

                    ((job.DepartmentCode != null && emp.DepartmentCode != null && job.DepartmentCode == emp.DepartmentCode) ||
                    (job.DepartmentCode == null && emp.DepartmentCode == null) ||
                    (job.DepartmentCode != null && emp.DepartmentCode == null)) &&  //end department condition

                    ((job.DevisionCode != null && emp.DevisionCode != null && job.DevisionCode == emp.DevisionCode) ||
                    (job.DevisionCode == null && emp.DevisionCode == null) ||
                    (job.DevisionCode != null && emp.DevisionCode == null)) && // end devision condition

                    ((job.SectionCode != null && emp.SectionCode != null && job.SectionCode == emp.SectionCode) ||
                    (job.SectionCode == null && emp.SectionCode == null) ||
                    (job.SectionCode != null && emp.SectionCode == null)) && // end section condition

                   ((job.UnitCode != null && emp.UnitCode != null && job.UnitCode == emp.UnitCode) ||
                   (job.UnitCode == null && emp.UnitCode == null) ||
                   (job.UnitCode != null && emp.UnitCode == null)) // end unit condition and 6 levels

                    ));

            return jobListHasError.Any();
        }

    }
}
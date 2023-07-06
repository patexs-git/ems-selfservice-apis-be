using AutoMapper;
using LinqKit;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using Newtonsoft.Json;
using RestSharp;
using SelfService.Domain.Abstraction;
using SelfService.Domain.DomainEvents;
using SelfService.Domain.DTO;
using SelfService.Domain.DTO.BpmDto.Request.RequestDtos;
using SelfService.Domain.DTO.UserDetails;
using SelfService.Domain.Enum;
using SelfService.Domain.Helpers;
using SelfService.Domain.IntegrationUrls;
using SelfService.Entities.Entities;
using SelfService.Integration.Helpers.RestSharp;
using SelfService.Integration.Repositories.BpmRepository;
using SelfService.Integration.Repositories.BpmRepository.Dtos.Dashboard;
using SelfService.Integration.Repositories.BpmRepository.Dtos.GetMyTasks;
using SelfService.Integration.Repositories.BpmRepository.Dtos.ReopenRequest;
using SelfService.Integration.Repositories.BpmRepository.Dtos.TerminateProcess;
using SelfService.Integration.Repositories.EMSRepository;
using SelfService.Integration.Repositories.FileRepository;
using SelfService.Integration.Repositories.FileRepository.Dtos;
using SelfService.Integration.Repositories.FormRepository;
using SelfService.Integration.Repositories.FormRepository.Dtos.FormView;
using SelfService.Integration.Repositories.OracleRepository;
using SelfService.Integration.Repositories.OracleRepository.Dtos.SpecialCircumstancesTransferRequest;
using SelfService.Integration.Repositories.UserRepository.Dtos;
using SelfService.Services.Common.Dtos;
using SelfService.Services.Helpers.DateHelper;
using SelfService.Services.InternalServices.SpecialCircuTransferRequestInternalServices;
using SelfService.Services.InternalServices.TemporaryAssignmentService;
using SelfService.Services.Profiler.MappingProfiles;
using SelfService.Services.Services.EMS.Enum;
using SelfService.Services.Services.JobApplication.DomainEvents.JobApplicationCreated;
using SelfService.Services.Services.RequestCommentsService.Dto;
using SelfService.Services.Services.RequestServices.Dto;
using SelfService.Services.Services.RequestServices.Dto.Bpm;
using SelfService.Services.Services.SelfServicesService.Dto;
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

namespace SelfService.Services.Services.RequestServices
{
    public class RequestService : ServiceResponse, IRequestService
    {
        public RequestService(IMapper mapper, IUserCacheService userCacheService, IUnitOfWork unitOfWork,
            ILogger<RequestService> logger, IConfiguration configuration, IBpmRepository bpmRepository,
            IFormRepository formRepository, MicroServicesUrls microServicesUrls, IFileRepository fileRepository,
            ITasksService tasksService, IRestSharpContainer restSharpContainer, IRequestServiceValidator serviceValidator
            , ITrainingBudgetService trainingBudgetService, IOracleRepository oracleRepository
            , ISpecialCircuTransferRequestInternalServices specialCircuTransferRequestInternalServices,
            IAdminDashboardRequestRepository adminDashboardRequestRepository, IJobApplicationRepository jobApplicationRepository, IEMSRepository emsRepository,
            IGeneralSettingsConfigRepository generalSettingsConfigRepository, IDomainEventManager domainEventManager, ISelfServiceValidation selfServiceValidation,
            ITemporaryAssignmentInternalService temporaryAssignmentInternalService)
        {
            _uow = unitOfWork;
            _mapper = mapper;
            _userCacheService = userCacheService;
            _logger = logger;
            _configuration = configuration;
            _domainEventManager = domainEventManager;
            this.selfServiceValidation = selfServiceValidation;
            _serviceRepository = _uow.GetRepository<IServiceRepository>();
            _requestRepository = _uow.GetRepository<IIRequestRepository>();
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
            _adminDashboardRequestRepository = _uow.GetRepository<IAdminDashboardRequestRepository>();
            _jobApplicationRepository = _uow.GetRepository<IJobApplicationRepository>();
            _temporaryAssignmentInternalService = temporaryAssignmentInternalService;
        }

        #region private fields

        private readonly ITaskRepository _taskRepository;
        private readonly IIRequestRepository _requestRepository;
        private readonly IRequestMonitorRepository _requestMonitorRepository;
        private readonly IStatusRepository _statusRepository;
        private readonly IPendingOnRepository _pendingOnRepository;
        private readonly IServiceRepository _serviceRepository;
        private readonly IActionRepository _actionRepository;
        private readonly IMapper _mapper;
        private readonly ILogger _logger;
        private readonly IUserCacheService _userCacheService;
        private readonly IUnitOfWork _uow;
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
        private readonly IAdminDashboardRequestRepository _adminDashboardRequestRepository;
        private readonly IJobApplicationRepository _jobApplicationRepository;
        private readonly IJobVacancyRepository _jobVaccancyRepository;
        private readonly ITemporaryAssignmentInternalService _temporaryAssignmentInternalService;

        #endregion


        #region Public Methods

        /// <summary>
        ///     Get My Requests
        /// </summary>
        /// <param name="filter"></param>
        /// <param name="userEmail"></param>
        /// <returns></returns>

        public async Task<ServiceOutput> GetAllPagedAsync(BaseParam<RequestFilter> filter, string userEmail)
        {

            var limit = filter.PageSize;
            var offset = --filter.PageNumber * filter.PageSize;
            //var query = await _requestRepository.FindPagedAsync(PredicateBuilderFunction(filter.Filter, userEmail),
            //    offset, limit, filter.OrderByValue,
            //    src =>
            //        src.Include(s => s.Status)
            //            .Include(p => p.RequestPendingOn)
            //            .Include(sr => sr.Service)
            //            .Include(t => t.Tasks));
            var isServiceParent = false;
            if (filter?.Filter?.ServiceId != Guid.Empty && filter?.Filter?.ServiceId != null)
            {
                var serviceObj = await _serviceRepository.FindAsync(filter.Filter.ServiceId);
                if (serviceObj != null && serviceObj.HasSubService)
                {
                    isServiceParent = true;
                }
            }


            var predicate = PredicateBuilderFunction(filter.Filter, userEmail, isServiceParent);

            var query = await _requestRepository.FindPagedSelectAsync(x => new RequestPagedList
            {
                ItRequestId = x.ItRequestId,
                LeaveRequestId = x.LeaveRequestId,
                IsCompleted = x.IsCompleted.Value,
                IsRequestAgain = x.Service.IsRequestAgain,
                RequestId = x.RequestOrder,
                PageCode = x.Service.PageCode,
                Platform = x.Platform,
                CreatedDate = x.CreatedDate,
                ModifiedDate = x.ModifiedDate,
                DaysRequested = (int)(DateTime.Now - x.CreatedDate).TotalDays,
                ServiceName = x.Service.ParentService == null ? (Thread.CurrentThread.CurrentCulture.TwoLetterISOLanguageName ==
                                 Language.En.ToString().ToLower()
                       ? x.Service.NameEn
                       : x.Service.NameAr)
                       :
                       (Thread.CurrentThread.CurrentCulture.TwoLetterISOLanguageName ==
                                        Language.En.ToString().ToLower()
                                                               ? x.Service.ParentService.NameEn
                       : x.Service.ParentService.NameAr)
                       ,

                DisplayServiceName = x.Service.ParentService == null ? (Thread.CurrentThread.CurrentCulture.TwoLetterISOLanguageName ==
                                        Language.En.ToString().ToLower()
                       ? x.Service.DisplayNameEn
                       : x.Service.DisplayNameAr)
                        :
                        (Thread.CurrentThread.CurrentCulture.TwoLetterISOLanguageName ==
                                            Language.En.ToString().ToLower()
                           ? x.Service.ParentService.DisplayNameEn
                           : x.Service.ParentService.DisplayNameAr)
                        ,

                RequestPendingOn = _mapper.Map<PendingOnDto>(x.RequestPendingOn),
                Employee = _mapper.Map<Employee>(x),
                Status = _mapper.Map<StatusDto>(x.Status),
                ActiveBpmTaskId = x.Tasks.Where(a => !a.IsCompleted).Select(e => e.BpmTaskId).FirstOrDefault(),
                IsImportant = x.IsImportant,
            },
               predicate, offset, limit,
               filter.OrderByValue);

            // var data = _mapper.Map<IEnumerable<Request>, IEnumerable<RequestPagedList>>(query.Item2);
            foreach (var request in query.Item2)
            {
                request.Employee.Photo = _microServicesUrls.GetUserImageByMail + "/?userMail=" +
                                         (request.Employee.Email ?? request.Employee.Name) + "&domain=" +
                                         request.Employee.Domain;
                request.ServiceImage = _microServicesUrls.GetAttachmentById + "/" + request.ServiceImage;
            }

            return GetPaginatedResponse(query.Item2, query.Item1, Convert.ToInt32(Math.Ceiling((double)query.Item1 / limit)));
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
        public async Task<ServiceOutput> GetAllApprovalHistoryPagedAsync(BaseParam<RequestFilter> filter,
            string userEmail)
        {
            var userTasks = await GetUserPreviousActions(userEmail);
            var requestIds = userTasks.Select(x => x.RequestId).ToList();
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


            var query = await _requestRepository.FindPagedAsync(
                PredicateApprovalBuilderFunction(filter.Filter, requestIds, isServiceParent), offset, limit, filter.OrderByValue,
                src =>
                    src.Include(s => s.Status)
                        .Include(p => p.RequestPendingOn)
                        .Include(sr => sr.Service).ThenInclude(ps => ps.ParentService));

            var data = _mapper.Map<IEnumerable<Request>, IEnumerable<RequestPagedList>>(query.Item2);
            foreach (var request in data)
            {
                request.ServiceName = request?.ServiceDto.ParentService == null ? request?.ServiceDto?.Name : request?.ServiceDto?.ParentName;


                request.DisplayServiceName = request?.ServiceDto.ParentService == null ? request?.ServiceDto?.DisplayName : request?.ServiceDto?.ParentDisplayName;


                request.Employee.Photo = _microServicesUrls.GetUserImageByMail + "?userMail=" +
                                         (request.Employee.Email ?? request.Employee.Name) + "&domain=" +
                                         request.Employee.Domain;
                request.ServiceImage = _microServicesUrls.GetAttachmentById + "/" + request.ServiceImage;
            }

            return GetPaginatedResponse(data, query.Item1, Convert.ToInt32(Math.Ceiling((double)query.Item1 / limit)));
        }


        /// <summary>
        ///     Get Requests For Admin
        /// </summary>
        /// <param name="filter"></param>
        /// <returns></returns>
        public async Task<ServiceOutput> GetRequestsForAdminAllPagedAsync(BaseParam<RequestFilter> filter)
        {
            var limit = filter.PageSize;
            var offset = --filter.PageNumber * filter.PageSize;
            /*Query definition by example
            A--->ID 1
            AA--->ID 2  ParentID = 1    parentService = A
            AAA--->ID 3 ParentID = 2    parentService = AA*/


            filter.Filter.ServiceList = await _serviceRepository.Query()
                .Where(a => a.Id == filter.Filter.ServiceId || a.ParentId == filter.Filter.ServiceId ||
                            a.ParentService.ParentId == filter.Filter.ServiceId).Select(e => e.Id).ToListAsync();

            //var query = await _requestRepository.FindPagedAsync(PredicateBuilderFunction(filter.Filter), offset, limit,
            //    filter.OrderByValue,
            //    src =>
            //        src.Include(s => s.Status)
            //            .Include(p => p.RequestPendingOn)
            //            .Include(sr => sr.Service));

            var predicate = PredicateBuilderFunction(filter.Filter);
            var query = await _requestRepository.FindPagedSelectAsync(x => new RequestPagedList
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
                DisplayServiceName = Thread.CurrentThread.CurrentCulture.TwoLetterISOLanguageName ==
                                         Language.En.ToString().ToLower()
                        ? x.Service.DisplayNameEn
                        : x.Service.DisplayNameAr,
                RequestPendingOn = _mapper.Map<PendingOnDto>(x.RequestPendingOn),
                Employee = _mapper.Map<Employee>(x),
                Status = _mapper.Map<StatusDto>(x.Status),
                ActiveBpmTaskId = x.Tasks.Where(a => !a.IsCompleted).Select(e => e.BpmTaskId).FirstOrDefault()
            },
                predicate, offset, limit,
                filter.OrderByValue);
            //var data = _mapper.Map<IEnumerable<Request>, IEnumerable<RequestPagedList>>(query.Item2);
            foreach (var request in query.Item2)
                request.Employee.Photo = _microServicesUrls.GetUserImageByMail + "/?userMail=" +
                                         (request.Employee.Email ?? request.Employee.Name ?? "zatca") + "&domain=" +
                                         request.Employee.Domain;
            return GetPaginatedResponse(query.Item2, query.Item1,
                Convert.ToInt32(Math.Ceiling((double)query.Item1 / limit)));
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
        public async Task<ServiceOutput> ExportRequestsForAdminAsync(RequestFilter filter)
        {
            var requestPagedList = new List<List<RequestPagedListInExcel>>();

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
            requestPagedList.Add(data.ToList());
            var requestsExcelSheet = ExcelGeneratorEngine.CreateExcel(requestPagedList, _language);
            var sheet = requestsExcelSheet.ToArray();
            var sheetBase64 = Convert.ToBase64String(sheet);
            return GetResponse(sheetBase64);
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
        ///     Get Request Details For View
        /// </summary>
        /// <param name="id"></param>
        /// <param name="lang"></param>
        /// <param name="userEmail"></param>
        /// <returns></returns>
        public async Task<ServiceOutput> GetAsync(string id, string platform, Language lang, string userEmail)
        {
            var entity = await _requestRepository.FirstOrDefaultAsync(x => x.RequestOrder == id,
                include: src => src.Include(s => s.Service)
                    .Include(st => st.Status)
                    .Include(st => st.SubmittedForm)
                    .Include(st => st.RequestPendingOn)
                    .Include(c => c.Comments));

            if (entity == null) throw new BusinessException("ERR_Internal_031");
            var requestDto = _mapper.Map<Request, RequestDetailDto>(entity);
            var request = new ViewFormRequest
            {
                FormCode = entity.FormCode,
                Version = entity.FormVersion,
                Values = JsonConvert.DeserializeObject<List<ViewValue>>(requestDto.ViewForm.ToString())
            };


            if (entity.SubmittedForm != null)
            {
                var requestSubmittedForm = new ViewFormRequest
                {
                    FormCode = entity.AdditionalFormCode,
                    Version = entity.AdditionalFormVersion,
                    Values = JsonConvert.DeserializeObject<List<ViewValue>>(requestDto.ViewAdditionalForm.ToString())
                };
                //requestDto.ViewAdditionalForm = await _formRepository.GetViewForm(requestSubmittedForm);
                var addForm = await _uow.GetEntityRepository<RequestSubmittedForms>()
                    .GetAsync(a => a.RequestId == entity.Id);
                requestDto.ViewAdditionalForm = JsonConvert.DeserializeObject<object>(addForm?.SubmittedRowDataJson);
                // requestDto.ViewAdditionalForm = await _formRepository.GetViewForm(requestSubmittedForm);
            }


            // get view form data from form builder
            requestDto.ViewForm = await _formRepository.GetViewForm(request);

            requestDto.Employee.Photo = _microServicesUrls.GetUserImageByMail + "?userMail=" +
                                        (requestDto.Employee.Email ?? requestDto.Employee.Name) + "&domain=" +
                                        requestDto.Employee.Domain;
            //requestDto.PreviousActions = _microServicesUrls.GetUserImageByMail + "?userMail=" +
            //                         (requestDto.Employee.Email ?? requestDto.Employee.Name) + "&domain=" +
            //                         requestDto.Employee.Domain; ;


            //condition to force mobile edit false "Devices CR"
            if (platform.ToLower() != "web" && requestDto.IsEditable == true && entity.IsMobileEditable.HasValue)
                requestDto.IsEditable = entity.IsMobileEditable;

            // get previous actions
            await GetPreviousActions(requestDto, userEmail);
            return GetResponse(requestDto);
        }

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
            if (res[1].name == "newGovernorOvertimeApprovalAdditional")
            {
                requestDto.ViewAdditionalForm = res[1].value[0];
                return GetResponse(requestDto);
            }
            requestDto.ViewAdditionalForm = PrepareForm(JsonConvert.DeserializeObject<InitiateRequestDto[]>(JsonConvert.SerializeObject(res[1].value)));
            return GetResponse(requestDto);
        }


        public async Task<ServiceOutput> GetById(Guid id, Language lang, string userEmail)
        {
            var entity = await _requestRepository.FirstOrDefaultAsync(x => x.Id == id,
                include: src => src.Include(s => s.Service)
                    .Include(st => st.Status)
                    .Include(st => st.SubmittedForm)
                    .Include(st => st.RequestPendingOn)
                    .Include(c => c.Comments));

            if (entity == null) throw new BusinessException("ERR_Internal_031");
            var requestDto = _mapper.Map<Request, RequestDetailDto>(entity);
            var request = new ViewFormRequest
            {
                FormCode = entity.FormCode,
                Version = entity.FormVersion,
                Values = JsonConvert.DeserializeObject<List<ViewValue>>(requestDto.ViewForm.ToString())
            };


            if (entity.SubmittedForm != null)
            {
                var requestSubmittedForm = new ViewFormRequest
                {
                    FormCode = entity.AdditionalFormCode,
                    Version = entity.AdditionalFormVersion,
                    Values = JsonConvert.DeserializeObject<List<ViewValue>>(requestDto.ViewAdditionalForm.ToString())
                };
                //requestDto.ViewAdditionalForm = await _formRepository.GetViewForm(requestSubmittedForm);
                var addForm = await _uow.GetEntityRepository<RequestSubmittedForms>()
                    .GetAsync(a => a.RequestId == entity.Id);
                requestDto.ViewAdditionalForm = JsonConvert.DeserializeObject<object>(addForm?.SubmittedRowDataJson);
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
                await UpdateRelatedRequestStatus(requestEntity?.Service, requestEntity);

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
            //_logger.LogInformation($"-----Bpm Update Request Body -------- : {JsonConvert.SerializeObject(dto)}");
            var statusEntity = await _statusRepository.GetAsync(status => status.StatusCode == dto.StatusCode);
            if (statusEntity == null) throw new YouxelException("Status Not Found In Db");
            var pendingOnEntity =
                await _pendingOnRepository.GetAsync(pending => pending.PendingOnCode == dto.PendingOn);
            if (pendingOnEntity == null) throw new YouxelException("Pending On Not Found In Db");
            var requestEntity = await _requestRepository.GetAsync(request => request.RequestOrder == dto.RequestId, includes: c => c.Service);
            if (requestEntity == null) throw new YouxelException("Request Not Found In Db");
            requestEntity.IsReceived = true;
            requestEntity.BpmProcessId = dto.BpmProcessId;
            requestEntity.ApproverLevelName = dto.ApproverLevelName;
            requestEntity.StatusId = statusEntity.Id;
            requestEntity.RequestPendingOnId = pendingOnEntity.Id;
            requestEntity.IsCompleted = dto.IsRequestCompleted == "TRUE";
            requestEntity.IsEditable = dto.IsEditable == "TRUE";
            if (!string.IsNullOrEmpty(dto.IsMobileEditable))
                requestEntity.IsMobileEditable = dto.IsMobileEditable != "FALSE";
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
            var affectedRows = await _uow.CommitAsync();
            // Update Request Status in Report Micro-Service

            UpdateRequestInReport(requestEntity, statusEntity, dto.PendingOn);

            // UpdateRelatedRequestStatus
            if (affectedRows > 0)
                await UpdateRelatedRequestStatus(requestEntity?.Service, requestEntity);

            ////////////////////////
            return affectedRows > 0;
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
            if (affectedRows > 0) return GetResponse(true);

            return GetResponse(false);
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
                var initiateNewProjectURL = _microServicesUrls.UpdateRequest + "?reportType=ProcessDocumentationRequest";

                _ = _restSharpContainer.SendBasicRequest<GenericGlobalResponse<bool>>(initiateNewProjectURL, Method.PUT, root).Result;
            }

            if (requestEntity.Service.BusinessServiceName == "DependentsServices")
            {
                var initiateNewProjectURL = _microServicesUrls.UpdateRequest + "?reportType=Dependents";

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

            catch(Exception ex)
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
            var createdUserDetails = await _userCacheService.RestoreUserFromCache(userEmail, _language);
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
            var application = await _jobApplicationRepository.GetAsync(c => c.RequestId == entity.Id);
            if (application == null) throw new EntityNotFoundException(dto.RequestId);
            application.IsWithdrawal = true;
            application.RequestStatusId = status.Id;
            application.RequestPendingOnId = pendingOnEntity.Id;
            application.ModifiedDate = DateTime.UtcNow;
            await _jobApplicationRepository.UpdateAsync(application);
            await _uow.CommitAsync();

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
            if (request.FormCode == "DevicesForm")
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

            if (request.FormCode == "newCreateOrCancelCustomsInvoiceForm")
            {
                var res = JsonConvert.DeserializeObject<InitiateRequestDto[]>(requestSubmittedForm.SubmittedRowDataJson);
                var deserilized = PrepareForm(JsonConvert.DeserializeObject<InitiateRequestDto[]>(JsonConvert.SerializeObject(res[1].value)));


                var url = _microServicesUrls.SetAdditionalFormData + "/" + "CreateCancelCustomsInvoice" + "/" + payload.RequestId;

                var requestDetails = _restSharpContainer.SendBasicRequest<GenericGlobalResponse<bool>>(url, Method.PUT, deserilized).Result;
            }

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
            var entity = await _requestRepository.GetAsync(x => x.RequestOrder == taskDto.requestId);
            if (entity == null) throw new EntityNotFoundException(taskDto.requestId);
            //var employee = await GetEmployeeData(taskDto.userEmail);
            var pendingOnEntity =
                await _pendingOnRepository.GetAsync(pending => pending.PendingOnCode.Trim() == taskDto.pendingOnCode);

            if (pendingOnEntity == null) throw new EntityNotFoundException(taskDto.pendingOnCode);

            var action = await _actionRepository.GetAsync(x => x.ActionCode == taskDto.actionCode);

            if (action == null) throw new EntityNotFoundException(taskDto.actionCode);

            if (!string.IsNullOrEmpty(taskDto.OldBpmTaskId))
            {
                var oldTask = await _taskRepository.GetAsync(x => x.BpmTaskId == taskDto.OldBpmTaskId);
                if (oldTask != null)
                {
                    oldTask.IsCompleted = true;
                    oldTask.TakenActionId = (await _actionRepository.GetAsync(x => x.ActionCode == "COMPLETE_ATTACHMENT"))?.Id;
                    oldTask.CompletionDate = DateTime.UtcNow;
                    await _taskRepository.UpdateAsync(oldTask);
                }
            }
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
                    var message = SystemMessages.GetErrorMessage("ERR_INT_05");
                    throw new YouxelException(message);
                }
                string foremplyeeId = payload.Payload[1].value[0]["emplyeeId"];
                var numberofrequestforEmployee = await  _temporaryAssignmentInternalService.CheckOnEmpolyeeNumberOfTransfer(foremplyeeId);
                if (!numberofrequestforEmployee)
                {
                    var message = SystemMessages.GetErrorMessage("ERR_INT_05");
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
                if (createdUserDetails.EmployeeId!=emplyeeManager)
                {
                    var message = SystemMessages.GetErrorMessage("ERR_INT_05");
                    throw new YouxelException(message);
                }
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
                    //nextApproval = new Guid() // that is for testing
                });
            }
            catch (Exception e)
            {
                _logger.LogError("Error At initiating Request" + JsonConvert.SerializeObject(e.Message));
                var message = SystemMessages.GetErrorMessage("ERR_INT_05");
                throw new YouxelException(message);
            }
        }
        #region Admin Services

        public async Task<ServiceOutput> GetByIdForAdminAsync(string id)
        {
            var entity = await _requestRepository.FirstOrDefaultAsync(x => x.RequestOrder == id,
                include: src => src.Include(s => s.Service)
                    .Include(st => st.Status)
                    .Include(st => st.SubmittedForm)
                    .Include(c => c.Comments));

            if (entity == null) throw new BusinessException("ERR_Internal_031");
            var requestDto = _mapper.Map<Request, RequestDetailDto>(entity);
            var request = new ViewFormRequest
            {
                FormCode = entity.FormCode,
                Version = entity.FormVersion,
                Values = JsonConvert.DeserializeObject<List<ViewValue>>(requestDto.ViewForm.ToString())
            };

            if (entity.SubmittedForm != null)
            {
                var requestSubmittedForm = new ViewFormRequest
                {
                    FormCode = entity.AdditionalFormCode,
                    Version = entity.AdditionalFormVersion,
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

        #endregion

        #region GetPreviousRequest
        public async Task<ServiceOutput> GetPreviousRequestsForEducationAllowance(string RequestID, string UserId)
        {
            var entities = await _requestRepository.GetAllAsync(x => x.RequestOrder != RequestID && x.ServiceId == new Guid("5bb23530-e291-4206-a3e7-72541f343451")
            && x.CreatedByNameEn == UserId && x.IsCompleted == true && x.StatusId == 4);
            if (entities.Count() == 0) return new ServiceOutput();

            var list = new List<EducationAllowanceDto>();
            foreach (var item in entities)
            {
                var dependentNumber = 1;
                int? totalAmount = 0;
                var row = JsonConvert.DeserializeObject<List<SubmittedRowDataJsonDto>>(item.SubmittedRowDataJson.ToString());
                if (row[1].Value.FirstNonDefault().DependentName2 != null)
                    dependentNumber = 2;
                if (row[1].Value.FirstNonDefault().DependentName3 != null)
                    dependentNumber = 3;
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
                    AcademicYear = row[1].Value.FirstNonDefault().AcademicYear?.Text,
                    DependentNumber = dependentNumber,
                    TotalAmount = totalAmount.ToString()

                });
            }
            return GetResponse(list);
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

        /// <summary>
        ///     Get User Previous Actions
        /// </summary>
        /// <param name="userEmail"></param>
        /// <returns></returns>
        private async Task<IEnumerable<Task>> GetUserPreviousActions(string userEmail)
        {
            var userTasks = await _taskRepository.FindAllAsync(
                x => x.IsCompleted && x.TaskOnUserId == Regex.GetUserId(userEmail) && !x.IsHidden &&
                     x.TakenAction.ActionCode != Action.Reopen && x.TakenAction.ActionCode != Action.Updated && x.TakenAction.ActionCode != Action.Withdraw, include: src => src.Include(ta => ta.TakenAction));
            return userTasks;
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
            string actionCode)
        {
            var pendingOnEntity =
                await _pendingOnRepository.GetAsync(pending => pending.PendingOnCode.Trim() == "REQUESTER");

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

        private async Task<bool> UpdateRelatedRequestStatus(Service service, Request request)
        {
            try
            {
                if (service?.ServiceRequestPrefix == "TRFSCS" || service?.ServiceRequestPrefix == "IVM" || service?.ServiceRequestPrefix == "JVA")
                {
                    switch (Enum.Parse<ServiceRequestPrefix>(service?.ServiceRequestPrefix, true))
                    {
                        case ServiceRequestPrefix.TRFSCS:
                            await _adminDashboardRequestRepository.UpdateRequestStatusFromBPM(request);
                            var model = new UpdateSpecialCircumstancesTransferRequestStatusDto();
                            model.RequestOrder = request.RequestOrder;
                            model.StatusId = (int)request.StatusId;
                            await _oracleRepository.UpdateSpecialCircumstancesTransferRequestStatus(model);
                            break;
                        case ServiceRequestPrefix.IVM:
                            await _jobVaccancyRepository.UpdateRequestStatusFromBPM(request);
                            break;
                        case ServiceRequestPrefix.JVA:
                            await _jobApplicationRepository.UpdateRequestStatusFromBPM(request);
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















    }
}
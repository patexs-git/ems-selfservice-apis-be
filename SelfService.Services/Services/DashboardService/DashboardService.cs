using AutoMapper;
using LinqKit;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Newtonsoft.Json;
using RestSharp;
using SelfService.Domain.IntegrationUrls;
using SelfService.Entities.Entities;
using SelfService.Integration.Helpers.RestSharp;
using SelfService.Integration.Repositories.BpmRepository;
using SelfService.Integration.Repositories.BpmRepository.Dtos.TaskAssignee;
using SelfService.Integration.Repositories.BpmRepository.Dtos.Dashboard;
using SelfService.Integration.Repositories.UserRepository.Dtos;
using SelfService.Services.Common.Dtos;
using SelfService.Services.Services.DashboardService.Dto;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Threading;
using System.Threading.Tasks;
using Youxel.BaseServices;
using Youxel.BaseServices.Models;
using Youxel.BusinessMessages;
using Youxel.Dtos;
using Youxel.Dtos.RequestAndResponse;
using Youxel.EntityFramework;
using Youxel.Exceptions;
using SelfService.Services.Services.SelfServicesService.Dto;
using ServiceStack;
using DashboardRequestsBody = SelfService.Services.Services.DashboardService.Dto.DashboardRequestsBody;
using static SelfService.Services.Services.DashboardService.Dto.DashboardCategorizedResponse;
using static SelfService.Services.Services.DashboardService.Dto.DashboardRequestsPerTeamResponse;
using SelfService.Services.Services.RequestServices.Dto;
using SelfService.Domain.DTO.Leaves;
using Youxel.Dtos.ERPUserInfo;
using RequestSearchDto = SelfService.Services.Services.DashboardService.Dto.RequestSearchDto;
using MainServiceSummaryDto = SelfService.Services.Services.DashboardService.Dto.MainServiceSummaryDto;
using MainServiceSummaryResponseDto = SelfService.Services.Services.DashboardService.Dto.MainServiceSummaryResponseDto;
using SelfService.Integration.Repositories.AssetsRepository;
using Dapper;
using Microsoft.Data.SqlClient;
using System.Data;
using Microsoft.Extensions.Configuration;

namespace SelfService.Services.Services.DashboardService
{
    public class DashboardService : ServiceResponse, IDashboardService
    {
        private readonly MicroServicesUrls _microServicesUrls;
        private readonly IRestSharpContainer _restSharpContainer;
        private readonly IBpmRepository _bpmRepository;
        private readonly Language _language;
        private readonly ILogger _logger;
        private readonly IMapper _mapper;
        private readonly IRepository<Category, Guid> _categoryRepository;
        private readonly IRepository<Service> _serviceRepository;
        private readonly IUnitOfWork _uow;
        private readonly IRepository<Request> _requestRepository;
        private readonly IAssetsRepository _assetsRepository;
        private readonly IConfiguration _configuration;

        public DashboardService(IRepository<Request> requestRepository, IConfiguration configuration, IRepository<Service> serviceRepository, IRepository<Category, Guid> categoryRepository, IMapper mapper, MicroServicesUrls microServicesUrls, IRestSharpContainer restSharpContainer, IBpmRepository bpmRepository, ILogger<DashboardService> logger , IAssetsRepository assetsRepository)
        {
            _microServicesUrls = microServicesUrls;
            _restSharpContainer = restSharpContainer;
            _bpmRepository = bpmRepository;
            _logger = logger;
            _language = Thread.CurrentThread.CurrentCulture.TwoLetterISOLanguageName == "en"
                ? Language.En
                : Language.Ar;
            _mapper = mapper;
            this._categoryRepository = categoryRepository;
            this._serviceRepository = serviceRepository;
            _requestRepository = requestRepository;
            _assetsRepository = assetsRepository;
            _configuration = configuration;
            _language = Thread.CurrentThread.CurrentCulture.TwoLetterISOLanguageName == "en"
                ? Language.En
                : Language.Ar;
        }
        public async Task<ServiceOutput> teamCategorizedRequests(DashboardRequestsBody DatesFromTo, string userName)
        {
            var userNames = await GetTeamUserNames(userName);
            if (userNames.Count == 0)
            {
                return null;
            }
            try
            {
                //userNames.Add("diwandemoc");
                //userNames.Add("diwandemob");
                IEnumerable<Request> entity = new List<Request>();
                if (DatesFromTo.fromDate.HasValue && DatesFromTo.toDate.HasValue)
                {
                    entity = await _requestRepository.FindAllAsync(x => userNames.Contains(x.UserId)
                    && (DatesFromTo.fromDate.HasValue && DatesFromTo.toDate.HasValue) ? (x.CreatedDate >= DatesFromTo.fromDate.Value && x.CreatedDate <= DatesFromTo.toDate.Value) : false,
                   include: res => res.Include(e => e.Service).ThenInclude(c => c.Category).ThenInclude(e => e.Parent));
                }
                else
                {
                    entity = await _requestRepository.FindAllAsync(x => userNames.Contains(x.UserId),
                   include: res => res.Include(e => e.Service).ThenInclude(c => c.Category).ThenInclude(e => e.Parent));
                }

                if (entity == null) throw new BusinessException("ERR_Internal_031");
                var grouped = entity.GroupBy(c => c.Service?.Category?.ParentId).ToList();
                var output = new List<DashboardOutput>();
                foreach (var item in grouped)
                {
                    var key = item.Key;
                    var value = item.FirstOrDefault();
                    if (value.Service?.Category?.Parent != null)
                    {
                        output.Add(new DashboardOutput()
                        {
                            Count = item.Count().ToString(),
                            CategoryEn = value.Service.Category.Parent.NameEn,
                            CategoryAr = value.Service.Category.Parent.NameAr,
                            Ratio = Math.Round(((Convert.ToDouble(item.Count()) / Convert.ToDouble(entity.Count())) * 100), 2).ToString() + "%",
                        });
                    }
                }
                return GetResponse(output);
            }
            catch (Exception)
            {
                var message = SystemMessages.GetErrorMessage("ERR_Internal_031");
                return new ServiceOutput();
                //throw new YouxelException(message);
            }
        }
        public async Task<ServiceOutput> GetRequestsStatusesCounts(DashboardRequestsBody DatesFromTo, string userName)
        {
            var userNames = await GetTeamUserNames(userName);
            if (userNames.Count == 0)
            {
                return null;
            }
            try
            {
                //userNames.Add("diwandemoc");
                //userNames.Add("diwandemob");
                var output = await _requestRepository.FindAllAsync(x =>
                x.CreatedDate.Date >= DatesFromTo.fromDate && x.CreatedDate.Date <= DatesFromTo.toDate && userNames.Contains(x.UserId),
                include: src => src.Include(s => s.Status));

                //if (!output.Any())
                //{
                //    throw new YouxelException("No Data Found");
                //}
                var items = output.AsEnumerable();
                var totalItems = items.Count();
                var completed = items.Where(e => e.StatusId == 4).Count();
                var Pending = items.Where(e => e.StatusId == 2).Count();
                var Rejected = items.Where(e => e.StatusId == 5).Count();
                var Other = totalItems - (Pending + Rejected + completed);
                var result = new MainServiceSummaryResponseDto()
                {
                    Completed = completed,
                    Pending = Pending,
                    Rejected = Rejected,
                    TotalRequests = totalItems,
                    Other = Other
                };

                return GetResponse(result);
            }
            catch (Exception e)
            {

                throw new YouxelException("");
            }
        }
        public async Task<ServiceOutput> GetMyTeamRequestsWithStatus(DashboardRequestsBody DatesFromTo, string userName)
        {
            var userNames = await GetTeamUserNames(userName);
            if (userNames.Count == 0)
            {
                return null;
            }
            try
            {
                //userNames.Add("diwandemoc");
                //userNames.Add("diwandemob");
                //Returns only In Progress Requestst
                var output = await _requestRepository.FindPagedAsync(x => x.StatusId == 2
                        && x.CreatedDate.Date >= DatesFromTo.fromDate && x.CreatedDate.Date <= DatesFromTo.toDate && userNames.Contains(x.UserId)
                        , skip: 0,
                        take: 20,
                        orderBy: x => x.OrderBy(z => z.CreatedDate),
                        include: src => src.Include(s => s.Status).Include(s => s.Service).ThenInclude(c => c.Category));

                //Requested by tamer
                //output = output.OrderByDescending(r => r.CreatedDate).Skip(0).Take(20);
                var items = output.Item2.AsEnumerable();
                var result = new List<DashboardRequestsPerTeam>();

                foreach (var item in items)
                {
                    result.Add(new DashboardRequestsPerTeam()
                    {
                        RequestID = item.RequestOrder,
                        CreatedDate = item.CreatedDate.ToString(),
                        ModifiedDate = item.ModifiedDate.ToString(),
                        UserID = item.UserId,
                        StatusEn = item.Status?.NameEn,
                        StatusAr = item.Status?.NameAr,
                        RequestTypeEn = item.Service?.NameEn,
                        RequestTypeAr = item.Service?.NameAr,
                        RequestCategoryEn = item.Service?.Category?.NameEn,
                        RequestCategoryAr = item.Service?.Category?.NameAr,
                    });
                };
                return GetResponse(result);
            }
            catch (Exception e)
            {
                return new ServiceOutput();
                //throw new YouxelException("Can't Getting Datat from DB");
            }
        }

        public async Task<List<string>> GetTeamUserNames(string userId)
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
                return new List<string>();
            }

            var UsersInfo = _microServicesUrls.GetAllMyTeamInfo + $"/{Id}";

            var result2 = await _restSharpContainer.SendRequest<GenericGlobalResponse<List<UserInfoResponse>>>(UsersInfo, Method.GET, null, null, headers);

            List<string> usersNames = new List<string>();
            if (result2.Result != null && result.Result.Data != null)
            {
                foreach (var emp in result2.Result.Data)
                {
                    usersNames.Add(emp.Username);
                }
            }
            else
            {
                var message = "This user isn't manager";
                //throw new YouxelException(message);
            }

            //usersNames = usersNames.Substring(0, usersNames.Length - 1);
            return usersNames;
        }

        public async Task<ServiceOutput> GetMainCategoryServicesList(string userName)
        {
            try
            {
                var requestsBody = new DashboardUserBody()
                {
                    userID = userName,
                };

                var bpmResult = await _bpmRepository.GetMainCategoryServicesList(requestsBody);

                if (bpmResult == null)
                {
                    var message = SystemMessages.GetErrorMessage("ERR_INT_06");
                    //throw new YouxelException(message);
                }
                return GetResponse(bpmResult);
            }
            catch (Exception e)
            {
                _logger.LogError("Error At Get from Bpm RequestsCounts" + JsonConvert.SerializeObject(e.Message));
                var message = SystemMessages.GetErrorMessage("ERR_INT_05");
                //throw new YouxelException(message);
                return new ServiceOutput();
            }
        }

        public async Task<ServiceOutput> GetApprovalGroups(Guid serviceId)
        {
            try
            {
                var requestsBody = new DashboardRolesRequest()
                {
                    GUID = serviceId,
                };

                var bpmResult = await _bpmRepository.GetRolesPerService(requestsBody);

                if (bpmResult == null)
                {
                    var message = SystemMessages.GetErrorMessage("ERR_INT_06");
                    //throw new YouxelException(message);
                }
                return GetResponse(bpmResult);
            }
            catch (Exception e)
            {
                _logger.LogError("Error At Get from Bpm RequestsCounts" + JsonConvert.SerializeObject(e.Message));
                var message = SystemMessages.GetErrorMessage("ERR_INT_05");
                //throw new YouxelException(message);
                return new ServiceOutput();
            }
        }

        /// <summary>
        /// /////////////////
        /// </summary>
        /// <param name=""></param>
        /// <returns></returns>
        public async Task<ServiceOutput> GetMainDashboardStatistics(SelfService.Integration.Repositories.BpmRepository.Dtos.Dashboard.MainServiceSummaryDto input)
        {
            try
            {
                var bpmResult = await _bpmRepository.GetMainDashboardStatistics(input);

                if (bpmResult == null)
                {
                    return new ServiceOutput();
                }
                var total = 0;
                var completed = 0;
                var Pending = 0;
                var Rejected = 0;
                var Other = 0;

                for (int i = 0; i < bpmResult.VPdashboard_Output.Count; i++)
                {
                    var status = bpmResult.VPdashboard_Output[i];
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
                var result = new MainServiceSummaryResponseDto()
                {
                    Completed = completed,
                    Pending = Pending,
                    Rejected = Rejected,
                    TotalRequests = total,
                    Other = Other
                };

                return GetResponse(result);
            }
            catch (Exception)
            {
                return new ServiceOutput();
            }
        }
        public async Task<ServiceOutput> GetSubCategories(Guid CategoryId)
        {
            var query = (await _categoryRepository.FindAllAsync(x => x.ParentId == CategoryId && !x.IsDeleted && x.Services.Count > 0,
                include: src => src.Include(sb => sb.Services), orderBy: x => x.OrderBy(o => o.Order),
                disableTracking: false)).ToList();


            return GetResponse(query);
        }
        public async Task<ServiceOutput> GetServicesByCatId(Guid CategoryId)
        {
            var output = await _serviceRepository.GetAllAsync(e => e.CategoryId == CategoryId);
            var result = output.ToList();
            return GetResponse(result);
        }
        public async Task<ServiceOutput> RequestSearch(BaseParam<RequestSearchDto> input)
        {
            var limit = input.PageSize;
            var offset = --input.PageNumber * input.PageSize;
            if (_configuration["EnvironmentSS:Environment"] != "NonProduction")
            {
                
                var predicate = PredicateBuilderFunction(input.Filter);

                var query = await _requestRepository.FindPagedSelectAsync(x => new RequestResultList
                {
                    RequestId = x.Id,
                    TicketNo = x.RequestOrder,
                    CreatedDate = x.CreatedDate,
                    ModifiedDate = x.ModifiedDate,
                    ActionDate = x.Tasks.Where(a => !a.IsCompleted).Select(e => e.CreatedDate).FirstOrDefault(),
                    ServiceName = Thread.CurrentThread.CurrentCulture.TwoLetterISOLanguageName ==
                                     Language.En.ToString().ToLower()
                           ? x.Service.NameEn
                           : x.Service.NameAr,
                    DisplayServiceName = Thread.CurrentThread.CurrentCulture.TwoLetterISOLanguageName ==
                                            Language.En.ToString().ToLower()
                           ? x.Service.DisplayNameEn
                           : x.Service.DisplayNameAr,
                    RequestPendingOn = _mapper.Map<PendingOnDto>(x.RequestPendingOn),
                    StatusId = x.StatusId,
                    Requester = _mapper.Map<Employee>(x),
                    Status = _mapper.Map<Common.Dtos.StatusDto>(x.Status),
                    Service = _mapper.Map<ServiceDto>(x.Service),
                    ActiveBpmTaskId = x.Tasks.Where(a => !a.IsCompleted).Select(e => e.BpmTaskId).FirstOrDefault(),
                },
                  predicate, offset, limit, input.OrderByValue, include: src =>
                        src.Include(s => s.Service).ThenInclude(s => s.Category)
                        .ThenInclude(s => s.Parent)
                         .Include(st => st.Tasks)
                         .Include(st => st.Status)
                         .Include(st => st.RequestPendingOn));
                return GetPaginatedResponse(query.Item2, query.Item1, Convert.ToInt32(Math.Ceiling((double)query.Item1 / limit)));
            }
  
            try
            {
                var connectionString = _configuration["ConnectionStrings:SelfServiceDatabase"];
                using (var connection = new SqlConnection(connectionString))
                {

                    var lang = Thread.CurrentThread.CurrentCulture.TwoLetterISOLanguageName.ToLower();

                    var parameters = new DynamicParameters();
                    if (input.Filter.StatusId == 0)
                    {
                        parameters.Add("@otherStatus", "true");
                        input.Filter.StatusId = null;
                    }
                    else
                        parameters.Add("@otherStatus", "false");

                    parameters.Add("@statusId", input.Filter.StatusId);
                    if (input.Filter.StatusId == 4)//Approve
                        parameters.Add("@statusId2", 8);
                    else if (input.Filter.StatusId == 5)//Reject
                        parameters.Add("@statusId2", 7);
                    else
                        parameters.Add("@statusId2", input.Filter.StatusId);

                    parameters.Add("@requestId", input.Filter.RequestId);
                    parameters.Add("@employeeId", input.Filter.EmployeeId);
                    parameters.Add("@subCategoryId", input.Filter.SubCategoryId);
                    parameters.Add("@mainCategoryId", input.Filter.MainCategoryId);
                    parameters.Add("@serviceId", input.Filter.ServiceId);
                    parameters.Add("@pendingDays", input.Filter.PendingDays);
                    parameters.Add("@fromDate", input.Filter.FromDate.ToShortDateString() + " 00:00:01");
                    parameters.Add("@toDate", input.Filter.ToDate.ToShortDateString() + " 23:59:59");
                    parameters.Add("@requestPendingOnId", input.Filter.PendingOnId);
                    parameters.Add("@page", offset);
                    parameters.Add("@limit", limit);
                    parameters.Add("@lang", lang);

                    await connection.OpenAsync();
                    var sqlQuery = generateSqlQuery(input);
                    var query = await connection.QueryAsync<RequestResultList, PendingOnDto, Employee, Common.Dtos.StatusDto, RequestResultList>(sqlQuery,
                    map: (RequestResultList, RequestPendingOn, Requester, Status) =>
                    {
                        var requestEntry = RequestResultList;
                        requestEntry.RequestPendingOn = RequestPendingOn;
                        if (Requester != null)
                        {
                            Requester.Photo = _microServicesUrls.GetUserImageByMail + "/?userMail=" + Requester.Email + "&domain=" + Requester.Domain;
                            requestEntry.Requester = Requester;
                        }
                        else
                            requestEntry.Requester = new Employee();
                        requestEntry.Status = Status;
                        return requestEntry;
                    }, param: parameters, splitOn: "Id,Id,Id", commandType: CommandType.Text);
                    var sqlQueryCount = generateSqlCountQuery();
                    var countQuery = await connection.QueryAsync<Guid>(
                       sqlQueryCount, parameters,
                       commandType: CommandType.Text);
                    await connection.CloseAsync();
                    var totalCount = countQuery.Count();
                    return GetPaginatedResponse(query.ToList(), totalCount, Convert.ToInt32(Math.Ceiling((double)totalCount / limit)));
                }
            }
            catch (Exception ex)
            {
                return GetResponse(false, "ERR_INT_01", false);
            } 
        }
        private string generateSqlCountQuery()
        {
            var sqlQuery = $@"
                        SET TRANSACTION ISOLATION LEVEL READ UNCOMMITTED;
                        SELECT [t].[Id] 
                        FROM (
                            SELECT 
                            [r].[Id],
                            [r].[ServiceId],
                            [r].[ModifiedDate], 
	                        [r].[LeaveRequestId],
	                        [r].[ItRequestId],
	                        [r].[RequestPendingOnId], 
	                        [r].[StatusId], 
	                        [r].[CreatedDate]
                            FROM [Requests] AS [r]
                            WHERE 
                              ((@statusId IS NULL OR @statusId ='') OR (LOWER([r].[StatusId]) =@statusId OR LOWER([r].[StatusId]) =@statusId2) )                            
                            And ((@otherStatus IS NULL OR @otherStatus ='false') OR (LOWER([r].[StatusId]) not in (4,5,2,8,7)) )                            
	                        AND ((@requestId IS NULL OR @requestId ='') OR (LOWER([r].[RequestOrder]) LIKE '%'+LOWER(@requestId)+'%') OR (LOWER([r].[ItRequestId]) LIKE '%'+LOWER(@requestId)+'%'))
                            AND ((@serviceId IS NULL) OR [r].[ServiceId] = CAST(@serviceId AS UNIQUEIDENTIFIER))
	                        AND ((@fromDate IS NULL OR @fromDate ='') OR ([r].[CreatedDate] >= @fromDate))
	                        AND ((@toDate IS NULL OR @toDate ='') OR ([r].[CreatedDate] <= @toDate))
	                        AND ((@requestPendingOnId IS NULL) OR ([r].[RequestPendingOnId] = CAST(@requestPendingOnId AS UNIQUEIDENTIFIER)))
                        ) AS [t]
                        LEFT JOIN [Services] AS [s] ON [t].[ServiceId] = [s].[Id]
                        LEFT JOIN [Categories] AS [c] ON [s].[CategoryId] = [c].[Id]
                        WHERE
                        ((@subCategoryId IS NULL) OR [c].[Id] = CAST(@subCategoryId AS UNIQUEIDENTIFIER))
                         AND ((@mainCategoryId IS NULL) OR [c].[ParentId] = CAST(@mainCategoryId AS UNIQUEIDENTIFIER)) " +
                        "SET TRANSACTION ISOLATION LEVEL READ COMMITTED;";
            return sqlQuery;
        }
        private string generateSqlQuery(BaseParam<RequestSearchDto> filter)
        {
            var sqlQuery = $@"
                        SET TRANSACTION ISOLATION LEVEL READ UNCOMMITTED;
                        SELECT 
                        [t].[Id] as RequestId,
                        [t].[RequestOrder] as TicketNo,  
                        [t].[IsCompleted], 
                        [t].[CreatedDate], 
                        [t].[ModifiedDate],
                        [t].[StatusId],
                        (
                            SELECT TOP(1) [t0].[BpmTaskId]
                            FROM [Tasks] AS [t0]
                            WHERE [t].[Id] = [t0].[RequestId] AND [t0].[IsCompleted] = CAST(0 AS bit)
                        ) AS ActiveBpmTaskId,
                        (
                            SELECT TOP(1) [t0].[CreatedDate]
                            FROM [Tasks] AS [t0]
                            WHERE [t].[Id] = [t0].[RequestId] AND [t0].[IsCompleted] = CAST(0 AS bit)
                        ) AS ActionDate,
                        CASE
							WHEN @lang='en' THEN [s].[DisplayNameEn]
							ELSE [s].[DisplayNameAr]
						END as DisplayServiceName,
                        CASE
							WHEN @lang='en' THEN [s].[NameEn]
							ELSE [s].[NameAr]
						END as ServiceName,
                       

                        [r0].[Id] as Id, 
                        CASE
							WHEN @lang='en' THEN [r0].[NameEn]
							ELSE [r0].[NameAr]
						END as Name,                        

                        [t].[CreatedByEmpId] as Id,
                        CASE 
	                        WHEN @lang='en' THEN [t].[CreatedByNameEn]
	                        ELSE [t].[CreatedByNameAr]
                        END as Name,
                        [t].[CreatedByEmail] as Email,
                        [t].[CreatedByEmpDomain] as Domain,


                        [r1].[Id] as Id,  
                        CASE 
	                        WHEN @lang='en' THEN  [r1].[NameEn]
	                        ELSE [r1].[NameAr]
                        END as Name


                        FROM (
                            SELECT [r].[Id], 
	                        [r].[ServiceId], 
	                        [r].[RequestOrder], 
	                        [r].[RequestPendingOnId], 
	                        [r].[StatusId], 
	                        [r].[ModifiedDate], 
	                        [r].[CreatedDate], 
	                        [r].[CreatedByEmpId], 
	                        [r].[CreatedByPersonId], 
	                        [r].[CreatedByNameEn],
	                        [r].[CreatedByNameAr],
	                        [r].[CreatedByEmail],
	                        [r].[CreatedByDepartmentNameEn],
	                        [r].[CreatedByDepartmentNameAr],
	                        [r].[CreatedByJobTitleEn],
	                        [r].[CreatedByJobTitleAr],
	                        [r].[CreatedByEmpDomain],
	                        [r].[RequestedBy],
                            [r].[IsCompleted],
	                        [r].[UserId]
                            FROM [Requests] AS [r]
                            WHERE
                             ((@statusId IS NULL OR @statusId ='') OR (LOWER([r].[StatusId]) =@statusId OR LOWER([r].[StatusId]) =@statusId2) )                            
                            And ((@otherStatus IS NULL OR @otherStatus ='false') OR (LOWER([r].[StatusId]) not in (4,5,2,8,7)) )                            
	                        AND ((@requestId IS NULL OR @requestId ='') OR (LOWER([r].[RequestOrder]) LIKE '%'+LOWER(@requestId)+'%') OR (LOWER([r].[ItRequestId]) LIKE '%'+LOWER(@requestId)+'%'))
                            AND ((@serviceId IS NULL ) OR [r].[ServiceId] = CAST(@serviceId AS UNIQUEIDENTIFIER))
	                        AND ((@fromDate IS NULL OR @fromDate ='') OR ([r].[CreatedDate] >= @fromDate))
	                        AND ((@toDate IS NULL OR @toDate ='') OR ([r].[CreatedDate] <= @toDate))
	                        AND ((@requestPendingOnId IS NULL) OR ([r].[RequestPendingOnId] = CAST(@requestPendingOnId AS UNIQUEIDENTIFIER)))                      
                        ) AS [t]
                        LEFT JOIN [Services] AS [s] ON [t].[ServiceId] = [s].[Id]
                        LEFT JOIN [Categories] AS [c] ON [s].[CategoryId] = [c].[Id]
                        LEFT JOIN [RequestPendingOns] AS [r0] ON [t].[RequestPendingOnId] = [r0].[Id]
                        LEFT JOIN [RequestStatuses] AS [r1] ON [t].[StatusId] = [r1].[Id]
                        WHERE
                         ((@subCategoryId IS NULL) OR [c].[Id] = CAST(@subCategoryId AS UNIQUEIDENTIFIER))
                         AND ((@mainCategoryId IS NULL) OR [c].[ParentId] = CAST(@mainCategoryId AS UNIQUEIDENTIFIER)) ";
            if (filter.OrderByValue != null && filter.OrderByValue.Any())
                sqlQuery += @"ORDER BY " + filter.OrderByValue.FirstOrDefault().ColId + " " + filter.OrderByValue.FirstOrDefault().Sort;
            else
                sqlQuery += @"order by CreatedDate desc ";
            sqlQuery += @"  OFFSET @page ROWS FETCH NEXT @limit ROWS ONLY "
                         + "SET TRANSACTION ISOLATION LEVEL READ COMMITTED;";
            return sqlQuery;
        }



        private async System.Threading.Tasks.Task<GetTaskAssigneeResponse> GetRequestPendingOnUser(string taskId, string requesterEmail)
        {
            var employeeEmails = await _bpmRepository.GetTaskAssignee(taskId, _language, requesterEmail);
            return employeeEmails;
        }

        private static Expression<Func<Request, bool>> PredicateBuilderFunction(RequestSearchDto input)
        {
            var predicate = PredicateBuilder.New<Request>(true);

            if (!String.IsNullOrEmpty(input.RequestId))
            {
                predicate = predicate.And(x => x.RequestOrder.ToLower().Contains(input.RequestId.ToLower()));
            }
            if (input.MainCategoryId.HasValue && !input.ServiceId.HasValue)
            {
                predicate = predicate.And(x => x.Service.Category.ParentId == input.MainCategoryId);
            }
            if (input.SubCategoryId.HasValue && !input.ServiceId.HasValue)
            {
                predicate = predicate.And(x => x.Service.CategoryId == input.SubCategoryId);
            }
            if (input.ServiceId.HasValue)
            {
                predicate = predicate.And(x => x.ServiceId == input.ServiceId);
            }
            if (input.StatusId.HasValue)
            {
                if (input.StatusId.Value == 0)
                {
                    predicate = predicate.And(x => x.StatusId != 4 && x.StatusId != 5 && x.StatusId != 2 && x.StatusId != 8 && x.StatusId != 7);
                }
                else
                {
                    if (input.StatusId.Value == 4)//Approve
                    {
                        predicate = predicate.And(x => x.StatusId == 4 || x.StatusId == 8);
                    }
                    else if (input.StatusId.Value == 5)//Reject
                    {
                        predicate = predicate.And(x => x.StatusId == 5 || x.StatusId == 7);
                    }else
                    {
                        predicate = predicate.And(x => x.StatusId == input.StatusId);
                    }
                }
            }
            if (!String.IsNullOrEmpty(input.PendingOnId))
            {
                predicate = predicate.And(x => x.RequestPendingOn.PendingOnCode == input.PendingOnId);
            }
            predicate.And(x => x.CreatedDate.Date >= input.FromDate.Date);
            predicate.And(x => x.CreatedDate.Date <= input.ToDate.Date);
            return predicate;
        }



        //public async Task<ServiceOutput> GetSubCategoryChart(MainServiceSummaryDto input)
        //{
        //    var output = await _requestRepository.FindAllAsync(x => x.Service.Category.ParentId == input.MainCategoryId
        //    && x.CreatedDate.Date >= input.FromDate.Date && x.CreatedDate.Date <= input.ToDate.Date,
        //        include: src => src.Include(s => s.Service).ThenInclude(s => s.Category).ThenInclude(s => s.Parent));

        //    var items = output.ToList().GroupBy(e => e.Service.CategoryId);

        //    var list = new List<SubCategoryChart>();
        //    foreach (var item in items)
        //    {
        //        var key = item.Key;
        //        var request = item.FirstOrDefault();
        //        var value = new SubCategoryChart()
        //        {
        //            CatId = key.Value,
        //            NameAr = request.Service.Category.NameAr,
        //            NameEn = request.Service.Category.NameEn,
        //            Count = item.Count()
        //        };
        //        list.Add(value);
        //    }

        //    return GetResponse(list);
        //}

        public async Task<ServiceOutput> GetDepartmentGroupsFromKey(string key)
        {
            try
            {
                var requestsBody = new DepartmentGroupsfromKeyInput()
                {
                    key = key,
                };

                var bpmResult = await _bpmRepository.GetDepartmentGroupsfromKey(requestsBody);

                if (bpmResult == null)
                {
                    var message = SystemMessages.GetErrorMessage("ERR_INT_06");
                    throw new YouxelException(message);
                }
                return GetResponse(bpmResult);
            }
            catch (Exception e)
            {
                _logger.LogError("Error At Get from Bpm RequestsCounts" + JsonConvert.SerializeObject(e.Message));
                var message = SystemMessages.GetErrorMessage("ERR_INT_05");
                throw new YouxelException(message);
            }
        }

        public async Task<ServiceOutput> requestPerStatus(SelfService.Integration.Repositories.BpmRepository.Dtos.Dashboard.RequestSearchChartDto input)
        {
            try
            {
                var isOther = false;
                if (input.StatusId == 0)
                {
                    input.StatusId = null;
                    isOther = true;
                }
                var bpmResult = await _bpmRepository.requestPerStatus(input);

                if (bpmResult == null)
                {
                    return new ServiceOutput();
                }
                var total = 0;
                var completed = 0;
                var Pending = 0;
                var Rejected = 0;
                var Other = 0;

                for (int i = 0; i < bpmResult.VPdashboard_Output.Count; i++)
                {
                    var status = bpmResult.VPdashboard_Output[i];
                    int count = Int32.Parse(status.Count);
                    total = total + count;
                    if (status.NameEn == "In Progress")
                    {
                        Pending = count;
                    }
                    else if (status.NameEn == "Completed" || status.NameEn == "Auto Approved")
                    {
                        completed += count;
                    }
                    else if (status.NameEn == "Rejected" || status.NameEn == "Auto Rejected")
                    {
                        Rejected += count;
                    }
                    else
                    {
                        Other += count;
                    }

                }
                var result = new MainServiceSummaryResponseDto()
                {
                    Completed = isOther?0: completed,
                    Pending = isOther ? 0 : Pending,
                    Rejected = isOther ? 0 : Rejected,
                    TotalRequests = isOther ? Other : total,
                    Other = Other
                };

                return GetResponse(result);
            }
            catch (Exception)
            {
                return new ServiceOutput();
            }
        }
        public async Task<ServiceOutput> GetsubCategoryChart(SelfService.Integration.Repositories.BpmRepository.Dtos.Dashboard.RequestSearchChartDto input)
        {
            try
            {
                var bpmResult = await _bpmRepository.subCategoryChart(input);

                if (bpmResult == null)
                {
                    return new ServiceOutput();
                }

                var result = (from b in bpmResult.VPdashboard_Output
                select new Integration.Repositories.BpmRepository.Dtos.Dashboard.SubCategoryChart
                {
                    Count = b.Count,
                    NameAr = b.NameAr,
                    NameEn = b.NameEn
                }).ToList();
                

                return GetResponse(result);
            }
            catch (Exception)
            {
                return new ServiceOutput();
            }
        }
        public async Task<ServiceOutput> GetUserAssets(string userName)
        {
            try
            {
                var assetResult = await _assetsRepository.GetAssets(userName);

                if (assetResult == null)
                {
                    return new ServiceOutput();
                }

                return GetResponse(assetResult);
            }
            catch (Exception)
            {
                return new ServiceOutput();
            }
        }
    }
}

using AutoMapper;
using DocumentFormat.OpenXml.Bibliography;
using Microsoft.Extensions.Logging;
using SelfService.Domain.Abstraction;
using SelfService.Domain.IntegrationUrls;
using SelfService.Entities.Entities;
using SelfService.Integration.Helpers.RestSharp;
using SelfService.Services.Services.DependentService.Dto;
using SelfService.Integration.Repositories.DependentsIntegrationRepository;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using Youxel.BaseServices;
using Youxel.BaseServices.Models;
using Youxel.EntityFramework;
using SelfService.Domain.DTO.UserDetails;
using Youxel.Dtos;
using SelfService.Services.Services.UserServices;
using System.Linq;
using Microsoft.Data.SqlClient;
using Dapper;
using Microsoft.Extensions.Configuration;
using DocumentFormat.OpenXml.Wordprocessing;
using System.Threading;
using SelfService.Services.Services.SeizureService.Dto;
using LinqKit;
using System.Linq.Expressions;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Query;
using Youxel.Exceptions;
using MoreLinq;
using DocumentFormat.OpenXml.Math;
using DocumentFormat.OpenXml.ExtendedProperties;
using SelfService.Services.Services.RequestServices.Dto;
using SelfService.Services.Services.TasksService;
using SelfService.Services.Services.TasksService.Dto;

namespace SelfService.Services.Services.SeizureService
{
    public class SeizureService : ServiceResponse, ISeizureService
    {
        private readonly ISeizureRepository _seizureRepository;
        private readonly ISeizureRolesRepository _rolesRepository;
        private readonly ITasksService _tasksService;
        private readonly IUnitOfWork _uow;
        private readonly IMapper _mapper;
        private readonly IUserCacheService _userCacheService;
        private readonly IConfiguration _configuration;
        private readonly Language _language;

        public SeizureService(IConfiguration configuration, IUnitOfWork unitOfWork, IMapper mapper, ITasksService tasksService, IUserCacheService userCacheService)
        {
            _uow = unitOfWork;
            _mapper = mapper;
            _userCacheService = userCacheService;
            _configuration = configuration;
            _tasksService = tasksService;
            _seizureRepository = _uow.GetRepository<ISeizureRepository>();
            _rolesRepository = _uow.GetRepository<ISeizureRolesRepository>();
            _language = Thread.CurrentThread.CurrentCulture.TwoLetterISOLanguageName == "en"
               ? Language.En
               : Language.Ar;
        }
        public async Task<ServiceOutput> CheckEmployeeRole(string userName)
        {
            var query = await _rolesRepository.FirstOrDefaultAsync(a=>a.UserName == userName);
            var result = new CheckSeizureEmployeeRoleResponseDto();
            if (query == null)
                result.IsAllowed = false;
            else
            {
                result.IsAllowed = true;
                result.Role = query.SeizureRole;
            }
            return GetResponse(result);
        }

        public async Task<ServiceOutput> GetAllSeizureReportsByMonth()
        {
            var connectionString = _configuration["ConnectionStrings:SelfServiceDatabase"];
            using (var connection = new SqlConnection(connectionString))
            {
                await connection.OpenAsync();
                var result = await connection.QueryAsync<MonthlySiezureDto>(MonthlySeizureSqlQuery());
                await connection.CloseAsync();
                return GetResponse(result.ToList());
            }
        }
        public async Task<ServiceOutput> GetMonthlySeizureApprovedDDL()
        {
            var connectionString = _configuration["ConnectionStrings:SelfServiceDatabase"];
            using (var connection = new SqlConnection(connectionString))
            {
                await connection.OpenAsync();
                var query = _language == Language.En ?
                            @"SET TRANSACTION ISOLATION LEVEL READ UNCOMMITTED;
                              SELECT DATENAME(Month, CreatedDate) AS Month, Month(CreatedDate) AS MonthNo, YEAR(CreatedDate) AS Year
                              FROM SeizureRequest
                              WHERE Status = 5
                              GROUP BY  DATENAME(Month, CreatedDate), YEAR(CreatedDate),Month(CreatedDate)" :
                              @"SET TRANSACTION ISOLATION LEVEL READ UNCOMMITTED;
                                SELECT     CASE MONTH(CreatedDate)        
                                WHEN 1 THEN N'يناير'         
                                WHEN 2 THEN N'فبراير'         
                                WHEN 3 THEN N'مارس'         
                                WHEN 4 THEN N'أبريل'        
                                WHEN 5 THEN N'مايو'         
                                WHEN 6 THEN N'يونيو'        
                                WHEN 7 THEN N'يوليو'        
                                WHEN 8 THEN N'أغسطس'         
                                WHEN 9 THEN N'سبتمبر'         
                                WHEN 10 THEN N'أكتوبر'         
                                WHEN 11 THEN N'نوفمبر'         
                                WHEN 12 THEN N'ديسمبر'     
                                END AS Month, Month(CreatedDate) AS MonthNo, YEAR(CreatedDate) AS Year
                                FROM SeizureRequest
                                WHERE Status = 5
                                GROUP BY  DATENAME(Month, CreatedDate), YEAR(CreatedDate),Month(CreatedDate)";
                var result = await connection.QueryAsync<MonthlySiezureApproveDDL>(query);
                await connection.CloseAsync();
                return GetResponse(result.ToList());
            }
        }
        public async Task<bool> CheckForSeizureNotRepeatedReport(string seizureSpecialNumber)
        {
            var connectionString = _configuration["ConnectionStrings:SelfServiceDatabase"];
            using (var connection = new SqlConnection(connectionString))
            {
                await connection.OpenAsync();
                string SeizureQuery = "SET TRANSACTION ISOLATION LEVEL READ UNCOMMITTED; Select Id from SeizureRequest WHERE SeizureSpecialNumber=@SeizureSpecialNumber;";
                var result = await connection.QueryFirstOrDefaultAsync<Guid>(SeizureQuery, new { SeizureSpecialNumber = seizureSpecialNumber });
                await connection.CloseAsync();
                return (result == null || result == Guid.Empty);
            }
        }
        public async Task<ServiceOutput> CheckForSeizureSpecialNumber(string seizureNumber, string violationType)
        {

            var speicalSeizureNumber = SeizureMainViolationPrefix(violationType) + "-" + seizureNumber;
            var result = await CheckForSeizureNotRepeatedReport(speicalSeizureNumber);
            return GetResponse(result);
        }

        public async Task<ServiceOutput> UpdateReward(decimal reward, Guid seizureId, string notes)
        {
            Func<IQueryable<SeizureRequest>, IIncludableQueryable<SeizureRequest, object>> includeFunc = src =>
               src.Include(s => s.SeizureCategoryTable)
                  .Include(s => s.InsideOfficerTable).Include(s => s.OutsideOfficerTable);

            var entity = await _seizureRepository.FirstOrDefaultAsync(a => a.Id == seizureId, include: src => src.Include(s => s.InsideOfficerTable)
                    .Include(sr => sr.OutsideOfficerTable));
            if (entity == null)
                return GetResponse(null, "ERR_EMS_50", false);
            entity.UpdatedRewardsNote = notes;
            entity.TotalUpdatedReward = reward;
            entity = CalculatSeizureOfficersReward(entity, reward);
            await _seizureRepository.UpdateAsync(entity);
            return GetResponse(await _uow.CommitAsync() > 0);
        }
        

        public SeizureRequest CalculatSeizureReward(SeizureRequest seizureRequest)
        {
            seizureRequest.TotalReward = 0;
            foreach (var item in seizureRequest.SeizureCategoryTable)
            {
                switch (item.SeizureMainCategory)
                {
                    case "الحبوب المخدرة":

                        switch (item.SeizureSubCategory)
                        {
                            case "الحبوب المحتوية على باربيترونات":
                                item.Reward = item.Quantity * 0.2m;
                                seizureRequest.TotalReward += item.Reward;
                                break;

                            case "الحبوب المحتوية على إمفيتامين وكافيين حر مثل (الكبتاجون والترامادول والمدما)":
                                item.Reward = item.Quantity * 0.4m;
                                seizureRequest.TotalReward += item.Reward;
                                break;

                            case "الحبوب المهدئة والمنشطة مثل (البروزولام  والزينكس والليركا)":
                            case "الحبوب المخدرة والخاضعة للرقابة":
                                item.Reward = item.Quantity * .3m;
                                seizureRequest.TotalReward += item.Reward;
                                break;

                        }
                        break;

                    case "الخمور":

                        switch (item.SeizureSubCategory)
                        {
                            case "المسكرات حجم العبوة لا يزيد عن 1 لتر":
                            case "المسكرات حجم العبوة يزيد عن 1 لتر":
                                if (item.Quantity > 36)
                                {
                                    item.Reward = (36 * 41.667m) + ((item.Quantity - 36) * 25);
                                    seizureRequest.TotalReward += item.Reward;
                                }
                                else
                                {
                                    item.Reward = item.Quantity * 41.667m;
                                    seizureRequest.TotalReward += item.Reward;
                                }
                                break;

                            case "بيرة مسكرة حجم العبوة يزيد عن 1 لتر":
                            case "بيرة مسكرة حجم العبوة لا يزيد عن 1 لتر":
                                item.Reward = item.Quantity * 6m;
                                seizureRequest.TotalReward += item.Reward;
                                break;

                            case "حلاوة مسكرة":
                                item.Reward = item.Quantity * 100;
                                seizureRequest.TotalReward += item.Reward;
                                break;

                        }
                        break;

                    case "المخدرات":

                        switch (item.SeizureSubCategory)
                        {
                            case "أفيون":
                            case "هيرويـن":
                            case "كوكائيـن":
                            case "الشبوا":
                                if (item.Quantity > 10)
                                {
                                    item.Reward = (10 * 20000) + ((item.Quantity - 10) * 10000);
                                    seizureRequest.TotalReward += item.Reward;
                                }
                                else
                                {
                                    item.Reward = item.Quantity * 20000;
                                    seizureRequest.TotalReward += item.Reward;
                                }
                                break;
                            case "ميروانـا":
                            case "حشيش":
                            case "بذور الخشخاش":
                            case "زيت الحشيش":
                                if (item.Quantity > 25)
                                {
                                    item.Reward = (25 * 5000) + ((item.Quantity - 25) * 2500);
                                    seizureRequest.TotalReward += item.Reward;
                                }
                                else
                                {
                                    item.Reward = item.Quantity * 5000;
                                    seizureRequest.TotalReward += item.Reward;
                                }
                                break;
                        }
                        break;

                    case "المتفجرات":
                        item.Reward = item.Quantity * 50000;
                        seizureRequest.TotalReward += item.Reward;
                        break;

                    case "الغش التجاري والتهريب الجمركي":
                        if (seizureRequest.ContainProhibitedItems == "نعم" || seizureRequest.ContainProhibitedItems.ToLower() == "yes")
                        {
                            item.Reward = seizureRequest.CommercialFraudViolation * 0.2m;
                            seizureRequest.TotalReward += item.Reward;
                            break;
                        }
                        item.Reward = seizureRequest.ViolationAmount * 0.2m;
                        seizureRequest.TotalReward += item.Reward;
                        break;

                    case "مواشي مباعة":
                    case "ذهب مباع":
                    case "ممتلكات ثمينة مباعة":
                        if (seizureRequest.ContainProhibitedItems == "نعم" || seizureRequest.ContainProhibitedItems.ToLower() == "yes")
                        {
                            item.Reward = (seizureRequest.CommercialFraudViolation + item.SellingPrice) * 0.2m;
                            seizureRequest.TotalReward += item.Reward;
                            break;
                        }
                        item.Reward = (seizureRequest.ViolationAmount + item.SellingPrice) * 0.2m;
                        seizureRequest.TotalReward += item.Reward;
                        break;

                    default:
                        break;
                }
            }
            return seizureRequest;
        }
        public string SeizureMainViolationPrefix(string seizureMainViolation)
        {
            switch (seizureMainViolation)
            {
                case "مخالفة ممنوعات":
                    return "A";
                case "مخالفة غش تجاري تهريب جمركي":
                    return "B";
                default:
                    return "A";
            }
        }
        public SeizureRequest CalculatSeizureOfficersReward(SeizureRequest seizureRequest, decimal reward)
        {
            if (seizureRequest.SeizureCategory == "NonZATCAOfficersSeizure")
            {
                foreach (var item in seizureRequest.OutsideOfficerTable)
                {
                    item.Reward = (reward * 0.7m) / seizureRequest.OutsideOfficerTable.Count();
                }
                seizureRequest.PortReward = reward * .3m;
            }
            else
                switch (seizureRequest.SeizureCategory)
                {
                    case "PrimeOfficerSeizure":
                        foreach (var item in seizureRequest.InsideOfficerTable)
                        {
                            if (item.RoleInSeizure != "PrimeOfficer")
                                throw new YouxelException("can't apply this Seizure role.");
                            item.Reward = reward * 0.7m;
                            seizureRequest.PortReward = reward * 0.3m;
                            if (item.Reward > 1000000)
                                seizureRequest.CustomsFundReward = item.Reward - 1000000;
                            item.Reward -= seizureRequest.CustomsFundReward;
                            break;
                        }
                        break;
                    case "VisceraSeizure":
                        var assistantsCount = seizureRequest.InsideOfficerTable.Count(a => a.RoleInSeizure == "AssistantOfficer");
                        foreach (var item in seizureRequest.InsideOfficerTable)
                        {
                            switch (item.RoleInSeizure)
                            {
                                case "Suspicious":
                                    item.Reward = reward * 0.5m;
                                    break;
                                case "AssistantOfficer":
                                    if (reward * 0.3m / assistantsCount > 1200)
                                        item.Reward = 1200;
                                    else
                                        item.Reward = reward * 0.3m / assistantsCount;
                                    break;
                                case "XRayOfficer":
                                    item.Reward = reward * 0.2m;
                                    break;
                            }
                        }
                        if (assistantsCount == 0)
                            seizureRequest.PortReward = reward * 0.3m;
                        break;
                    case "SuspicionSeizure":
                        foreach (var item in seizureRequest.InsideOfficerTable)
                        {
                            item.Reward = reward * 0.35m;
                            if (item.Reward > 1000000)
                            {
                                seizureRequest.CustomsFundReward += item.Reward - 1000000;
                                item.Reward -= seizureRequest.CustomsFundReward;
                            }
                            break;
                        }
                        seizureRequest.PortReward = reward * 0.3m;
                        break;
                    case "TipOffSeizure":
                        foreach (var item in seizureRequest.InsideOfficerTable)
                        {
                            item.Reward = reward * 0.5m / seizureRequest.InsideOfficerTable.Count();
                            if (item.Reward > 100000)
                            {
                                seizureRequest.CustomsFundReward += item.Reward - 100000;
                                item.Reward -= seizureRequest.CustomsFundReward;
                            }
                            break;
                        }
                        if ((seizureRequest.ReasonForSeizure == "اشتباه النظام الاستخباراتي (صقر)" || seizureRequest.ReasonForSeizure == "مركز القيادة والتحكم"
                            || seizureRequest.ReasonForSeizure == "اخبارية عن طريق ادارة الإستهداف") || !seizureRequest.InsideOfficerTable.Any())
                            seizureRequest.CustomsFundReward = reward * 0.5m;
                        seizureRequest.PortReward = reward * 0.5m;
                        break;
                }
            return seizureRequest;
        }

        public async Task<ServiceOutput> GetApprovedRequestsAsync(int year, int month)
        {
            var predicate = PredicateBuilder.New<SeizureRequest>(true);

            predicate = predicate.And(e => e.CreatedDate.Year == year);
            predicate = predicate.And(e => e.CreatedDate.Month == month);
            predicate = predicate.And(e => e.status == 5);

            Func<IQueryable<SeizureRequest>, IIncludableQueryable<SeizureRequest, object>> includeFunc = src =>
              src.Include(s => s.InsideOfficerTable).Include(s => s.OutsideOfficerTable);

            var query = await _seizureRepository.FindAllAsync(predicate, include: includeFunc);
            var officers = query
                            .SelectMany(s =>
                                s.OutsideOfficerTable.Select(o => new { Officer = o.Id, RoleInSeizure = o.RoleInSeizure }))
                            .Concat(query
                                .SelectMany(s =>
                                    s.InsideOfficerTable.Select(i => new { Officer = i.Id, RoleInSeizure = i.RoleInSeizureText })))
                            .GroupBy(x => x.RoleInSeizure)
                            .Select(g => new SiezuresOfficersResultDto
                            {
                                RoleInSeizure = g.Key,
                                OfficersCount = g.Select(x => x.Officer).Distinct().Count()
                            })
                            .ToList();

            var result = new ApprovedSiezuresDto()
            {
                CommercialFrauds = query.Where(a => a.SeizureSpecialNumber?[0] == 'B').Count(),
                ForbiddenViolations = query.Where(a => a.SeizureSpecialNumber?[0] == 'A').Count(),
                ToltalRewards = query.Sum(a => a.TotalUpdatedReward),
                TasksList = query.Select(a => a.BPMActiveTask).ToList(),
                Officers = officers
            };
            return GetResponse(result);
        }

        public async Task<ServiceOutput> GetPagedAsync(BaseParam<SiezureFilterDto> filter)
        {
            var limit = filter.PageSize;
            var offset = --filter.PageNumber * filter.PageSize;
            var predicate = SiezurePredicateBuilderFunction(filter.Filter);
            Func<IQueryable<SeizureRequest>, IIncludableQueryable<SeizureRequest, object>> includeFunc = src =>
                src.Include(s => s.SeizureCategoryTable).Include(s => s.PendingOn)
                   .Include(s => s.InsideOfficerTable).Include(s => s.OutsideOfficerTable);

            var query = await _seizureRepository.FindPagedAsync(predicate, offset, limit, filter.OrderByValue, include: includeFunc);
            var result = _mapper.Map<List<SiezurePagedDto>>(query.Item2);
            return GetPaginatedResponse(result, query.Item1, Convert.ToInt32(Math.Ceiling((double)query.Item1 / limit)));
        }
        public async Task<ServiceOutput> ExecuteSeizureAction(Actions action, Guid seizureId,string userName)
        {
            var entity = await _seizureRepository.FirstOrDefaultAsync(a => a.Id == seizureId,include: a=>a.Include(a=>a.ActionsHistory));
            if (entity == null)
                return GetResponse(null, "ERR_EMS_50", false);
            switch (action)
            {
                case Actions.REJECT:
                    entity.status = 8;
                    entity.PendingOnId = Guid.Parse("CE164CCF-3CD9-4C6D-BDD6-FE5D76F2CD3D");
                    var rejectAction = new ExecuteActionDto() {
                        ActionId = Guid.Parse("77737BDA-6F80-4B06-94FE-303963E6655E"),
                        BpmTaskId = entity.BPMActiveTask,
                        IsOwner = true
                    };
                    await _tasksService.ExecuteAction(rejectAction, userName, _language);
                    break;
                case Actions.ACCEPT:
                    entity.status++;
                    entity.PendingOnId = Guid.Parse(PendingOnIdUponStatus(entity.status));
                    break;
                case Actions.SENTBACK:
                    entity.status--;
                    entity.PendingOnId = Guid.Parse(PendingOnIdUponStatus(entity.status));
                    var sentBackAction = new ExecuteActionDto()
                    {
                        ActionId = Guid.Parse("37E828B5-0B29-4E8E-B184-602D2E667334"),
                        BpmTaskId = entity.BPMActiveTask,
                        IsOwner = true
                    };
                    await _tasksService.ExecuteAction(sentBackAction, userName, _language);

                    break;
            }
            entity.ActionsHistory.Add(new SeizureRequestHistory() { Action = Enum.GetName( typeof(Actions),action), userName = userName, CreatedDate = DateTime.Now });

            await _seizureRepository.UpdateAsync(entity);
            return GetResponse(await _uow.CommitAsync() > 0);
        }
        private static Expression<Func<SeizureRequest, bool>> SiezurePredicateBuilderFunction(SiezureFilterDto filter, string email = null)
        {
            var predicate = PredicateBuilder.New<SeizureRequest>(true);

            if (!string.IsNullOrWhiteSpace(filter?.RequestId))
                predicate = predicate.And(e => e.Id.ToString()==filter.RequestId);

            if (!string.IsNullOrWhiteSpace(filter?.SeizureReport))
                predicate = predicate.And(e => e.SeizureReportNumber.Contains(filter.SeizureReport));

            if (!string.IsNullOrWhiteSpace(filter?.MainCategory))
                predicate = predicate.And(e => e.SeizureCategory.Contains(filter.MainCategory));

            if (!string.IsNullOrWhiteSpace(filter?.Port))
                predicate = predicate.And(e => e.PortName.Contains(filter.Port));
            
            if (filter?.Year != null && filter?.Year > 0)
                predicate = predicate.And(e => e.CreatedDate.Year == filter.Year);

            if (filter?.Month != null && filter?.Month > 0)
                predicate = predicate.And(e => e.CreatedDate.Month == filter.Month);
            
            if (filter?.Status != null && filter?.Status > 0)
                predicate = predicate.And(e => e.status == filter.Status);
            else
                predicate = predicate.And(e => e.status != 0);

            if (filter?.TotalReward != null && filter?.TotalReward > 0)
                predicate = predicate.And(e => e.TotalReward == filter.TotalReward || e.TotalUpdatedReward == filter.TotalReward);
            
            if (filter?.PendingOn != null && filter?.PendingOn != Guid.Empty)
                predicate = predicate.And(e => e.PendingOnId == filter.PendingOn);

            if (filter?.From != null )
                predicate = predicate.And(e => e.CreatedDate.Date >= filter.From.Value.Date);
            if (filter?.To != null )
                predicate = predicate.And(e => e.CreatedDate.Date <= filter.To.Value.Date);

          
            return predicate;
        }
        private string MonthlySeizureSqlQuery()
        {
            return @"SET TRANSACTION ISOLATION LEVEL READ UNCOMMITTED;                    
                    SELECT 
                        s.Year,
                        s.MonthNo,
                        s.Month,
                        MIN(s.Status) AS Status,
						COUNT(DISTINCT s.Id) AS RequestsCount,
                        COUNT(DISTINCT s.SeizureReportNumber) AS SeizuresCount,
                        SUM(s.TotalReward) AS TotalReward,
                        SUM(s.TotalUpdatedReward) AS TotalUpdatedReward,
                        SUM(COALESCE(i.InsideOfficersCount,0) + COALESCE(o.OutsideOfficersCount,0)) AS OfficersCount
                    FROM (
                        SELECT 
                            id,
                            YEAR(CreatedDate) AS Year,
                            MONTH(CreatedDate) AS MonthNo,
                            DATENAME(Month, CreatedDate) AS Month,
                            status,
                            SeizureReportNumber,
                            TotalReward,
                            TotalUpdatedReward
                        FROM SeizureRequest
                        WHERE Status != 0
                    ) AS s
                    LEFT JOIN (
                        SELECT SeizureRequestId, COUNT(DISTINCT IqamaNumber) AS OutsideOfficersCount
                        FROM OutsideOfficer
                        GROUP BY SeizureRequestId
                    ) AS o ON s.id = o.SeizureRequestId
                    LEFT JOIN (
                        SELECT SeizureRequestId, COUNT(DISTINCT EmployeeId) AS InsideOfficersCount
                        FROM InsideOfficer
                        GROUP BY SeizureRequestId
                    ) AS i ON s.id = i.SeizureRequestId
                    GROUP BY s.Year, s.MonthNo, s.Month
                    ORDER BY s.Year, s.MonthNo DESC ";
        }

        private string PendingOnIdUponStatus(int status)
        {
            switch (status)
            {
                case 0:
                    return "CE164CCF-3CD9-4C6D-BDD6-FE5D76F2CD3D";
                case 1:
                    return "6d22d3c3-fae0-4d2d-8d65-52d91e589967";
                case 2:
                    return "6d22d3c3-fae0-4d2d-8d65-52d91e589963";
                case 3:
                    return "6d22d3c3-fae0-4d2d-8d65-52d91e589964";
                case 4:
                    return "6d22d3c3-fae0-4d2d-8d65-52d91e589965";
                case 5:
                    return "6d22d3c3-fae0-4d2d-8d65-52d91e589966";
                case 6:
                    return "CE164CCF-3CD9-4C6D-BDD6-FE5D76F2CD3D";
                case 7:
                    return "CE164CCF-3CD9-4C6D-BDD6-FE5D76F2CD3D";
                case 8:
                    return "CE164CCF-3CD9-4C6D-BDD6-FE5D76F2CD3D";
                default:
                    break;
            }
            return "CE164CCF-3CD9-4C6D-BDD6-FE5D76F2CD3D";
        }
       
    }
}

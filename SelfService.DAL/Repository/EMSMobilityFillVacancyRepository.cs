using DocumentFormat.OpenXml.InkML;
using Microsoft.EntityFrameworkCore;
using SelfService.DAL.DataContext;
using SelfService.Domain.Abstraction;
using SelfService.Domain.DTO.EMSFillVacancy;
using SelfService.Domain.DTO.EmsReport;
using SelfService.Domain.Enum;
using SelfService.Domain.Helpers;
using SelfService.Entities.Entities;
using SelfService.Services.Services.EMSFillVacancy.Enum;
using ServiceStack;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Transactions;
using Youxel.Dtos;
using Youxel.Entities;
using Youxel.EntityFramework;

namespace SelfService.DAL.Repository
{
    public class EMSMobilityFillVacancyRepository : Repository<EMSMobilityFillVacancy>, IEMSMobilityFillVacancyRepository
    {
        private  readonly DbContext _context;
        private readonly SelfServiceDbContext _selfServiceDbContext;
        public EMSMobilityFillVacancyRepository(DbContext context, SelfServiceDbContext selfServiceDbContext) : base(context)
        {
            _context = context;
            _selfServiceDbContext = selfServiceDbContext;
        }
        public async Task<IEnumerable<EMSMobilityFillVacancy>> GetRequestsOfFillVacancy(DateTime? FromDate, DateTime? ToDate)
        {
            var requests = await FindAllAsync(x =>
            (FromDate == null || (FromDate.HasValue && x.CreatedDate.Value.Date >= FromDate.Value.Date))
              && (ToDate == null || (ToDate.HasValue && x.CreatedDate.Value.Date <= ToDate.Value.Date))
             && ServicesTypes.FilteringStatus.Contains(x.Requests.Status.StatusCode),
             include: src => src.Include(x => x.Requests).ThenInclude(x => x.Status));

            return requests;
        }
        public async Task<IEnumerable<EMSMobilityFillVacancy>> GetRequestsOfFillVacancyByFinanicalImpact(DateTime? FromDate, DateTime? ToDate)
         {
             var requests = await FindAllAsync(x =>
                (FromDate == null || (FromDate.HasValue && x.CreatedDate.Value.Date >= FromDate.Value.Date))
              && (ToDate == null || (ToDate.HasValue && x.CreatedDate.Value.Date <= ToDate.Value.Date))
                 && ServicesTypes.FilteringStatus.Contains(x.Requests.Status.StatusCode)
                 && x.HasFinancialImpact != null,
                 include: src => src.Include(x => x.Requests).ThenInclude(x => x.Status));

            return requests;
        }
        
        public async Task<List<DateTime?>> GetRequestsOfFillVacancyByYear(int FromDate, int ToDate)
        {
            var requests = await Query().Where(x => ServicesTypes.FilteringStatus.Contains(x.Requests.Status.StatusCode))
                            .Select(x => x.CreatedDate)
                            .Where(g => (String.IsNullOrEmpty(FromDate.ToString()) || g.Value.Year >= FromDate)
                               && (String.IsNullOrEmpty(ToDate.ToString()) || g.Value.Year <= ToDate))
                           .ToListAsync();

            return requests;
        }
        public List<int> GetYears()
        {
            var requests = Query().Select(x => x.CreatedDate.Value.Year).Distinct().ToList();
            return requests;
        }
        public async Task<IEnumerable<EMSMobilityFillVacancy>> GetRequestsOfFillVacancyForLog(EMSReportFillVacancyRequest dto)
        {
            var requests = await FindAllAsync(x =>
            (dto.DateFrom == null || (dto.DateFrom.HasValue && x.CreatedDate.Value.Date >= dto.DateFrom.Value.Date))
            && (dto.DateTo == null || (dto.DateTo.HasValue && x.CreatedDate.Value.Date <= dto.DateTo.Value.Date))
            && (String.IsNullOrEmpty(dto.RequestId) || x.Requests.RequestOrder.Equals(dto.RequestId))
            && (String.IsNullOrEmpty(dto.EmployeeEmail) || x.Requests.CreatedByEmail.Contains(dto.EmployeeEmail))
            && (dto.Status == null || (dto.Status != null && dto.Status.Contains(x.Requests.StatusId)))
            && x.RequestId != null,
            include: src => src
                           .Include(x => x.Requests)
                               .ThenInclude(x => x.Tasks)
                                   .ThenInclude(x => x.TakenAction)
                           .Include(x => x.Requests)
                               .ThenInclude(x => x.Tasks)
                                   .ThenInclude(x => x.RequestPendingOn)
                           .Include(x => x.Requests)
                               .ThenInclude(x => x.RequestPendingOn)
                           .Include(x => x.Requests)
                               .ThenInclude(x => x.Status));

            return requests;
        }

        public void DeattacheEntity(EMSMobilityFillVacancy enti)
        {
            _context.Entry(enti).State = EntityState.Detached;
        }

        public List<FillVacancyListDto> GetFillVacancies(FillVacancyListFilterDto filter)
        {
            try
            {
                var list = (from _jobVacancy in _selfServiceDbContext.JobVacancy.ToList()
                            join _request in _selfServiceDbContext.EMSMobilityFillVacancies.ToList()
                             on _jobVacancy.Code equals _request.VacancyCode into _groupedRequests
                            where
                            (
                               ( _groupedRequests.Count() == 0 && filter.From == null && filter.To == null && filter.Status == null) ||
                               (
                               _groupedRequests.Count() !=0
                               &&
                                _groupedRequests.All(x =>
                                x.StatusId != (int)FillVacancyStatusEnum.Closed &&
                                (
                                    (filter.From == null && filter.To == null) ||
                                    (filter.From != null && filter.To != null &&
                                    filter.From.Value.Date <= x.RequestDate.Date && filter.To.Value.Date >= x.RequestDate.Date)
                                )
                                &&
                                ((filter.Status == null || filter.Status?.Count() == 0) || 
                                (filter.Status != null && filter.Status?.Count() > 0 && 
                                    filter.Status.Contains(x.StatusId.ToString()) ))
                                )
                               )
                            )
                            && _jobVacancy.ToBeRecruited != null && _jobVacancy.ToBeRecruited.Value && (_jobVacancy.RequestStatusId == null || _jobVacancy.RequestStatusId == 1)
                            && (
                                (filter.Location == null || (filter.Location.Count() > 0 && filter.Location == _jobVacancy.LocationCode))
                                && (filter.Sector == null || (filter.Sector.Count() > 0 && filter.Sector == _jobVacancy.SectorCode))
                                && (filter.VacancyList == null || (filter.VacancyList.Count() > 0 && filter.VacancyList.Contains(_jobVacancy.Code)))
                               )
                            && (filter.SearchTxt == null || _jobVacancy.JobTitleEN.ToLower().Contains(filter.SearchTxt.ToLower()) || _jobVacancy.JobTitleAR.Contains(filter.SearchTxt))


                            select new
                            {
                                FillVacancy = (from req in _groupedRequests join _status in _selfServiceDbContext.RequestStatuses
                                               on req.StatusId equals _status.Id orderby req.CreatedDate descending 
                                               select new {Req = req, Status = _status}).Take(1),
                                               
                                Vacancy = _jobVacancy
                            }).ToList();
                List<FillVacancyListDto> requests = new List<FillVacancyListDto>();
                foreach (var req in list)
                {
                    if(req.FillVacancy.Count() > 0)
                    foreach (var fill in req.FillVacancy)
                    {
                        requests.Add(new FillVacancyListDto
                        {
                            Code = req.Vacancy.Code,
                            Title = Thread.CurrentThread.CurrentCulture.TwoLetterISOLanguageName == Language.En.ToString().ToLower() ? req.Vacancy.JobTitleEN : req.Vacancy.JobTitleAR,
                            SectorCode = req.Vacancy.SectorCode,
                            SectorEN = req.Vacancy.SectorEN,
                            SectorAR = req.Vacancy.SectorAR,
                            SectorType = req.Vacancy.SectorType,
                            LocationCode = req.Vacancy.LocationCode,
                            LocationAR = req.Vacancy.LocationAR,
                            LocationEN = req.Vacancy.LocationEN,
                            RequestOrder = fill.Req.RequestOrder,
                            StatusId = fill.Req.StatusId,
                            StatusCode = fill.Status?.StatusCode,
                            StatusEn = fill.Status?.NameEn,
                            StatusAr = fill.Status?.NameAr,
                            RequestDate = fill.Req.RequestDate
                        });
                    }
                    else
                    {
                        requests.Add(new FillVacancyListDto
                        {
                            Code = req.Vacancy.Code,
                            Title = Thread.CurrentThread.CurrentCulture.TwoLetterISOLanguageName == Language.En.ToString().ToLower() ? req.Vacancy.JobTitleEN : req.Vacancy.JobTitleAR,
                            SectorCode = req.Vacancy.SectorCode,
                            SectorEN = req.Vacancy.SectorEN,
                            SectorAR = req.Vacancy.SectorAR,
                            SectorType = req.Vacancy.SectorType,
                            LocationCode = req.Vacancy.LocationCode,
                            LocationAR = req.Vacancy.LocationAR,
                            LocationEN = req.Vacancy.LocationEN,
                            RequestOrder = null,
                            StatusId = null,
                            StatusCode = null,
                            StatusEn = null,
                            StatusAr = null,
                            RequestDate = null
                        });
                    }
                }
                return requests.OrderByDescending(x=>x.RequestDate).ToList();
            }
            catch(Exception e)
            {
                return null;
            }

        }

        public async Task<IEnumerable<EMSMobilityFillVacancy>> GetRequestsOfFillVacancyBySourceDestination(DateTime? FromDate, DateTime? ToDate)
        {
            var requests = await FindAllAsync(x =>
            (FromDate == null || (FromDate.HasValue && x.CreatedDate.Value.Date >= FromDate.Value.Date))
              && (ToDate == null || (ToDate.HasValue && x.CreatedDate.Value.Date <= ToDate.Value.Date))
             && ServicesTypes.FilteringStatus.Contains(x.Requests.Status.StatusCode) && x.EmployeeLocationCode != null,
             include: src => src.Include(x => x.Requests).ThenInclude(x => x.Status));

            return requests;
        }



        public List<FillVacancyExportDto> GetFillVacanciesForExport(FillVacancyListFilterDto filter)
        {
            try
            {
                var list = (from _jobVacancy in _selfServiceDbContext.JobVacancy.ToList()
                            join _request in _selfServiceDbContext.EMSMobilityFillVacancies.ToList()
                             on _jobVacancy.Code equals _request.VacancyCode into _groupedRequests
                            where
                            (
                               (_groupedRequests.Count() == 0 && filter.From == null && filter.To == null && filter.Status == null) ||
                               (
                               _groupedRequests.Count() != 0
                               &&
                                _groupedRequests.All(x =>
                                x.StatusId != (int)FillVacancyStatusEnum.Closed &&
                                (
                                    (filter.From == null && filter.To == null) ||
                                    (filter.From != null && filter.To != null &&
                                    filter.From.Value.Date <= x.RequestDate.Date && filter.To.Value.Date >= x.RequestDate.Date)
                                )
                                &&
                                ((filter.Status == null || filter.Status?.Count() == 0) ||
                                (filter.Status != null && filter.Status?.Count() > 0 &&
                                    filter.Status.Contains(x.StatusId.ToString())))
                                )
                               )
                            )
                            && _jobVacancy.ToBeRecruited != null && _jobVacancy.ToBeRecruited.Value && (_jobVacancy.RequestStatusId == null || _jobVacancy.RequestStatusId == 1)
                            && (
                                (filter.Location == null || (filter.Location.Count() > 0 && filter.Location == _jobVacancy.LocationCode))
                                && (filter.Sector == null || (filter.Sector.Count() > 0 && filter.Sector == _jobVacancy.SectorCode))
                                && (filter.VacancyList == null || (filter.VacancyList.Count() > 0 && filter.VacancyList.Contains(_jobVacancy.Code)))
                               )
                            && (filter.SearchTxt == null || _jobVacancy.JobTitleEN.ToLower().Contains(filter.SearchTxt.ToLower()) || _jobVacancy.JobTitleAR.Contains(filter.SearchTxt))


                            select new
                            {
                                FillVacancy = (from req in _groupedRequests
                                               join _status in _selfServiceDbContext.RequestStatuses
                                               on req.StatusId equals _status.Id
                                               orderby req.CreatedDate descending
                                               select new { Req = req, Status = _status }).Take(1),

                                Vacancy = _jobVacancy
                            }).ToList();
                List<FillVacancyExportDto> requests = new List<FillVacancyExportDto>();
                foreach (var req in list)
                {
                    if (req.FillVacancy.Count() > 0)
                        foreach (var fill in req.FillVacancy)
                        {
                            requests.Add(new FillVacancyExportDto
                            {
                                Code = req.Vacancy.Code,
                                TitleAr = req.Vacancy.JobTitleAR,
                                TitleEn = req.Vacancy.JobTitleEN ,
                                SectorEN = req.Vacancy.SectorEN,
                                SectorAR = req.Vacancy.SectorAR,
                                LocationAR = req.Vacancy.LocationAR,
                                LocationEN = req.Vacancy.LocationEN,
                                RequestOrder = fill.Req.RequestOrder,
                                StatusEn = fill.Status?.NameEn,
                                StatusAr = fill.Status?.NameAr,
                                RequestDate = fill.Req.RequestDate
                            });
                        }
                    else
                    {
                        requests.Add(new FillVacancyExportDto
                        {
                            Code = req.Vacancy.Code,
                            TitleAr = req.Vacancy.JobTitleAR,
                            TitleEn = req.Vacancy.JobTitleEN,
                            SectorEN = req.Vacancy.SectorEN,
                            SectorAR = req.Vacancy.SectorAR,
                            LocationAR = req.Vacancy.LocationAR,
                            LocationEN = req.Vacancy.LocationEN,
                            RequestOrder = null,
                            StatusEn = null,
                            StatusAr = null,
                            RequestDate = null
                        });
                    }
                }
                return requests.OrderByDescending(x => x.RequestDate).ToList();
            }
            catch (Exception e)
            {
                return null;
            }

        }
    }
}

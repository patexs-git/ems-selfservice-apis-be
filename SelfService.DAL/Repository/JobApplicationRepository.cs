using Microsoft.EntityFrameworkCore;
using MoreLinq;
using SelfService.DAL.DataContext;
using SelfService.Domain.Abstraction;
using SelfService.Domain.DTO.AppsInHandoverRequestDto;
using SelfService.Domain.DTO.JobApplication;
using SelfService.Domain.DTO.LiveDashboardDto;
using SelfService.Domain.DTO.OverviewDashboardDto;
using SelfService.Domain.Enum;
using SelfService.Entities.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Dynamic.Core;
using System.Threading.Tasks;
using Youxel.EntityFramework;
using Youxel.Helpers.Regex;

namespace SelfService.DAL.Repository
{
    public class JobApplicationRepository : Repository<JobApplication>, IJobApplicationRepository
    {
        private readonly DbContext _dbContext;
        private SelfServiceDbContext _selfServiceDbContext;
        public JobApplicationRepository(DbContext dbContext, SelfServiceDbContext selfServiceDbContext) : base(dbContext)
        {
            _dbContext = dbContext;
            _selfServiceDbContext = selfServiceDbContext;
        }
        public async System.Threading.Tasks.Task UpdateApplicationsAfterRecruiterScreening(SelectedAndUnselectedJobApplicationsFromRecruiterDto dto)
        {
            var applications = _dbContext.Set<JobApplication>().Where(a => a.JobVacancyRequestOrder == dto.JobVacancyRequestOrder)
                .Include(a => a.JobVacancy).AsQueryable();

            if (applications.Any() && applications.FirstOrDefault().JobVacancy.Assessment == true)
                applications.Where(a => dto.SelectedApplicationIds.Contains(a.Id)).ForEach(a =>
                {
                    a.IsRecruiterSelected = true;
                    a.IsAssessmentDone = false;
                });
            else
                applications.Where(a => dto.SelectedApplicationIds.Contains(a.Id)).ForEach(a => a.IsRecruiterSelected = true);
            applications.Where(a => a.IsRecruiterSelected != true && !dto.SelectedApplicationIds.Contains(a.Id))
                .ForEach(a => a.IsRecruiterSelected = false);
            foreach (var app in dto.UnselectedApplications)
            {
                var application = await applications.FirstOrDefaultAsync(a => a.Id == app.ApplicationId);
                if (application == null) continue;

                application.RecruiterReasoneForNotChoosing = app.ReasoneForUnselected;
            }

            _dbContext.Set<JobApplication>().UpdateRange(applications);
        }

        public async System.Threading.Tasks.Task UpdateRequestFromBPM(Request request)
        {
            if (request == null)
                return;

            var jobApplicationRequest = await _dbContext.Set<JobApplication>().FirstOrDefaultAsync(c => c.RequestId == request.Id);
            if (jobApplicationRequest == null)
                return;

            // Update Status & RequestPendingOn
            jobApplicationRequest.RequestStatusId = request.StatusId;
            jobApplicationRequest.RequestPendingOnId = request.RequestPendingOnId;
            jobApplicationRequest.ModifiedDate = DateTime.Now;

            _dbContext.Set<JobApplication>().Update(jobApplicationRequest);
        }

        public async System.Threading.Tasks.Task UpdateRequestStatusFromBPM(Request request)
        {
            if (request == null)
                return;

            var jobApplicationRequest = await _dbContext.Set<JobApplication>().FirstOrDefaultAsync(c => c.RequestId == request.Id);
            if (jobApplicationRequest == null)
                return;

            jobApplicationRequest.RequestStatusId = request.StatusId;
            jobApplicationRequest.ModifiedDate = DateTime.Now;

            _dbContext.Set<JobApplication>().Update(jobApplicationRequest);
        }

        public async Task<(int, List<JobApplication>)> GetEmployeeApplicationJobVacanciesForRecruiterScreening(JobVacancyApplicationsForRecruiterScreeningFilterDto filterEntity)
        {
            var query = _selfServiceDbContext.JobApplication.Where(a => a.JobVacancyRequestOrder == filterEntity.JobVacancyRequestOrder
                 && a.IsRecruiterSelected != true && !a.IsWithdrawal && a.RequestStatusId != (int)Status.Rejected && a.IsClear != false)
                .AsQueryable().AsNoTracking();

            switch (filterEntity.TotalScoresSortType)
            {
                case Domain.Enum.SortType.ASC: query = query.OrderBy(a => a.InternalJobScoring + a.SpecialCaseScoring).ThenBy(a => a.TieBreakScoring); break;
                case Domain.Enum.SortType.DESC: query = query.OrderByDescending(a => a.InternalJobScoring + a.SpecialCaseScoring).ThenByDescending(a => a.TieBreakScoring); break;
            }

            if (!string.IsNullOrEmpty(filterEntity.EmployeeEmail))
                query = query.Where(a => Regex.GetUserId(filterEntity.EmployeeEmail).ToLower() == a.CreatedByUserId.ToLower());

            if (!string.IsNullOrEmpty(filterEntity.LocationId))
                query = query.Where(a => a.LocationId == filterEntity.LocationId);

            if (!string.IsNullOrEmpty(filterEntity.JobTitelId))
                query = query.Where(a => a.JobCode == filterEntity.JobTitelId);

            if (filterEntity.Score != null && filterEntity.Score?.From != null && filterEntity.Score?.To != null)
                query = query.Where(a => a.InternalJobScoring + a.SpecialCaseScoring >= filterEntity.Score.From &&
                    a.InternalJobScoring + a.SpecialCaseScoring < filterEntity.Score.To);

            return (query.Count(), await query.Skip(filterEntity.Skip).Take(filterEntity.Take).ToListAsync());
        }

        public async Task<List<JobApplication>> GetEmployeeApplicationJobVacanciesForRecruiterSettingInterview(JobVacancyApplicationsForRecruiterSettingInterviewFilterDto filter)
        {
            var query = _selfServiceDbContext.JobApplication.Where(a => a.JobVacancyRequestOrder == filter.JobVacancyRequestOrder
                && a.IsRecruiterSelected == true && !a.IsWithdrawal && a.RequestStatusId != (int)Status.Rejected && a.IsClear != false)
               .AsQueryable().AsNoTracking();

            switch (filter.TotalScoresSortType)
            {
                case Domain.Enum.SortType.ASC: query = query.OrderBy(a => a.InternalJobScoring + a.SpecialCaseScoring).ThenBy(a => a.TieBreakScoring); break;
                case Domain.Enum.SortType.DESC: query = query.OrderByDescending(a => a.InternalJobScoring + a.SpecialCaseScoring).ThenByDescending(a => a.TieBreakScoring); break;
            }

            query = query.Include(a => a.JobApplicationInterview)
                .Include(a => a.JobVacancy).ThenInclude(jv => jv.EmployeesJobVacancies);
            return await query.ToListAsync();
        }

        public async Task<JobApplication> GetInterviewAndAssessmentResults(Guid id)
        {
            var query = _selfServiceDbContext.JobApplication.Where(a => a.Id == id).AsQueryable().AsNoTracking();
            query = query.Include(a => a.JobVacancy).ThenInclude(jv => jv.EmployeesJobVacancies)
                .Include(a => a.JobApplicationInterviewResults).Include(a => a.JobApplicationAssessmentResults);

            return await query.FirstOrDefaultAsync();
        }

        public async Task<List<JobApplication>> GetjobVacancyApplicationsOrderByNewRank(string jobVacancyRequestOrder)
        {
            var query = _selfServiceDbContext.JobApplication.Where(a => a.JobVacancyRequestOrder == jobVacancyRequestOrder
                && a.IsRecruiterSelected == true && a.RequestStatusId != (int)Status.Rejected && a.NewRank != null)
               .OrderBy(a => a.NewRank).AsQueryable().AsNoTracking();

            query = query.Include(a => a.JobVacancy).ThenInclude(jv => jv.EmployeesJobVacancies);
            return await query.ToListAsync();
        }

        public async Task<JobApplication> GetFirstJobApplication(string jobVacancyRequestOrder)
        {
            var query = _selfServiceDbContext.JobApplication.Where(a => a.JobVacancyRequestOrder == jobVacancyRequestOrder
               && a.IsRecruiterSelected == true && a.RequestStatusId != (int)Status.Rejected && a.NewRank != null)
              .OrderBy(a => a.NewRank).AsQueryable();

            return await query.FirstOrDefaultAsync();
        }

        public async Task<List<JobApplication>> GetjobVacancyApplicationsForExportation(string jobVacancyRequestOrder)
        {
            var query = _selfServiceDbContext.JobApplication.Where(a => a.JobVacancyRequestOrder == jobVacancyRequestOrder
               && a.IsRecruiterSelected == true && !a.IsWithdrawal && a.RequestStatusId != (int)Status.Rejected)
              .OrderBy(a => a.NewRank).AsQueryable().AsNoTracking();

            query = query.Include(a => a.EmployeeProfile).ThenInclude(jv => jv.EmployeesJobVacancies);
            return await query.ToListAsync();
        }

        #region Custom Export
        public async Task<List<dynamic>> CustomHandoveExpor(CustomExcelReportAppsInHandoverRequest customeExportHandoveRequest)
        {
            //string quertString = "new {";
            //int i = 0;
            //foreach (var item in customeExportHandoveRequest.dataCustomeLst)
            //{
            //    i += 1;
            //    if (i < customeExportHandoveRequest.dataCustomeLst.Count())
            //    {
            //        quertString += item + ",";
            //    }
            //    else quertString += item;
            //}
            //quertString += "}";
            string quertString = "new {" + string.Join(",", customeExportHandoveRequest.dataCustomeLst) + "}";
            var JobAppCustomList = _selfServiceDbContext.JobApplication.Where(x =>
           ((!customeExportHandoveRequest.Position.Any() || (customeExportHandoveRequest.Position.Contains(x.JobVacancy.JobTitleEN) || customeExportHandoveRequest.Position.Contains(x.JobVacancy.JobTitleAR))) &&
            (!customeExportHandoveRequest.Location.Any() || (customeExportHandoveRequest.Location.Contains(x.JobVacancy.LocationEN) || customeExportHandoveRequest.Location.Contains(x.JobVacancy.LocationAR))) &&
            (!customeExportHandoveRequest.SectorDeputyShip.Any() || (customeExportHandoveRequest.SectorDeputyShip.Contains(x.JobVacancy.SectorEN) || customeExportHandoveRequest.SectorDeputyShip.Contains(x.JobVacancy.SectorAR))))
            && x.IsApplicationAccepted == true &&
            (!customeExportHandoveRequest.DateOfHandoverFrom.HasValue || x.HandoverDate.Value.Date >= customeExportHandoveRequest.DateOfHandoverFrom.Value.Date) &&
            (!customeExportHandoveRequest.DateOfHandoverTo.HasValue || x.HandoverDate.Value.Date <= customeExportHandoveRequest.DateOfHandoverTo.Value.Date)
            ).Select(quertString).ToDynamicList();

            //if (customeExportHandoveRequest.Position.Any())
            //    JobAppCustomList = JobAppCustomList.Where(item =>item.JobVacancy!=null || ( customeExportHandoveRequest.Position.Contains(item.JobVacancy.JobTitleEN)
            //        || customeExportHandoveRequest.Position.Contains(item.JobVacancy.JobTitleAR))).ToDynamicList();

            //if (!string.IsNullOrWhiteSpace(customeExportHandoveRequest.Location))
            //    JobAppCustomList = JobAppCustomList.Where(item => customeExportHandoveRequest.Location.Contains(item.JobVacancy.LocationEN)
            //    || customeExportHandoveRequest.Location.Contains(item.JobVacancy.LocationAR)).ToDynamicList();

            //if (!string.IsNullOrWhiteSpace(customeExportHandoveRequest.SectorDeputyShip))
            //    JobAppCustomList = JobAppCustomList.Where(item => customeExportHandoveRequest.SectorDeputyShip.Contains(item.JobVacancy.SectorEN)
            //    || customeExportHandoveRequest.SectorDeputyShip.Contains(item.JobVacancy.SectorAR)).ToDynamicList();

            return JobAppCustomList;
        }

        public async Task<List<dynamic>> CustomAppNumberExport(CustomExcelNumberOfApplicationsRequest customeExportAppNumberRequest)
        {
            string quertString = "new {" + string.Join(",", customeExportAppNumberRequest.dataCustomeLst) + "}";
            var JobAppCustomList = _selfServiceDbContext.JobApplication.Where(x =>
                    (customeExportAppNumberRequest.ApplicationDateFrom == null || (x.CreatedDate.Value.Date >= customeExportAppNumberRequest.ApplicationDateFrom.Value.Date)) &&
                    (customeExportAppNumberRequest.ApplicationDateTo == null || (x.CreatedDate.Value.Date <= customeExportAppNumberRequest.ApplicationDateTo.Value.Date)) &&
                    (customeExportAppNumberRequest.PositionList == null || !customeExportAppNumberRequest.PositionList.Any() || customeExportAppNumberRequest.PositionList.Contains(x.JobVacancy.Code)) &&
                    (customeExportAppNumberRequest.LocationList == null || !customeExportAppNumberRequest.LocationList.Any() || customeExportAppNumberRequest.LocationList.Contains(x.JobVacancy.SectorCode))


            ).Select(quertString).ToDynamicList();




            return JobAppCustomList;
        }

        public async Task<List<dynamic>> CustomAppAvgInZatcaExport(CustomExcelAppAvgTimeOfServiceInZatcaRequest customeExportAppAvgTimeOfServiceInZatcaRequest)
        {
            string quertString = "new {" + string.Join(",", customeExportAppAvgTimeOfServiceInZatcaRequest.dataCustomeLst) + "}";
            var JobAppCustomList = _selfServiceDbContext.JobApplication.Where(x => (customeExportAppAvgTimeOfServiceInZatcaRequest.ApplicationDateFrom == null || (x.CreatedDate.Value.Date >= customeExportAppAvgTimeOfServiceInZatcaRequest.ApplicationDateFrom.Value.Date)) &&
                   (customeExportAppAvgTimeOfServiceInZatcaRequest.ApplicationDateTo == null || (x.CreatedDate.Value.Date <= customeExportAppAvgTimeOfServiceInZatcaRequest.ApplicationDateTo.Value.Date)) &&
                   (customeExportAppAvgTimeOfServiceInZatcaRequest.PositionList == null || !customeExportAppAvgTimeOfServiceInZatcaRequest.PositionList.Any() || customeExportAppAvgTimeOfServiceInZatcaRequest.PositionList.Contains(x.JobVacancy.Code)) &&
                   (customeExportAppAvgTimeOfServiceInZatcaRequest.LocationList == null || !customeExportAppAvgTimeOfServiceInZatcaRequest.LocationList.Any() || customeExportAppAvgTimeOfServiceInZatcaRequest.LocationList.Contains(x.JobVacancy.LocationCode))

            ).Select(quertString).ToDynamicList();

            return JobAppCustomList;

        }

        public async Task<List<dynamic>> CustomAppAvgYearsOfExperienceExport(CustomExcelAppAvgYearsOfExperienceRequest customeExportAppAvgYearsOfExperienceRequest)
        {
            string quertString = "new {" + string.Join(",", customeExportAppAvgYearsOfExperienceRequest.dataCustomeLst) + "}";
            var JobAppCustomList = _selfServiceDbContext.JobApplication.Where(x => (customeExportAppAvgYearsOfExperienceRequest.ApplicationDateFrom == null || (x.CreatedDate.Value.Date >= customeExportAppAvgYearsOfExperienceRequest.ApplicationDateFrom.Value.Date)) &&
                   (customeExportAppAvgYearsOfExperienceRequest.ApplicationDateTo == null || (x.CreatedDate.Value.Date <= customeExportAppAvgYearsOfExperienceRequest.ApplicationDateTo.Value.Date)) &&
                   (customeExportAppAvgYearsOfExperienceRequest.PositionList == null || !customeExportAppAvgYearsOfExperienceRequest.PositionList.Any() || customeExportAppAvgYearsOfExperienceRequest.PositionList.Contains(x.JobVacancy.Code)) &&
                   (customeExportAppAvgYearsOfExperienceRequest.LocationList == null || !customeExportAppAvgYearsOfExperienceRequest.LocationList.Any() || customeExportAppAvgYearsOfExperienceRequest.LocationList.Contains(x.JobVacancy.LocationCode))

            ).Select(quertString).ToDynamicList();

            return JobAppCustomList;

        }

        public async Task<List<dynamic>> CustomAverageTimeOfClosingPositionsExport(CustomExcelAverageTimeOfClosingPositionsRequest customExportAvgTimeOfClosingPositionsRequest)
        {
            string quertString = "new {" + string.Join(",", customExportAvgTimeOfClosingPositionsRequest.dataCustomeLst) + "}";
            var JobAppCustomList = _selfServiceDbContext.JobApplication.Where(x => (customExportAvgTimeOfClosingPositionsRequest.ClosingDateFrom == null || (x.JobVacancy.ClosingDate.Value.Date >= customExportAvgTimeOfClosingPositionsRequest.ClosingDateFrom.Value.Date)) &&
                   (customExportAvgTimeOfClosingPositionsRequest.ClosingDateTo == null || (x.JobVacancy.ClosingDate.Value.Date <= customExportAvgTimeOfClosingPositionsRequest.ClosingDateTo.Value.Date)) &&
                   (customExportAvgTimeOfClosingPositionsRequest.PositionList == null || !customExportAvgTimeOfClosingPositionsRequest.PositionList.Any() || customExportAvgTimeOfClosingPositionsRequest.PositionList.Contains(x.JobVacancy.Code)) &&
                   (customExportAvgTimeOfClosingPositionsRequest.LocationList == null || !customExportAvgTimeOfClosingPositionsRequest.LocationList.Any() || customExportAvgTimeOfClosingPositionsRequest.LocationList.Contains(x.JobVacancy.LocationCode)) &&
                   (x.JobVacancy.RequestStatusId == (int)SelfService.Domain.Enum.Status.Closed || x.JobVacancy.RequestStatusId == (int)SelfService.Domain.Enum.Status.Completed)

            ).Select(quertString).ToDynamicList();

            return JobAppCustomList;

        }

        public async Task<List<dynamic>> CustomExportAllNumberOfPositionsFilledUsingJobPosting(CustomExcelNumberOfPositionsFilledUsingJobPostingRequest customExcelNumOfPosFilledJobPostingRequest)
        {
            string quertString = "new {" + string.Join(",", customExcelNumOfPosFilledJobPostingRequest.dataCustomeLst) + "}";
            var JobAppCustomList = _selfServiceDbContext.JobApplication.Where(x => x.IsApplicationAccepted == true && (customExcelNumOfPosFilledJobPostingRequest.EffectiveDateFrom == null || (x.CreatedDate.Value.Date >= customExcelNumOfPosFilledJobPostingRequest.EffectiveDateFrom.Value.Date)) &&
                   (customExcelNumOfPosFilledJobPostingRequest.EffectiveDateTo == null || (x.CreatedDate.Value.Date <= customExcelNumOfPosFilledJobPostingRequest.EffectiveDateTo.Value.Date)) &&//change effctive date to close date
                   (customExcelNumOfPosFilledJobPostingRequest.PositionList == null || !customExcelNumOfPosFilledJobPostingRequest.PositionList.Any() || customExcelNumOfPosFilledJobPostingRequest.PositionList.Contains(x.JobVacancy.Code)) &&
                   (customExcelNumOfPosFilledJobPostingRequest.LocationList == null || !customExcelNumOfPosFilledJobPostingRequest.LocationList.Any() || customExcelNumOfPosFilledJobPostingRequest.LocationList.Contains(x.JobVacancy.LocationCode)) &&
                   (x.JobVacancy.RequestStatusId == (int)SelfService.Domain.Enum.Status.Completed)
            ).Select(quertString).ToDynamicList();

            return JobAppCustomList;

        }

        public async Task<List<dynamic>> CustumExportAllTotalNumberOfAppPerCurrentSector(CustomExcelNumOfApplPerCurrentSectorRequest customExcelNumOfApplPerCurrentSectorRequest)
        {
            string quertString = "new {" + string.Join(",", customExcelNumOfApplPerCurrentSectorRequest.dataCustomeLst) + "}";
            var JobAppCustomList = _selfServiceDbContext.JobApplication.Where(x => (customExcelNumOfApplPerCurrentSectorRequest.ApplicationDateFrom == null || (x.CreatedDate.Value.Date >= customExcelNumOfApplPerCurrentSectorRequest.ApplicationDateFrom.Value.Date)) &&
                    (customExcelNumOfApplPerCurrentSectorRequest.ApplicationDateTo == null || (x.CreatedDate.Value.Date <= customExcelNumOfApplPerCurrentSectorRequest.ApplicationDateTo.Value.Date)) &&
                    (customExcelNumOfApplPerCurrentSectorRequest.PositionList == null || !customExcelNumOfApplPerCurrentSectorRequest.PositionList.Any() || customExcelNumOfApplPerCurrentSectorRequest.PositionList.Contains(x.JobVacancy.Code)) &&
                   (customExcelNumOfApplPerCurrentSectorRequest.LocationList == null || !customExcelNumOfApplPerCurrentSectorRequest.LocationList.Any() || customExcelNumOfApplPerCurrentSectorRequest.LocationList.Contains(x.JobVacancy.LocationCode)) &&
                   (x.SectorId == x.JobVacancy.SectorCode)
            ).Select(quertString).ToDynamicList();

            return JobAppCustomList;

        }

        public async Task<List<dynamic>> CustumExportAllTotalNumberOfAppPerCurrentLocation(CustomExcelNumOfApplPerCurrentLocationRequest customExcelNumOfApplPerCurrentLocationRequest)
        {
            string quertString = "new {" + string.Join(",", customExcelNumOfApplPerCurrentLocationRequest.dataCustomeLst) + "}";
            var JobAppCustomList = _selfServiceDbContext.JobApplication.Where(x => (customExcelNumOfApplPerCurrentLocationRequest.ApplicationDateFrom == null || (x.CreatedDate.Value.Date >= customExcelNumOfApplPerCurrentLocationRequest.ApplicationDateFrom.Value.Date)) &&
                   (customExcelNumOfApplPerCurrentLocationRequest.ApplicationDateTo == null || (x.CreatedDate.Value.Date <= customExcelNumOfApplPerCurrentLocationRequest.ApplicationDateTo.Value.Date)) &&
                   (customExcelNumOfApplPerCurrentLocationRequest.PositionList == null || !customExcelNumOfApplPerCurrentLocationRequest.PositionList.Any() || customExcelNumOfApplPerCurrentLocationRequest.PositionList.Contains(x.JobVacancy.Code)) &&
                   (customExcelNumOfApplPerCurrentLocationRequest.LocationList == null || !customExcelNumOfApplPerCurrentLocationRequest.LocationList.Any() || customExcelNumOfApplPerCurrentLocationRequest.LocationList.Contains(x.JobVacancy.LocationCode)) &&
                   (x.LocationId == x.JobVacancy.LocationCode)
                   ).Select(quertString).ToDynamicList();

            return JobAppCustomList;

        }

        public async Task<List<dynamic>> CustumExportAllTotalNumberOfAppPerFutureSector(CustomExcelNumOfApplPerFutureSectorRequest customExcelNumOfApplPerFutureSectorRequest)
        {
            string quertString = "new {" + string.Join(",", customExcelNumOfApplPerFutureSectorRequest.dataCustomeLst) + "}";
            var JobAppCustomList = _selfServiceDbContext.JobApplication.Where(x => (customExcelNumOfApplPerFutureSectorRequest.ApplicationDateFrom == null || (x.CreatedDate.Value.Date >= customExcelNumOfApplPerFutureSectorRequest.ApplicationDateFrom.Value.Date)) &&
                   (customExcelNumOfApplPerFutureSectorRequest.ApplicationDateTo == null || (x.CreatedDate.Value.Date <= customExcelNumOfApplPerFutureSectorRequest.ApplicationDateTo.Value.Date)) &&
                   (customExcelNumOfApplPerFutureSectorRequest.PositionList == null || !customExcelNumOfApplPerFutureSectorRequest.PositionList.Any() || customExcelNumOfApplPerFutureSectorRequest.PositionList.Contains(x.JobVacancy.Code)) &&
                   (customExcelNumOfApplPerFutureSectorRequest.LocationList == null || !customExcelNumOfApplPerFutureSectorRequest.LocationList.Any() || customExcelNumOfApplPerFutureSectorRequest.LocationList.Contains(x.JobVacancy.LocationCode)) &&
                   (x.SectorId != x.JobVacancy.SectorCode)
            ).Select(quertString).ToDynamicList();

            return JobAppCustomList;

        }

        public async Task<List<dynamic>> CustumExportAllTotalNumberOfAppPerFutureLocation(CustomExcelNumOfApplPerFutureLocationRequest customExcelNumOfApplPerFutureLocationRequest)
        {
            string quertString = "new {" + string.Join(",", customExcelNumOfApplPerFutureLocationRequest.dataCustomeLst) + "}";
            var JobAppCustomList = _selfServiceDbContext.JobApplication.Where(x => (customExcelNumOfApplPerFutureLocationRequest.ApplicationDateFrom == null || (x.CreatedDate.Value.Date >= customExcelNumOfApplPerFutureLocationRequest.ApplicationDateFrom.Value.Date)) &&
                   (customExcelNumOfApplPerFutureLocationRequest.ApplicationDateTo == null || (x.CreatedDate.Value.Date <= customExcelNumOfApplPerFutureLocationRequest.ApplicationDateTo.Value.Date)) &&
                   (customExcelNumOfApplPerFutureLocationRequest.PositionList == null || !customExcelNumOfApplPerFutureLocationRequest.PositionList.Any() || customExcelNumOfApplPerFutureLocationRequest.PositionList.Contains(x.JobVacancy.Code)) &&
                   (customExcelNumOfApplPerFutureLocationRequest.LocationList == null || !customExcelNumOfApplPerFutureLocationRequest.LocationList.Any() || customExcelNumOfApplPerFutureLocationRequest.LocationList.Contains(x.JobVacancy.LocationCode)) &&
                   (x.LocationId != x.JobVacancy.LocationCode)
            ).Select(quertString).ToDynamicList();

            return JobAppCustomList;

        }

        public async Task<List<dynamic>> CustumExportNumOfAppRejectedByCurrentManager(CustomExcelNumOfAppRejectedByCurrentManagerRequest customExcelNumOfAppRejectedByCurrentManagerRequest)
        {
            string quertString = "new {" + string.Join(",", customExcelNumOfAppRejectedByCurrentManagerRequest.dataCustomeLst) + "}";
            var JobAppCustomList = _selfServiceDbContext.JobApplication.Where(x => (customExcelNumOfAppRejectedByCurrentManagerRequest.ApplicationDateFrom == null || (x.CreatedDate.Value.Date >= customExcelNumOfAppRejectedByCurrentManagerRequest.ApplicationDateFrom.Value.Date)) &&
                   (customExcelNumOfAppRejectedByCurrentManagerRequest.ApplicationDateTo == null || (x.CreatedDate.Value.Date <= customExcelNumOfAppRejectedByCurrentManagerRequest.ApplicationDateTo.Value.Date)) &&
                   (customExcelNumOfAppRejectedByCurrentManagerRequest.PositionList == null || !customExcelNumOfAppRejectedByCurrentManagerRequest.PositionList.Any() || customExcelNumOfAppRejectedByCurrentManagerRequest.PositionList.Contains(x.JobVacancy.Code)) &&
                   (customExcelNumOfAppRejectedByCurrentManagerRequest.LocationList == null || !customExcelNumOfAppRejectedByCurrentManagerRequest.LocationList.Any() || customExcelNumOfAppRejectedByCurrentManagerRequest.LocationList.Contains(x.JobVacancy.LocationCode)) &&
                   (x.RequestStatusId == (int)SelfService.Domain.Enum.Status.Rejected && x.RequestPendingOn.PendingOnCode == SelfService.Domain.Enum.PendingOn.DIRECTMANAGER)

            ).Select(quertString).ToDynamicList();

            return JobAppCustomList;

        }

        public async Task<List<dynamic>> CustumExportNumOfRejectedAppByBusiness(CustomExcelNumOfRejectedAppByBusinessRequest customExcelNumOfRejectedAppByBusinessRequest)
        {
            string quertString = "new {" + string.Join(",", customExcelNumOfRejectedAppByBusinessRequest.dataCustomeLst) + "}";
            var JobAppCustomList = _selfServiceDbContext.JobApplication.Where(x => (customExcelNumOfRejectedAppByBusinessRequest.ApplicationDateFrom == null || (x.CreatedDate.Value.Date >= customExcelNumOfRejectedAppByBusinessRequest.ApplicationDateFrom.Value.Date)) &&
                   (customExcelNumOfRejectedAppByBusinessRequest.ApplicationDateTo == null || (x.CreatedDate.Value.Date <= customExcelNumOfRejectedAppByBusinessRequest.ApplicationDateTo.Value.Date)) &&
                   (customExcelNumOfRejectedAppByBusinessRequest.PositionList == null || !customExcelNumOfRejectedAppByBusinessRequest.PositionList.Any() || customExcelNumOfRejectedAppByBusinessRequest.PositionList.Contains(x.JobVacancy.Code)) &&
                   (customExcelNumOfRejectedAppByBusinessRequest.LocationList == null || !customExcelNumOfRejectedAppByBusinessRequest.LocationList.Any() || customExcelNumOfRejectedAppByBusinessRequest.LocationList.Contains(x.JobVacancy.LocationCode)) &&
                   (x.RequestStatusId == (int)SelfService.Domain.Enum.Status.Rejected && x.RequestPendingOn.PendingOnCode == SelfService.Domain.Enum.PendingOn.HiringManager)

            ).Select(quertString).ToDynamicList();

            return JobAppCustomList;

        }
        public async Task<List<dynamic>> CustomJobApplicationsExportForHiringManager(CustomExportJobApplicationsRequest customExcelJobApplicationsRequest)
        {
            var emp = _selfServiceDbContext.EmployeeProfile.Where(x => x.EmployeeEmail == customExcelJobApplicationsRequest.UserEmail).FirstOrDefault();

            string quertString = "new {" + string.Join(",", customExcelJobApplicationsRequest.dataCustomeLst) + "}";
            var JobAppCustomList = _selfServiceDbContext.JobApplication.Where(x =>
                   (x.JobVacancy.SectorCode != null && emp.SectorCode != null && x.JobVacancy.SectorCode == emp.SectorCode) && // end sector condition 
               ((x.JobVacancy.GeneralDepartmentCode != null && emp.GeneralDepartmentCode != null && x.JobVacancy.GeneralDepartmentCode == emp.GeneralDepartmentCode) ||
               (x.JobVacancy.GeneralDepartmentCode == null && emp.GeneralDepartmentCode == null) ||
               (x.JobVacancy.GeneralDepartmentCode != null && emp.GeneralDepartmentCode == null)) &&  //end general department conditions

               ((x.JobVacancy.DepartmentCode != null && emp.DepartmentCode != null && x.JobVacancy.DepartmentCode == emp.DepartmentCode) ||
               (x.JobVacancy.DepartmentCode == null && emp.DepartmentCode == null) ||
               (x.JobVacancy.DepartmentCode != null && emp.DepartmentCode == null)) &&  //end department condition

               ((x.JobVacancy.DevisionCode != null && emp.DevisionCode != null && x.JobVacancy.DevisionCode == emp.DevisionCode) ||
               (x.JobVacancy.DevisionCode == null && emp.DevisionCode == null) ||
               (x.JobVacancy.DevisionCode != null && emp.DevisionCode == null)) && // end devision condition

               ((x.JobVacancy.SectionCode != null && emp.SectionCode != null && x.JobVacancy.SectionCode == emp.SectionCode) ||
               (x.JobVacancy.SectionCode == null && emp.SectionCode == null) ||
               (x.JobVacancy.SectionCode != null && emp.SectionCode == null)) && // end section condition
              ((x.JobVacancy.UnitCode != null && emp.UnitCode != null && x.JobVacancy.UnitCode == emp.UnitCode) ||
              (x.JobVacancy.UnitCode == null && emp.UnitCode == null) ||
              (x.JobVacancy.UnitCode != null && emp.UnitCode == null)) // end unit condition and 6 levels 

            && (!customExcelJobApplicationsRequest.DateOfApplicationFrom.HasValue || x.CreatedDate.Value.Date >= customExcelJobApplicationsRequest.DateOfApplicationFrom.Value.Date) &&
                   (!customExcelJobApplicationsRequest.DateOfApplicationTo.HasValue || x.CreatedDate.Value.Date <= customExcelJobApplicationsRequest.DateOfApplicationTo.Value.Date) &&

                   (!customExcelJobApplicationsRequest.Position.Any() || (customExcelJobApplicationsRequest.Position.Contains(x.JobVacancy.JobTitleEN) || customExcelJobApplicationsRequest.Position.Contains(x.JobVacancy.JobTitleAR))) &&
                   (!customExcelJobApplicationsRequest.Location.Any() || (customExcelJobApplicationsRequest.Location.Contains(x.JobVacancy.LocationEN) || customExcelJobApplicationsRequest.Location.Contains(x.JobVacancy.LocationAR)))

            ).Select(quertString).ToDynamicList();

            return JobAppCustomList;

        }
        public async Task<List<dynamic>> CustomJobApplicationsExportForHRBP(CustomExportJobApplicationsRequest customExcelJobApplicationsRequest)
        {
            var emp = _selfServiceDbContext.EmployeeProfile.Where(x => x.EmployeeEmail == customExcelJobApplicationsRequest.UserEmail).FirstOrDefault();

            string quertString = "new {" + string.Join(",", customExcelJobApplicationsRequest.dataCustomeLst) + "}";
            var JobAppCustomList = _selfServiceDbContext.JobApplication.Where(x =>
                   (x.JobVacancy.SectorCode != null && emp.SectorCode != null && x.JobVacancy.SectorCode == emp.SectorCode) && // end sector condition 
               ((x.JobVacancy.GeneralDepartmentCode != null && emp.GeneralDepartmentCode != null && x.JobVacancy.GeneralDepartmentCode == emp.GeneralDepartmentCode) ||
               (x.JobVacancy.GeneralDepartmentCode == null && emp.GeneralDepartmentCode == null) ||
               (x.JobVacancy.GeneralDepartmentCode != null && emp.GeneralDepartmentCode == null)) &&  //end general department conditions

               ((x.JobVacancy.DepartmentCode != null && emp.DepartmentCode != null && x.JobVacancy.DepartmentCode == emp.DepartmentCode) ||
               (x.JobVacancy.DepartmentCode == null && emp.DepartmentCode == null) ||
               (x.JobVacancy.DepartmentCode != null && emp.DepartmentCode == null)) &&  //end department condition

               ((x.JobVacancy.DevisionCode != null && emp.DevisionCode != null && x.JobVacancy.DevisionCode == emp.DevisionCode) ||
               (x.JobVacancy.DevisionCode == null && emp.DevisionCode == null) ||
               (x.JobVacancy.DevisionCode != null && emp.DevisionCode == null)) && // end devision condition

               ((x.JobVacancy.SectionCode != null && emp.SectionCode != null && x.JobVacancy.SectionCode == emp.SectionCode) ||
               (x.JobVacancy.SectionCode == null && emp.SectionCode == null) ||
               (x.JobVacancy.SectionCode != null && emp.SectionCode == null)) && // end section condition
              ((x.JobVacancy.UnitCode != null && emp.UnitCode != null && x.JobVacancy.UnitCode == emp.UnitCode) ||
              (x.JobVacancy.UnitCode == null && emp.UnitCode == null) ||
              (x.JobVacancy.UnitCode != null && emp.UnitCode == null)) // end unit condition and 6 levels 

            && (!customExcelJobApplicationsRequest.DateOfApplicationFrom.HasValue || x.CreatedDate.Value.Date >= customExcelJobApplicationsRequest.DateOfApplicationFrom.Value.Date) &&
                   (!customExcelJobApplicationsRequest.DateOfApplicationTo.HasValue || x.CreatedDate.Value.Date <= customExcelJobApplicationsRequest.DateOfApplicationTo.Value.Date) &&

                   (!customExcelJobApplicationsRequest.Position.Any() || (customExcelJobApplicationsRequest.Position.Contains(x.JobVacancy.JobTitleEN) || customExcelJobApplicationsRequest.Position.Contains(x.JobVacancy.JobTitleAR))) &&
                   (!customExcelJobApplicationsRequest.Location.Any() || (customExcelJobApplicationsRequest.Location.Contains(x.JobVacancy.LocationEN) || customExcelJobApplicationsRequest.Location.Contains(x.JobVacancy.LocationAR)))

            ).Select(quertString).ToDynamicList();

            return JobAppCustomList;

        }
        public async Task<List<dynamic>> CustomJobApplicationsExportForRecruiter(CustomExportJobApplicationsRequest customExcelJobApplicationsRequest)
        {
            var emp = _selfServiceDbContext.EmployeeProfile.Where(x => x.EmployeeEmail == customExcelJobApplicationsRequest.UserEmail).FirstOrDefault();

            string quertString = "new {" + string.Join(",", customExcelJobApplicationsRequest.dataCustomeLst) + "}";
            var JobAppCustomList = _selfServiceDbContext.JobApplication.Where(x =>
                   (x.JobVacancy.SectorCode != null && emp.SectorCode != null && x.JobVacancy.SectorCode == emp.SectorCode) && // end sector condition 
               ((x.JobVacancy.GeneralDepartmentCode != null && emp.GeneralDepartmentCode != null && x.JobVacancy.GeneralDepartmentCode == emp.GeneralDepartmentCode) ||
               (x.JobVacancy.GeneralDepartmentCode == null && emp.GeneralDepartmentCode == null) ||
               (x.JobVacancy.GeneralDepartmentCode != null && emp.GeneralDepartmentCode == null)) &&  //end general department conditions

               ((x.JobVacancy.DepartmentCode != null && emp.DepartmentCode != null && x.JobVacancy.DepartmentCode == emp.DepartmentCode) ||
               (x.JobVacancy.DepartmentCode == null && emp.DepartmentCode == null) ||
               (x.JobVacancy.DepartmentCode != null && emp.DepartmentCode == null)) &&  //end department condition

               ((x.JobVacancy.DevisionCode != null && emp.DevisionCode != null && x.JobVacancy.DevisionCode == emp.DevisionCode) ||
               (x.JobVacancy.DevisionCode == null && emp.DevisionCode == null) ||
               (x.JobVacancy.DevisionCode != null && emp.DevisionCode == null)) && // end devision condition

               ((x.JobVacancy.SectionCode != null && emp.SectionCode != null && x.JobVacancy.SectionCode == emp.SectionCode) ||
               (x.JobVacancy.SectionCode == null && emp.SectionCode == null) ||
               (x.JobVacancy.SectionCode != null && emp.SectionCode == null)) && // end section condition
              ((x.JobVacancy.UnitCode != null && emp.UnitCode != null && x.JobVacancy.UnitCode == emp.UnitCode) ||
              (x.JobVacancy.UnitCode == null && emp.UnitCode == null) ||
              (x.JobVacancy.UnitCode != null && emp.UnitCode == null)) // end unit condition and 6 levels 

            && (!customExcelJobApplicationsRequest.DateOfApplicationFrom.HasValue || x.CreatedDate.Value.Date >= customExcelJobApplicationsRequest.DateOfApplicationFrom.Value.Date) &&
                   (!customExcelJobApplicationsRequest.DateOfApplicationTo.HasValue || x.CreatedDate.Value.Date <= customExcelJobApplicationsRequest.DateOfApplicationTo.Value.Date) &&

                   (!customExcelJobApplicationsRequest.Position.Any() || (customExcelJobApplicationsRequest.Position.Contains(x.JobVacancy.JobTitleEN) || customExcelJobApplicationsRequest.Position.Contains(x.JobVacancy.JobTitleAR))) &&
                   (!customExcelJobApplicationsRequest.Location.Any() || (customExcelJobApplicationsRequest.Location.Contains(x.JobVacancy.LocationEN) || customExcelJobApplicationsRequest.Location.Contains(x.JobVacancy.LocationAR)))

            ).Select(quertString).ToDynamicList();

            return JobAppCustomList;

        }
        public async Task<List<dynamic>> CustomJobApplicationsExportForGMOfHiringManager(CustomExportJobApplicationsRequest customExcelJobApplicationsRequest)
        {
            var emp = _selfServiceDbContext.EmployeeProfile.Where(x => x.EmployeeEmail == customExcelJobApplicationsRequest.UserEmail).FirstOrDefault();

            string quertString = "new {" + string.Join(",", customExcelJobApplicationsRequest.dataCustomeLst) + "}";
            var JobAppCustomList = _selfServiceDbContext.JobApplication.Where(x =>
                   (x.JobVacancy.SectorCode != null && emp.SectorCode != null && x.JobVacancy.SectorCode == emp.SectorCode) && // end sector condition 
               ((x.JobVacancy.GeneralDepartmentCode != null && emp.GeneralDepartmentCode != null && x.JobVacancy.GeneralDepartmentCode == emp.GeneralDepartmentCode) ||
               (x.JobVacancy.GeneralDepartmentCode == null && emp.GeneralDepartmentCode == null) ||
               (x.JobVacancy.GeneralDepartmentCode != null && emp.GeneralDepartmentCode == null)) &&  //end general department conditions

               ((x.JobVacancy.DepartmentCode != null && emp.DepartmentCode != null && x.JobVacancy.DepartmentCode == emp.DepartmentCode) ||
               (x.JobVacancy.DepartmentCode == null && emp.DepartmentCode == null) ||
               (x.JobVacancy.DepartmentCode != null && emp.DepartmentCode == null)) &&  //end department condition

               ((x.JobVacancy.DevisionCode != null && emp.DevisionCode != null && x.JobVacancy.DevisionCode == emp.DevisionCode) ||
               (x.JobVacancy.DevisionCode == null && emp.DevisionCode == null) ||
               (x.JobVacancy.DevisionCode != null && emp.DevisionCode == null)) && // end devision condition

               ((x.JobVacancy.SectionCode != null && emp.SectionCode != null && x.JobVacancy.SectionCode == emp.SectionCode) ||
               (x.JobVacancy.SectionCode == null && emp.SectionCode == null) ||
               (x.JobVacancy.SectionCode != null && emp.SectionCode == null)) && // end section condition
              ((x.JobVacancy.UnitCode != null && emp.UnitCode != null && x.JobVacancy.UnitCode == emp.UnitCode) ||
              (x.JobVacancy.UnitCode == null && emp.UnitCode == null) ||
              (x.JobVacancy.UnitCode != null && emp.UnitCode == null)) // end unit condition and 6 levels 

            && (!customExcelJobApplicationsRequest.DateOfApplicationFrom.HasValue || x.CreatedDate.Value.Date >= customExcelJobApplicationsRequest.DateOfApplicationFrom.Value.Date) &&
                   (!customExcelJobApplicationsRequest.DateOfApplicationTo.HasValue || x.CreatedDate.Value.Date <= customExcelJobApplicationsRequest.DateOfApplicationTo.Value.Date) &&

                   (!customExcelJobApplicationsRequest.Position.Any() || (customExcelJobApplicationsRequest.Position.Contains(x.JobVacancy.JobTitleEN) || customExcelJobApplicationsRequest.Position.Contains(x.JobVacancy.JobTitleAR))) &&
                   (!customExcelJobApplicationsRequest.Location.Any() || (customExcelJobApplicationsRequest.Location.Contains(x.JobVacancy.LocationEN) || customExcelJobApplicationsRequest.Location.Contains(x.JobVacancy.LocationAR)))

            ).Select(quertString).ToDynamicList();

            return JobAppCustomList;

        }
        public async Task<List<dynamic>> CustomJobApplicationsExportForDeputyGovernorOfHiringManager(CustomExportJobApplicationsRequest customExcelJobApplicationsRequest)
        {
            var emp = _selfServiceDbContext.EmployeeProfile.Where(x => x.EmployeeEmail == customExcelJobApplicationsRequest.UserEmail).FirstOrDefault();

            string quertString = "new {" + string.Join(",", customExcelJobApplicationsRequest.dataCustomeLst) + "}";
            var JobAppCustomList = _selfServiceDbContext.JobApplication.Where(x =>
                   (x.JobVacancy.SectorCode != null && emp.SectorCode != null && x.JobVacancy.SectorCode == emp.SectorCode) && // end sector condition 
               ((x.JobVacancy.GeneralDepartmentCode != null && emp.GeneralDepartmentCode != null && x.JobVacancy.GeneralDepartmentCode == emp.GeneralDepartmentCode) ||
               (x.JobVacancy.GeneralDepartmentCode == null && emp.GeneralDepartmentCode == null) ||
               (x.JobVacancy.GeneralDepartmentCode != null && emp.GeneralDepartmentCode == null)) &&  //end general department conditions

               ((x.JobVacancy.DepartmentCode != null && emp.DepartmentCode != null && x.JobVacancy.DepartmentCode == emp.DepartmentCode) ||
               (x.JobVacancy.DepartmentCode == null && emp.DepartmentCode == null) ||
               (x.JobVacancy.DepartmentCode != null && emp.DepartmentCode == null)) &&  //end department condition

               ((x.JobVacancy.DevisionCode != null && emp.DevisionCode != null && x.JobVacancy.DevisionCode == emp.DevisionCode) ||
               (x.JobVacancy.DevisionCode == null && emp.DevisionCode == null) ||
               (x.JobVacancy.DevisionCode != null && emp.DevisionCode == null)) && // end devision condition

               ((x.JobVacancy.SectionCode != null && emp.SectionCode != null && x.JobVacancy.SectionCode == emp.SectionCode) ||
               (x.JobVacancy.SectionCode == null && emp.SectionCode == null) ||
               (x.JobVacancy.SectionCode != null && emp.SectionCode == null)) && // end section condition
              ((x.JobVacancy.UnitCode != null && emp.UnitCode != null && x.JobVacancy.UnitCode == emp.UnitCode) ||
              (x.JobVacancy.UnitCode == null && emp.UnitCode == null) ||
              (x.JobVacancy.UnitCode != null && emp.UnitCode == null)) // end unit condition and 6 levels 

            && (!customExcelJobApplicationsRequest.DateOfApplicationFrom.HasValue || x.CreatedDate.Value.Date >= customExcelJobApplicationsRequest.DateOfApplicationFrom.Value.Date) &&
                   (!customExcelJobApplicationsRequest.DateOfApplicationTo.HasValue || x.CreatedDate.Value.Date <= customExcelJobApplicationsRequest.DateOfApplicationTo.Value.Date) &&

                   (!customExcelJobApplicationsRequest.Position.Any() || (customExcelJobApplicationsRequest.Position.Contains(x.JobVacancy.JobTitleEN) || customExcelJobApplicationsRequest.Position.Contains(x.JobVacancy.JobTitleAR))) &&
                   (!customExcelJobApplicationsRequest.Location.Any() || (customExcelJobApplicationsRequest.Location.Contains(x.JobVacancy.LocationEN) || customExcelJobApplicationsRequest.Location.Contains(x.JobVacancy.LocationAR)))

            ).Select(quertString).ToDynamicList();

            return JobAppCustomList;

        }
        public async Task<List<dynamic>> CustomAppsInCurrentManagerApprovalStageExportForHRBP(CustomExportAppsInCurrentManagerApprovalStageRequest customExcelAppsInCurrentManagerApprovalStageRequest)
        {
            var emp = _selfServiceDbContext.EmployeeProfile.Where(x => x.EmployeeEmail == customExcelAppsInCurrentManagerApprovalStageRequest.UserEmail).FirstOrDefault();

            string quertString = "new {" + string.Join(",", customExcelAppsInCurrentManagerApprovalStageRequest.dataCustomeLst) + "}";
            var JobAppCustomList = _selfServiceDbContext.JobApplication.Where(x =>
                   x.RequestPendingOn.PendingOnCode == PendingOn.DIRECTMANAGER &&
                   (x.JobVacancy.SectorCode != null && emp.SectorCode != null && x.JobVacancy.SectorCode == emp.SectorCode) && // end sector condition 
               ((x.JobVacancy.GeneralDepartmentCode != null && emp.GeneralDepartmentCode != null && x.JobVacancy.GeneralDepartmentCode == emp.GeneralDepartmentCode) ||
               (x.JobVacancy.GeneralDepartmentCode == null && emp.GeneralDepartmentCode == null) ||
               (x.JobVacancy.GeneralDepartmentCode != null && emp.GeneralDepartmentCode == null)) &&  //end general department conditions

               ((x.JobVacancy.DepartmentCode != null && emp.DepartmentCode != null && x.JobVacancy.DepartmentCode == emp.DepartmentCode) ||
               (x.JobVacancy.DepartmentCode == null && emp.DepartmentCode == null) ||
               (x.JobVacancy.DepartmentCode != null && emp.DepartmentCode == null)) &&  //end department condition

               ((x.JobVacancy.DevisionCode != null && emp.DevisionCode != null && x.JobVacancy.DevisionCode == emp.DevisionCode) ||
               (x.JobVacancy.DevisionCode == null && emp.DevisionCode == null) ||
               (x.JobVacancy.DevisionCode != null && emp.DevisionCode == null)) && // end devision condition

               ((x.JobVacancy.SectionCode != null && emp.SectionCode != null && x.JobVacancy.SectionCode == emp.SectionCode) ||
               (x.JobVacancy.SectionCode == null && emp.SectionCode == null) ||
               (x.JobVacancy.SectionCode != null && emp.SectionCode == null)) && // end section condition
              ((x.JobVacancy.UnitCode != null && emp.UnitCode != null && x.JobVacancy.UnitCode == emp.UnitCode) ||
              (x.JobVacancy.UnitCode == null && emp.UnitCode == null) ||
              (x.JobVacancy.UnitCode != null && emp.UnitCode == null)) // end unit condition and 6 levels 

            && (!customExcelAppsInCurrentManagerApprovalStageRequest.DateOfApplicationFrom.HasValue || x.CreatedDate.Value.Date >= customExcelAppsInCurrentManagerApprovalStageRequest.DateOfApplicationFrom.Value.Date) &&
                   (!customExcelAppsInCurrentManagerApprovalStageRequest.DateOfApplicationTo.HasValue || x.CreatedDate.Value.Date <= customExcelAppsInCurrentManagerApprovalStageRequest.DateOfApplicationTo.Value.Date) &&

                   (!customExcelAppsInCurrentManagerApprovalStageRequest.Position.Any() || (customExcelAppsInCurrentManagerApprovalStageRequest.Position.Contains(x.JobVacancy.JobTitleEN) || customExcelAppsInCurrentManagerApprovalStageRequest.Position.Contains(x.JobVacancy.JobTitleAR))) &&
                   (!customExcelAppsInCurrentManagerApprovalStageRequest.Location.Any() || (customExcelAppsInCurrentManagerApprovalStageRequest.Location.Contains(x.JobVacancy.LocationEN) || customExcelAppsInCurrentManagerApprovalStageRequest.Location.Contains(x.JobVacancy.LocationAR)))

            ).Select(quertString).ToDynamicList();

            return JobAppCustomList;

        }

        public async Task<List<dynamic>> CustomExportAppsInInterviewStageExportForRecruiter(CustomExportRecruitersNameAppsInInterviewStageRequest customExcelRecruitersNameAppsInInterviewStageRequest)
        {
            var emp = _selfServiceDbContext.EmployeeProfile.Where(x => x.EmployeeEmail == customExcelRecruitersNameAppsInInterviewStageRequest.UserEmail).FirstOrDefault();
            string quertString = "new {" + string.Join(",", customExcelRecruitersNameAppsInInterviewStageRequest.dataCustomeLst) + "}";
            var JobAppCustomList = _selfServiceDbContext.JobApplication.Where(x =>
            (x.JobVacancy.RequestPendingOn.PendingOnCode == PendingOn.Recruiter && x.JobVacancy.Interview.HasValue && x.JobVacancy.Interview.Value && x.JobApplicationInterview != null) &&
                   //(!customExcelRecruitersNameAppsInInterviewStageRequest.DateOfInitaitingProcessFrom.HasValue || x.CreatedDate.Value.Date >= customExcelRecruitersNameAppsInInterviewStageRequest.DateOfInitaitingProcessFrom.Value.Date) &&
                   //  (!customExcelRecruitersNameAppsInInterviewStageRequest.DateOfInitaitingProcessTo.HasValue || x.CreatedDate.Value.Date <= customExcelRecruitersNameAppsInInterviewStageRequest.DateOfInitaitingProcessTo.Value.Date) &&
                   (x.JobVacancy.SectorCode != null && emp.SectorCode != null && x.JobVacancy.SectorCode == emp.SectorCode) && // end sector condition 
               ((x.JobVacancy.GeneralDepartmentCode != null && emp.GeneralDepartmentCode != null && x.JobVacancy.GeneralDepartmentCode == emp.GeneralDepartmentCode) ||
               (x.JobVacancy.GeneralDepartmentCode == null && emp.GeneralDepartmentCode == null) ||
               (x.JobVacancy.GeneralDepartmentCode != null && emp.GeneralDepartmentCode == null)) &&  //end general department conditions

               ((x.JobVacancy.DepartmentCode != null && emp.DepartmentCode != null && x.JobVacancy.DepartmentCode == emp.DepartmentCode) ||
               (x.JobVacancy.DepartmentCode == null && emp.DepartmentCode == null) ||
               (x.JobVacancy.DepartmentCode != null && emp.DepartmentCode == null)) &&  //end department condition

               ((x.JobVacancy.DevisionCode != null && emp.DevisionCode != null && x.JobVacancy.DevisionCode == emp.DevisionCode) ||
               (x.JobVacancy.DevisionCode == null && emp.DevisionCode == null) ||
               (x.JobVacancy.DevisionCode != null && emp.DevisionCode == null)) && // end devision condition

               ((x.JobVacancy.SectionCode != null && emp.SectionCode != null && x.JobVacancy.SectionCode == emp.SectionCode) ||
               (x.JobVacancy.SectionCode == null && emp.SectionCode == null) ||
               (x.JobVacancy.SectionCode != null && emp.SectionCode == null)) && // end section condition
              ((x.JobVacancy.UnitCode != null && emp.UnitCode != null && x.JobVacancy.UnitCode == emp.UnitCode) ||
              (x.JobVacancy.UnitCode == null && emp.UnitCode == null) ||
              (x.JobVacancy.UnitCode != null && emp.UnitCode == null)) // end unit condition and 6 levels 

           && (!customExcelRecruitersNameAppsInInterviewStageRequest.Position.Any() || (customExcelRecruitersNameAppsInInterviewStageRequest.Position.Contains(x.JobVacancy.JobTitleEN) || customExcelRecruitersNameAppsInInterviewStageRequest.Position.Contains(x.JobVacancy.JobTitleAR))) &&
                   (!customExcelRecruitersNameAppsInInterviewStageRequest.Location.Any() || (customExcelRecruitersNameAppsInInterviewStageRequest.Location.Contains(x.JobVacancy.LocationEN) || customExcelRecruitersNameAppsInInterviewStageRequest.Location.Contains(x.JobVacancy.LocationAR))) &&
                   (!customExcelRecruitersNameAppsInInterviewStageRequest.SectorDeputyShip.Any() || (customExcelRecruitersNameAppsInInterviewStageRequest.SectorDeputyShip.Contains(x.JobVacancy.SectorEN) || customExcelRecruitersNameAppsInInterviewStageRequest.SectorDeputyShip.Contains(x.JobVacancy.SectorAR)))

            ).Select(quertString).ToDynamicList();

            return JobAppCustomList;

        }
        public async Task<List<dynamic>> CustomAppsInAssessmentStageExportForHiringManager(CustomExportAppsInAssessmentStageRequest customExcelAppsInAssessmentStageRequest)
        {
            var emp = _selfServiceDbContext.EmployeeProfile.Where(x => x.EmployeeEmail == customExcelAppsInAssessmentStageRequest.UserEmail).FirstOrDefault();
            string quertString = "new {" + string.Join(",", customExcelAppsInAssessmentStageRequest.dataCustomeLst) + "}";
            var JobAppCustomList = _selfServiceDbContext.JobApplication.Where(x =>
            (x.JobVacancy.RequestPendingOn.PendingOnCode == PendingOn.Recruiter && x.JobVacancy.Assessment.HasValue && x.JobVacancy.Assessment.Value) &&
                   //(!customExcelRecruitersNameAppsInInterviewStageRequest.DateOfInitaitingProcessFrom.HasValue || x.CreatedDate.Value.Date >= customExcelRecruitersNameAppsInInterviewStageRequest.DateOfInitaitingProcessFrom.Value.Date) &&
                   //(!customExcelRecruitersNameAppsInInterviewStageRequest.DateOfInitaitingProcessTo.HasValue || x.CreatedDate.Value.Date <= customExcelRecruitersNameAppsInInterviewStageRequest.DateOfInitaitingProcessTo.Value.Date) &&
                   (x.JobVacancy.SectorCode != null && emp.SectorCode != null && x.JobVacancy.SectorCode == emp.SectorCode) && // end sector condition 
               ((x.JobVacancy.GeneralDepartmentCode != null && emp.GeneralDepartmentCode != null && x.JobVacancy.GeneralDepartmentCode == emp.GeneralDepartmentCode) ||
               (x.JobVacancy.GeneralDepartmentCode == null && emp.GeneralDepartmentCode == null) ||
               (x.JobVacancy.GeneralDepartmentCode != null && emp.GeneralDepartmentCode == null)) &&  //end general department conditions

               ((x.JobVacancy.DepartmentCode != null && emp.DepartmentCode != null && x.JobVacancy.DepartmentCode == emp.DepartmentCode) ||
               (x.JobVacancy.DepartmentCode == null && emp.DepartmentCode == null) ||
               (x.JobVacancy.DepartmentCode != null && emp.DepartmentCode == null)) &&  //end department condition

               ((x.JobVacancy.DevisionCode != null && emp.DevisionCode != null && x.JobVacancy.DevisionCode == emp.DevisionCode) ||
               (x.JobVacancy.DevisionCode == null && emp.DevisionCode == null) ||
               (x.JobVacancy.DevisionCode != null && emp.DevisionCode == null)) && // end devision condition

               ((x.JobVacancy.SectionCode != null && emp.SectionCode != null && x.JobVacancy.SectionCode == emp.SectionCode) ||
               (x.JobVacancy.SectionCode == null && emp.SectionCode == null) ||
               (x.JobVacancy.SectionCode != null && emp.SectionCode == null)) && // end section condition
              ((x.JobVacancy.UnitCode != null && emp.UnitCode != null && x.JobVacancy.UnitCode == emp.UnitCode) ||
              (x.JobVacancy.UnitCode == null && emp.UnitCode == null) ||
              (x.JobVacancy.UnitCode != null && emp.UnitCode == null)) // end unit condition and 6 levels 

           && (!customExcelAppsInAssessmentStageRequest.Position.Any() || (customExcelAppsInAssessmentStageRequest.Position.Contains(x.JobVacancy.JobTitleEN) || customExcelAppsInAssessmentStageRequest.Position.Contains(x.JobVacancy.JobTitleAR))) &&
                   (!customExcelAppsInAssessmentStageRequest.Location.Any() || (customExcelAppsInAssessmentStageRequest.Location.Contains(x.JobVacancy.LocationEN) || customExcelAppsInAssessmentStageRequest.Location.Contains(x.JobVacancy.LocationAR))) &&
                   (!customExcelAppsInAssessmentStageRequest.SectorDeputyShip.Any() || (customExcelAppsInAssessmentStageRequest.SectorDeputyShip.Contains(x.JobVacancy.SectorEN) || customExcelAppsInAssessmentStageRequest.SectorDeputyShip.Contains(x.JobVacancy.SectorAR)))

            ).Include(j => j.JobVacancy).ThenInclude(p => p.RequestPendingOn).Select(quertString).ToDynamicList();

            return JobAppCustomList;
        }
        public async Task<List<dynamic>> CustomAppsInAssessmentStageExportForGMOfHiringManager(CustomExportAppsInAssessmentStageRequest customExcelAppsInAssessmentStageRequest)
        {
            var emp = _selfServiceDbContext.EmployeeProfile.Where(x => x.EmployeeEmail == customExcelAppsInAssessmentStageRequest.UserEmail).FirstOrDefault();
            string quertString = "new {" + string.Join(",", customExcelAppsInAssessmentStageRequest.dataCustomeLst) + "}";
            var JobAppCustomList = _selfServiceDbContext.JobApplication.Where(x =>
            (x.JobVacancy.RequestPendingOn.PendingOnCode == PendingOn.Recruiter && x.JobVacancy.Assessment.HasValue && x.JobVacancy.Assessment.Value) &&
                   //(!customExcelRecruitersNameAppsInInterviewStageRequest.DateOfInitaitingProcessFrom.HasValue || x.CreatedDate.Value.Date >= customExcelRecruitersNameAppsInInterviewStageRequest.DateOfInitaitingProcessFrom.Value.Date) &&
                   //(!customExcelRecruitersNameAppsInInterviewStageRequest.DateOfInitaitingProcessTo.HasValue || x.CreatedDate.Value.Date <= customExcelRecruitersNameAppsInInterviewStageRequest.DateOfInitaitingProcessTo.Value.Date) &&
                   (x.JobVacancy.SectorCode != null && emp.SectorCode != null && x.JobVacancy.SectorCode == emp.SectorCode) && // end sector condition 
               ((x.JobVacancy.GeneralDepartmentCode != null && emp.GeneralDepartmentCode != null && x.JobVacancy.GeneralDepartmentCode == emp.GeneralDepartmentCode) ||
               (x.JobVacancy.GeneralDepartmentCode == null && emp.GeneralDepartmentCode == null) ||
               (x.JobVacancy.GeneralDepartmentCode != null && emp.GeneralDepartmentCode == null)) &&  //end general department conditions

               ((x.JobVacancy.DepartmentCode != null && emp.DepartmentCode != null && x.JobVacancy.DepartmentCode == emp.DepartmentCode) ||
               (x.JobVacancy.DepartmentCode == null && emp.DepartmentCode == null) ||
               (x.JobVacancy.DepartmentCode != null && emp.DepartmentCode == null)) &&  //end department condition

               ((x.JobVacancy.DevisionCode != null && emp.DevisionCode != null && x.JobVacancy.DevisionCode == emp.DevisionCode) ||
               (x.JobVacancy.DevisionCode == null && emp.DevisionCode == null) ||
               (x.JobVacancy.DevisionCode != null && emp.DevisionCode == null)) && // end devision condition

               ((x.JobVacancy.SectionCode != null && emp.SectionCode != null && x.JobVacancy.SectionCode == emp.SectionCode) ||
               (x.JobVacancy.SectionCode == null && emp.SectionCode == null) ||
               (x.JobVacancy.SectionCode != null && emp.SectionCode == null)) && // end section condition
              ((x.JobVacancy.UnitCode != null && emp.UnitCode != null && x.JobVacancy.UnitCode == emp.UnitCode) ||
              (x.JobVacancy.UnitCode == null && emp.UnitCode == null) ||
              (x.JobVacancy.UnitCode != null && emp.UnitCode == null)) // end unit condition and 6 levels 

           && (!customExcelAppsInAssessmentStageRequest.Position.Any() || (customExcelAppsInAssessmentStageRequest.Position.Contains(x.JobVacancy.JobTitleEN) || customExcelAppsInAssessmentStageRequest.Position.Contains(x.JobVacancy.JobTitleAR))) &&
                   (!customExcelAppsInAssessmentStageRequest.Location.Any() || (customExcelAppsInAssessmentStageRequest.Location.Contains(x.JobVacancy.LocationEN) || customExcelAppsInAssessmentStageRequest.Location.Contains(x.JobVacancy.LocationAR))) &&
                   (!customExcelAppsInAssessmentStageRequest.SectorDeputyShip.Any() || (customExcelAppsInAssessmentStageRequest.SectorDeputyShip.Contains(x.JobVacancy.SectorEN) || customExcelAppsInAssessmentStageRequest.SectorDeputyShip.Contains(x.JobVacancy.SectorAR)))

            ).Include(j => j.JobVacancy).ThenInclude(p => p.RequestPendingOn).Select(quertString).ToDynamicList();

            return JobAppCustomList;
        }
        public async Task<List<dynamic>> CustomAppsInAssessmentStageExportForDeputyGovernorOfHiringManager(CustomExportAppsInAssessmentStageRequest customExcelAppsInAssessmentStageRequest)
        {
            var emp = _selfServiceDbContext.EmployeeProfile.Where(x => x.EmployeeEmail == customExcelAppsInAssessmentStageRequest.UserEmail).FirstOrDefault();
            string quertString = "new {" + string.Join(",", customExcelAppsInAssessmentStageRequest.dataCustomeLst) + "}";
            var JobAppCustomList = _selfServiceDbContext.JobApplication.Where(x =>
            (x.JobVacancy.RequestPendingOn.PendingOnCode == PendingOn.Recruiter && x.JobVacancy.Assessment.HasValue && x.JobVacancy.Assessment.Value) &&
                   //(!customExcelRecruitersNameAppsInInterviewStageRequest.DateOfInitaitingProcessFrom.HasValue || x.CreatedDate.Value.Date >= customExcelRecruitersNameAppsInInterviewStageRequest.DateOfInitaitingProcessFrom.Value.Date) &&
                   //(!customExcelRecruitersNameAppsInInterviewStageRequest.DateOfInitaitingProcessTo.HasValue || x.CreatedDate.Value.Date <= customExcelRecruitersNameAppsInInterviewStageRequest.DateOfInitaitingProcessTo.Value.Date) &&
                   (x.JobVacancy.SectorCode != null && emp.SectorCode != null && x.JobVacancy.SectorCode == emp.SectorCode) && // end sector condition 
               ((x.JobVacancy.GeneralDepartmentCode != null && emp.GeneralDepartmentCode != null && x.JobVacancy.GeneralDepartmentCode == emp.GeneralDepartmentCode) ||
               (x.JobVacancy.GeneralDepartmentCode == null && emp.GeneralDepartmentCode == null) ||
               (x.JobVacancy.GeneralDepartmentCode != null && emp.GeneralDepartmentCode == null)) &&  //end general department conditions

               ((x.JobVacancy.DepartmentCode != null && emp.DepartmentCode != null && x.JobVacancy.DepartmentCode == emp.DepartmentCode) ||
               (x.JobVacancy.DepartmentCode == null && emp.DepartmentCode == null) ||
               (x.JobVacancy.DepartmentCode != null && emp.DepartmentCode == null)) &&  //end department condition

               ((x.JobVacancy.DevisionCode != null && emp.DevisionCode != null && x.JobVacancy.DevisionCode == emp.DevisionCode) ||
               (x.JobVacancy.DevisionCode == null && emp.DevisionCode == null) ||
               (x.JobVacancy.DevisionCode != null && emp.DevisionCode == null)) && // end devision condition

               ((x.JobVacancy.SectionCode != null && emp.SectionCode != null && x.JobVacancy.SectionCode == emp.SectionCode) ||
               (x.JobVacancy.SectionCode == null && emp.SectionCode == null) ||
               (x.JobVacancy.SectionCode != null && emp.SectionCode == null)) && // end section condition
              ((x.JobVacancy.UnitCode != null && emp.UnitCode != null && x.JobVacancy.UnitCode == emp.UnitCode) ||
              (x.JobVacancy.UnitCode == null && emp.UnitCode == null) ||
              (x.JobVacancy.UnitCode != null && emp.UnitCode == null)) // end unit condition and 6 levels 

           && (!customExcelAppsInAssessmentStageRequest.Position.Any() || (customExcelAppsInAssessmentStageRequest.Position.Contains(x.JobVacancy.JobTitleEN) || customExcelAppsInAssessmentStageRequest.Position.Contains(x.JobVacancy.JobTitleAR))) &&
                   (!customExcelAppsInAssessmentStageRequest.Location.Any() || (customExcelAppsInAssessmentStageRequest.Location.Contains(x.JobVacancy.LocationEN) || customExcelAppsInAssessmentStageRequest.Location.Contains(x.JobVacancy.LocationAR))) &&
                   (!customExcelAppsInAssessmentStageRequest.SectorDeputyShip.Any() || (customExcelAppsInAssessmentStageRequest.SectorDeputyShip.Contains(x.JobVacancy.SectorEN) || customExcelAppsInAssessmentStageRequest.SectorDeputyShip.Contains(x.JobVacancy.SectorAR)))

            ).Include(j => j.JobVacancy).ThenInclude(p => p.RequestPendingOn).Select(quertString).ToDynamicList();

            return JobAppCustomList;
        }
        public async Task<List<dynamic>> CustomAppsInAssessmentStageExportForZatcaAcademy(CustomExportAppsInAssessmentStageRequest customExcelAppsInAssessmentStageRequest)
        {
            var emp = _selfServiceDbContext.EmployeeProfile.Where(x => x.EmployeeEmail == customExcelAppsInAssessmentStageRequest.UserEmail).FirstOrDefault();
            string quertString = "new {" + string.Join(",", customExcelAppsInAssessmentStageRequest.dataCustomeLst) + "}";
            var JobAppCustomList = _selfServiceDbContext.JobApplication.Where(x =>
            (x.JobVacancy.RequestPendingOn.PendingOnCode == PendingOn.Recruiter && x.JobVacancy.Assessment.HasValue && x.JobVacancy.Assessment.Value) &&
                   //(!customExcelRecruitersNameAppsInInterviewStageRequest.DateOfInitaitingProcessFrom.HasValue || x.CreatedDate.Value.Date >= customExcelRecruitersNameAppsInInterviewStageRequest.DateOfInitaitingProcessFrom.Value.Date) &&
                   //(!customExcelRecruitersNameAppsInInterviewStageRequest.DateOfInitaitingProcessTo.HasValue || x.CreatedDate.Value.Date <= customExcelRecruitersNameAppsInInterviewStageRequest.DateOfInitaitingProcessTo.Value.Date) &&
                   (x.JobVacancy.SectorCode != null && emp.SectorCode != null && x.JobVacancy.SectorCode == emp.SectorCode) && // end sector condition 
               ((x.JobVacancy.GeneralDepartmentCode != null && emp.GeneralDepartmentCode != null && x.JobVacancy.GeneralDepartmentCode == emp.GeneralDepartmentCode) ||
               (x.JobVacancy.GeneralDepartmentCode == null && emp.GeneralDepartmentCode == null) ||
               (x.JobVacancy.GeneralDepartmentCode != null && emp.GeneralDepartmentCode == null)) &&  //end general department conditions

               ((x.JobVacancy.DepartmentCode != null && emp.DepartmentCode != null && x.JobVacancy.DepartmentCode == emp.DepartmentCode) ||
               (x.JobVacancy.DepartmentCode == null && emp.DepartmentCode == null) ||
               (x.JobVacancy.DepartmentCode != null && emp.DepartmentCode == null)) &&  //end department condition

               ((x.JobVacancy.DevisionCode != null && emp.DevisionCode != null && x.JobVacancy.DevisionCode == emp.DevisionCode) ||
               (x.JobVacancy.DevisionCode == null && emp.DevisionCode == null) ||
               (x.JobVacancy.DevisionCode != null && emp.DevisionCode == null)) && // end devision condition

               ((x.JobVacancy.SectionCode != null && emp.SectionCode != null && x.JobVacancy.SectionCode == emp.SectionCode) ||
               (x.JobVacancy.SectionCode == null && emp.SectionCode == null) ||
               (x.JobVacancy.SectionCode != null && emp.SectionCode == null)) && // end section condition
              ((x.JobVacancy.UnitCode != null && emp.UnitCode != null && x.JobVacancy.UnitCode == emp.UnitCode) ||
              (x.JobVacancy.UnitCode == null && emp.UnitCode == null) ||
              (x.JobVacancy.UnitCode != null && emp.UnitCode == null)) // end unit condition and 6 levels 

           && (!customExcelAppsInAssessmentStageRequest.Position.Any() || (customExcelAppsInAssessmentStageRequest.Position.Contains(x.JobVacancy.JobTitleEN) || customExcelAppsInAssessmentStageRequest.Position.Contains(x.JobVacancy.JobTitleAR))) &&
                   (!customExcelAppsInAssessmentStageRequest.Location.Any() || (customExcelAppsInAssessmentStageRequest.Location.Contains(x.JobVacancy.LocationEN) || customExcelAppsInAssessmentStageRequest.Location.Contains(x.JobVacancy.LocationAR))) &&
                   (!customExcelAppsInAssessmentStageRequest.SectorDeputyShip.Any() || (customExcelAppsInAssessmentStageRequest.SectorDeputyShip.Contains(x.JobVacancy.SectorEN) || customExcelAppsInAssessmentStageRequest.SectorDeputyShip.Contains(x.JobVacancy.SectorAR)))

            ).Include(j => j.JobVacancy).ThenInclude(p => p.RequestPendingOn).Select(quertString).ToDynamicList();

            return JobAppCustomList;
        }
        public async Task<List<dynamic>> CustomAppsInAssessmentStageExportForEMSGMTalentManagementAndPerformance(CustomExportAppsInAssessmentStageRequest customExcelAppsInAssessmentStageRequest)
        {
            var emp = _selfServiceDbContext.EmployeeProfile.Where(x => x.EmployeeEmail == customExcelAppsInAssessmentStageRequest.UserEmail).FirstOrDefault();
            string quertString = "new {" + string.Join(",", customExcelAppsInAssessmentStageRequest.dataCustomeLst) + "}";
            var JobAppCustomList = _selfServiceDbContext.JobApplication.Where(x =>
            (x.JobVacancy.RequestPendingOn.PendingOnCode == PendingOn.Recruiter && x.JobVacancy.Assessment.HasValue && x.JobVacancy.Assessment.Value) &&
                   //(!customExcelRecruitersNameAppsInInterviewStageRequest.DateOfInitaitingProcessFrom.HasValue || x.CreatedDate.Value.Date >= customExcelRecruitersNameAppsInInterviewStageRequest.DateOfInitaitingProcessFrom.Value.Date) &&
                   //(!customExcelRecruitersNameAppsInInterviewStageRequest.DateOfInitaitingProcessTo.HasValue || x.CreatedDate.Value.Date <= customExcelRecruitersNameAppsInInterviewStageRequest.DateOfInitaitingProcessTo.Value.Date) &&
                   (x.JobVacancy.SectorCode != null && emp.SectorCode != null && x.JobVacancy.SectorCode == emp.SectorCode) && // end sector condition 
               ((x.JobVacancy.GeneralDepartmentCode != null && emp.GeneralDepartmentCode != null && x.JobVacancy.GeneralDepartmentCode == emp.GeneralDepartmentCode) ||
               (x.JobVacancy.GeneralDepartmentCode == null && emp.GeneralDepartmentCode == null) ||
               (x.JobVacancy.GeneralDepartmentCode != null && emp.GeneralDepartmentCode == null)) &&  //end general department conditions

               ((x.JobVacancy.DepartmentCode != null && emp.DepartmentCode != null && x.JobVacancy.DepartmentCode == emp.DepartmentCode) ||
               (x.JobVacancy.DepartmentCode == null && emp.DepartmentCode == null) ||
               (x.JobVacancy.DepartmentCode != null && emp.DepartmentCode == null)) &&  //end department condition

               ((x.JobVacancy.DevisionCode != null && emp.DevisionCode != null && x.JobVacancy.DevisionCode == emp.DevisionCode) ||
               (x.JobVacancy.DevisionCode == null && emp.DevisionCode == null) ||
               (x.JobVacancy.DevisionCode != null && emp.DevisionCode == null)) && // end devision condition

               ((x.JobVacancy.SectionCode != null && emp.SectionCode != null && x.JobVacancy.SectionCode == emp.SectionCode) ||
               (x.JobVacancy.SectionCode == null && emp.SectionCode == null) ||
               (x.JobVacancy.SectionCode != null && emp.SectionCode == null)) && // end section condition
              ((x.JobVacancy.UnitCode != null && emp.UnitCode != null && x.JobVacancy.UnitCode == emp.UnitCode) ||
              (x.JobVacancy.UnitCode == null && emp.UnitCode == null) ||
              (x.JobVacancy.UnitCode != null && emp.UnitCode == null)) // end unit condition and 6 levels 

           && (!customExcelAppsInAssessmentStageRequest.Position.Any() || (customExcelAppsInAssessmentStageRequest.Position.Contains(x.JobVacancy.JobTitleEN) || customExcelAppsInAssessmentStageRequest.Position.Contains(x.JobVacancy.JobTitleAR))) &&
                   (!customExcelAppsInAssessmentStageRequest.Location.Any() || (customExcelAppsInAssessmentStageRequest.Location.Contains(x.JobVacancy.LocationEN) || customExcelAppsInAssessmentStageRequest.Location.Contains(x.JobVacancy.LocationAR))) &&
                   (!customExcelAppsInAssessmentStageRequest.SectorDeputyShip.Any() || (customExcelAppsInAssessmentStageRequest.SectorDeputyShip.Contains(x.JobVacancy.SectorEN) || customExcelAppsInAssessmentStageRequest.SectorDeputyShip.Contains(x.JobVacancy.SectorAR)))

            ).Include(j => j.JobVacancy).ThenInclude(p => p.RequestPendingOn).Select(quertString).ToDynamicList();

            return JobAppCustomList;
        }
        public async Task<List<dynamic>> CustomAppsInAssessmentStageExportForEMSDeputyGovernorHR(CustomExportAppsInAssessmentStageRequest customExcelAppsInAssessmentStageRequest)
        {
            var emp = _selfServiceDbContext.EmployeeProfile.Where(x => x.EmployeeEmail == customExcelAppsInAssessmentStageRequest.UserEmail).FirstOrDefault();
            string quertString = "new {" + string.Join(",", customExcelAppsInAssessmentStageRequest.dataCustomeLst) + "}";
            var JobAppCustomList = _selfServiceDbContext.JobApplication.Where(x =>
            (x.JobVacancy.RequestPendingOn.PendingOnCode == PendingOn.Recruiter && x.JobVacancy.Assessment.HasValue && x.JobVacancy.Assessment.Value) &&
                   //(!customExcelRecruitersNameAppsInInterviewStageRequest.DateOfInitaitingProcessFrom.HasValue || x.CreatedDate.Value.Date >= customExcelRecruitersNameAppsInInterviewStageRequest.DateOfInitaitingProcessFrom.Value.Date) &&
                   //(!customExcelRecruitersNameAppsInInterviewStageRequest.DateOfInitaitingProcessTo.HasValue || x.CreatedDate.Value.Date <= customExcelRecruitersNameAppsInInterviewStageRequest.DateOfInitaitingProcessTo.Value.Date) &&
                   (x.JobVacancy.SectorCode != null && emp.SectorCode != null && x.JobVacancy.SectorCode == emp.SectorCode) && // end sector condition 
               ((x.JobVacancy.GeneralDepartmentCode != null && emp.GeneralDepartmentCode != null && x.JobVacancy.GeneralDepartmentCode == emp.GeneralDepartmentCode) ||
               (x.JobVacancy.GeneralDepartmentCode == null && emp.GeneralDepartmentCode == null) ||
               (x.JobVacancy.GeneralDepartmentCode != null && emp.GeneralDepartmentCode == null)) &&  //end general department conditions

               ((x.JobVacancy.DepartmentCode != null && emp.DepartmentCode != null && x.JobVacancy.DepartmentCode == emp.DepartmentCode) ||
               (x.JobVacancy.DepartmentCode == null && emp.DepartmentCode == null) ||
               (x.JobVacancy.DepartmentCode != null && emp.DepartmentCode == null)) &&  //end department condition

               ((x.JobVacancy.DevisionCode != null && emp.DevisionCode != null && x.JobVacancy.DevisionCode == emp.DevisionCode) ||
               (x.JobVacancy.DevisionCode == null && emp.DevisionCode == null) ||
               (x.JobVacancy.DevisionCode != null && emp.DevisionCode == null)) && // end devision condition

               ((x.JobVacancy.SectionCode != null && emp.SectionCode != null && x.JobVacancy.SectionCode == emp.SectionCode) ||
               (x.JobVacancy.SectionCode == null && emp.SectionCode == null) ||
               (x.JobVacancy.SectionCode != null && emp.SectionCode == null)) && // end section condition
              ((x.JobVacancy.UnitCode != null && emp.UnitCode != null && x.JobVacancy.UnitCode == emp.UnitCode) ||
              (x.JobVacancy.UnitCode == null && emp.UnitCode == null) ||
              (x.JobVacancy.UnitCode != null && emp.UnitCode == null)) // end unit condition and 6 levels 

           && (!customExcelAppsInAssessmentStageRequest.Position.Any() || (customExcelAppsInAssessmentStageRequest.Position.Contains(x.JobVacancy.JobTitleEN) || customExcelAppsInAssessmentStageRequest.Position.Contains(x.JobVacancy.JobTitleAR))) &&
                   (!customExcelAppsInAssessmentStageRequest.Location.Any() || (customExcelAppsInAssessmentStageRequest.Location.Contains(x.JobVacancy.LocationEN) || customExcelAppsInAssessmentStageRequest.Location.Contains(x.JobVacancy.LocationAR))) &&
                   (!customExcelAppsInAssessmentStageRequest.SectorDeputyShip.Any() || (customExcelAppsInAssessmentStageRequest.SectorDeputyShip.Contains(x.JobVacancy.SectorEN) || customExcelAppsInAssessmentStageRequest.SectorDeputyShip.Contains(x.JobVacancy.SectorAR)))

            ).Include(j => j.JobVacancy).ThenInclude(p => p.RequestPendingOn).Select(quertString).ToDynamicList();

            return JobAppCustomList;
        }
        public async Task<List<dynamic>> CustomExportAppsInBusinessLineApprovalStageForHRBP(CustomExportAppsInBusinessLineApprovalStageRequest customExcelAppsInBusinessLineApprovalStageRequest)
        {
            var emp = _selfServiceDbContext.EmployeeProfile.Where(x => x.EmployeeEmail == customExcelAppsInBusinessLineApprovalStageRequest.UserEmail).FirstOrDefault();
            string quertString = "new {" + string.Join(",", customExcelAppsInBusinessLineApprovalStageRequest.dataCustomeLst) + "}";
            var JobAppCustomList = _selfServiceDbContext.JobApplication.Where(x =>
            (x.JobVacancy.RequestPendingOn.PendingOnCode == PendingOn.HiringManager ||
            x.JobVacancy.RequestPendingOn.PendingOnCode == PendingOn.DeputyGovernorOfHiringManager ||
            x.JobVacancy.RequestPendingOn.PendingOnCode == PendingOn.GMOfHiringManager) &&
                   //(!customExcelRecruitersNameAppsInInterviewStageRequest.DateOfInitaitingProcessFrom.HasValue || x.CreatedDate.Value.Date >= customExcelRecruitersNameAppsInInterviewStageRequest.DateOfInitaitingProcessFrom.Value.Date) &&
                   //(!customExcelRecruitersNameAppsInInterviewStageRequest.DateOfInitaitingProcessTo.HasValue || x.CreatedDate.Value.Date <= customExcelRecruitersNameAppsInInterviewStageRequest.DateOfInitaitingProcessTo.Value.Date) &&
                   (x.JobVacancy.SectorCode != null && emp.SectorCode != null && x.JobVacancy.SectorCode == emp.SectorCode) && // end sector condition 
               ((x.JobVacancy.GeneralDepartmentCode != null && emp.GeneralDepartmentCode != null && x.JobVacancy.GeneralDepartmentCode == emp.GeneralDepartmentCode) ||
               (x.JobVacancy.GeneralDepartmentCode == null && emp.GeneralDepartmentCode == null) ||
               (x.JobVacancy.GeneralDepartmentCode != null && emp.GeneralDepartmentCode == null)) &&  //end general department conditions

               ((x.JobVacancy.DepartmentCode != null && emp.DepartmentCode != null && x.JobVacancy.DepartmentCode == emp.DepartmentCode) ||
               (x.JobVacancy.DepartmentCode == null && emp.DepartmentCode == null) ||
               (x.JobVacancy.DepartmentCode != null && emp.DepartmentCode == null)) &&  //end department condition

               ((x.JobVacancy.DevisionCode != null && emp.DevisionCode != null && x.JobVacancy.DevisionCode == emp.DevisionCode) ||
               (x.JobVacancy.DevisionCode == null && emp.DevisionCode == null) ||
               (x.JobVacancy.DevisionCode != null && emp.DevisionCode == null)) && // end devision condition

               ((x.JobVacancy.SectionCode != null && emp.SectionCode != null && x.JobVacancy.SectionCode == emp.SectionCode) ||
               (x.JobVacancy.SectionCode == null && emp.SectionCode == null) ||
               (x.JobVacancy.SectionCode != null && emp.SectionCode == null)) && // end section condition
              ((x.JobVacancy.UnitCode != null && emp.UnitCode != null && x.JobVacancy.UnitCode == emp.UnitCode) ||
              (x.JobVacancy.UnitCode == null && emp.UnitCode == null) ||
              (x.JobVacancy.UnitCode != null && emp.UnitCode == null)) // end unit condition and 6 levels 

           && (!customExcelAppsInBusinessLineApprovalStageRequest.Position.Any() || (customExcelAppsInBusinessLineApprovalStageRequest.Position.Contains(x.JobVacancy.JobTitleEN) || customExcelAppsInBusinessLineApprovalStageRequest.Position.Contains(x.JobVacancy.JobTitleAR))) &&
                   (!customExcelAppsInBusinessLineApprovalStageRequest.Location.Any() || (customExcelAppsInBusinessLineApprovalStageRequest.Location.Contains(x.JobVacancy.LocationEN) || customExcelAppsInBusinessLineApprovalStageRequest.Location.Contains(x.JobVacancy.LocationAR))) &&
                   (!customExcelAppsInBusinessLineApprovalStageRequest.SectorDeputyShip.Any() || (customExcelAppsInBusinessLineApprovalStageRequest.SectorDeputyShip.Contains(x.JobVacancy.SectorEN) || customExcelAppsInBusinessLineApprovalStageRequest.SectorDeputyShip.Contains(x.JobVacancy.SectorAR)))

            ).Select(quertString).ToDynamicList();

            return JobAppCustomList;

        }
        public async Task<List<dynamic>> CustomExportAppsInBusinessLineApprovalStageForRecruiter(CustomExportAppsInBusinessLineApprovalStageRequest customExcelAppsInBusinessLineApprovalStageRequest)
        {
            var emp = _selfServiceDbContext.EmployeeProfile.Where(x => x.EmployeeEmail == customExcelAppsInBusinessLineApprovalStageRequest.UserEmail).FirstOrDefault();
            string quertString = "new {" + string.Join(",", customExcelAppsInBusinessLineApprovalStageRequest.dataCustomeLst) + "}";
            var JobAppCustomList = _selfServiceDbContext.JobApplication.Where(x =>
            (x.JobVacancy.RequestPendingOn.PendingOnCode == PendingOn.HiringManager ||
            x.JobVacancy.RequestPendingOn.PendingOnCode == PendingOn.DeputyGovernorOfHiringManager ||
            x.JobVacancy.RequestPendingOn.PendingOnCode == PendingOn.GMOfHiringManager) &&
                   //(!customExcelRecruitersNameAppsInInterviewStageRequest.DateOfInitaitingProcessFrom.HasValue || x.CreatedDate.Value.Date >= customExcelRecruitersNameAppsInInterviewStageRequest.DateOfInitaitingProcessFrom.Value.Date) &&
                   //(!customExcelRecruitersNameAppsInInterviewStageRequest.DateOfInitaitingProcessTo.HasValue || x.CreatedDate.Value.Date <= customExcelRecruitersNameAppsInInterviewStageRequest.DateOfInitaitingProcessTo.Value.Date) &&
                   (x.JobVacancy.SectorCode != null && emp.SectorCode != null && x.JobVacancy.SectorCode == emp.SectorCode) && // end sector condition 
               ((x.JobVacancy.GeneralDepartmentCode != null && emp.GeneralDepartmentCode != null && x.JobVacancy.GeneralDepartmentCode == emp.GeneralDepartmentCode) ||
               (x.JobVacancy.GeneralDepartmentCode == null && emp.GeneralDepartmentCode == null) ||
               (x.JobVacancy.GeneralDepartmentCode != null && emp.GeneralDepartmentCode == null)) &&  //end general department conditions

               ((x.JobVacancy.DepartmentCode != null && emp.DepartmentCode != null && x.JobVacancy.DepartmentCode == emp.DepartmentCode) ||
               (x.JobVacancy.DepartmentCode == null && emp.DepartmentCode == null) ||
               (x.JobVacancy.DepartmentCode != null && emp.DepartmentCode == null)) &&  //end department condition

               ((x.JobVacancy.DevisionCode != null && emp.DevisionCode != null && x.JobVacancy.DevisionCode == emp.DevisionCode) ||
               (x.JobVacancy.DevisionCode == null && emp.DevisionCode == null) ||
               (x.JobVacancy.DevisionCode != null && emp.DevisionCode == null)) && // end devision condition

               ((x.JobVacancy.SectionCode != null && emp.SectionCode != null && x.JobVacancy.SectionCode == emp.SectionCode) ||
               (x.JobVacancy.SectionCode == null && emp.SectionCode == null) ||
               (x.JobVacancy.SectionCode != null && emp.SectionCode == null)) && // end section condition
              ((x.JobVacancy.UnitCode != null && emp.UnitCode != null && x.JobVacancy.UnitCode == emp.UnitCode) ||
              (x.JobVacancy.UnitCode == null && emp.UnitCode == null) ||
              (x.JobVacancy.UnitCode != null && emp.UnitCode == null)) // end unit condition and 6 levels 

           && (!customExcelAppsInBusinessLineApprovalStageRequest.Position.Any() || (customExcelAppsInBusinessLineApprovalStageRequest.Position.Contains(x.JobVacancy.JobTitleEN) || customExcelAppsInBusinessLineApprovalStageRequest.Position.Contains(x.JobVacancy.JobTitleAR))) &&
                   (!customExcelAppsInBusinessLineApprovalStageRequest.Location.Any() || (customExcelAppsInBusinessLineApprovalStageRequest.Location.Contains(x.JobVacancy.LocationEN) || customExcelAppsInBusinessLineApprovalStageRequest.Location.Contains(x.JobVacancy.LocationAR))) &&
                   (!customExcelAppsInBusinessLineApprovalStageRequest.SectorDeputyShip.Any() || (customExcelAppsInBusinessLineApprovalStageRequest.SectorDeputyShip.Contains(x.JobVacancy.SectorEN) || customExcelAppsInBusinessLineApprovalStageRequest.SectorDeputyShip.Contains(x.JobVacancy.SectorAR)))

            ).Select(quertString).ToDynamicList();

            return JobAppCustomList;

        }

        public async Task<List<dynamic>> CustomAppsInSecurityClearanceStageExportForRecruiter(CustomExportAppsInSecurityClearanceStageRequest customExcelAppsInSecurityClearanceStageRequest)
        {
            var emp = _selfServiceDbContext.EmployeeProfile.Where(x => x.EmployeeEmail == customExcelAppsInSecurityClearanceStageRequest.UserEmail).FirstOrDefault();
            string quertString = "new {" + string.Join(",", customExcelAppsInSecurityClearanceStageRequest.dataCustomeLst) + "}";
            var JobAppCustomList = _selfServiceDbContext.JobApplication.Where(x =>
            x.JobVacancy.RequestPendingOn.PendingOnCode == PendingOn.SecurityUnit &&
                   //(!customExcelRecruitersNameAppsInInterviewStageRequest.DateOfInitaitingProcessFrom.HasValue || x.CreatedDate.Value.Date >= customExcelRecruitersNameAppsInInterviewStageRequest.DateOfInitaitingProcessFrom.Value.Date) &&
                   //(!customExcelRecruitersNameAppsInInterviewStageRequest.DateOfInitaitingProcessTo.HasValue || x.CreatedDate.Value.Date <= customExcelRecruitersNameAppsInInterviewStageRequest.DateOfInitaitingProcessTo.Value.Date) &&
                   (x.JobVacancy.SectorCode != null && emp.SectorCode != null && x.JobVacancy.SectorCode == emp.SectorCode) && // end sector condition 
               ((x.JobVacancy.GeneralDepartmentCode != null && emp.GeneralDepartmentCode != null && x.JobVacancy.GeneralDepartmentCode == emp.GeneralDepartmentCode) ||
               (x.JobVacancy.GeneralDepartmentCode == null && emp.GeneralDepartmentCode == null) ||
               (x.JobVacancy.GeneralDepartmentCode != null && emp.GeneralDepartmentCode == null)) &&  //end general department conditions

               ((x.JobVacancy.DepartmentCode != null && emp.DepartmentCode != null && x.JobVacancy.DepartmentCode == emp.DepartmentCode) ||
               (x.JobVacancy.DepartmentCode == null && emp.DepartmentCode == null) ||
               (x.JobVacancy.DepartmentCode != null && emp.DepartmentCode == null)) &&  //end department condition

               ((x.JobVacancy.DevisionCode != null && emp.DevisionCode != null && x.JobVacancy.DevisionCode == emp.DevisionCode) ||
               (x.JobVacancy.DevisionCode == null && emp.DevisionCode == null) ||
               (x.JobVacancy.DevisionCode != null && emp.DevisionCode == null)) && // end devision condition

               ((x.JobVacancy.SectionCode != null && emp.SectionCode != null && x.JobVacancy.SectionCode == emp.SectionCode) ||
               (x.JobVacancy.SectionCode == null && emp.SectionCode == null) ||
               (x.JobVacancy.SectionCode != null && emp.SectionCode == null)) && // end section condition
              ((x.JobVacancy.UnitCode != null && emp.UnitCode != null && x.JobVacancy.UnitCode == emp.UnitCode) ||
              (x.JobVacancy.UnitCode == null && emp.UnitCode == null) ||
              (x.JobVacancy.UnitCode != null && emp.UnitCode == null)) // end unit condition and 6 levels 

           && (!customExcelAppsInSecurityClearanceStageRequest.Position.Any() || (customExcelAppsInSecurityClearanceStageRequest.Position.Contains(x.JobVacancy.JobTitleEN) || customExcelAppsInSecurityClearanceStageRequest.Position.Contains(x.JobVacancy.JobTitleAR))) &&
                   (!customExcelAppsInSecurityClearanceStageRequest.Location.Any() || (customExcelAppsInSecurityClearanceStageRequest.Location.Contains(x.JobVacancy.LocationEN) || customExcelAppsInSecurityClearanceStageRequest.Location.Contains(x.JobVacancy.LocationAR))) &&
                   (!customExcelAppsInSecurityClearanceStageRequest.SectorDeputyShip.Any() || (customExcelAppsInSecurityClearanceStageRequest.SectorDeputyShip.Contains(x.JobVacancy.SectorEN) || customExcelAppsInSecurityClearanceStageRequest.SectorDeputyShip.Contains(x.JobVacancy.SectorAR)))

            ).Select(quertString).ToDynamicList();

            return JobAppCustomList;

        }
        public async Task<List<dynamic>> CustomAppsInSecurityClearanceStageExportForSecurity(CustomExportAppsInSecurityClearanceStageRequest customExcelAppsInSecurityClearanceStageRequest)
        {
            var emp = _selfServiceDbContext.EmployeeProfile.Where(x => x.EmployeeEmail == customExcelAppsInSecurityClearanceStageRequest.UserEmail).FirstOrDefault();
            string quertString = "new {" + string.Join(",", customExcelAppsInSecurityClearanceStageRequest.dataCustomeLst) + "}";
            var JobAppCustomList = _selfServiceDbContext.JobApplication.Where(x =>
            x.JobVacancy.RequestPendingOn.PendingOnCode == PendingOn.SecurityUnit &&
                   //(!customExcelRecruitersNameAppsInInterviewStageRequest.DateOfInitaitingProcessFrom.HasValue || x.CreatedDate.Value.Date >= customExcelRecruitersNameAppsInInterviewStageRequest.DateOfInitaitingProcessFrom.Value.Date) &&
                   //(!customExcelRecruitersNameAppsInInterviewStageRequest.DateOfInitaitingProcessTo.HasValue || x.CreatedDate.Value.Date <= customExcelRecruitersNameAppsInInterviewStageRequest.DateOfInitaitingProcessTo.Value.Date) &&
                   (x.JobVacancy.SectorCode != null && emp.SectorCode != null && x.JobVacancy.SectorCode == emp.SectorCode) && // end sector condition 
               ((x.JobVacancy.GeneralDepartmentCode != null && emp.GeneralDepartmentCode != null && x.JobVacancy.GeneralDepartmentCode == emp.GeneralDepartmentCode) ||
               (x.JobVacancy.GeneralDepartmentCode == null && emp.GeneralDepartmentCode == null) ||
               (x.JobVacancy.GeneralDepartmentCode != null && emp.GeneralDepartmentCode == null)) &&  //end general department conditions

               ((x.JobVacancy.DepartmentCode != null && emp.DepartmentCode != null && x.JobVacancy.DepartmentCode == emp.DepartmentCode) ||
               (x.JobVacancy.DepartmentCode == null && emp.DepartmentCode == null) ||
               (x.JobVacancy.DepartmentCode != null && emp.DepartmentCode == null)) &&  //end department condition

               ((x.JobVacancy.DevisionCode != null && emp.DevisionCode != null && x.JobVacancy.DevisionCode == emp.DevisionCode) ||
               (x.JobVacancy.DevisionCode == null && emp.DevisionCode == null) ||
               (x.JobVacancy.DevisionCode != null && emp.DevisionCode == null)) && // end devision condition

               ((x.JobVacancy.SectionCode != null && emp.SectionCode != null && x.JobVacancy.SectionCode == emp.SectionCode) ||
               (x.JobVacancy.SectionCode == null && emp.SectionCode == null) ||
               (x.JobVacancy.SectionCode != null && emp.SectionCode == null)) && // end section condition
              ((x.JobVacancy.UnitCode != null && emp.UnitCode != null && x.JobVacancy.UnitCode == emp.UnitCode) ||
              (x.JobVacancy.UnitCode == null && emp.UnitCode == null) ||
              (x.JobVacancy.UnitCode != null && emp.UnitCode == null)) // end unit condition and 6 levels 

           && (!customExcelAppsInSecurityClearanceStageRequest.Position.Any() || (customExcelAppsInSecurityClearanceStageRequest.Position.Contains(x.JobVacancy.JobTitleEN) || customExcelAppsInSecurityClearanceStageRequest.Position.Contains(x.JobVacancy.JobTitleAR))) &&
                   (!customExcelAppsInSecurityClearanceStageRequest.Location.Any() || (customExcelAppsInSecurityClearanceStageRequest.Location.Contains(x.JobVacancy.LocationEN) || customExcelAppsInSecurityClearanceStageRequest.Location.Contains(x.JobVacancy.LocationAR))) &&
                   (!customExcelAppsInSecurityClearanceStageRequest.SectorDeputyShip.Any() || (customExcelAppsInSecurityClearanceStageRequest.SectorDeputyShip.Contains(x.JobVacancy.SectorEN) || customExcelAppsInSecurityClearanceStageRequest.SectorDeputyShip.Contains(x.JobVacancy.SectorAR)))

            ).Select(quertString).ToDynamicList();

            return JobAppCustomList;

        }
        public async Task<List<dynamic>> CustomExportAppsInCompensationStageForEMSCompensation(CustomExportAppsInCompensationStageRequest customExportAppsInCompensationStageRequest)
        {
            var emp = _selfServiceDbContext.EmployeeProfile.Where(x => x.EmployeeEmail == customExportAppsInCompensationStageRequest.UserEmail).FirstOrDefault();
            string quertString = "new {" + string.Join(",", customExportAppsInCompensationStageRequest.dataCustomeLst) + "}";
            var JobAppCustomList = _selfServiceDbContext.JobApplication.Where(x =>
            (x.JobVacancy.RequestPendingOn.PendingOnCode == PendingOn.EMSCompensation || x.JobVacancy.RequestPendingOn.PendingOnCode == PendingOn.EMSCompensationTeamManager) &&
                   //(!customExcelRecruitersNameAppsInInterviewStageRequest.DateOfInitaitingProcessFrom.HasValue || x.CreatedDate.Value.Date >= customExcelRecruitersNameAppsInInterviewStageRequest.DateOfInitaitingProcessFrom.Value.Date) &&
                   //(!customExcelRecruitersNameAppsInInterviewStageRequest.DateOfInitaitingProcessTo.HasValue || x.CreatedDate.Value.Date <= customExcelRecruitersNameAppsInInterviewStageRequest.DateOfInitaitingProcessTo.Value.Date) &&
                   (x.JobVacancy.SectorCode != null && emp.SectorCode != null && x.JobVacancy.SectorCode == emp.SectorCode) && // end sector condition 
               ((x.JobVacancy.GeneralDepartmentCode != null && emp.GeneralDepartmentCode != null && x.JobVacancy.GeneralDepartmentCode == emp.GeneralDepartmentCode) ||
               (x.JobVacancy.GeneralDepartmentCode == null && emp.GeneralDepartmentCode == null) ||
               (x.JobVacancy.GeneralDepartmentCode != null && emp.GeneralDepartmentCode == null)) &&  //end general department conditions

               ((x.JobVacancy.DepartmentCode != null && emp.DepartmentCode != null && x.JobVacancy.DepartmentCode == emp.DepartmentCode) ||
               (x.JobVacancy.DepartmentCode == null && emp.DepartmentCode == null) ||
               (x.JobVacancy.DepartmentCode != null && emp.DepartmentCode == null)) &&  //end department condition

               ((x.JobVacancy.DevisionCode != null && emp.DevisionCode != null && x.JobVacancy.DevisionCode == emp.DevisionCode) ||
               (x.JobVacancy.DevisionCode == null && emp.DevisionCode == null) ||
               (x.JobVacancy.DevisionCode != null && emp.DevisionCode == null)) && // end devision condition

               ((x.JobVacancy.SectionCode != null && emp.SectionCode != null && x.JobVacancy.SectionCode == emp.SectionCode) ||
               (x.JobVacancy.SectionCode == null && emp.SectionCode == null) ||
               (x.JobVacancy.SectionCode != null && emp.SectionCode == null)) && // end section condition
              ((x.JobVacancy.UnitCode != null && emp.UnitCode != null && x.JobVacancy.UnitCode == emp.UnitCode) ||
              (x.JobVacancy.UnitCode == null && emp.UnitCode == null) ||
              (x.JobVacancy.UnitCode != null && emp.UnitCode == null)) // end unit condition and 6 levels 

           && (!customExportAppsInCompensationStageRequest.Position.Any() || (customExportAppsInCompensationStageRequest.Position.Contains(x.JobVacancy.JobTitleEN) || customExportAppsInCompensationStageRequest.Position.Contains(x.JobVacancy.JobTitleAR))) &&
                   (!customExportAppsInCompensationStageRequest.Location.Any() || (customExportAppsInCompensationStageRequest.Location.Contains(x.JobVacancy.LocationEN) || customExportAppsInCompensationStageRequest.Location.Contains(x.JobVacancy.LocationAR))) &&
                   (!customExportAppsInCompensationStageRequest.SectorDeputyShip.Any() || (customExportAppsInCompensationStageRequest.SectorDeputyShip.Contains(x.JobVacancy.SectorEN) || customExportAppsInCompensationStageRequest.SectorDeputyShip.Contains(x.JobVacancy.SectorAR)))

            ).Select(quertString).ToDynamicList();

            return JobAppCustomList;

        }
        public async Task<List<dynamic>> CustomExportAppsInCompensationStageForEMSCompensationTeamManager(CustomExportAppsInCompensationStageRequest customExportAppsInCompensationStageRequest)
        {
            var emp = _selfServiceDbContext.EmployeeProfile.Where(x => x.EmployeeEmail == customExportAppsInCompensationStageRequest.UserEmail).FirstOrDefault();
            string quertString = "new {" + string.Join(",", customExportAppsInCompensationStageRequest.dataCustomeLst) + "}";
            var JobAppCustomList = _selfServiceDbContext.JobApplication.Where(x =>
            (x.JobVacancy.RequestPendingOn.PendingOnCode == PendingOn.EMSCompensation || x.JobVacancy.RequestPendingOn.PendingOnCode == PendingOn.EMSCompensationTeamManager) &&
                   //(!customExcelRecruitersNameAppsInInterviewStageRequest.DateOfInitaitingProcessFrom.HasValue || x.CreatedDate.Value.Date >= customExcelRecruitersNameAppsInInterviewStageRequest.DateOfInitaitingProcessFrom.Value.Date) &&
                   //(!customExcelRecruitersNameAppsInInterviewStageRequest.DateOfInitaitingProcessTo.HasValue || x.CreatedDate.Value.Date <= customExcelRecruitersNameAppsInInterviewStageRequest.DateOfInitaitingProcessTo.Value.Date) &&
                   (x.JobVacancy.SectorCode != null && emp.SectorCode != null && x.JobVacancy.SectorCode == emp.SectorCode) && // end sector condition 
               ((x.JobVacancy.GeneralDepartmentCode != null && emp.GeneralDepartmentCode != null && x.JobVacancy.GeneralDepartmentCode == emp.GeneralDepartmentCode) ||
               (x.JobVacancy.GeneralDepartmentCode == null && emp.GeneralDepartmentCode == null) ||
               (x.JobVacancy.GeneralDepartmentCode != null && emp.GeneralDepartmentCode == null)) &&  //end general department conditions

               ((x.JobVacancy.DepartmentCode != null && emp.DepartmentCode != null && x.JobVacancy.DepartmentCode == emp.DepartmentCode) ||
               (x.JobVacancy.DepartmentCode == null && emp.DepartmentCode == null) ||
               (x.JobVacancy.DepartmentCode != null && emp.DepartmentCode == null)) &&  //end department condition

               ((x.JobVacancy.DevisionCode != null && emp.DevisionCode != null && x.JobVacancy.DevisionCode == emp.DevisionCode) ||
               (x.JobVacancy.DevisionCode == null && emp.DevisionCode == null) ||
               (x.JobVacancy.DevisionCode != null && emp.DevisionCode == null)) && // end devision condition

               ((x.JobVacancy.SectionCode != null && emp.SectionCode != null && x.JobVacancy.SectionCode == emp.SectionCode) ||
               (x.JobVacancy.SectionCode == null && emp.SectionCode == null) ||
               (x.JobVacancy.SectionCode != null && emp.SectionCode == null)) && // end section condition
              ((x.JobVacancy.UnitCode != null && emp.UnitCode != null && x.JobVacancy.UnitCode == emp.UnitCode) ||
              (x.JobVacancy.UnitCode == null && emp.UnitCode == null) ||
              (x.JobVacancy.UnitCode != null && emp.UnitCode == null)) // end unit condition and 6 levels 

           && (!customExportAppsInCompensationStageRequest.Position.Any() || (customExportAppsInCompensationStageRequest.Position.Contains(x.JobVacancy.JobTitleEN) || customExportAppsInCompensationStageRequest.Position.Contains(x.JobVacancy.JobTitleAR))) &&
                   (!customExportAppsInCompensationStageRequest.Location.Any() || (customExportAppsInCompensationStageRequest.Location.Contains(x.JobVacancy.LocationEN) || customExportAppsInCompensationStageRequest.Location.Contains(x.JobVacancy.LocationAR))) &&
                   (!customExportAppsInCompensationStageRequest.SectorDeputyShip.Any() || (customExportAppsInCompensationStageRequest.SectorDeputyShip.Contains(x.JobVacancy.SectorEN) || customExportAppsInCompensationStageRequest.SectorDeputyShip.Contains(x.JobVacancy.SectorAR)))

            ).Select(quertString).ToDynamicList();

            return JobAppCustomList;

        }
        public async Task<List<dynamic>> CustomExportAppsInCompensationStageForEMSDeputyGovernorHR(CustomExportAppsInCompensationStageRequest customExportAppsInCompensationStageRequest)
        {
            var emp = _selfServiceDbContext.EmployeeProfile.Where(x => x.EmployeeEmail == customExportAppsInCompensationStageRequest.UserEmail).FirstOrDefault();
            string quertString = "new {" + string.Join(",", customExportAppsInCompensationStageRequest.dataCustomeLst) + "}";
            var JobAppCustomList = _selfServiceDbContext.JobApplication.Where(x =>
            (x.JobVacancy.RequestPendingOn.PendingOnCode == PendingOn.EMSCompensation || x.JobVacancy.RequestPendingOn.PendingOnCode == PendingOn.EMSCompensationTeamManager) &&
                   //(!customExcelRecruitersNameAppsInInterviewStageRequest.DateOfInitaitingProcessFrom.HasValue || x.CreatedDate.Value.Date >= customExcelRecruitersNameAppsInInterviewStageRequest.DateOfInitaitingProcessFrom.Value.Date) &&
                   //(!customExcelRecruitersNameAppsInInterviewStageRequest.DateOfInitaitingProcessTo.HasValue || x.CreatedDate.Value.Date <= customExcelRecruitersNameAppsInInterviewStageRequest.DateOfInitaitingProcessTo.Value.Date) &&
                   (x.JobVacancy.SectorCode != null && emp.SectorCode != null && x.JobVacancy.SectorCode == emp.SectorCode) && // end sector condition 
               ((x.JobVacancy.GeneralDepartmentCode != null && emp.GeneralDepartmentCode != null && x.JobVacancy.GeneralDepartmentCode == emp.GeneralDepartmentCode) ||
               (x.JobVacancy.GeneralDepartmentCode == null && emp.GeneralDepartmentCode == null) ||
               (x.JobVacancy.GeneralDepartmentCode != null && emp.GeneralDepartmentCode == null)) &&  //end general department conditions

               ((x.JobVacancy.DepartmentCode != null && emp.DepartmentCode != null && x.JobVacancy.DepartmentCode == emp.DepartmentCode) ||
               (x.JobVacancy.DepartmentCode == null && emp.DepartmentCode == null) ||
               (x.JobVacancy.DepartmentCode != null && emp.DepartmentCode == null)) &&  //end department condition

               ((x.JobVacancy.DevisionCode != null && emp.DevisionCode != null && x.JobVacancy.DevisionCode == emp.DevisionCode) ||
               (x.JobVacancy.DevisionCode == null && emp.DevisionCode == null) ||
               (x.JobVacancy.DevisionCode != null && emp.DevisionCode == null)) && // end devision condition

               ((x.JobVacancy.SectionCode != null && emp.SectionCode != null && x.JobVacancy.SectionCode == emp.SectionCode) ||
               (x.JobVacancy.SectionCode == null && emp.SectionCode == null) ||
               (x.JobVacancy.SectionCode != null && emp.SectionCode == null)) && // end section condition
              ((x.JobVacancy.UnitCode != null && emp.UnitCode != null && x.JobVacancy.UnitCode == emp.UnitCode) ||
              (x.JobVacancy.UnitCode == null && emp.UnitCode == null) ||
              (x.JobVacancy.UnitCode != null && emp.UnitCode == null)) // end unit condition and 6 levels 

           && (!customExportAppsInCompensationStageRequest.Position.Any() || (customExportAppsInCompensationStageRequest.Position.Contains(x.JobVacancy.JobTitleEN) || customExportAppsInCompensationStageRequest.Position.Contains(x.JobVacancy.JobTitleAR))) &&
                   (!customExportAppsInCompensationStageRequest.Location.Any() || (customExportAppsInCompensationStageRequest.Location.Contains(x.JobVacancy.LocationEN) || customExportAppsInCompensationStageRequest.Location.Contains(x.JobVacancy.LocationAR))) &&
                   (!customExportAppsInCompensationStageRequest.SectorDeputyShip.Any() || (customExportAppsInCompensationStageRequest.SectorDeputyShip.Contains(x.JobVacancy.SectorEN) || customExportAppsInCompensationStageRequest.SectorDeputyShip.Contains(x.JobVacancy.SectorAR)))

            ).Select(quertString).ToDynamicList();

            return JobAppCustomList;

        }
        public async Task<List<dynamic>> CustomExportAppsInCompensationStageForGovernor(CustomExportAppsInCompensationStageRequest customExportAppsInCompensationStageRequest)
        {
            var emp = _selfServiceDbContext.EmployeeProfile.Where(x => x.EmployeeEmail == customExportAppsInCompensationStageRequest.UserEmail).FirstOrDefault();
            string quertString = "new {" + string.Join(",", customExportAppsInCompensationStageRequest.dataCustomeLst) + "}";
            var JobAppCustomList = _selfServiceDbContext.JobApplication.Where(x =>
            (x.JobVacancy.RequestPendingOn.PendingOnCode == PendingOn.EMSCompensation || x.JobVacancy.RequestPendingOn.PendingOnCode == PendingOn.EMSCompensationTeamManager) &&
                   //(!customExcelRecruitersNameAppsInInterviewStageRequest.DateOfInitaitingProcessFrom.HasValue || x.CreatedDate.Value.Date >= customExcelRecruitersNameAppsInInterviewStageRequest.DateOfInitaitingProcessFrom.Value.Date) &&
                   //(!customExcelRecruitersNameAppsInInterviewStageRequest.DateOfInitaitingProcessTo.HasValue || x.CreatedDate.Value.Date <= customExcelRecruitersNameAppsInInterviewStageRequest.DateOfInitaitingProcessTo.Value.Date) &&
                   (x.JobVacancy.SectorCode != null && emp.SectorCode != null && x.JobVacancy.SectorCode == emp.SectorCode) && // end sector condition 
               ((x.JobVacancy.GeneralDepartmentCode != null && emp.GeneralDepartmentCode != null && x.JobVacancy.GeneralDepartmentCode == emp.GeneralDepartmentCode) ||
               (x.JobVacancy.GeneralDepartmentCode == null && emp.GeneralDepartmentCode == null) ||
               (x.JobVacancy.GeneralDepartmentCode != null && emp.GeneralDepartmentCode == null)) &&  //end general department conditions

               ((x.JobVacancy.DepartmentCode != null && emp.DepartmentCode != null && x.JobVacancy.DepartmentCode == emp.DepartmentCode) ||
               (x.JobVacancy.DepartmentCode == null && emp.DepartmentCode == null) ||
               (x.JobVacancy.DepartmentCode != null && emp.DepartmentCode == null)) &&  //end department condition

               ((x.JobVacancy.DevisionCode != null && emp.DevisionCode != null && x.JobVacancy.DevisionCode == emp.DevisionCode) ||
               (x.JobVacancy.DevisionCode == null && emp.DevisionCode == null) ||
               (x.JobVacancy.DevisionCode != null && emp.DevisionCode == null)) && // end devision condition

               ((x.JobVacancy.SectionCode != null && emp.SectionCode != null && x.JobVacancy.SectionCode == emp.SectionCode) ||
               (x.JobVacancy.SectionCode == null && emp.SectionCode == null) ||
               (x.JobVacancy.SectionCode != null && emp.SectionCode == null)) && // end section condition
              ((x.JobVacancy.UnitCode != null && emp.UnitCode != null && x.JobVacancy.UnitCode == emp.UnitCode) ||
              (x.JobVacancy.UnitCode == null && emp.UnitCode == null) ||
              (x.JobVacancy.UnitCode != null && emp.UnitCode == null)) // end unit condition and 6 levels 

           && (!customExportAppsInCompensationStageRequest.Position.Any() || (customExportAppsInCompensationStageRequest.Position.Contains(x.JobVacancy.JobTitleEN) || customExportAppsInCompensationStageRequest.Position.Contains(x.JobVacancy.JobTitleAR))) &&
                   (!customExportAppsInCompensationStageRequest.Location.Any() || (customExportAppsInCompensationStageRequest.Location.Contains(x.JobVacancy.LocationEN) || customExportAppsInCompensationStageRequest.Location.Contains(x.JobVacancy.LocationAR))) &&
                   (!customExportAppsInCompensationStageRequest.SectorDeputyShip.Any() || (customExportAppsInCompensationStageRequest.SectorDeputyShip.Contains(x.JobVacancy.SectorEN) || customExportAppsInCompensationStageRequest.SectorDeputyShip.Contains(x.JobVacancy.SectorAR)))

            ).Select(quertString).ToDynamicList();

            return JobAppCustomList;

        }

        public async Task<List<dynamic>> CustomApproversNameAppsInFinalApprovalStageExportForRecruiter(CustomExportApproversNameAppsInFinalApprovalStageRequest customExcelAppsInSecurityClearanceStageRequest)
        {
            var emp = _selfServiceDbContext.EmployeeProfile.Where(x => x.EmployeeEmail == customExcelAppsInSecurityClearanceStageRequest.UserEmail).FirstOrDefault();
            string quertString = "new {" + string.Join(",", customExcelAppsInSecurityClearanceStageRequest.dataCustomeLst) + "}";
            var JobAppCustomList = _selfServiceDbContext.JobApplication.Where(x =>
            (x.JobVacancy.RequestPendingOn.PendingOnCode == PendingOn.EMSGMTalentManagementAndPerformance ||
            x.JobVacancy.RequestPendingOn.PendingOnCode == PendingOn.EMSDeputyGovernorHR ||
            x.JobVacancy.RequestPendingOn.PendingOnCode == PendingOn.Governor) &&
                   //(!customExcelRecruitersNameAppsInInterviewStageRequest.DateOfInitaitingProcessFrom.HasValue || x.CreatedDate.Value.Date >= customExcelRecruitersNameAppsInInterviewStageRequest.DateOfInitaitingProcessFrom.Value.Date) &&
                   //(!customExcelRecruitersNameAppsInInterviewStageRequest.DateOfInitaitingProcessTo.HasValue || x.CreatedDate.Value.Date <= customExcelRecruitersNameAppsInInterviewStageRequest.DateOfInitaitingProcessTo.Value.Date) &&
                   (x.JobVacancy.SectorCode != null && emp.SectorCode != null && x.JobVacancy.SectorCode == emp.SectorCode) && // end sector condition 
               ((x.JobVacancy.GeneralDepartmentCode != null && emp.GeneralDepartmentCode != null && x.JobVacancy.GeneralDepartmentCode == emp.GeneralDepartmentCode) ||
               (x.JobVacancy.GeneralDepartmentCode == null && emp.GeneralDepartmentCode == null) ||
               (x.JobVacancy.GeneralDepartmentCode != null && emp.GeneralDepartmentCode == null)) &&  //end general department conditions

               ((x.JobVacancy.DepartmentCode != null && emp.DepartmentCode != null && x.JobVacancy.DepartmentCode == emp.DepartmentCode) ||
               (x.JobVacancy.DepartmentCode == null && emp.DepartmentCode == null) ||
               (x.JobVacancy.DepartmentCode != null && emp.DepartmentCode == null)) &&  //end department condition

               ((x.JobVacancy.DevisionCode != null && emp.DevisionCode != null && x.JobVacancy.DevisionCode == emp.DevisionCode) ||
               (x.JobVacancy.DevisionCode == null && emp.DevisionCode == null) ||
               (x.JobVacancy.DevisionCode != null && emp.DevisionCode == null)) && // end devision condition

               ((x.JobVacancy.SectionCode != null && emp.SectionCode != null && x.JobVacancy.SectionCode == emp.SectionCode) ||
               (x.JobVacancy.SectionCode == null && emp.SectionCode == null) ||
               (x.JobVacancy.SectionCode != null && emp.SectionCode == null)) && // end section condition
              ((x.JobVacancy.UnitCode != null && emp.UnitCode != null && x.JobVacancy.UnitCode == emp.UnitCode) ||
              (x.JobVacancy.UnitCode == null && emp.UnitCode == null) ||
              (x.JobVacancy.UnitCode != null && emp.UnitCode == null)) // end unit condition and 6 levels 

           && (!customExcelAppsInSecurityClearanceStageRequest.Position.Any() || (customExcelAppsInSecurityClearanceStageRequest.Position.Contains(x.JobVacancy.JobTitleEN) || customExcelAppsInSecurityClearanceStageRequest.Position.Contains(x.JobVacancy.JobTitleAR))) &&
                   (!customExcelAppsInSecurityClearanceStageRequest.Location.Any() || (customExcelAppsInSecurityClearanceStageRequest.Location.Contains(x.JobVacancy.LocationEN) || customExcelAppsInSecurityClearanceStageRequest.Location.Contains(x.JobVacancy.LocationAR))) &&
                   (!customExcelAppsInSecurityClearanceStageRequest.SectorDeputyShip.Any() || (customExcelAppsInSecurityClearanceStageRequest.SectorDeputyShip.Contains(x.JobVacancy.SectorEN) || customExcelAppsInSecurityClearanceStageRequest.SectorDeputyShip.Contains(x.JobVacancy.SectorAR)))

            ).Select(quertString).ToDynamicList();

            return JobAppCustomList;

        }

        public async Task<List<dynamic>> CustomApproversNameAppsInFinalApprovalStageExportForHRBP(CustomExportApproversNameAppsInFinalApprovalStageRequest customExcelAppsInSecurityClearanceStageRequest)
        {
            var emp = _selfServiceDbContext.EmployeeProfile.Where(x => x.EmployeeEmail == customExcelAppsInSecurityClearanceStageRequest.UserEmail).FirstOrDefault();
            string quertString = "new {" + string.Join(",", customExcelAppsInSecurityClearanceStageRequest.dataCustomeLst) + "}";
            var JobAppCustomList = _selfServiceDbContext.JobApplication.Where(x =>
            (x.JobVacancy.RequestPendingOn.PendingOnCode == PendingOn.EMSGMTalentManagementAndPerformance ||
            x.JobVacancy.RequestPendingOn.PendingOnCode == PendingOn.EMSDeputyGovernorHR ||
            x.JobVacancy.RequestPendingOn.PendingOnCode == PendingOn.Governor) &&
                   //(!customExcelRecruitersNameAppsInInterviewStageRequest.DateOfInitaitingProcessFrom.HasValue || x.CreatedDate.Value.Date >= customExcelRecruitersNameAppsInInterviewStageRequest.DateOfInitaitingProcessFrom.Value.Date) &&
                   //(!customExcelRecruitersNameAppsInInterviewStageRequest.DateOfInitaitingProcessTo.HasValue || x.CreatedDate.Value.Date <= customExcelRecruitersNameAppsInInterviewStageRequest.DateOfInitaitingProcessTo.Value.Date) &&
                   (x.JobVacancy.SectorCode != null && emp.SectorCode != null && x.JobVacancy.SectorCode == emp.SectorCode) && // end sector condition 
               ((x.JobVacancy.GeneralDepartmentCode != null && emp.GeneralDepartmentCode != null && x.JobVacancy.GeneralDepartmentCode == emp.GeneralDepartmentCode) ||
               (x.JobVacancy.GeneralDepartmentCode == null && emp.GeneralDepartmentCode == null) ||
               (x.JobVacancy.GeneralDepartmentCode != null && emp.GeneralDepartmentCode == null)) &&  //end general department conditions

               ((x.JobVacancy.DepartmentCode != null && emp.DepartmentCode != null && x.JobVacancy.DepartmentCode == emp.DepartmentCode) ||
               (x.JobVacancy.DepartmentCode == null && emp.DepartmentCode == null) ||
               (x.JobVacancy.DepartmentCode != null && emp.DepartmentCode == null)) &&  //end department condition

               ((x.JobVacancy.DevisionCode != null && emp.DevisionCode != null && x.JobVacancy.DevisionCode == emp.DevisionCode) ||
               (x.JobVacancy.DevisionCode == null && emp.DevisionCode == null) ||
               (x.JobVacancy.DevisionCode != null && emp.DevisionCode == null)) && // end devision condition

               ((x.JobVacancy.SectionCode != null && emp.SectionCode != null && x.JobVacancy.SectionCode == emp.SectionCode) ||
               (x.JobVacancy.SectionCode == null && emp.SectionCode == null) ||
               (x.JobVacancy.SectionCode != null && emp.SectionCode == null)) && // end section condition
              ((x.JobVacancy.UnitCode != null && emp.UnitCode != null && x.JobVacancy.UnitCode == emp.UnitCode) ||
              (x.JobVacancy.UnitCode == null && emp.UnitCode == null) ||
              (x.JobVacancy.UnitCode != null && emp.UnitCode == null)) // end unit condition and 6 levels 

           && (!customExcelAppsInSecurityClearanceStageRequest.Position.Any() || (customExcelAppsInSecurityClearanceStageRequest.Position.Contains(x.JobVacancy.JobTitleEN) || customExcelAppsInSecurityClearanceStageRequest.Position.Contains(x.JobVacancy.JobTitleAR))) &&
                   (!customExcelAppsInSecurityClearanceStageRequest.Location.Any() || (customExcelAppsInSecurityClearanceStageRequest.Location.Contains(x.JobVacancy.LocationEN) || customExcelAppsInSecurityClearanceStageRequest.Location.Contains(x.JobVacancy.LocationAR))) &&
                   (!customExcelAppsInSecurityClearanceStageRequest.SectorDeputyShip.Any() || (customExcelAppsInSecurityClearanceStageRequest.SectorDeputyShip.Contains(x.JobVacancy.SectorEN) || customExcelAppsInSecurityClearanceStageRequest.SectorDeputyShip.Contains(x.JobVacancy.SectorAR)))

            ).Select(quertString).ToDynamicList();

            return JobAppCustomList;

        }


        #endregion
    }
}

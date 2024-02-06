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
                case Domain.Enum.SortType.ASC: query = query.OrderBy(a => (a.InternalJobScoring ?? 0) + (a.SpecialCaseScoring ?? 0)).ThenBy(a => a.TieBreakScoring); break;
                case Domain.Enum.SortType.DESC: query = query.OrderByDescending(a => (a.InternalJobScoring ?? 0) + (a.SpecialCaseScoring ?? 0)).ThenByDescending(a => a.TieBreakScoring); break;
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
                case Domain.Enum.SortType.ASC: query = query.OrderBy(a => (a.InternalJobScoring ?? 0) + (a.SpecialCaseScoring ?? 0)).ThenBy(a => a.TieBreakScoring); break;
                case Domain.Enum.SortType.DESC: query = query.OrderByDescending(a => (a.InternalJobScoring ?? 0) + (a.SpecialCaseScoring ?? 0)).ThenByDescending(a => a.TieBreakScoring); break;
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
                && a.IsRecruiterSelected == true && a.RequestStatusId != (int)Status.Rejected && !a.IsWithdrawal && a.NewRank != null)
               .OrderBy(a => a.NewRank).AsQueryable().AsNoTracking();

            query = query.Include(a => a.JobVacancy).ThenInclude(jv => jv.EmployeesJobVacancies);
            return await query.ToListAsync();
        }

        public async Task<JobApplication> GetFirstJobApplication(string jobVacancyRequestOrder)
        {
            var query = _selfServiceDbContext.JobApplication.Where(a => a.JobVacancyRequestOrder == jobVacancyRequestOrder
               && a.IsRecruiterSelected == true && a.NewRank != null)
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
           (customeExportHandoveRequest.Position==null || (customeExportHandoveRequest.Position==x.JobVacancy.Code)) &&
           (customeExportHandoveRequest.Location==null || (customeExportHandoveRequest.Location==x.JobVacancy.LocationCode)) &&
           (customeExportHandoveRequest.SectorDeputyShip==null || (customeExportHandoveRequest.SectorDeputyShip==x.JobVacancy.SectorCode)) &&
            x.IsApplicationAccepted == true &&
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
                    (string.IsNullOrWhiteSpace(customeExportAppNumberRequest.PositionList) || (!string.IsNullOrWhiteSpace(customeExportAppNumberRequest.PositionList) && customeExportAppNumberRequest.PositionList.Equals(x.JobVacancy.Code))) &&
                    (string.IsNullOrWhiteSpace(customeExportAppNumberRequest.LocationList) || (!string.IsNullOrWhiteSpace(customeExportAppNumberRequest.LocationList) && customeExportAppNumberRequest.LocationList.Equals(x.JobVacancy.SectorCode)))


            ).Select(quertString).ToDynamicList();




            return JobAppCustomList;
        }

        public async Task<List<dynamic>> CustomAppAvgInZatcaExport(CustomExcelAppAvgTimeOfServiceInZatcaRequest customeExportAppAvgTimeOfServiceInZatcaRequest)
        {
            string quertString = "new {" + string.Join(",", customeExportAppAvgTimeOfServiceInZatcaRequest.dataCustomeLst) + "}";
            var JobAppCustomList = _selfServiceDbContext.JobApplication.Where(x => (customeExportAppAvgTimeOfServiceInZatcaRequest.ApplicationDateFrom == null || (x.CreatedDate.Value.Date >= customeExportAppAvgTimeOfServiceInZatcaRequest.ApplicationDateFrom.Value.Date)) &&
                   (customeExportAppAvgTimeOfServiceInZatcaRequest.ApplicationDateTo == null || (x.CreatedDate.Value.Date <= customeExportAppAvgTimeOfServiceInZatcaRequest.ApplicationDateTo.Value.Date)) &&
                   (string.IsNullOrWhiteSpace(customeExportAppAvgTimeOfServiceInZatcaRequest.PositionList) || (!string.IsNullOrWhiteSpace(customeExportAppAvgTimeOfServiceInZatcaRequest.PositionList) && customeExportAppAvgTimeOfServiceInZatcaRequest.PositionList.Equals(x.JobVacancy.Code))) &&
                   (string.IsNullOrWhiteSpace(customeExportAppAvgTimeOfServiceInZatcaRequest.LocationList) || (!string.IsNullOrWhiteSpace(customeExportAppAvgTimeOfServiceInZatcaRequest.LocationList) && customeExportAppAvgTimeOfServiceInZatcaRequest.LocationList.Equals(x.JobVacancy.LocationCode)))

            ).Select(quertString).ToDynamicList();

            return JobAppCustomList;

        }

        public async Task<List<dynamic>> CustomAppAvgYearsOfExperienceExport(CustomExcelAppAvgYearsOfExperienceRequest customeExportAppAvgYearsOfExperienceRequest)
        {
            string quertString = "new {" + string.Join(",", customeExportAppAvgYearsOfExperienceRequest.dataCustomeLst) + "}";
            var JobAppCustomList = _selfServiceDbContext.JobApplication.Where(x => (customeExportAppAvgYearsOfExperienceRequest.ApplicationDateFrom == null || (x.CreatedDate.Value.Date >= customeExportAppAvgYearsOfExperienceRequest.ApplicationDateFrom.Value.Date)) &&
                   (customeExportAppAvgYearsOfExperienceRequest.ApplicationDateTo == null || (x.CreatedDate.Value.Date <= customeExportAppAvgYearsOfExperienceRequest.ApplicationDateTo.Value.Date)) &&
                   (string.IsNullOrWhiteSpace(customeExportAppAvgYearsOfExperienceRequest.PositionList) || (!string.IsNullOrWhiteSpace(customeExportAppAvgYearsOfExperienceRequest.PositionList) && customeExportAppAvgYearsOfExperienceRequest.PositionList.Equals(x.JobVacancy.Code))) &&
                   (string.IsNullOrWhiteSpace(customeExportAppAvgYearsOfExperienceRequest.LocationList) || (!string.IsNullOrWhiteSpace(customeExportAppAvgYearsOfExperienceRequest.LocationList) && customeExportAppAvgYearsOfExperienceRequest.LocationList.Equals(x.JobVacancy.LocationCode)))

            ).Select(quertString).ToDynamicList();

            return JobAppCustomList;

        }

        public async Task<List<dynamic>> CustomAverageTimeOfClosingPositionsExport(CustomExcelAverageTimeOfClosingPositionsRequest customExportAvgTimeOfClosingPositionsRequest)
        {
            string quertString = "new {" + string.Join(",", customExportAvgTimeOfClosingPositionsRequest.dataCustomeLst) + "}";
            var JobAppCustomList = _selfServiceDbContext.JobApplication.Where(x => (customExportAvgTimeOfClosingPositionsRequest.ClosingDateFrom == null || (x.JobVacancy.ClosingDate.Value.Date >= customExportAvgTimeOfClosingPositionsRequest.ClosingDateFrom.Value.Date)) &&
                   (customExportAvgTimeOfClosingPositionsRequest.ClosingDateTo == null || (x.JobVacancy.ClosingDate.Value.Date <= customExportAvgTimeOfClosingPositionsRequest.ClosingDateTo.Value.Date)) &&
                   (string.IsNullOrWhiteSpace(customExportAvgTimeOfClosingPositionsRequest.PositionList) || (!string.IsNullOrWhiteSpace(customExportAvgTimeOfClosingPositionsRequest.PositionList) && customExportAvgTimeOfClosingPositionsRequest.PositionList.Equals(x.JobVacancy.Code))) &&
                   (string.IsNullOrWhiteSpace(customExportAvgTimeOfClosingPositionsRequest.LocationList) || (!string.IsNullOrWhiteSpace(customExportAvgTimeOfClosingPositionsRequest.LocationList) && customExportAvgTimeOfClosingPositionsRequest.LocationList.Equals(x.JobVacancy.LocationCode))) &&
                   (x.JobVacancy.RequestStatusId == (int)SelfService.Domain.Enum.Status.Closed || x.JobVacancy.RequestStatusId == (int)SelfService.Domain.Enum.Status.Completed)

            ).Select(quertString).ToDynamicList();

            return JobAppCustomList;

        }

        public async Task<List<dynamic>> CustomExportAllNumberOfPositionsFilledUsingJobPosting(CustomExcelNumberOfPositionsFilledUsingJobPostingRequest customExcelNumOfPosFilledJobPostingRequest)
        {
            string quertString = "new {" + string.Join(",", customExcelNumOfPosFilledJobPostingRequest.dataCustomeLst) + "}";
            var JobAppCustomList = _selfServiceDbContext.JobApplication.Where(x => x.IsApplicationAccepted == true && (customExcelNumOfPosFilledJobPostingRequest.EffectiveDateFrom == null || (x.CreatedDate.Value.Date >= customExcelNumOfPosFilledJobPostingRequest.EffectiveDateFrom.Value.Date)) &&
                   (customExcelNumOfPosFilledJobPostingRequest.EffectiveDateTo == null || (x.CreatedDate.Value.Date <= customExcelNumOfPosFilledJobPostingRequest.EffectiveDateTo.Value.Date)) &&//change effctive date to close date
                   (string.IsNullOrWhiteSpace(customExcelNumOfPosFilledJobPostingRequest.PositionList) || (string.IsNullOrWhiteSpace(customExcelNumOfPosFilledJobPostingRequest.PositionList) && customExcelNumOfPosFilledJobPostingRequest.PositionList.Equals(x.JobVacancy.Code))) &&
                   (string.IsNullOrWhiteSpace(customExcelNumOfPosFilledJobPostingRequest.LocationList) || (!string.IsNullOrWhiteSpace(customExcelNumOfPosFilledJobPostingRequest.LocationList) && customExcelNumOfPosFilledJobPostingRequest.LocationList.Equals(x.JobVacancy.LocationCode))) &&
                   (x.JobVacancy.RequestStatusId == (int)SelfService.Domain.Enum.Status.Completed)
            ).Select(quertString).ToDynamicList();

            return JobAppCustomList;

        }

        public async Task<List<dynamic>> CustumExportAllTotalNumberOfAppPerCurrentSector(CustomExcelNumOfApplPerCurrentSectorRequest customExcelNumOfApplPerCurrentSectorRequest)
        {
            string quertString = "new {" + string.Join(",", customExcelNumOfApplPerCurrentSectorRequest.dataCustomeLst) + "}";
            var JobAppCustomList = _selfServiceDbContext.JobApplication.Where(x => (customExcelNumOfApplPerCurrentSectorRequest.ApplicationDateFrom == null || (x.CreatedDate.Value.Date >= customExcelNumOfApplPerCurrentSectorRequest.ApplicationDateFrom.Value.Date)) &&
                    (customExcelNumOfApplPerCurrentSectorRequest.ApplicationDateTo == null || (x.CreatedDate.Value.Date <= customExcelNumOfApplPerCurrentSectorRequest.ApplicationDateTo.Value.Date)) &&
                    (string.IsNullOrWhiteSpace(customExcelNumOfApplPerCurrentSectorRequest.PositionList) || (!string.IsNullOrWhiteSpace(customExcelNumOfApplPerCurrentSectorRequest.PositionList) && customExcelNumOfApplPerCurrentSectorRequest.PositionList.Equals(x.JobVacancy.Code))) &&
                    (string.IsNullOrWhiteSpace(customExcelNumOfApplPerCurrentSectorRequest.LocationList) || (!string.IsNullOrWhiteSpace(customExcelNumOfApplPerCurrentSectorRequest.LocationList) && customExcelNumOfApplPerCurrentSectorRequest.LocationList.Equals(x.JobVacancy.LocationCode))) &&
                    (x.SectorId == x.JobVacancy.SectorCode)
            ).Select(quertString).ToDynamicList();

            return JobAppCustomList;

        }

        public async Task<List<dynamic>> CustumExportAllTotalNumberOfAppPerCurrentLocation(CustomExcelNumOfApplPerCurrentLocationRequest customExcelNumOfApplPerCurrentLocationRequest)
        {
            string quertString = "new {" + string.Join(",", customExcelNumOfApplPerCurrentLocationRequest.dataCustomeLst) + "}";
            var JobAppCustomList = _selfServiceDbContext.JobApplication.Where(x => (customExcelNumOfApplPerCurrentLocationRequest.ApplicationDateFrom == null || (x.CreatedDate.Value.Date >= customExcelNumOfApplPerCurrentLocationRequest.ApplicationDateFrom.Value.Date)) &&
                   (customExcelNumOfApplPerCurrentLocationRequest.ApplicationDateTo == null || (x.CreatedDate.Value.Date <= customExcelNumOfApplPerCurrentLocationRequest.ApplicationDateTo.Value.Date)) &&
                   (string.IsNullOrWhiteSpace(customExcelNumOfApplPerCurrentLocationRequest.PositionList) || (!string.IsNullOrWhiteSpace(customExcelNumOfApplPerCurrentLocationRequest.PositionList) && customExcelNumOfApplPerCurrentLocationRequest.PositionList.Equals(x.JobVacancy.Code))) &&
                   (string.IsNullOrWhiteSpace(customExcelNumOfApplPerCurrentLocationRequest.LocationList) || (string.IsNullOrWhiteSpace(customExcelNumOfApplPerCurrentLocationRequest.LocationList) && customExcelNumOfApplPerCurrentLocationRequest.LocationList.Equals(x.JobVacancy.LocationCode))) &&
                   (x.LocationId == x.JobVacancy.LocationCode)
                   ).Select(quertString).ToDynamicList();

            return JobAppCustomList;

        }

        public async Task<List<dynamic>> CustumExportAllTotalNumberOfAppPerFutureSector(CustomExcelNumOfApplPerFutureSectorRequest customExcelNumOfApplPerFutureSectorRequest)
        {
            string quertString = "new {" + string.Join(",", customExcelNumOfApplPerFutureSectorRequest.dataCustomeLst) + "}";
            var JobAppCustomList = _selfServiceDbContext.JobApplication.Where(x => (customExcelNumOfApplPerFutureSectorRequest.ApplicationDateFrom == null || (x.CreatedDate.Value.Date >= customExcelNumOfApplPerFutureSectorRequest.ApplicationDateFrom.Value.Date)) &&
                   (customExcelNumOfApplPerFutureSectorRequest.ApplicationDateTo == null || (x.CreatedDate.Value.Date <= customExcelNumOfApplPerFutureSectorRequest.ApplicationDateTo.Value.Date)) &&
                   (string.IsNullOrWhiteSpace(customExcelNumOfApplPerFutureSectorRequest.PositionList) || (!string.IsNullOrWhiteSpace(customExcelNumOfApplPerFutureSectorRequest.PositionList) && customExcelNumOfApplPerFutureSectorRequest.PositionList.Equals(x.JobVacancy.Code))) &&
                   (string.IsNullOrWhiteSpace(customExcelNumOfApplPerFutureSectorRequest.LocationList) || (!string.IsNullOrWhiteSpace(customExcelNumOfApplPerFutureSectorRequest.LocationList) && customExcelNumOfApplPerFutureSectorRequest.LocationList.Equals(x.JobVacancy.LocationCode))) &&
                   (x.SectorId != x.JobVacancy.SectorCode)
            ).Select(quertString).ToDynamicList();

            return JobAppCustomList;

        }

        public async Task<List<dynamic>> CustumExportAllTotalNumberOfAppPerFutureLocation(CustomExcelNumOfApplPerFutureLocationRequest customExcelNumOfApplPerFutureLocationRequest)
        {
            string quertString = "new {" + string.Join(",", customExcelNumOfApplPerFutureLocationRequest.dataCustomeLst) + "}";
            var JobAppCustomList = _selfServiceDbContext.JobApplication.Where(x => (customExcelNumOfApplPerFutureLocationRequest.ApplicationDateFrom == null || (x.CreatedDate.Value.Date >= customExcelNumOfApplPerFutureLocationRequest.ApplicationDateFrom.Value.Date)) &&
                   (customExcelNumOfApplPerFutureLocationRequest.ApplicationDateTo == null || (x.CreatedDate.Value.Date <= customExcelNumOfApplPerFutureLocationRequest.ApplicationDateTo.Value.Date)) &&
                   (string.IsNullOrWhiteSpace(customExcelNumOfApplPerFutureLocationRequest.PositionList) || (!string.IsNullOrWhiteSpace(customExcelNumOfApplPerFutureLocationRequest.PositionList) && customExcelNumOfApplPerFutureLocationRequest.PositionList.Equals(x.JobVacancy.Code))) &&
                   (string.IsNullOrWhiteSpace(customExcelNumOfApplPerFutureLocationRequest.LocationList) || (!string.IsNullOrWhiteSpace(customExcelNumOfApplPerFutureLocationRequest.LocationList) && customExcelNumOfApplPerFutureLocationRequest.LocationList.Equals(x.JobVacancy.LocationCode))) &&
                   (x.LocationId != x.JobVacancy.LocationCode)
            ).Select(quertString).ToDynamicList();

            return JobAppCustomList;

        }

        public async Task<List<dynamic>> CustumExportNumOfAppRejectedByCurrentManager(CustomExcelNumOfAppRejectedByCurrentManagerRequest customExcelNumOfAppRejectedByCurrentManagerRequest)
        {
            string quertString = "new {" + string.Join(",", customExcelNumOfAppRejectedByCurrentManagerRequest.dataCustomeLst) + "}";
            var JobAppCustomList = _selfServiceDbContext.JobApplication.Where(x => (customExcelNumOfAppRejectedByCurrentManagerRequest.ApplicationDateFrom == null || (x.CreatedDate.Value.Date >= customExcelNumOfAppRejectedByCurrentManagerRequest.ApplicationDateFrom.Value.Date)) &&
                   (customExcelNumOfAppRejectedByCurrentManagerRequest.ApplicationDateTo == null || (x.CreatedDate.Value.Date <= customExcelNumOfAppRejectedByCurrentManagerRequest.ApplicationDateTo.Value.Date)) &&
                   (string.IsNullOrWhiteSpace(customExcelNumOfAppRejectedByCurrentManagerRequest.PositionList) || (!string.IsNullOrWhiteSpace(customExcelNumOfAppRejectedByCurrentManagerRequest.PositionList) && customExcelNumOfAppRejectedByCurrentManagerRequest.PositionList.Equals(x.JobVacancy.Code))) &&
                   (string.IsNullOrWhiteSpace(customExcelNumOfAppRejectedByCurrentManagerRequest.LocationList) || (!string.IsNullOrWhiteSpace(customExcelNumOfAppRejectedByCurrentManagerRequest.LocationList) && customExcelNumOfAppRejectedByCurrentManagerRequest.LocationList.Equals(x.JobVacancy.LocationCode))) &&
                   (x.RequestStatusId == (int)SelfService.Domain.Enum.Status.Rejected && x.RequestPendingOn.PendingOnCode == SelfService.Domain.Enum.PendingOn.DIRECTMANAGER)

            ).Select(quertString).ToDynamicList();

            return JobAppCustomList;

        }

        public async Task<List<dynamic>> CustumExportNumOfRejectedAppByBusiness(CustomExcelNumOfRejectedAppByBusinessRequest customExcelNumOfRejectedAppByBusinessRequest)
        {
            string quertString = "new {" + string.Join(",", customExcelNumOfRejectedAppByBusinessRequest.dataCustomeLst) + "}";
            var JobAppCustomList = _selfServiceDbContext.JobApplication.Where(x => (customExcelNumOfRejectedAppByBusinessRequest.ApplicationDateFrom == null || (x.CreatedDate.Value.Date >= customExcelNumOfRejectedAppByBusinessRequest.ApplicationDateFrom.Value.Date)) &&
                   (customExcelNumOfRejectedAppByBusinessRequest.ApplicationDateTo == null || (x.CreatedDate.Value.Date <= customExcelNumOfRejectedAppByBusinessRequest.ApplicationDateTo.Value.Date)) &&
                   (string.IsNullOrWhiteSpace(customExcelNumOfRejectedAppByBusinessRequest.PositionList) || (!string.IsNullOrWhiteSpace(customExcelNumOfRejectedAppByBusinessRequest.PositionList) && customExcelNumOfRejectedAppByBusinessRequest.PositionList.Equals(x.JobVacancy.Code))) &&
                   (string.IsNullOrWhiteSpace(customExcelNumOfRejectedAppByBusinessRequest.LocationList) || (!string.IsNullOrWhiteSpace(customExcelNumOfRejectedAppByBusinessRequest.LocationList) && customExcelNumOfRejectedAppByBusinessRequest.LocationList.Equals(x.JobVacancy.LocationCode))) &&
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
                   (customExcelJobApplicationsRequest.Position==null || (customExcelJobApplicationsRequest.Position==x.JobVacancy.Code)) &&
                   (customExcelJobApplicationsRequest.Location == null || (customExcelJobApplicationsRequest.Location==x.JobVacancy.LocationCode))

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
                    (customExcelJobApplicationsRequest.Position == null || (customExcelJobApplicationsRequest.Position == x.JobVacancy.Code)) &&
                   (customExcelJobApplicationsRequest.Location == null || (customExcelJobApplicationsRequest.Location == x.JobVacancy.LocationCode))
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
                   
                   (customExcelJobApplicationsRequest.Position == null || (customExcelJobApplicationsRequest.Position == x.JobVacancy.Code)) &&
                   (customExcelJobApplicationsRequest.Location == null || (customExcelJobApplicationsRequest.Location == x.JobVacancy.LocationCode))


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

                  (customExcelJobApplicationsRequest.Position == null || (customExcelJobApplicationsRequest.Position == x.JobVacancy.Code)) &&
                   (customExcelJobApplicationsRequest.Location == null || (customExcelJobApplicationsRequest.Location == x.JobVacancy.LocationCode))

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

                   (customExcelJobApplicationsRequest.Position == null || (customExcelJobApplicationsRequest.Position == x.JobVacancy.Code)) &&
                   (customExcelJobApplicationsRequest.Location == null || (customExcelJobApplicationsRequest.Location == x.JobVacancy.LocationCode))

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

                   (customExcelAppsInCurrentManagerApprovalStageRequest.Position==null || (customExcelAppsInCurrentManagerApprovalStageRequest.Position==x.JobVacancy.Code)) &&
                   (customExcelAppsInCurrentManagerApprovalStageRequest.Location==null || (customExcelAppsInCurrentManagerApprovalStageRequest.Location==x.JobVacancy.LocationCode))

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
           && (customExcelRecruitersNameAppsInInterviewStageRequest.Position==null || (customExcelRecruitersNameAppsInInterviewStageRequest.Position==x.JobVacancy.Code)) &&
                   (customExcelRecruitersNameAppsInInterviewStageRequest.Location==null || (customExcelRecruitersNameAppsInInterviewStageRequest.Location==x.JobVacancy.LocationEN)) &&
                   (customExcelRecruitersNameAppsInInterviewStageRequest.SectorDeputyShip==null|| (customExcelRecruitersNameAppsInInterviewStageRequest.SectorDeputyShip==x.JobVacancy.SectorCode))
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

           && (customExcelAppsInAssessmentStageRequest.Position==null|| (customExcelAppsInAssessmentStageRequest.Position==x.JobVacancy.Code)) &&
                   (customExcelAppsInAssessmentStageRequest.Location==null || (customExcelAppsInAssessmentStageRequest.Location==x.JobVacancy.Code)) &&
                   (customExcelAppsInAssessmentStageRequest.SectorDeputyShip==null || (customExcelAppsInAssessmentStageRequest.SectorDeputyShip==x.JobVacancy.SectorCode))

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
                 && (customExcelAppsInAssessmentStageRequest.Position == null || (customExcelAppsInAssessmentStageRequest.Position == x.JobVacancy.Code)) &&
                   (customExcelAppsInAssessmentStageRequest.Location == null || (customExcelAppsInAssessmentStageRequest.Location == x.JobVacancy.Code)) &&
                   (customExcelAppsInAssessmentStageRequest.SectorDeputyShip == null || (customExcelAppsInAssessmentStageRequest.SectorDeputyShip == x.JobVacancy.SectorCode))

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

           && (customExcelAppsInAssessmentStageRequest.Position == null || (customExcelAppsInAssessmentStageRequest.Position == x.JobVacancy.Code)) &&
                   (customExcelAppsInAssessmentStageRequest.Location == null || (customExcelAppsInAssessmentStageRequest.Location == x.JobVacancy.Code)) &&
                   (customExcelAppsInAssessmentStageRequest.SectorDeputyShip == null || (customExcelAppsInAssessmentStageRequest.SectorDeputyShip == x.JobVacancy.SectorCode))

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

         && (customExcelAppsInAssessmentStageRequest.Position == null || (customExcelAppsInAssessmentStageRequest.Position == x.JobVacancy.Code)) &&
                   (customExcelAppsInAssessmentStageRequest.Location == null || (customExcelAppsInAssessmentStageRequest.Location == x.JobVacancy.Code)) &&
                   (customExcelAppsInAssessmentStageRequest.SectorDeputyShip == null || (customExcelAppsInAssessmentStageRequest.SectorDeputyShip == x.JobVacancy.SectorCode))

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

           && (customExcelAppsInAssessmentStageRequest.Position == null || (customExcelAppsInAssessmentStageRequest.Position == x.JobVacancy.Code)) &&
                   (customExcelAppsInAssessmentStageRequest.Location == null || (customExcelAppsInAssessmentStageRequest.Location == x.JobVacancy.Code)) &&
                   (customExcelAppsInAssessmentStageRequest.SectorDeputyShip == null || (customExcelAppsInAssessmentStageRequest.SectorDeputyShip == x.JobVacancy.SectorCode))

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

             && (customExcelAppsInBusinessLineApprovalStageRequest.Position == null || (customExcelAppsInBusinessLineApprovalStageRequest.Position == x.JobVacancy.Code)) &&
                   (customExcelAppsInBusinessLineApprovalStageRequest.Location == null || (customExcelAppsInBusinessLineApprovalStageRequest.Location == x.JobVacancy.Code)) &&
                   (customExcelAppsInBusinessLineApprovalStageRequest.SectorDeputyShip == null || (customExcelAppsInBusinessLineApprovalStageRequest.SectorDeputyShip == x.JobVacancy.SectorCode))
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
              && (customExcelAppsInBusinessLineApprovalStageRequest.Position == null || (customExcelAppsInBusinessLineApprovalStageRequest.Position == x.JobVacancy.Code)) &&
                   (customExcelAppsInBusinessLineApprovalStageRequest.Location == null || (customExcelAppsInBusinessLineApprovalStageRequest.Location == x.JobVacancy.Code)) &&
                   (customExcelAppsInBusinessLineApprovalStageRequest.SectorDeputyShip == null || (customExcelAppsInBusinessLineApprovalStageRequest.SectorDeputyShip == x.JobVacancy.SectorCode))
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
                     && (customExcelAppsInSecurityClearanceStageRequest.Position == null || (customExcelAppsInSecurityClearanceStageRequest.Position == x.JobVacancy.Code)) &&
                   (customExcelAppsInSecurityClearanceStageRequest.Location == null || (customExcelAppsInSecurityClearanceStageRequest.Location == x.JobVacancy.LocationCode)) &&
                   (customExcelAppsInSecurityClearanceStageRequest.SectorDeputyShip == null || (customExcelAppsInSecurityClearanceStageRequest.SectorDeputyShip == x.JobVacancy.SectorCode))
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

           && (customExcelAppsInSecurityClearanceStageRequest.Position == null || (customExcelAppsInSecurityClearanceStageRequest.Position == x.JobVacancy.Code)) &&
                   (customExcelAppsInSecurityClearanceStageRequest.Location == null || (customExcelAppsInSecurityClearanceStageRequest.Location == x.JobVacancy.LocationCode)) &&
                   (customExcelAppsInSecurityClearanceStageRequest.SectorDeputyShip == null || (customExcelAppsInSecurityClearanceStageRequest.SectorDeputyShip == x.JobVacancy.SectorCode))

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

           && (customExportAppsInCompensationStageRequest.Position==null || (customExportAppsInCompensationStageRequest.Position==x.JobVacancy.Code) ) &&
                   (customExportAppsInCompensationStageRequest.Location == null || (customExportAppsInCompensationStageRequest.Location==x.JobVacancy.LocationCode)) &&
                   (customExportAppsInCompensationStageRequest.SectorDeputyShip == null || (customExportAppsInCompensationStageRequest.SectorDeputyShip==x.JobVacancy.SectorCode))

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

                    && (customExportAppsInCompensationStageRequest.Position == null || (customExportAppsInCompensationStageRequest.Position == x.JobVacancy.Code)) &&
                   (customExportAppsInCompensationStageRequest.Location == null || (customExportAppsInCompensationStageRequest.Location == x.JobVacancy.LocationCode)) &&
                   (customExportAppsInCompensationStageRequest.SectorDeputyShip == null || (customExportAppsInCompensationStageRequest.SectorDeputyShip == x.JobVacancy.SectorCode))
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

                   && (customExportAppsInCompensationStageRequest.Position == null || (customExportAppsInCompensationStageRequest.Position == x.JobVacancy.Code)) &&
                   (customExportAppsInCompensationStageRequest.Location == null || (customExportAppsInCompensationStageRequest.Location == x.JobVacancy.LocationCode)) &&
                   (customExportAppsInCompensationStageRequest.SectorDeputyShip == null || (customExportAppsInCompensationStageRequest.SectorDeputyShip == x.JobVacancy.SectorCode))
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

                  && (customExportAppsInCompensationStageRequest.Position == null || (customExportAppsInCompensationStageRequest.Position == x.JobVacancy.Code)) &&
                   (customExportAppsInCompensationStageRequest.Location == null || (customExportAppsInCompensationStageRequest.Location == x.JobVacancy.LocationCode)) &&
                   (customExportAppsInCompensationStageRequest.SectorDeputyShip == null || (customExportAppsInCompensationStageRequest.SectorDeputyShip == x.JobVacancy.SectorCode))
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

          && (customExcelAppsInSecurityClearanceStageRequest.Position == null || (customExcelAppsInSecurityClearanceStageRequest.Position == x.JobVacancy.Code)) &&
                   (customExcelAppsInSecurityClearanceStageRequest.Location == null || (customExcelAppsInSecurityClearanceStageRequest.Location == x.JobVacancy.LocationCode)) &&
                   (customExcelAppsInSecurityClearanceStageRequest.SectorDeputyShip == null || (customExcelAppsInSecurityClearanceStageRequest.SectorDeputyShip == x.JobVacancy.SectorCode))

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


          && (customExcelAppsInSecurityClearanceStageRequest.Position == null || (customExcelAppsInSecurityClearanceStageRequest.Position == x.JobVacancy.Code)) &&
                   (customExcelAppsInSecurityClearanceStageRequest.Location == null || (customExcelAppsInSecurityClearanceStageRequest.Location == x.JobVacancy.LocationCode)) &&
                   (customExcelAppsInSecurityClearanceStageRequest.SectorDeputyShip == null || (customExcelAppsInSecurityClearanceStageRequest.SectorDeputyShip == x.JobVacancy.SectorCode))
            ).Select(quertString).ToDynamicList();

            return JobAppCustomList;

        }


        #endregion
    }
}

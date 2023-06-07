using Microsoft.EntityFrameworkCore;
using MoreLinq;
using SelfService.DAL.DataContext;
using SelfService.Domain.Abstraction;
using SelfService.Domain.DTO.JobApplication;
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
            var applications = _dbContext.Set<JobApplication>().Where(a => a.JobVacancyRequestOrder == dto.JobVacancyRequestOrder).AsQueryable();
            applications.Where(a => dto.SelectedApplicationIds.Contains(a.Id)).ForEach(a => a.IsRecruiterSelected = true);
            applications.Where(a => !dto.SelectedApplicationIds.Contains(a.Id))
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
                 && a.IsRecruiterSelected != true && !a.IsWithdrawal && a.RequestStatusId != (int)Status.Rejected)
                .OrderByDescending(a => a.InternalJobScoring + a.SpecialCaseScoring).ThenByDescending(a => a.TieBreakScoring)
                .AsQueryable().AsNoTracking();

            if (!string.IsNullOrEmpty(filterEntity.EmployeeEmail))
                query = query.Where(a => Regex.GetUserId(filterEntity.EmployeeEmail).ToLower().Contains(a.CreatedByUserId.ToLower()));

            if (!string.IsNullOrEmpty(filterEntity.LocationId))
                query = query.Where(a => a.LocationId == filterEntity.LocationId);

            if (!string.IsNullOrEmpty(filterEntity.JobTitelId))
                query = query.Where(a => a.JobCode == filterEntity.JobTitelId);

            if (filterEntity.Score != null && filterEntity.Score?.From != null && filterEntity.Score?.To != null)
                query = query.Where(a => a.InternalJobScoring + a.SpecialCaseScoring > filterEntity.Score.From &&
                    a.InternalJobScoring + a.SpecialCaseScoring <= filterEntity.Score.To);
            return (query.Count(), await query.Skip(filterEntity.Skip).Take(filterEntity.Take).ToListAsync());
        }

        public async Task<List<JobApplication>> GetEmployeeApplicationJobVacanciesForRecruiterSettingInterview(JobVacancyApplicationsForRecruiterSettingInterviewFilterDto filter)
        {
            var query = _selfServiceDbContext.JobApplication.Where(a => a.JobVacancyRequestOrder == filter.JobVacancyRequestOrder
                && a.IsRecruiterSelected == true && !a.IsWithdrawal && a.RequestStatusId != (int)Status.Rejected)
               .OrderByDescending(a => a.InternalJobScoring + a.SpecialCaseScoring).ThenByDescending(a => a.TieBreakScoring)
               .AsQueryable().AsNoTracking();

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
               && a.IsRecruiterSelected == true && !a.IsWithdrawal && a.RequestStatusId != (int)Status.Rejected)
              .OrderByDescending(a => a.NewRank).AsQueryable().AsNoTracking();

            query = query.Include(a => a.JobVacancy).ThenInclude(jv => jv.EmployeesJobVacancies);
            return await query.ToListAsync();
        }

        public async Task<JobApplication> GetFirstJobApplication(string jobVacancyRequestOrder)
        {
            var query = _selfServiceDbContext.JobApplication.Where(a => a.JobVacancyRequestOrder == jobVacancyRequestOrder
               && a.IsRecruiterSelected == true && !a.IsWithdrawal && a.RequestStatusId != (int)Status.Rejected)
              .OrderByDescending(a => a.NewRank).AsQueryable();

            return await query.FirstOrDefaultAsync();
        }
    }
}

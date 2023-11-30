using Microsoft.EntityFrameworkCore;
using SelfService.Domain.Abstraction;
using SelfService.Services.Services.InternalJobOverviewDashboardService.InternalJobOverviewDashboardDto;
using System;
using System.Linq;
using System.Linq.Dynamic.Core;
using System.Threading;
using System.Threading.Tasks;
using Youxel.BaseServices;
using Youxel.BaseServices.Models;
using Youxel.Dtos;

namespace SelfService.Services.Services.InternalJobOverviewDashboardService
{
    public class InternalJobOverviewDashboardService : ServiceResponse, IInternalJobOverviewDashboardService
    {
        private readonly IJobVacancyRepository _jobVacancyRepository;
        private readonly IJobApplicationRepository _jobApplicationRepository;
        private readonly Language _language;

        public InternalJobOverviewDashboardService(
        IJobVacancyRepository jobVacancyRepository,
        IJobApplicationRepository jobApplicationRepository)
        {
            _jobVacancyRepository = jobVacancyRepository;
            _jobApplicationRepository = jobApplicationRepository;
            _language = Thread.CurrentThread.CurrentCulture.TwoLetterISOLanguageName == "en"
             ? Language.En
             : Language.Ar;

        }
        public async Task<ServiceOutput> GetOverviewDashboardCardsCounts(InternalJobOverviewDashboardRequest filter)
        {
            var getClosePositions = await _jobApplicationRepository.FindAllAsync(x =>
                x.JobVacancy.RequestStatusId == (int?)Domain.Enum.Status.Closed ||
                x.JobVacancy.RequestStatusId == (int?)Domain.Enum.Status.Completed &&
                (filter.StartDatePostingFrom == null || (x.JobVacancy.StartDatePosting.Value.Date >= filter.StartDatePostingFrom.Value.Date)) &&
                (filter.StartDatePostingTo == null || (x.JobVacancy.StartDatePosting.Value.Date <= filter.StartDatePostingTo.Value.Date)),
                include:
                    src => src.Include(ta => ta.JobVacancy)
                );

            var closePositionHasValueList = getClosePositions.Where(i => i.JobVacancy.ClosingDate.HasValue);
            
            var sumTimeOClosePos = closePositionHasValueList.Sum(x => x.JobVacancy.ClosingDate.Value.Subtract((System.DateTime)x.JobVacancy.CreatedDate).Days);

            var countPos = closePositionHasValueList.Count();

            var getAppInZatca = await _jobApplicationRepository.FindAllAsync(x =>
                (filter.StartDatePostingFrom == null || (x.JobVacancy.StartDatePosting.Value.Date >= filter.StartDatePostingFrom.Value.Date)) &&
                (filter.StartDatePostingTo == null || (x.JobVacancy.StartDatePosting.Value.Date <= filter.StartDatePostingTo.Value.Date)) &&
                (filter.Status == null || (x.JobVacancy.RequestStatusId == filter.Status)),
                include:
                    src => src.Include(e => e.EmployeeProfile)
               );
            var sumTimeInZatca = getAppInZatca.Sum(t => t.CreatedDate.Value.Year - (t.EmployeeProfile.HiringDate.Year));

            var countInZatca = getAppInZatca.Count();

            var totalNumberOfApplicationsRejectedByBusiness = (await _jobApplicationRepository.FindAllAsync(x =>
              x.RequestStatusId == (int?)Domain.Enum.Status.Rejected &&
              x.RequestPendingOn.PendingOnCode == Domain.Enum.PendingOn.HiringManager &&
              (filter.StartDatePostingFrom == null || (x.JobVacancy.StartDatePosting.Value.Date >= filter.StartDatePostingFrom.Value.Date)) &&
              (filter.StartDatePostingTo == null || (x.JobVacancy.StartDatePosting.Value.Date <= filter.StartDatePostingTo.Value.Date)),
              include:
                  src => src.Include(ta => ta.RequestPendingOn).Include(e => e.JobVacancy)
              )).Count();

            var totalNumberOfApplicationsRejectedByCurrentManager = (await _jobApplicationRepository.FindAllAsync(x =>
                x.RequestStatusId == (int?)Domain.Enum.Status.Rejected &&
                x.RequestPendingOn.PendingOnCode == Domain.Enum.PendingOn.DIRECTMANAGER &&
                (filter.StartDatePostingFrom == null || (x.JobVacancy.StartDatePosting.Value.Date >= filter.StartDatePostingFrom.Value.Date)) &&
                (filter.StartDatePostingTo == null || (x.JobVacancy.StartDatePosting.Value.Date <= filter.StartDatePostingTo.Value.Date)),
                include:
                    src => src.Include(ta => ta.RequestPendingOn).Include(e => e.JobVacancy)
                )).Count();

            var countApplicantsAverageYearsOfExperience = await _jobApplicationRepository.FindAllAsync(x =>
                (filter.StartDatePostingFrom == null || (x.JobVacancy.StartDatePosting.Value.Date >= filter.StartDatePostingFrom.Value.Date)) &&
                (filter.StartDatePostingTo == null || (x.JobVacancy.StartDatePosting.Value.Date <= filter.StartDatePostingTo.Value.Date)) &&
                (filter.Status == null || (x.JobVacancy.RequestStatusId == filter.Status)),
                include:
                    src => src.Include(ta => ta.JobVacancy).Include(e => e.EmployeeProfile)
                );

            var sumApplicantsAverageYearsOfExperience = countApplicantsAverageYearsOfExperience.Sum(e => e.EmployeeProfile.TotalYearsOfExperience);

            var totalNumberOfApplicationPerCurrentSector = (await _jobApplicationRepository.FindAllAsync(x =>
                x.SectorId == x.JobVacancy.SectorCode &&
                (filter.Status == null || (x.JobVacancy.RequestStatusId == filter.Status)) &&
                (filter.StartDatePostingFrom == null || (x.JobVacancy.StartDatePosting.Value.Date >= filter.StartDatePostingFrom.Value.Date)) &&
                (filter.StartDatePostingTo == null || (x.JobVacancy.StartDatePosting.Value.Date <= filter.StartDatePostingTo.Value.Date)),
                include:
                    src => src.Include(ta => ta.JobVacancy)
                )).Count();

            var totalNumberOfApplicationPerCurrentLocation = (await _jobApplicationRepository.FindAllAsync(x =>
                x.LocationId == x.JobVacancy.LocationCode &&
                (filter.Status == null || (x.JobVacancy.RequestStatusId == filter.Status)) &&
                (filter.StartDatePostingFrom == null || (x.JobVacancy.StartDatePosting.Value.Date >= filter.StartDatePostingFrom.Value.Date)) &&
                (filter.StartDatePostingTo == null || (x.JobVacancy.StartDatePosting.Value.Date <= filter.StartDatePostingTo.Value.Date)),
                include:
                    src => src.Include(ta => ta.JobVacancy)
                )).Count();

            var totalNumberOfApplicationPerFutureSector = (await _jobApplicationRepository.FindAllAsync(x =>
                (filter.StartDatePostingFrom == null || (x.JobVacancy.StartDatePosting.Value.Date >= filter.StartDatePostingFrom.Value.Date)) &&
                (filter.StartDatePostingTo == null || (x.JobVacancy.StartDatePosting.Value.Date <= filter.StartDatePostingTo.Value.Date)) &&
                (x.SectorId != x.JobVacancy.SectorCode) &&
                (filter.Status == null || (x.JobVacancy.RequestStatusId == filter.Status)),
                include:
                    src => src.Include(ta => ta.JobVacancy)
                )).Count();

            var totalNumberOfApplicationPerFutureLocation = (await _jobApplicationRepository.FindAllAsync(x =>
                (filter.StartDatePostingFrom == null || (x.JobVacancy.StartDatePosting.Value.Date >= filter.StartDatePostingFrom.Value.Date)) &&
                (filter.StartDatePostingTo == null || (x.JobVacancy.StartDatePosting.Value.Date <= filter.StartDatePostingTo.Value.Date)) &&
                (x.LocationId != x.JobVacancy.LocationCode) &&
                (filter.Status == null || (x.JobVacancy.RequestStatusId == filter.Status)),
                include:
                    src => src.Include(ta => ta.JobVacancy)
                )).Count();

            var totalJobApplicationsCount = (await _jobApplicationRepository.FindAllAsync(x =>
                (filter.StartDatePostingFrom == null || (x.JobVacancy.StartDatePosting.Value.Date >= filter.StartDatePostingFrom.Value.Date)) &&
                (filter.StartDatePostingTo == null || (x.JobVacancy.StartDatePosting.Value.Date <= filter.StartDatePostingTo.Value.Date)) &&
                (filter.Status == null || x.JobVacancy.RequestStatusId == filter.Status),
                include:
                    src => src.Include(ta => ta.JobVacancy)
                )).Count();

            var totalJobPostedCount = (await _jobVacancyRepository.FindAllAsync(x =>
                (filter.Status == null ?
                    (x.RequestStatusId == (int?)Domain.Enum.Status.InProgress || x.RequestStatusId == (int?)Domain.Enum.Status.Completed || x.RequestStatusId == (int?)Domain.Enum.Status.Closed) : 
                    (x.RequestStatusId == filter.Status)) &&
                (filter.StartDatePostingFrom == null || (x.StartDatePosting.Value.Date >= filter.StartDatePostingFrom.Value.Date)) &&
                (filter.StartDatePostingTo == null || (x.StartDatePosting.Value.Date <= filter.StartDatePostingTo.Value.Date))
                )).Count();

            var totalClosedPositions = (await _jobVacancyRepository.FindAllAsync(x =>
                x.RequestStatusId == (int?)Domain.Enum.Status.Closed &&
                (filter.StartDatePostingFrom == null || (x.StartDatePosting.Value.Date >= filter.StartDatePostingFrom.Value.Date)) &&
                (filter.StartDatePostingTo == null || (x.StartDatePosting.Value.Date <= filter.StartDatePostingTo.Value.Date))
                )).Count();

            var totalFilledPositionsCount = (await _jobApplicationRepository.FindAllAsync(x =>
                x.JobVacancy.RequestStatusId == (int?)Domain.Enum.Status.Completed &&
                x.IsApplicationAccepted == true &&
                (filter.StartDatePostingFrom == null || (x.JobVacancy.StartDatePosting.Value.Date >= filter.StartDatePostingFrom.Value.Date)) &&
                (filter.StartDatePostingTo == null || (x.JobVacancy.StartDatePosting.Value.Date <= filter.StartDatePostingTo.Value.Date)),
                include:
                    src => src.Include(ta => ta.JobVacancy)
                )).Count();

            var applicantsAverageYearsOfExperienceTotal = (await _jobApplicationRepository.FindAllAsync(x =>
                (filter.StartDatePostingFrom == null || (x.JobVacancy.StartDatePosting.Value.Date >= filter.StartDatePostingFrom.Value.Date)) &&
                (filter.StartDatePostingTo == null || (x.JobVacancy.StartDatePosting.Value.Date <= filter.StartDatePostingTo.Value.Date)) &&
                (filter.Status == null || (x.JobVacancy.RequestStatusId == filter.Status)),
                include:
                    src => src.Include(ta => ta.JobVacancy)
                )).Count();

            var result = new InternalJobOverviewDashboardListCounts()
            {

                JobApplicationsCount = totalJobApplicationsCount,

                JobPostedCount = totalJobPostedCount,

                ClosedPositions = totalClosedPositions,

                FilledPositions = totalFilledPositionsCount,

                AverageTimeOfClosingPosition = (countPos == 0) ? 0 : sumTimeOClosePos / countPos,

                ApplicantsAverageYearsOfExperience = Math.Round((applicantsAverageYearsOfExperienceTotal == 0) ? 0 : sumApplicantsAverageYearsOfExperience / applicantsAverageYearsOfExperienceTotal, 2),

                TimeOfServiceInZatcaCount = (countInZatca == 0) ? 0 : sumTimeInZatca / countInZatca,

                TotalNumberOfApplicationsRejectedByBusinessCount = totalNumberOfApplicationsRejectedByBusiness,

                TotalNumberOfApplicationsRejectedByCurrentManagerCount = totalNumberOfApplicationsRejectedByCurrentManager,

                TotalNumberOfApplicationPerCurrentSectorCount = totalNumberOfApplicationPerCurrentSector,

                TotalNumberOfApplicationPerCurrentLocationCount = totalNumberOfApplicationPerCurrentLocation,

                TotalNumberOfApplicationPerFutureSectorCount = totalNumberOfApplicationPerFutureSector,

                TotalNumberOfApplicationPerFutureLocationCount = totalNumberOfApplicationPerFutureLocation,

            };

            return GetResponse(result);
        }
    }
}
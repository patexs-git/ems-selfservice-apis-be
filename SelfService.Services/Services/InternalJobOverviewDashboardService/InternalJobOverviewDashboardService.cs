using DocumentFormat.OpenXml.Math;
using DocumentFormat.OpenXml.Vml;
using Microsoft.EntityFrameworkCore;
using MoreLinq;
using MoreLinq.Extensions;
using Newtonsoft.Json;
using SelfService.Domain.Abstraction;
using SelfService.Domain.Enum;
using SelfService.Entities.Entities;
using SelfService.Services.Services.InternalJobOverviewDashboardService.InternalJobOverviewDashboardDto;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Dynamic.Core;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using Youxel.BaseServices;
using Youxel.BaseServices.Models;
using Youxel.Dtos;
using static ClosedXML.Excel.XLPredefinedFormat;
using Status = SelfService.Domain.Enum.Status;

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
        public async Task<ServiceOutput> GetOverviewDashboardCardsCounts(InternalJobOverviewDashboardRequest filter )
        {
          
           var getClosePositions = await _jobApplicationRepository.FindAllAsync(x =>x.JobVacancy.RequestStatusId == (int)SelfService.Domain.Enum.Status.Closed || x.JobVacancy.RequestStatusId == (int)SelfService.Domain.Enum.Status.Completed &&
                  (filter.Status == "0") &&
                   (filter.StartDatePostingFrom == null || (x.JobVacancy.StartDatePosting.Value.Date >= filter.StartDatePostingFrom.Value.Date)) &&
                   (filter.StartDatePostingTo == null || (x.JobVacancy.StartDatePosting.Value.Date <= filter.StartDatePostingTo.Value.Date)),

                include:
                src => src.Include(ta => ta.JobVacancy)
                 .ThenInclude(v => v.Request)
                );
            var sumTimeOClosePos= getClosePositions.Sum(x => x.JobVacancy.ClosingDate.Value.Subtract(x.JobVacancy.Request.CreatedDate).Days);
           
            var countPos= getClosePositions.Count();

            var getAppInZatca = await _jobApplicationRepository.FindAllAsync(x=>
                   (filter.StartDatePostingFrom == null || (x.JobVacancy.StartDatePosting.Value.Date >= filter.StartDatePostingFrom.Value.Date)) &&
                   (filter.StartDatePostingTo == null || (x.JobVacancy.StartDatePosting.Value.Date <= filter.StartDatePostingTo.Value.Date))&&
                   (filter.Status == "0" || filter.Status =="9" && (x.JobVacancy.RequestStatusId == (int)SelfService.Domain.Enum.Status.Closed) || filter.Status =="2" && (x.JobVacancy.RequestStatusId == (int)SelfService.Domain.Enum.Status.InProgress)),
                  
               include:
               src => src.Include(ta => ta.Request)
                .Include(e=>e.EmployeeProfile)
               );
            var sumTimeInZatca = getAppInZatca.Sum(t => t.Request.CreatedDate.Year - (t.EmployeeProfile.HiringDate.Year));

            var countInZatca = getAppInZatca.Count();

            var totalNumberOfApplicationsRejectedByBusiness = await _jobApplicationRepository.FindAllAsync(x => x.RequestStatusId == (int)SelfService.Domain.Enum.Status.Rejected && x.RequestPendingOn.PendingOnCode == SelfService.Domain.Enum.PendingOn.HiringManager &&
                   (filter.Status == "0" || filter.Status == "9" && (x.JobVacancy.RequestStatusId == (int)SelfService.Domain.Enum.Status.Closed) || filter.Status == "2" && (x.JobVacancy.RequestStatusId == (int)SelfService.Domain.Enum.Status.InProgress)) &&
                   (filter.StartDatePostingFrom == null || (x.JobVacancy.StartDatePosting.Value.Date >= filter.StartDatePostingFrom.Value.Date)) &&
                   (filter.StartDatePostingTo == null || (x.JobVacancy.StartDatePosting.Value.Date <= filter.StartDatePostingTo.Value.Date)),
               include:
               src => src.Include(ta => ta.Request)
                .Include(e => e.RequestPendingOn)
               );

            var totalNumberOfApplicationsRejectedByCurrentManager = await _jobApplicationRepository.FindAllAsync(x => x.RequestStatusId == (int)SelfService.Domain.Enum.Status.Rejected && x.RequestPendingOn.PendingOnCode == SelfService.Domain.Enum.PendingOn.DIRECTMANAGER &&
                   (filter.Status == "0" || filter.Status == "9" && (x.JobVacancy.RequestStatusId == (int)SelfService.Domain.Enum.Status.Closed) || filter.Status == "2" && (x.JobVacancy.RequestStatusId == (int)SelfService.Domain.Enum.Status.InProgress)) &&
                   (filter.StartDatePostingFrom == null || (x.JobVacancy.StartDatePosting.Value.Date >= filter.StartDatePostingFrom.Value.Date)) &&
                   (filter.StartDatePostingTo == null || (x.JobVacancy.StartDatePosting.Value.Date <= filter.StartDatePostingTo.Value.Date)),
              include:
              src => src.Include(ta => ta.Request)
               .Include(e => e.RequestPendingOn)
              );

            var countApplicantsAverageYearsOfExperience = await _jobApplicationRepository.FindAllAsync(x=>
                   (filter.StartDatePostingFrom == null || (x.JobVacancy.StartDatePosting.Value.Date >= filter.StartDatePostingFrom.Value.Date)) &&
                   (filter.StartDatePostingTo == null || (x.JobVacancy.StartDatePosting.Value.Date <= filter.StartDatePostingTo.Value.Date))&&
                   (filter.Status == "0" || filter.Status == "9" && (x.JobVacancy.RequestStatusId == (int)SelfService.Domain.Enum.Status.Closed) || filter.Status == "2" && (x.JobVacancy.RequestStatusId == (int)SelfService.Domain.Enum.Status.InProgress)) ,
                   
                include:
               src => src.Include(ta => ta.Request)
                .Include(e => e.EmployeeProfile));

            var sumApplicantsAverageYearsOfExperience = countApplicantsAverageYearsOfExperience.Sum(e => e.EmployeeProfile.Yearsofexperience);

            var totalNumberOfApplicationPerCurrentSector = await _jobApplicationRepository.FindAllAsync(x => x.SectorId == x.JobVacancy.SectorCode &&
                   (filter.Status == "0" || filter.Status == "9" && (x.JobVacancy.RequestStatusId == (int)SelfService.Domain.Enum.Status.Closed) || filter.Status == "2" && (x.JobVacancy.RequestStatusId == (int)SelfService.Domain.Enum.Status.InProgress)) &&
                   (filter.StartDatePostingFrom == null || (x.JobVacancy.StartDatePosting.Value.Date >= filter.StartDatePostingFrom.Value.Date)) &&
                   (filter.StartDatePostingTo == null || (x.JobVacancy.StartDatePosting.Value.Date <= filter.StartDatePostingTo.Value.Date)),
               include:
               src => src.Include(ta => ta.JobVacancy)
                .ThenInclude(v => v.Request)
               );

            var totalNumberOfApplicationPerCurrentLocation = await _jobApplicationRepository.FindAllAsync(x => x.LocationId == x.JobVacancy.LocationCode &&
                   (filter.Status == "0" || filter.Status == "9" && (x.JobVacancy.RequestStatusId == (int)SelfService.Domain.Enum.Status.Closed) || filter.Status == "2" && (x.JobVacancy.RequestStatusId == (int)SelfService.Domain.Enum.Status.InProgress)) &&
                   (filter.StartDatePostingFrom == null || (x.JobVacancy.StartDatePosting.Value.Date >= filter.StartDatePostingFrom.Value.Date)) &&
                   (filter.StartDatePostingTo == null || (x.JobVacancy.StartDatePosting.Value.Date <= filter.StartDatePostingTo.Value.Date)),
               include:
               src => src.Include(ta => ta.JobVacancy)
                .ThenInclude(v => v.Request)
               );

            var totalNumberOfApplicationPerFutureSector = await _jobApplicationRepository.FindAllAsync(x =>
                   (filter.StartDatePostingFrom == null || (x.JobVacancy.StartDatePosting.Value.Date >= filter.StartDatePostingFrom.Value.Date)) &&
                   (filter.StartDatePostingTo == null || (x.JobVacancy.StartDatePosting.Value.Date <= filter.StartDatePostingTo.Value.Date))&&
                   (x.SectorId != x.JobVacancy.SectorCode) &&
                   (filter.Status == "0" || filter.Status == "9" && (x.JobVacancy.RequestStatusId == (int)SelfService.Domain.Enum.Status.Closed) || filter.Status == "2" && (x.JobVacancy.RequestStatusId == (int)SelfService.Domain.Enum.Status.InProgress)) ,
                  
               include:
               src => src.Include(ta => ta.JobVacancy)
                .ThenInclude(v => v.Request)
               );

            var totalNumberOfApplicationPerFutureLocation = await _jobApplicationRepository.FindAllAsync(x => 
                   (filter.StartDatePostingFrom == null || (x.JobVacancy.StartDatePosting.Value.Date >= filter.StartDatePostingFrom.Value.Date)) &&
                   (filter.StartDatePostingTo == null || (x.JobVacancy.StartDatePosting.Value.Date <= filter.StartDatePostingTo.Value.Date))&&
                   ( x.LocationId != x.JobVacancy.LocationCode) &&
                   (filter.Status == "0" || filter.Status == "9" && (x.JobVacancy.RequestStatusId == (int)SelfService.Domain.Enum.Status.Closed) || filter.Status == "2" && (x.JobVacancy.RequestStatusId == (int)SelfService.Domain.Enum.Status.InProgress)) ,
                  
               include:
               src => src.Include(ta => ta.JobVacancy)
                .ThenInclude(v => v.Request)
               );

            var totalJobApplicationsCount = await _jobApplicationRepository.FindAllAsync(x => (filter.StartDatePostingFrom == null || (x.JobVacancy.StartDatePosting.Value.Date >= filter.StartDatePostingFrom.Value.Date)) &&
                   (filter.StartDatePostingTo == null || (x.JobVacancy.StartDatePosting.Value.Date <= filter.StartDatePostingTo.Value.Date))&&
                   (filter.Status == "0" || filter.Status == "9" && (x.JobVacancy.RequestStatusId == (int)SelfService.Domain.Enum.Status.Closed) || filter.Status == "2" && (x.JobVacancy.RequestStatusId == (int)SelfService.Domain.Enum.Status.InProgress)) ,
                  
               include:
               src => src.Include(ta => ta.JobVacancy)
                .ThenInclude(v => v.Request)
               );

            var totalJobPostedCount = await _jobVacancyRepository.FindAllAsync(x =>x.RequestStatusId == (int)SelfService.Domain.Enum.Status.InProgress &&
                   (filter.Status == "0") &&
                   (filter.StartDatePostingFrom == null || (x.StartDatePosting.Value.Date >= filter.StartDatePostingFrom.Value.Date)) &&
                   (filter.StartDatePostingTo == null || (x.StartDatePosting.Value.Date <= filter.StartDatePostingTo.Value.Date)),
               include:
                src => src.Include(v => v.Request)
               );

            var totalClosedPositions = await _jobVacancyRepository.FindAllAsync(x => x.RequestStatusId == (int)SelfService.Domain.Enum.Status.Closed &&
                   (filter.Status == "0" ) &&
                   (filter.StartDatePostingFrom == null || (x.StartDatePosting.Value.Date >= filter.StartDatePostingFrom.Value.Date)) &&
                   (filter.StartDatePostingTo == null || (x.StartDatePosting.Value.Date <= filter.StartDatePostingTo.Value.Date)),
               include:
                src => src.Include(v => v.Request)
               );

            var totalFilledPositionsCount = await _jobApplicationRepository.FindAllAsync(x => x.RequestStatusId == (int)SelfService.Domain.Enum.Status.Completed &&
                   (filter.Status == "0" || filter.Status == "9" && (x.JobVacancy.RequestStatusId == (int)SelfService.Domain.Enum.Status.Closed) || filter.Status == "2" && (x.JobVacancy.RequestStatusId == (int)SelfService.Domain.Enum.Status.InProgress)) &&
                   (filter.StartDatePostingFrom == null || (x.JobVacancy.StartDatePosting.Value.Date >= filter.StartDatePostingFrom.Value.Date)) &&
                   (filter.StartDatePostingTo == null || (x.JobVacancy.StartDatePosting.Value.Date <= filter.StartDatePostingTo.Value.Date)),
               include:
               src => src.Include(ta => ta.JobVacancy)
                .ThenInclude(v => v.Request)
               );

            var ApplicantsAverageYearsOfExperienceTotal = _jobApplicationRepository.GetAll().Count();

            var result = new InternalJobOverviewDashboardListCounts()
            {

                JobApplicationsCount = totalJobApplicationsCount.Count(),

                JobPostedCount = totalJobPostedCount.Count(),

                ClosedPositions = totalClosedPositions.Count(),

                FilledPositions = totalFilledPositionsCount.Count(),

                AverageTimeOfClosingPosition = (countPos == 0) ? 0 : sumTimeOClosePos / countPos,

                ApplicantsAverageYearsOfExperience = (ApplicantsAverageYearsOfExperienceTotal == 0) ? 0 : sumApplicantsAverageYearsOfExperience / ApplicantsAverageYearsOfExperienceTotal,
                
                TimeOfServiceInZatcaCount = (countInZatca == 0) ? 0 : sumTimeInZatca / countInZatca,

                TotalNumberOfApplicationsRejectedByBusinessCount = totalNumberOfApplicationsRejectedByBusiness.Count(),

                TotalNumberOfApplicationsRejectedByCurrentManagerCount= totalNumberOfApplicationsRejectedByCurrentManager.Count(),

                TotalNumberOfApplicationPerCurrentSectorCount= totalNumberOfApplicationPerCurrentSector.Count(),

                TotalNumberOfApplicationPerCurrentLocationCount= totalNumberOfApplicationPerCurrentLocation.Count(),
               
                TotalNumberOfApplicationPerFutureSectorCount = totalNumberOfApplicationPerFutureSector.Count(),

                TotalNumberOfApplicationPerFutureLocationCount = totalNumberOfApplicationPerFutureLocation.Count(),

            };

           

            return GetResponse(result);
        }
    }
}

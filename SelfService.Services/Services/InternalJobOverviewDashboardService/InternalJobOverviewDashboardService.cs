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
        public async Task<ServiceOutput> GetOverviewDashboardCardsCounts()
        {
            var getClosePositions = await _jobApplicationRepository.FindAllAsync(x => x.JobVacancy.RequestStatusId == (int)SelfService.Domain.Enum.Status.Closed || x.JobVacancy.RequestStatusId == (int)SelfService.Domain.Enum.Status.Completed,
                include:
                src => src.Include(ta => ta.JobVacancy)
                 .ThenInclude(v => v.Request)
                );
            var sumTimeOClosePos= getClosePositions.Sum(x => x.JobVacancy.ClosingDate.Subtract(x.JobVacancy.Request.CreatedDate).Days);
           
            var countPos= getClosePositions.Count();

            var getAppInZatca = await _jobApplicationRepository.FindAllAsync(
               include:
               src => src.Include(ta => ta.Request)
                .Include(e=>e.EmployeeProfile)
               );
            var sumTimeInZatca = getAppInZatca.Sum(t => t.Request.CreatedDate.Year - (t.EmployeeProfile.HiringDate.Year));

            var countInZatca = getAppInZatca.Count();

            var totalNumberOfApplicationsRejectedByBusiness = await _jobApplicationRepository.FindAllAsync(x => x.RequestStatusId == (int)SelfService.Domain.Enum.Status.Rejected && x.RequestPendingOn.PendingOnCode == SelfService.Domain.Enum.PendingOn.HiringManager,
               include:
               src => src.Include(ta => ta.Request)
                .Include(e => e.RequestPendingOn)
               );

            var totalNumberOfApplicationsRejectedByCurrentManager = await _jobApplicationRepository.FindAllAsync(x => x.RequestStatusId == (int)SelfService.Domain.Enum.Status.Rejected && x.RequestPendingOn.PendingOnCode == SelfService.Domain.Enum.PendingOn.DIRECTMANAGER,
              include:
              src => src.Include(ta => ta.Request)
               .Include(e => e.RequestPendingOn)
              );

            var result = new InternalJobOverviewDashboardListCounts()
            {

                JobApplicationsCount = _jobApplicationRepository.GetAll().Count(),

                JobPostedCount = _jobVacancyRepository.GetAll().Where(x => x.RequestStatusId == (int)SelfService.Domain.Enum.Status.InProgress).Count(),

                ClosedPositions = _jobVacancyRepository.GetAll().Where(x => x.RequestStatusId == (int)SelfService.Domain.Enum.Status.Closed).Count(),

                FilledPositions = _jobApplicationRepository.GetAll(
                  x => x.JobVacancy.RequestStatusId == (int)SelfService.Domain.Enum.Status.Completed).Count(),

                AverageTimeOfClosingPosition = sumTimeOClosePos / countPos,

                ApplicantsAverageYearsOfExperience = 
                _jobApplicationRepository.GetAll().Sum(e=>e.EmployeeProfile.Yearsofexperience)/ _jobApplicationRepository.GetAll().Count(),
                
                TimeOfServiceInZatcaCount = sumTimeInZatca / countInZatca,

                TotalNumberOfApplicationsRejectedByBusinessCount = totalNumberOfApplicationsRejectedByBusiness.Count(),

                TotalNumberOfApplicationsRejectedByCurrentManagerCount= totalNumberOfApplicationsRejectedByCurrentManager.Count(),

                TotalNumberOfApplicationPerCurrentSectorCount= _jobApplicationRepository.GetAll().Where(x=> x.SectorId == x.JobVacancy.SectorId.ToString()).Count(),

                TotalNumberOfApplicationPerCurrentLocationCount= _jobApplicationRepository.FindAllQuery().Where(x => x.LocationId == x.JobVacancy.LocationId.ToString()).Count(),
               
                TotalNumberOfApplicationPerFutureSectorCount = _jobApplicationRepository.FindAllQuery().Where(x => x.SectorId != x.JobVacancy.SectorId.ToString()).Count(),

                TotalNumberOfApplicationPerFutureLocationCount = _jobApplicationRepository.FindAllQuery().Where(x => x.LocationId != x.JobVacancy.LocationId.ToString()).Count(),

            };

           

            return GetResponse(result);
        }
    }
}

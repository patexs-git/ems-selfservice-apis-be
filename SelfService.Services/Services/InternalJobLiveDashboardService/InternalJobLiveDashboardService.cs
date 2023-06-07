using SelfService.Domain.Abstraction;
using SelfService.Services.Services.InternalJobLiveDashboardService.Dto;
using System.Linq;
using System.Linq.Dynamic.Core;
using System.Threading;
using System.Threading.Tasks;
using Youxel.BaseServices;
using Youxel.BaseServices.Models;
using Youxel.Dtos;
using Status = SelfService.Domain.Enum.Status;
using PendingOn = SelfService.Domain.Enum.PendingOn;
using MoreLinq;

namespace SelfService.Services.Services.InternalJobLiveDashboardService
{
    public class InternalJobLiveDashboardService :
        ServiceResponse,
        IInternalJobLiveDashboardService
    {
        private readonly IJobVacancyRepository _jobVacancyRepository;
        private readonly IJobApplicationRepository _jobApplicationRepository;
        private readonly Language _language;

        public InternalJobLiveDashboardService(
        IJobVacancyRepository jobVacancyRepository,
        IJobApplicationRepository jobApplicationRepository)
        {
            _jobVacancyRepository = jobVacancyRepository;
            _jobApplicationRepository = jobApplicationRepository;
            _language = Thread.CurrentThread.CurrentCulture.TwoLetterISOLanguageName == "en"
             ? Language.En
             : Language.Ar;

        }

        public async Task<ServiceOutput> GetAllPositions()
        {
            var data = _jobVacancyRepository.GetAll().Where(x => x.JobTitleId != null).DistinctBy(x => x.JobTitleId).ToList();

            var positionList = (from item in data
                                select new PositionListResponse
                                {
                                    JobTitleId = item.JobTitleId,
                                    JobTitleAR = item.JobTitleAR,
                                    JobTitleEN = item.JobTitleEN,
                                });

            return GetResponse(positionList);
        }

        public async Task<ServiceOutput> GetAllCardsLiveDashboardCounts()
        {
            var result = new InternalJobLiveDashboardListCounts()
            {
                OpenedVacanciesCount = _jobVacancyRepository.GetAll().Where(el => el.RequestStatusId == (int)Status.New).Count(),

                VacanciesRequestedForHiringCount = _jobVacancyRepository.GetAll().Where(el =>
                el.RequestStatusId == (int)Status.Requested).Count(),

                VacanciesPostedCount = _jobVacancyRepository.FindAllQuery(el =>
                el.StartDatePosting.HasValue && el.EndDatePosting.HasValue && el.RequestStatusId == (int)Status.InProgress).Count(),

                JobApplicationsCount = _jobApplicationRepository.GetAll().Count(),
                AppsInCurrentManagerApprovalStageCount = _jobApplicationRepository.FindAllQuery(el => el.RequestPendingOn.PendingOnCode == PendingOn.DIRECTMANAGER).Count(),
                //.Where(el => el.RequestPendingOn!=null && el.RequestPendingOn.PendingOnCode == PendingOn.DIRECTMANAGER).Count(),

                AppsInRecruiterScreeningStageCount = _jobVacancyRepository.GetAll()
                .Where(el => el.ToBeRecruited == true).Count(),

                AppsInInterviewStageCount = _jobApplicationRepository.GetAll().Count(),

                AppsInAssesmentStageCount = _jobApplicationRepository.GetAll().Count(),

                AppsInBusinessLineApprovalStageCount = _jobApplicationRepository.GetAll().Count(),

                AppsInSecurityClearanceStageCount = _jobApplicationRepository.GetAll().Count(),

                AppsInCompensationStageCount = _jobApplicationRepository.GetAll().Count(),

                AppsInFinalApprovalStageCount = _jobApplicationRepository.GetAll().Count(),
                HandoverRequestCount = _jobApplicationRepository.GetAll().Where(x=>x.IsApplicationAccepted==true).Count()

            };

            return GetResponse(result);
        }
    }
}
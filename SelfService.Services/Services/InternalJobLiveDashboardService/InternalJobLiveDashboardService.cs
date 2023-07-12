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
using SelfService.Domain.Enum;
using SelfService.Entities.Entities;

namespace SelfService.Services.Services.InternalJobLiveDashboardService
{
    public class InternalJobLiveDashboardService :
        ServiceResponse,
        IInternalJobLiveDashboardService
    {
        private readonly IJobVacancyRepository _jobVacancyRepository;
        private readonly IJobApplicationRepository _jobApplicationRepository;
        private readonly Language _language;
        private readonly IEmployeeProfileRepository _empProfileRepository;
        public InternalJobLiveDashboardService(
        IJobVacancyRepository jobVacancyRepository,
        IJobApplicationRepository jobApplicationRepository
        , IEmployeeProfileRepository empProfileRepository)
        {
            _jobVacancyRepository = jobVacancyRepository;
            _jobApplicationRepository = jobApplicationRepository;
            _language = Thread.CurrentThread.CurrentCulture.TwoLetterISOLanguageName == "en"
             ? Language.En
             : Language.Ar;
            _empProfileRepository = empProfileRepository;
        }

        public async Task<ServiceOutput> GetAllPositions()
        {
            var data = _jobVacancyRepository.GetAll().Where(x => x.JobTitleCode != null).DistinctBy(x => x.JobTitleCode).ToList();

            var positionList = (from item in data
                                select new PositionListResponse
                                {
                                    JobTitleId = item.JobTitleCode,
                                    JobTitleAR = item.JobTitleAR,
                                    JobTitleEN = item.JobTitleEN,
                                });

            return GetResponse(positionList);
        }

        public async Task<ServiceOutput> GetAllCardsLiveDashboardCounts(string role, string userEmail)
        {
            InternalJobLiveDashboardListCounts result = new InternalJobLiveDashboardListCounts() { };
            switch (role)
            {
                case PendingOnVacancyLiveDashboard.HRBP:
                    InternalJobLiveDashboardListCounts countHRBP = await GetAllCardsLiveDashboardCountsForHRBP(userEmail);
                    return GetResponse(result);
                    break;
                //case PendingOnVacancyLiveDashboard.Recruiter:
                //    InternalJobLiveDashboardListCounts countRecruiter = await GetAllCardsLiveDashboardCountsForRecruiter(userEmail);
                //    return GetResponse(result);
                //    break;
               
            }
            return GetResponse(null, "ERR_INT_54", false);
        }

        #region private method
        private async Task<InternalJobLiveDashboardListCounts> GetAllCardsLiveDashboardCountsForHRBP(string userEmail)
        {
            var emp = _empProfileRepository.Get(x => x.EmployeeEmail == userEmail);

            var result = new InternalJobLiveDashboardListCounts()
            {
                OpenedVacanciesCount = GetOpenedVacanciesCount(PendingOnVacancyLiveDashboard.HRBP, emp),
                VacanciesRequestedForHiringCount = GetVacanciesRequestedForHiringCount(PendingOnVacancyLiveDashboard.HRBP, emp),
                VacanciesPostedCount = GetVacanciesPostedCount(PendingOnVacancyLiveDashboard.HRBP, emp),
                JobApplicationsCount = GetJobApplicationsCount(PendingOnVacancyLiveDashboard.HRBP, emp),
                AppsInRecruiterScreeningStageCount = GetAppsInRecruiterScreeningStageCount(PendingOnVacancyLiveDashboard.HRBP, emp),
                AppsInInterviewStageCount = GetAppsInInterviewStageCount(PendingOnVacancyLiveDashboard.HRBP, emp),
                AppsInAssesmentStageCount = GetAppsInAssesmentStageCount(PendingOnVacancyLiveDashboard.HRBP, emp),
                AppsInBusinessLineApprovalStageCount = GetAppsInBusinessLineApprovalStageCount(PendingOnVacancyLiveDashboard.HRBP, emp),
                AppsInSecurityClearanceStageCount = GetAppsInSecurityClearanceStageCount(PendingOnVacancyLiveDashboard.HRBP, emp),
                AppsInCompensationStageCount = GetAppsInCompensationStageCount(PendingOnVacancyLiveDashboard.HRBP, emp),
                AppsInFinalApprovalStageCount = GetAppsInFinalApprovalStageCount(PendingOnVacancyLiveDashboard.HRBP, emp),
                HandoverRequestCount = _jobApplicationRepository.GetAll().Where(x => x.IsApplicationAccepted == true).Count()

            };
            return result;
        }
        private async Task<InternalJobLiveDashboardListCounts> GetAllCardsLiveDashboardCountsBK(string userEmail)
        {
            //var result = new InternalJobLiveDashboardListCounts()
            //{
            //    OpenedVacanciesCount = _jobVacancyRepository.GetAll().Where(el => el.RequestStatusId == (int)Status.New).Count(),

            //    VacanciesRequestedForHiringCount = _jobVacancyRepository.GetAll().Where(el =>
            //    el.RequestStatusId == (int)Status.Requested).Count(),

            //    VacanciesPostedCount = _jobVacancyRepository.GetAll(el =>
            //    el.StartDatePosting.HasValue && el.EndDatePosting.HasValue && el.RequestStatusId == (int)Status.InProgress).Count(),

            //    JobApplicationsCount = _jobApplicationRepository.GetAll().Count(),
            //    AppsInCurrentManagerApprovalStageCount = _jobApplicationRepository.GetAll(el => el.RequestPendingOn.PendingOnCode == PendingOn.DIRECTMANAGER).Count(),

            //    AppsInRecruiterScreeningStageCount = _jobVacancyRepository.GetAll()
            //     .Where(el => el.ToBeRecruited == true).Count(),

            //    AppsInInterviewStageCount = _jobApplicationRepository.GetAll().Count(),

            //    AppsInAssesmentStageCount = _jobApplicationRepository.GetAll().Count(),

            //    AppsInBusinessLineApprovalStageCount = _jobApplicationRepository.GetAll().Count(),

            //    AppsInSecurityClearanceStageCount = _jobApplicationRepository.GetAll().Count(),

            //    AppsInCompensationStageCount = _jobApplicationRepository.GetAll().Count(),

            //    AppsInFinalApprovalStageCount = _jobApplicationRepository.GetAll().Count(),
            //    HandoverRequestCount = _jobApplicationRepository.GetAll().Where(x => x.IsApplicationAccepted == true).Count()

            //};
            var result = new InternalJobLiveDashboardListCounts()
            {
                OpenedVacanciesCount = _jobVacancyRepository.GetAll().Where(el => el.RequestStatusId == (int)Status.New).Count(),

                VacanciesRequestedForHiringCount = _jobVacancyRepository.GetAll().Where(el =>
                el.RequestStatusId == (int)Status.Requested).Count(),

                VacanciesPostedCount = _jobVacancyRepository.GetAll(el =>
                el.StartDatePosting.HasValue && el.EndDatePosting.HasValue && el.RequestStatusId == (int)Status.InProgress).Count(),

                JobApplicationsCount = _jobApplicationRepository.GetAll().Count(),
                AppsInCurrentManagerApprovalStageCount = _jobApplicationRepository.GetAll(el => el.RequestPendingOn.PendingOnCode == PendingOn.DIRECTMANAGER).Count(),

                AppsInRecruiterScreeningStageCount = _jobVacancyRepository.GetAll()
                  .Where(el => el.ToBeRecruited == true).Count(),

                AppsInInterviewStageCount = _jobApplicationRepository.GetAll().Count(),

                AppsInAssesmentStageCount = _jobApplicationRepository.GetAll().Count(),

                AppsInBusinessLineApprovalStageCount = _jobApplicationRepository.GetAll().Count(),

                AppsInSecurityClearanceStageCount = _jobApplicationRepository.GetAll().Count(),

                AppsInCompensationStageCount = _jobApplicationRepository.GetAll().Count(),

                AppsInFinalApprovalStageCount = _jobApplicationRepository.GetAll().Count(),
                HandoverRequestCount = _jobApplicationRepository.GetAll().Where(x => x.IsApplicationAccepted == true).Count()

            };
            return result;
        }

        private int GetOpenedVacanciesCount(string role, EmployeeProfile emp) {
            int openedVacanciesCount = _jobVacancyRepository.GetAll().Where(el => el.RequestStatusId == (int)Status.New
             && el.RequestPendingOn.PendingOnCode == role && (el.SectorCode != null && emp.SectorCode != null && el.SectorCode == emp.SectorCode) && // end sector condition 
            ((el.GeneralDepartmentCode != null && emp.GeneralDepartmentCode != null && el.GeneralDepartmentCode == emp.GeneralDepartmentCode) ||
            (el.GeneralDepartmentCode == null && emp.GeneralDepartmentCode == null) ||
            (el.GeneralDepartmentCode != null && emp.GeneralDepartmentCode == null)) &&  //end general department conditions

            ((el.DepartmentCode != null && emp.DepartmentCode != null && el.DepartmentCode == emp.DepartmentCode) ||
            (el.DepartmentCode == null && emp.DepartmentCode == null) ||
            (el.DepartmentCode != null && emp.DepartmentCode == null)) &&  //end department condition

            ((el.DevisionCode != null && emp.DevisionCode != null && el.DevisionCode == emp.DevisionCode) ||
            (el.DevisionCode == null && emp.DevisionCode == null) ||
            (el.DevisionCode != null && emp.DevisionCode == null)) && // end devision condition

            ((el.SectionCode != null && emp.SectionCode != null && el.SectionCode == emp.SectionCode) ||
            (el.SectionCode == null && emp.SectionCode == null) ||
            (el.SectionCode != null && emp.SectionCode == null)) && // end section condition

           ((el.UnitCode != null && emp.UnitCode != null && el.UnitCode == emp.UnitCode) ||
           (el.UnitCode == null && emp.UnitCode == null) ||
           (el.UnitCode != null && emp.UnitCode == null)) // end unit condition and 6 levels)
           ).Count();
            return openedVacanciesCount;
        }
        private int GetVacanciesRequestedForHiringCount(string role, EmployeeProfile emp)
        {
            int vacanciesRequestedForHiringCount = _jobVacancyRepository.GetAll().Where(el => el.RequestStatusId == (int)Status.Requested
            && el.RequestPendingOn.PendingOnCode == role && (el.SectorCode != null && emp.SectorCode != null && el.SectorCode == emp.SectorCode) && // end sector condition 
            ((el.GeneralDepartmentCode != null && emp.GeneralDepartmentCode != null && el.GeneralDepartmentCode == emp.GeneralDepartmentCode) ||
            (el.GeneralDepartmentCode == null && emp.GeneralDepartmentCode == null) ||
            (el.GeneralDepartmentCode != null && emp.GeneralDepartmentCode == null)) &&  //end general department conditions

            ((el.DepartmentCode != null && emp.DepartmentCode != null && el.DepartmentCode == emp.DepartmentCode) ||
            (el.DepartmentCode == null && emp.DepartmentCode == null) ||
            (el.DepartmentCode != null && emp.DepartmentCode == null)) &&  //end department condition

            ((el.DevisionCode != null && emp.DevisionCode != null && el.DevisionCode == emp.DevisionCode) ||
            (el.DevisionCode == null && emp.DevisionCode == null) ||
            (el.DevisionCode != null && emp.DevisionCode == null)) && // end devision condition

            ((el.SectionCode != null && emp.SectionCode != null && el.SectionCode == emp.SectionCode) ||
            (el.SectionCode == null && emp.SectionCode == null) ||
            (el.SectionCode != null && emp.SectionCode == null)) && // end section condition

           ((el.UnitCode != null && emp.UnitCode != null && el.UnitCode == emp.UnitCode) ||
           (el.UnitCode == null && emp.UnitCode == null) ||
           (el.UnitCode != null && emp.UnitCode == null)) // end unit condition and 6 levels)
           ).Count();
            return vacanciesRequestedForHiringCount;
        }

        private int GetVacanciesPostedCount(string role, EmployeeProfile emp)
        {
            int vacanciesPostedCount = _jobVacancyRepository.GetAll(el => el.StartDatePosting.HasValue && el.EndDatePosting.HasValue && el.RequestStatusId == (int)Status.InProgress
             && el.RequestPendingOn.PendingOnCode == role && (el.SectorCode != null && emp.SectorCode != null && el.SectorCode == emp.SectorCode) && // end sector condition 
            ((el.GeneralDepartmentCode != null && emp.GeneralDepartmentCode != null && el.GeneralDepartmentCode == emp.GeneralDepartmentCode) ||
            (el.GeneralDepartmentCode == null && emp.GeneralDepartmentCode == null) ||
            (el.GeneralDepartmentCode != null && emp.GeneralDepartmentCode == null)) &&  //end general department conditions

            ((el.DepartmentCode != null && emp.DepartmentCode != null && el.DepartmentCode == emp.DepartmentCode) ||
            (el.DepartmentCode == null && emp.DepartmentCode == null) ||
            (el.DepartmentCode != null && emp.DepartmentCode == null)) &&  //end department condition

            ((el.DevisionCode != null && emp.DevisionCode != null && el.DevisionCode == emp.DevisionCode) ||
            (el.DevisionCode == null && emp.DevisionCode == null) ||
            (el.DevisionCode != null && emp.DevisionCode == null)) && // end devision condition

            ((el.SectionCode != null && emp.SectionCode != null && el.SectionCode == emp.SectionCode) ||
            (el.SectionCode == null && emp.SectionCode == null) ||
            (el.SectionCode != null && emp.SectionCode == null)) && // end section condition

           ((el.UnitCode != null && emp.UnitCode != null && el.UnitCode == emp.UnitCode) ||
           (el.UnitCode == null && emp.UnitCode == null) ||
           (el.UnitCode != null && emp.UnitCode == null)) // end unit condition and 6 levels)
           ).Count();
            return vacanciesPostedCount;
        }
        private int GetJobApplicationsCount(string role, EmployeeProfile emp)
        {
           int jobApplicationsCount = _jobApplicationRepository.GetAll(el => el.RequestPendingOn.PendingOnCode == PendingOn.DIRECTMANAGER
             && el.RequestPendingOn.PendingOnCode == role && (el.JobVacancy.SectorCode != null && emp.SectorCode != null && el.JobVacancy.SectorCode == emp.SectorCode) && // end sector condition 
            ((el.JobVacancy.GeneralDepartmentCode != null && emp.GeneralDepartmentCode != null && el.JobVacancy.GeneralDepartmentCode == emp.GeneralDepartmentCode) ||
            (el.JobVacancy.GeneralDepartmentCode == null && emp.GeneralDepartmentCode == null) ||
            (el.JobVacancy.GeneralDepartmentCode != null && emp.GeneralDepartmentCode == null)) &&  //end general department conditions

            ((el.JobVacancy.DepartmentCode != null && emp.DepartmentCode != null && el.JobVacancy.DepartmentCode == emp.DepartmentCode) ||
            (el.JobVacancy.DepartmentCode == null && emp.DepartmentCode == null) ||
            (el.JobVacancy.DepartmentCode != null && emp.DepartmentCode == null)) &&  //end department condition

            ((el.JobVacancy.DevisionCode != null && emp.DevisionCode != null && el.JobVacancy.DevisionCode == emp.DevisionCode) ||
            (el.JobVacancy.DevisionCode == null && emp.DevisionCode == null) ||
            (el.JobVacancy.DevisionCode != null && emp.DevisionCode == null)) && // end devision condition

            ((el.JobVacancy.SectionCode != null && emp.SectionCode != null && el.JobVacancy.SectionCode == emp.SectionCode) ||
            (el.JobVacancy.SectionCode == null && emp.SectionCode == null) ||
            (el.JobVacancy.SectionCode != null && emp.SectionCode == null)) && // end section condition

           ((el.JobVacancy.UnitCode != null && emp.UnitCode != null && el.JobVacancy.UnitCode == emp.UnitCode) ||
           (el.JobVacancy.UnitCode == null && emp.UnitCode == null) ||
           (el.JobVacancy.UnitCode != null && emp.UnitCode == null)) // end unit condition and 6 levels)
           ).Count();
            return jobApplicationsCount;
        }
        private int GetAppsInRecruiterScreeningStageCount(string role, EmployeeProfile emp)
        {
            int appsInRecruiterScreeningStageCount = _jobVacancyRepository.GetAll().Where(el => el.ToBeRecruited == true
            && el.RequestPendingOn.PendingOnCode == role && (el.SectorCode != null && emp.SectorCode != null && el.SectorCode == emp.SectorCode) && // end sector condition 
            ((el.GeneralDepartmentCode != null && emp.GeneralDepartmentCode != null && el.GeneralDepartmentCode == emp.GeneralDepartmentCode) ||
            (el.GeneralDepartmentCode == null && emp.GeneralDepartmentCode == null) ||
            (el.GeneralDepartmentCode != null && emp.GeneralDepartmentCode == null)) &&  //end general department conditions
            ((el.DepartmentCode != null && emp.DepartmentCode != null && el.DepartmentCode == emp.DepartmentCode) ||
            (el.DepartmentCode == null && emp.DepartmentCode == null) ||
            (el.DepartmentCode != null && emp.DepartmentCode == null)) &&  //end department condition
            ((el.DevisionCode != null && emp.DevisionCode != null && el.DevisionCode == emp.DevisionCode) ||
            (el.DevisionCode == null && emp.DevisionCode == null) ||
            (el.DevisionCode != null && emp.DevisionCode == null)) && // end devision condition
            ((el.SectionCode != null && emp.SectionCode != null && el.SectionCode == emp.SectionCode) ||
            (el.SectionCode == null && emp.SectionCode == null) ||
            (el.SectionCode != null && emp.SectionCode == null)) && // end section condition
           ((el.UnitCode != null && emp.UnitCode != null && el.UnitCode == emp.UnitCode) ||
           (el.UnitCode == null && emp.UnitCode == null) ||
           (el.UnitCode != null && emp.UnitCode == null)) // end unit condition and 6 levels)
           ).Count();
            return appsInRecruiterScreeningStageCount;
        }
        private int GetAppsInInterviewStageCount(string role, EmployeeProfile emp)
        {
            int appsInInterviewStageCount = _jobApplicationRepository.GetAll(el=>el.RequestPendingOn.PendingOnCode == role && (el.JobVacancy.SectorCode != null && emp.SectorCode != null && el.JobVacancy.SectorCode == emp.SectorCode) && // end sector condition 
            ((el.JobVacancy.GeneralDepartmentCode != null && emp.GeneralDepartmentCode != null && el.JobVacancy.GeneralDepartmentCode == emp.GeneralDepartmentCode) ||
            (el.JobVacancy.GeneralDepartmentCode == null && emp.GeneralDepartmentCode == null) ||
            (el.JobVacancy.GeneralDepartmentCode != null && emp.GeneralDepartmentCode == null)) &&  //end general department conditions

            ((el.JobVacancy.DepartmentCode != null && emp.DepartmentCode != null && el.JobVacancy.DepartmentCode == emp.DepartmentCode) ||
            (el.JobVacancy.DepartmentCode == null && emp.DepartmentCode == null) ||
            (el.JobVacancy.DepartmentCode != null && emp.DepartmentCode == null)) &&  //end department condition

            ((el.JobVacancy.DevisionCode != null && emp.DevisionCode != null && el.JobVacancy.DevisionCode == emp.DevisionCode) ||
            (el.JobVacancy.DevisionCode == null && emp.DevisionCode == null) ||
            (el.JobVacancy.DevisionCode != null && emp.DevisionCode == null)) && // end devision condition

            ((el.JobVacancy.SectionCode != null && emp.SectionCode != null && el.JobVacancy.SectionCode == emp.SectionCode) ||
            (el.JobVacancy.SectionCode == null && emp.SectionCode == null) ||
            (el.JobVacancy.SectionCode != null && emp.SectionCode == null)) && // end section condition

           ((el.JobVacancy.UnitCode != null && emp.UnitCode != null && el.JobVacancy.UnitCode == emp.UnitCode) ||
           (el.JobVacancy.UnitCode == null && emp.UnitCode == null) ||
           (el.JobVacancy.UnitCode != null && emp.UnitCode == null)) // end unit condition and 6 levels)
           ).Count();
            return appsInInterviewStageCount;
        }
        private int GetAppsInAssesmentStageCount(string role, EmployeeProfile emp)
        {
            int appsInAssesmentStageCount = _jobApplicationRepository.GetAll(el => el.RequestPendingOn.PendingOnCode == role && (el.JobVacancy.SectorCode != null && emp.SectorCode != null && el.JobVacancy.SectorCode == emp.SectorCode) && // end sector condition 
            ((el.JobVacancy.GeneralDepartmentCode != null && emp.GeneralDepartmentCode != null && el.JobVacancy.GeneralDepartmentCode == emp.GeneralDepartmentCode) ||
            (el.JobVacancy.GeneralDepartmentCode == null && emp.GeneralDepartmentCode == null) ||
            (el.JobVacancy.GeneralDepartmentCode != null && emp.GeneralDepartmentCode == null)) &&  //end general department conditions

            ((el.JobVacancy.DepartmentCode != null && emp.DepartmentCode != null && el.JobVacancy.DepartmentCode == emp.DepartmentCode) ||
            (el.JobVacancy.DepartmentCode == null && emp.DepartmentCode == null) ||
            (el.JobVacancy.DepartmentCode != null && emp.DepartmentCode == null)) &&  //end department condition

            ((el.JobVacancy.DevisionCode != null && emp.DevisionCode != null && el.JobVacancy.DevisionCode == emp.DevisionCode) ||
            (el.JobVacancy.DevisionCode == null && emp.DevisionCode == null) ||
            (el.JobVacancy.DevisionCode != null && emp.DevisionCode == null)) && // end devision condition

            ((el.JobVacancy.SectionCode != null && emp.SectionCode != null && el.JobVacancy.SectionCode == emp.SectionCode) ||
            (el.JobVacancy.SectionCode == null && emp.SectionCode == null) ||
            (el.JobVacancy.SectionCode != null && emp.SectionCode == null)) && // end section condition

           ((el.JobVacancy.UnitCode != null && emp.UnitCode != null && el.JobVacancy.UnitCode == emp.UnitCode) ||
           (el.JobVacancy.UnitCode == null && emp.UnitCode == null) ||
           (el.JobVacancy.UnitCode != null && emp.UnitCode == null)) // end unit condition and 6 levels)
           ).Count();
            return appsInAssesmentStageCount;
        }
        private int GetAppsInBusinessLineApprovalStageCount(string role, EmployeeProfile emp)
        {
            int appsInBusinessLineApprovalStageCount = _jobApplicationRepository.GetAll(el => el.RequestPendingOn.PendingOnCode == role && (el.JobVacancy.SectorCode != null && emp.SectorCode != null && el.JobVacancy.SectorCode == emp.SectorCode) && // end sector condition 
            ((el.JobVacancy.GeneralDepartmentCode != null && emp.GeneralDepartmentCode != null && el.JobVacancy.GeneralDepartmentCode == emp.GeneralDepartmentCode) ||
            (el.JobVacancy.GeneralDepartmentCode == null && emp.GeneralDepartmentCode == null) ||
            (el.JobVacancy.GeneralDepartmentCode != null && emp.GeneralDepartmentCode == null)) &&  //end general department conditions

            ((el.JobVacancy.DepartmentCode != null && emp.DepartmentCode != null && el.JobVacancy.DepartmentCode == emp.DepartmentCode) ||
            (el.JobVacancy.DepartmentCode == null && emp.DepartmentCode == null) ||
            (el.JobVacancy.DepartmentCode != null && emp.DepartmentCode == null)) &&  //end department condition

            ((el.JobVacancy.DevisionCode != null && emp.DevisionCode != null && el.JobVacancy.DevisionCode == emp.DevisionCode) ||
            (el.JobVacancy.DevisionCode == null && emp.DevisionCode == null) ||
            (el.JobVacancy.DevisionCode != null && emp.DevisionCode == null)) && // end devision condition

            ((el.JobVacancy.SectionCode != null && emp.SectionCode != null && el.JobVacancy.SectionCode == emp.SectionCode) ||
            (el.JobVacancy.SectionCode == null && emp.SectionCode == null) ||
            (el.JobVacancy.SectionCode != null && emp.SectionCode == null)) && // end section condition

           ((el.JobVacancy.UnitCode != null && emp.UnitCode != null && el.JobVacancy.UnitCode == emp.UnitCode) ||
           (el.JobVacancy.UnitCode == null && emp.UnitCode == null) ||
           (el.JobVacancy.UnitCode != null && emp.UnitCode == null)) // end unit condition and 6 levels)
           ).Count();
            return appsInBusinessLineApprovalStageCount;
        }
        private int GetAppsInSecurityClearanceStageCount(string role, EmployeeProfile emp)
        {
            int appsInSecurityClearanceStageCount = _jobApplicationRepository.GetAll(el => el.RequestPendingOn.PendingOnCode == role && (el.JobVacancy.SectorCode != null && emp.SectorCode != null && el.JobVacancy.SectorCode == emp.SectorCode) && // end sector condition 
            ((el.JobVacancy.GeneralDepartmentCode != null && emp.GeneralDepartmentCode != null && el.JobVacancy.GeneralDepartmentCode == emp.GeneralDepartmentCode) ||
            (el.JobVacancy.GeneralDepartmentCode == null && emp.GeneralDepartmentCode == null) ||
            (el.JobVacancy.GeneralDepartmentCode != null && emp.GeneralDepartmentCode == null)) &&  //end general department conditions

            ((el.JobVacancy.DepartmentCode != null && emp.DepartmentCode != null && el.JobVacancy.DepartmentCode == emp.DepartmentCode) ||
            (el.JobVacancy.DepartmentCode == null && emp.DepartmentCode == null) ||
            (el.JobVacancy.DepartmentCode != null && emp.DepartmentCode == null)) &&  //end department condition

            ((el.JobVacancy.DevisionCode != null && emp.DevisionCode != null && el.JobVacancy.DevisionCode == emp.DevisionCode) ||
            (el.JobVacancy.DevisionCode == null && emp.DevisionCode == null) ||
            (el.JobVacancy.DevisionCode != null && emp.DevisionCode == null)) && // end devision condition

            ((el.JobVacancy.SectionCode != null && emp.SectionCode != null && el.JobVacancy.SectionCode == emp.SectionCode) ||
            (el.JobVacancy.SectionCode == null && emp.SectionCode == null) ||
            (el.JobVacancy.SectionCode != null && emp.SectionCode == null)) && // end section condition

           ((el.JobVacancy.UnitCode != null && emp.UnitCode != null && el.JobVacancy.UnitCode == emp.UnitCode) ||
           (el.JobVacancy.UnitCode == null && emp.UnitCode == null) ||
           (el.JobVacancy.UnitCode != null && emp.UnitCode == null)) // end unit condition and 6 levels)
           ).Count();
            return appsInSecurityClearanceStageCount;
        }
        private int GetAppsInCompensationStageCount(string role, EmployeeProfile emp)
        {
            int appsInCompensationStageCount = _jobApplicationRepository.GetAll(el => el.RequestPendingOn.PendingOnCode == role && (el.JobVacancy.SectorCode != null && emp.SectorCode != null && el.JobVacancy.SectorCode == emp.SectorCode) && // end sector condition 
            ((el.JobVacancy.GeneralDepartmentCode != null && emp.GeneralDepartmentCode != null && el.JobVacancy.GeneralDepartmentCode == emp.GeneralDepartmentCode) ||
            (el.JobVacancy.GeneralDepartmentCode == null && emp.GeneralDepartmentCode == null) ||
            (el.JobVacancy.GeneralDepartmentCode != null && emp.GeneralDepartmentCode == null)) &&  //end general department conditions

            ((el.JobVacancy.DepartmentCode != null && emp.DepartmentCode != null && el.JobVacancy.DepartmentCode == emp.DepartmentCode) ||
            (el.JobVacancy.DepartmentCode == null && emp.DepartmentCode == null) ||
            (el.JobVacancy.DepartmentCode != null && emp.DepartmentCode == null)) &&  //end department condition

            ((el.JobVacancy.DevisionCode != null && emp.DevisionCode != null && el.JobVacancy.DevisionCode == emp.DevisionCode) ||
            (el.JobVacancy.DevisionCode == null && emp.DevisionCode == null) ||
            (el.JobVacancy.DevisionCode != null && emp.DevisionCode == null)) && // end devision condition

            ((el.JobVacancy.SectionCode != null && emp.SectionCode != null && el.JobVacancy.SectionCode == emp.SectionCode) ||
            (el.JobVacancy.SectionCode == null && emp.SectionCode == null) ||
            (el.JobVacancy.SectionCode != null && emp.SectionCode == null)) && // end section condition

           ((el.JobVacancy.UnitCode != null && emp.UnitCode != null && el.JobVacancy.UnitCode == emp.UnitCode) ||
           (el.JobVacancy.UnitCode == null && emp.UnitCode == null) ||
           (el.JobVacancy.UnitCode != null && emp.UnitCode == null)) // end unit condition and 6 levels)
           ).Count();
            return appsInCompensationStageCount;
        }
        private int GetAppsInFinalApprovalStageCount(string role, EmployeeProfile emp)
        {
            int appsInFinalApprovalStageCount = _jobApplicationRepository.GetAll(el => el.RequestPendingOn.PendingOnCode == role && (el.JobVacancy.SectorCode != null && emp.SectorCode != null && el.JobVacancy.SectorCode == emp.SectorCode) && // end sector condition 
            ((el.JobVacancy.GeneralDepartmentCode != null && emp.GeneralDepartmentCode != null && el.JobVacancy.GeneralDepartmentCode == emp.GeneralDepartmentCode) ||
            (el.JobVacancy.GeneralDepartmentCode == null && emp.GeneralDepartmentCode == null) ||
            (el.JobVacancy.GeneralDepartmentCode != null && emp.GeneralDepartmentCode == null)) &&  //end general department conditions

            ((el.JobVacancy.DepartmentCode != null && emp.DepartmentCode != null && el.JobVacancy.DepartmentCode == emp.DepartmentCode) ||
            (el.JobVacancy.DepartmentCode == null && emp.DepartmentCode == null) ||
            (el.JobVacancy.DepartmentCode != null && emp.DepartmentCode == null)) &&  //end department condition

            ((el.JobVacancy.DevisionCode != null && emp.DevisionCode != null && el.JobVacancy.DevisionCode == emp.DevisionCode) ||
            (el.JobVacancy.DevisionCode == null && emp.DevisionCode == null) ||
            (el.JobVacancy.DevisionCode != null && emp.DevisionCode == null)) && // end devision condition

            ((el.JobVacancy.SectionCode != null && emp.SectionCode != null && el.JobVacancy.SectionCode == emp.SectionCode) ||
            (el.JobVacancy.SectionCode == null && emp.SectionCode == null) ||
            (el.JobVacancy.SectionCode != null && emp.SectionCode == null)) && // end section condition

           ((el.JobVacancy.UnitCode != null && emp.UnitCode != null && el.JobVacancy.UnitCode == emp.UnitCode) ||
           (el.JobVacancy.UnitCode == null && emp.UnitCode == null) ||
           (el.JobVacancy.UnitCode != null && emp.UnitCode == null)) // end unit condition and 6 levels)
           ).Count();
            return appsInFinalApprovalStageCount;
        }


        #endregion
    }
}
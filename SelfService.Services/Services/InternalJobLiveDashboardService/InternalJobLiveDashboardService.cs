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
            switch (role)
            {
                case PendingOnVacancyLiveDashboard.HiringManager:
                    InternalJobLiveDashboardListCounts countHiringManager = await GetAllCardsLiveDashboardCountsForHiringManager(userEmail);
                    return GetResponse(countHiringManager);
                    break;
                case PendingOnVacancyLiveDashboard.HRBP:
                    InternalJobLiveDashboardListCounts countHRBP = await GetAllCardsLiveDashboardCountsForHRBP(userEmail);
                    return GetResponse(countHRBP);
                    break;
                case PendingOnVacancyLiveDashboard.Recruiter:
                    InternalJobLiveDashboardListCounts countRecruiter = await GetAllCardsLiveDashboardCountsForRecruiter(userEmail);
                    return GetResponse(countRecruiter);
                    break;
                case PendingOnVacancyLiveDashboard.GMOfHiringManager:
                    InternalJobLiveDashboardListCounts countGMOfHiringManager = await GetAllCardsLiveDashboardCountsForGMOfHiringManager(userEmail);
                    return GetResponse(countGMOfHiringManager);
                    break;
                case PendingOnVacancyLiveDashboard.DeputyGovernorOfHiringManager:
                    InternalJobLiveDashboardListCounts countDeputyGovernorOfHiringManager = await GetAllCardsLiveDashboardCountsForDeputyGovernorOfHiringManager(userEmail);
                    return GetResponse(countDeputyGovernorOfHiringManager);
                    break;
                case PendingOnVacancyLiveDashboard.ZatcaAcademy:
                    InternalJobLiveDashboardListCounts countZatcaAcademy = await GetAllCardsLiveDashboardCountsForZatcaAcademy(userEmail);
                    return GetResponse(countZatcaAcademy);
                    break;
                case PendingOnVacancyLiveDashboard.SecurityUnit:
                    InternalJobLiveDashboardListCounts countSecurity = await GetAllCardsLiveDashboardCountsForSecurity(userEmail);
                    return GetResponse(countSecurity);
                    break;
                case PendingOnVacancyLiveDashboard.EMSCompensation:
                    InternalJobLiveDashboardListCounts countCompensation = await GetAllCardsLiveDashboardCountsForCompensation(userEmail);
                    return GetResponse(countCompensation);
                    break;
                case PendingOnVacancyLiveDashboard.EMSCompensationTeamManager:
                    InternalJobLiveDashboardListCounts countCompensationTeamManager = await GetAllCardsLiveDashboardCountsForCompensationTeamManager(userEmail);
                    return GetResponse(countCompensationTeamManager);
                    break;
                case PendingOnVacancyLiveDashboard.EMSGMTalentManagementAndPerformance:
                    InternalJobLiveDashboardListCounts countGMTalentManagementAndPerformanc = await GetAllCardsLiveDashboardCountsForGMTalentManagementAndPerformance(userEmail);
                    return GetResponse(countGMTalentManagementAndPerformanc);
                    break;
                case PendingOnVacancyLiveDashboard.EMSDeputyGovernorHR:
                    InternalJobLiveDashboardListCounts countDeputyGovernorHR = await GetAllCardsLiveDashboardCountsForDeputyGovernorHR(userEmail);
                    return GetResponse(countDeputyGovernorHR);
                    break;
                case PendingOnVacancyLiveDashboard.Governor:
                    InternalJobLiveDashboardListCounts countGovernor = await GetAllCardsLiveDashboardCountsForGovernor(userEmail);
                    return GetResponse(countGovernor);
                    break;


            }
            return GetResponse(null, "ERR_INT_54", false);
        }

        #region private method
        private async Task<InternalJobLiveDashboardListCounts> GetAllCardsLiveDashboardCountsForHiringManager(string userEmail)
        {
            var emp = _empProfileRepository.Get(x => x.EmployeeEmail == userEmail);
            var result = new InternalJobLiveDashboardListCounts()
            {
                OpenedVacanciesCount = GetOpenedVacanciesCount(PendingOnVacancyLiveDashboard.HiringManager, emp),
                VacanciesRequestedForHiringCount = GetVacanciesRequestedForHiringCount(PendingOnVacancyLiveDashboard.HiringManager, emp),
                VacanciesPostedCount = GetVacanciesPostedCount(PendingOnVacancyLiveDashboard.HiringManager, emp),
                JobApplicationsCount = GetJobApplicationsCount(PendingOnVacancyLiveDashboard.HiringManager, emp),
                AppsInCurrentManagerApprovalStageCount= 0,
                AppsInRecruiterScreeningStageCount = 0,
                AppsInInterviewStageCount = 0,
                AppsInAssesmentStageCount = GetAppsInAssesmentStageCount(PendingOnVacancyLiveDashboard.HiringManager, emp),
                AppsInBusinessLineApprovalStageCount = 0,
                AppsInSecurityClearanceStageCount = 0,
                AppsInCompensationStageCount =0,
                AppsInFinalApprovalStageCount = 0,
                HandoverRequestCount = _jobApplicationRepository.GetAll().Where(x => x.IsApplicationAccepted == true).Count()

            };
            return result;
        }
        private async Task<InternalJobLiveDashboardListCounts> GetAllCardsLiveDashboardCountsForHRBP(string userEmail)
        {
            var emp = _empProfileRepository.Get(x => x.EmployeeEmail == userEmail);

            var result = new InternalJobLiveDashboardListCounts()
            {
                OpenedVacanciesCount = GetOpenedVacanciesCount(PendingOnVacancyLiveDashboard.HRBP, emp),
                VacanciesRequestedForHiringCount = GetVacanciesRequestedForHiringCount(PendingOnVacancyLiveDashboard.HRBP, emp),
                VacanciesPostedCount = GetVacanciesPostedCount(PendingOnVacancyLiveDashboard.HRBP, emp),
                JobApplicationsCount = GetJobApplicationsCount(PendingOnVacancyLiveDashboard.HRBP, emp),
                AppsInCurrentManagerApprovalStageCount = GetAppsInCurrentManagerApprovalStageCount(PendingOnVacancyLiveDashboard.HRBP, emp),
                AppsInRecruiterScreeningStageCount = GetAppsInRecruiterScreeningStageCount(PendingOnVacancyLiveDashboard.HRBP, emp),
                AppsInInterviewStageCount = GetAppsInInterviewStageCount(PendingOnVacancyLiveDashboard.HRBP, emp),
                AppsInAssesmentStageCount = 0,
                AppsInBusinessLineApprovalStageCount = GetAppsInBusinessLineApprovalStageCount(PendingOnVacancyLiveDashboard.HRBP, emp),
                AppsInSecurityClearanceStageCount = 0,
                AppsInCompensationStageCount = 0,
                AppsInFinalApprovalStageCount = GetAppsInFinalApprovalStageCount(PendingOnVacancyLiveDashboard.HRBP, emp),
                HandoverRequestCount = _jobApplicationRepository.GetAll().Where(x => x.IsApplicationAccepted == true).Count()

            };
            return result;
        }
        private async Task<InternalJobLiveDashboardListCounts> GetAllCardsLiveDashboardCountsForRecruiter(string userEmail)
        {
            var emp = _empProfileRepository.Get(x => x.EmployeeEmail == userEmail);

            var result = new InternalJobLiveDashboardListCounts()
            {
                OpenedVacanciesCount = GetOpenedVacanciesCount(PendingOnVacancyLiveDashboard.Recruiter, emp),
                VacanciesRequestedForHiringCount = GetVacanciesRequestedForHiringCount(PendingOnVacancyLiveDashboard.Recruiter, emp),
                VacanciesPostedCount = GetVacanciesPostedCount(PendingOnVacancyLiveDashboard.Recruiter, emp),
                JobApplicationsCount = GetJobApplicationsCount(PendingOnVacancyLiveDashboard.Recruiter, emp),
                AppsInCurrentManagerApprovalStageCount = GetAppsInCurrentManagerApprovalStageCount(PendingOnVacancyLiveDashboard.Recruiter, emp),
                AppsInRecruiterScreeningStageCount = GetAppsInRecruiterScreeningStageCount(PendingOnVacancyLiveDashboard.Recruiter, emp),
                AppsInInterviewStageCount = GetAppsInInterviewStageCount(PendingOnVacancyLiveDashboard.Recruiter, emp),
                AppsInAssesmentStageCount = 0,
                AppsInBusinessLineApprovalStageCount = GetAppsInBusinessLineApprovalStageCount(PendingOnVacancyLiveDashboard.Recruiter, emp),
                AppsInSecurityClearanceStageCount = 0,
                AppsInCompensationStageCount = 0,
                AppsInFinalApprovalStageCount = GetAppsInFinalApprovalStageCount(PendingOnVacancyLiveDashboard.Recruiter, emp),
                HandoverRequestCount = _jobApplicationRepository.GetAll().Where(x => x.IsApplicationAccepted == true).Count()

            };
            return result;
        }
        private async Task<InternalJobLiveDashboardListCounts> GetAllCardsLiveDashboardCountsForGMOfHiringManager(string userEmail)
        {
            var emp = _empProfileRepository.Get(x => x.EmployeeEmail == userEmail);

            var result = new InternalJobLiveDashboardListCounts()
            {
                OpenedVacanciesCount = GetOpenedVacanciesCount(PendingOnVacancyLiveDashboard.GMOfHiringManager, emp),
                VacanciesRequestedForHiringCount = GetVacanciesRequestedForHiringCount(PendingOnVacancyLiveDashboard.GMOfHiringManager, emp),
                VacanciesPostedCount = GetVacanciesPostedCount(PendingOnVacancyLiveDashboard.GMOfHiringManager, emp),
                JobApplicationsCount = GetJobApplicationsCount(PendingOnVacancyLiveDashboard.GMOfHiringManager, emp),
                AppsInCurrentManagerApprovalStageCount = 0,
                AppsInRecruiterScreeningStageCount = 0,
                AppsInInterviewStageCount =0 ,
                AppsInAssesmentStageCount = GetAppsInAssesmentStageCount(PendingOnVacancyLiveDashboard.GMOfHiringManager, emp),
                AppsInBusinessLineApprovalStageCount = 0,
                AppsInSecurityClearanceStageCount = 0,
                AppsInCompensationStageCount = 0,
                AppsInFinalApprovalStageCount = 0,
                HandoverRequestCount = _jobApplicationRepository.GetAll().Where(x => x.IsApplicationAccepted == true).Count()

            };
            return result;
        }
        private async Task<InternalJobLiveDashboardListCounts> GetAllCardsLiveDashboardCountsForDeputyGovernorOfHiringManager(string userEmail)
        {
            var emp = _empProfileRepository.Get(x => x.EmployeeEmail == userEmail);

            var result = new InternalJobLiveDashboardListCounts()
            {
                OpenedVacanciesCount = GetOpenedVacanciesCount(PendingOnVacancyLiveDashboard.DeputyGovernorOfHiringManager, emp),
                VacanciesRequestedForHiringCount = GetVacanciesRequestedForHiringCount(PendingOnVacancyLiveDashboard.DeputyGovernorOfHiringManager, emp),
                VacanciesPostedCount = GetVacanciesPostedCount(PendingOnVacancyLiveDashboard.DeputyGovernorOfHiringManager, emp),
                JobApplicationsCount = GetJobApplicationsCount(PendingOnVacancyLiveDashboard.DeputyGovernorOfHiringManager, emp),
                AppsInCurrentManagerApprovalStageCount = 0,
                AppsInRecruiterScreeningStageCount = 0,
                AppsInInterviewStageCount = 0,
                AppsInAssesmentStageCount = GetAppsInAssesmentStageCount(PendingOnVacancyLiveDashboard.DeputyGovernorOfHiringManager, emp),
                AppsInBusinessLineApprovalStageCount = 0,
                AppsInSecurityClearanceStageCount = 0,
                AppsInCompensationStageCount = 0,
                AppsInFinalApprovalStageCount = 0,
                HandoverRequestCount = _jobApplicationRepository.GetAll().Where(x => x.IsApplicationAccepted == true).Count()

            };
            return result;
        }
        private async Task<InternalJobLiveDashboardListCounts> GetAllCardsLiveDashboardCountsForZatcaAcademy(string userEmail)
        {
            var emp = _empProfileRepository.Get(x => x.EmployeeEmail == userEmail);

            var result = new InternalJobLiveDashboardListCounts()
            {
                OpenedVacanciesCount = 0,
                VacanciesRequestedForHiringCount = 0,
                VacanciesPostedCount = 0,
                JobApplicationsCount =0,
                AppsInCurrentManagerApprovalStageCount = 0,
                AppsInRecruiterScreeningStageCount = 0,
                AppsInInterviewStageCount = 0,
                AppsInAssesmentStageCount = GetAppsInAssesmentStageCount(PendingOnVacancyLiveDashboard.ZatcaAcademy, emp),
                AppsInBusinessLineApprovalStageCount = 0,
                AppsInSecurityClearanceStageCount = 0,
                AppsInCompensationStageCount = 0,
                AppsInFinalApprovalStageCount = 0,
                HandoverRequestCount = _jobApplicationRepository.GetAll().Where(x => x.IsApplicationAccepted == true).Count()

            };
            return result;
        }
        private async Task<InternalJobLiveDashboardListCounts> GetAllCardsLiveDashboardCountsForSecurity(string userEmail)
        {
            var emp = _empProfileRepository.Get(x => x.EmployeeEmail == userEmail);

            var result = new InternalJobLiveDashboardListCounts()
            {
                OpenedVacanciesCount = 0,
                VacanciesRequestedForHiringCount = 0,
                VacanciesPostedCount = 0,
                JobApplicationsCount = 0,
                AppsInCurrentManagerApprovalStageCount = 0,
                AppsInRecruiterScreeningStageCount = 0,
                AppsInInterviewStageCount = 0,
                AppsInAssesmentStageCount = 0,
                AppsInBusinessLineApprovalStageCount = 0,
                AppsInSecurityClearanceStageCount = GetAppsInSecurityClearanceStageCount(PendingOnVacancyLiveDashboard.SecurityUnit, emp),
                AppsInCompensationStageCount = 0,
                AppsInFinalApprovalStageCount = 0,
                HandoverRequestCount = _jobApplicationRepository.GetAll().Where(x => x.IsApplicationAccepted == true).Count()

            };
            return result;
        }
        private async Task<InternalJobLiveDashboardListCounts> GetAllCardsLiveDashboardCountsForCompensation(string userEmail)
        {
            var emp = _empProfileRepository.Get(x => x.EmployeeEmail == userEmail);

            var result = new InternalJobLiveDashboardListCounts()
            {
                OpenedVacanciesCount = 0,
                VacanciesRequestedForHiringCount = 0,
                VacanciesPostedCount = 0,
                JobApplicationsCount = 0,
                AppsInCurrentManagerApprovalStageCount = 0,
                AppsInRecruiterScreeningStageCount = 0,
                AppsInInterviewStageCount = 0,
                AppsInAssesmentStageCount = 0,
                AppsInBusinessLineApprovalStageCount = 0,
                AppsInSecurityClearanceStageCount =0,
                AppsInCompensationStageCount = GetAppsInCompensationStageCount(PendingOnVacancyLiveDashboard.EMSCompensation, emp),
                AppsInFinalApprovalStageCount = 0,
                HandoverRequestCount = _jobApplicationRepository.GetAll().Where(x => x.IsApplicationAccepted == true).Count()

            };
            return result;
        }
        private async Task<InternalJobLiveDashboardListCounts> GetAllCardsLiveDashboardCountsForCompensationTeamManager(string userEmail)
        {
            var emp = _empProfileRepository.Get(x => x.EmployeeEmail == userEmail);

            var result = new InternalJobLiveDashboardListCounts()
            {
                OpenedVacanciesCount = 0,
                VacanciesRequestedForHiringCount = 0,
                VacanciesPostedCount = 0,
                JobApplicationsCount = 0,
                AppsInCurrentManagerApprovalStageCount = 0,
                AppsInRecruiterScreeningStageCount = 0,
                AppsInInterviewStageCount = 0,
                AppsInAssesmentStageCount = 0,
                AppsInBusinessLineApprovalStageCount = 0,
                AppsInSecurityClearanceStageCount = 0,
                AppsInCompensationStageCount = GetAppsInCompensationStageCount(PendingOnVacancyLiveDashboard.EMSCompensationTeamManager, emp),
                AppsInFinalApprovalStageCount = 0,
                HandoverRequestCount = _jobApplicationRepository.GetAll().Where(x => x.IsApplicationAccepted == true).Count()

            };
            return result;
        }
        private async Task<InternalJobLiveDashboardListCounts> GetAllCardsLiveDashboardCountsForGMTalentManagementAndPerformance(string userEmail)
        {
            var emp = _empProfileRepository.Get(x => x.EmployeeEmail == userEmail);

            var result = new InternalJobLiveDashboardListCounts()
            {
                OpenedVacanciesCount = 0,
                VacanciesRequestedForHiringCount = 0,
                VacanciesPostedCount = 0,
                JobApplicationsCount = 0,
                AppsInCurrentManagerApprovalStageCount = 0,
                AppsInRecruiterScreeningStageCount = 0,
                AppsInInterviewStageCount = 0,
                AppsInAssesmentStageCount = GetAppsInAssesmentStageCount(PendingOnVacancyLiveDashboard.EMSGMTalentManagementAndPerformance, emp),
                AppsInBusinessLineApprovalStageCount = 0,
                AppsInSecurityClearanceStageCount = 0,
                AppsInCompensationStageCount = GetAppsInCompensationStageCount(PendingOnVacancyLiveDashboard.EMSGMTalentManagementAndPerformance, emp),
                AppsInFinalApprovalStageCount = 0,
                HandoverRequestCount = _jobApplicationRepository.GetAll().Where(x => x.IsApplicationAccepted == true).Count()

            };
            return result;
        }
        private async Task<InternalJobLiveDashboardListCounts> GetAllCardsLiveDashboardCountsForDeputyGovernorHR(string userEmail)
        {
            var emp = _empProfileRepository.Get(x => x.EmployeeEmail == userEmail);

            var result = new InternalJobLiveDashboardListCounts()
            {
                OpenedVacanciesCount = 0,
                VacanciesRequestedForHiringCount = 0,
                VacanciesPostedCount = 0,
                JobApplicationsCount = 0,
                AppsInCurrentManagerApprovalStageCount = 0,
                AppsInRecruiterScreeningStageCount = 0,
                AppsInInterviewStageCount = 0,
                AppsInAssesmentStageCount = GetAppsInAssesmentStageCount(PendingOnVacancyLiveDashboard.EMSDeputyGovernorHR, emp),
                AppsInBusinessLineApprovalStageCount = 0,
                AppsInSecurityClearanceStageCount = 0,
                AppsInCompensationStageCount = GetAppsInCompensationStageCount(PendingOnVacancyLiveDashboard.EMSDeputyGovernorHR, emp),
                AppsInFinalApprovalStageCount = 0,
                HandoverRequestCount = _jobApplicationRepository.GetAll().Where(x => x.IsApplicationAccepted == true).Count()

            };
            return result;
        }
        private async Task<InternalJobLiveDashboardListCounts> GetAllCardsLiveDashboardCountsForGovernor(string userEmail)
        {
            var emp = _empProfileRepository.Get(x => x.EmployeeEmail == userEmail);

            var result = new InternalJobLiveDashboardListCounts()
            {
                OpenedVacanciesCount = 0,
                VacanciesRequestedForHiringCount = 0,
                VacanciesPostedCount = 0,
                JobApplicationsCount = 0,
                AppsInCurrentManagerApprovalStageCount = 0,
                AppsInRecruiterScreeningStageCount = 0,
                AppsInInterviewStageCount = 0,
                AppsInAssesmentStageCount = 0,
                AppsInBusinessLineApprovalStageCount = 0,
                AppsInSecurityClearanceStageCount = 0,
                AppsInCompensationStageCount = GetAppsInCompensationStageCount(PendingOnVacancyLiveDashboard.Governor, emp),
                AppsInFinalApprovalStageCount = 0,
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
           int jobApplicationsCount = _jobApplicationRepository.GetAll(el =>  el.RequestPendingOn.PendingOnCode == role && (el.JobVacancy.SectorCode != null && emp.SectorCode != null && el.JobVacancy.SectorCode == emp.SectorCode) && // end sector condition 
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
        private int GetAppsInCurrentManagerApprovalStageCount(string role, EmployeeProfile emp)
        {
            int jobApplicationsCount = _jobApplicationRepository.GetAll(el => el.RequestPendingOn.PendingOnCode == PendingOn.DIRECTMANAGER
              //&& el.RequestPendingOn.PendingOnCode == role 
              && (el.JobVacancy.SectorCode != null && emp.SectorCode != null && el.JobVacancy.SectorCode == emp.SectorCode) && // end sector condition 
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
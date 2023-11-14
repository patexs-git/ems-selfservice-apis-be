using Microsoft.EntityFrameworkCore;
using MoreLinq;
using SelfService.Domain.Abstraction;
using SelfService.Domain.Enum;
using SelfService.Entities.Entities;
using SelfService.Entities.Enum;
using SelfService.Services.Services.InternalJobLiveDashboardService.Dto;
using System.Linq;
using System.Linq.Dynamic.Core;
using System.Threading;
using System.Threading.Tasks;
using Youxel.BaseServices;
using Youxel.BaseServices.Models;
using Youxel.Dtos;
using PendingOn = SelfService.Domain.Enum.PendingOn;
using Status = SelfService.Domain.Enum.Status;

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
            var data = (await _jobVacancyRepository.FindAllAsync()).DistinctBy(x => x.Code).ToList();

            var positionList = (from item in data
                                select new PositionListResponse
                                {
                                    JobTitleId = item.Code,
                                    JobTitleAR = item.JobTitleAR,
                                    JobTitleEN = item.JobTitleEN,
                                });

            return GetResponse(positionList);
        }

        public async Task<ServiceOutput> GetAllCardsLiveDashboardCounts(string role, string userEmail)
        {
            switch (role) //PendingOnVacancyLiveDashboard IT'S like pending on enum
            {
                case PendingOnVacancyLiveDashboard.HiringManager:
                    InternalJobLiveDashboardListCounts countHiringManager = await GetAllCardsLiveDashboardCountsForHiringManager(userEmail);
                    return GetResponse(countHiringManager);
                case PendingOnVacancyLiveDashboard.HRBPTeam:
                case PendingOnVacancyLiveDashboard.EMSHRBusinessPartner:
                    InternalJobLiveDashboardListCounts countHRBP = await GetAllCardsLiveDashboardCountsForHRBP(userEmail);
                    return GetResponse(countHRBP);
                case PendingOnVacancyLiveDashboard.Recruiter:
                    InternalJobLiveDashboardListCounts countRecruiter = await GetAllCardsLiveDashboardCountsForRecruiter(userEmail);
                    return GetResponse(countRecruiter);
                case PendingOnVacancyLiveDashboard.GMOfHiringManager:
                    InternalJobLiveDashboardListCounts countGMOfHiringManager = await GetAllCardsLiveDashboardCountsForGMOfHiringManager(userEmail);
                    return GetResponse(countGMOfHiringManager);
                case PendingOnVacancyLiveDashboard.DeputyGovernorOfHiringManager:
                    InternalJobLiveDashboardListCounts countDeputyGovernorOfHiringManager = await GetAllCardsLiveDashboardCountsForDeputyGovernorOfHiringManager(userEmail);
                    return GetResponse(countDeputyGovernorOfHiringManager);
                case PendingOnVacancyLiveDashboard.ZatcaAcademy:
                    InternalJobLiveDashboardListCounts countZatcaAcademy = await GetAllCardsLiveDashboardCountsForZatcaAcademy(userEmail);
                    return GetResponse(countZatcaAcademy);
                case PendingOnVacancyLiveDashboard.SecurityUnit:
                    InternalJobLiveDashboardListCounts countSecurity = await GetAllCardsLiveDashboardCountsForSecurity(userEmail);
                    return GetResponse(countSecurity);
                case PendingOnVacancyLiveDashboard.EMSCompensation:
                    InternalJobLiveDashboardListCounts countCompensation = await GetAllCardsLiveDashboardCountsForCompensation(userEmail);
                    return GetResponse(countCompensation);
                case PendingOnVacancyLiveDashboard.EMSCompensationTeamManager:
                    InternalJobLiveDashboardListCounts countCompensationTeamManager = await GetAllCardsLiveDashboardCountsForCompensationTeamManager(userEmail);
                    return GetResponse(countCompensationTeamManager);
                case PendingOnVacancyLiveDashboard.EMSGMTalentManagementAndPerformance:
                    InternalJobLiveDashboardListCounts countGMTalentManagementAndPerformanc = await GetAllCardsLiveDashboardCountsForGMTalentManagementAndPerformance(userEmail);
                    return GetResponse(countGMTalentManagementAndPerformanc);
                case PendingOnVacancyLiveDashboard.EMSDeputyGovernorHR:
                    InternalJobLiveDashboardListCounts countDeputyGovernorHR = await GetAllCardsLiveDashboardCountsForDeputyGovernorHR(userEmail);
                    return GetResponse(countDeputyGovernorHR);
                case PendingOnVacancyLiveDashboard.Governor:
                case PendingOnVacancyLiveDashboard.EMSGoverner:
                    InternalJobLiveDashboardListCounts countGovernor = await GetAllCardsLiveDashboardCountsForGovernor(userEmail);
                    return GetResponse(countGovernor);
            }
            return GetResponse(null, "ERR_INT_54", false);
        }

        #region private method
        private async Task<InternalJobLiveDashboardListCounts> GetAllCardsLiveDashboardCountsForHiringManager(string userEmail)
        {
            var emp = _empProfileRepository.Get(x => x.EmployeeEmail == userEmail);
            var result = new InternalJobLiveDashboardListCounts()
            {
                OpenedVacanciesCount = await GetOpenedVacanciesCount(PendingOnVacancyLiveDashboard.HiringManager, emp),
                VacanciesRequestedForHiringCount = await GetVacanciesRequestedForHiringCount(PendingOnVacancyLiveDashboard.HiringManager, emp),
                VacanciesPostedCount = await GetVacanciesPostedCount(PendingOnVacancyLiveDashboard.HiringManager, emp),
                JobApplicationsCount = await GetJobApplicationsCount(PendingOnVacancyLiveDashboard.HiringManager, emp),
                AppsInCurrentManagerApprovalStageCount = 0,
                AppsInRecruiterScreeningStageCount = 0,
                AppsInInterviewStageCount = 0,
                AppsInAssesmentStageCount = await GetAppsInAssesmentStageCount(PendingOnVacancyLiveDashboard.HiringManager, emp),
                AppsInBusinessLineApprovalStageCount = 0,
                AppsInSecurityClearanceStageCount = 0,
                AppsInCompensationStageCount = 0,
                AppsInFinalApprovalStageCount = 0,
                HandoverRequestCount = (await _jobApplicationRepository.FindAllAsync(x => x.IsApplicationAccepted == true && x.HandoverDate != null)).Count()
            };
            return result;
        }
        private async Task<InternalJobLiveDashboardListCounts> GetAllCardsLiveDashboardCountsForHRBP(string userEmail)
        {
            var emp = _empProfileRepository.Get(x => x.EmployeeEmail == userEmail);

            var result = new InternalJobLiveDashboardListCounts()
            {
                OpenedVacanciesCount = await GetOpenedVacanciesCount(PendingOnVacancyLiveDashboard.HRBP, emp),
                VacanciesRequestedForHiringCount = await GetVacanciesRequestedForHiringCount(PendingOnVacancyLiveDashboard.HRBP, emp),
                VacanciesPostedCount = await GetVacanciesPostedCount(PendingOnVacancyLiveDashboard.HRBP, emp),
                JobApplicationsCount = await GetJobApplicationsCount(PendingOnVacancyLiveDashboard.HRBP, emp),
                AppsInCurrentManagerApprovalStageCount = await GetAppsInCurrentManagerApprovalStageCount(PendingOnVacancyLiveDashboard.HRBP, emp),
                AppsInRecruiterScreeningStageCount = await GetAppsInRecruiterScreeningStageCount(PendingOnVacancyLiveDashboard.HRBP, emp),
                AppsInInterviewStageCount = await GetAppsInInterviewStageCount(PendingOnVacancyLiveDashboard.HRBP, emp),
                AppsInAssesmentStageCount = 0,
                AppsInBusinessLineApprovalStageCount = await GetAppsInBusinessLineApprovalStageCount(PendingOnVacancyLiveDashboard.HRBP, emp),
                AppsInSecurityClearanceStageCount = 0,
                AppsInCompensationStageCount = 0,
                AppsInFinalApprovalStageCount = await GetAppsInFinalApprovalStageCount(PendingOnVacancyLiveDashboard.HRBP, emp),
                HandoverRequestCount = (await _jobApplicationRepository.FindAllAsync(x => x.IsApplicationAccepted == true && x.HandoverDate != null)).Count()
            };
            return result;
        }
        private async Task<InternalJobLiveDashboardListCounts> GetAllCardsLiveDashboardCountsForRecruiter(string userEmail)
        {
            var emp = _empProfileRepository.Get(x => x.EmployeeEmail == userEmail);

            var result = new InternalJobLiveDashboardListCounts()
            {
                OpenedVacanciesCount = await GetOpenedVacanciesCount(PendingOnVacancyLiveDashboard.Recruiter, emp),
                VacanciesRequestedForHiringCount = await GetVacanciesRequestedForHiringCount(PendingOnVacancyLiveDashboard.Recruiter, emp),
                VacanciesPostedCount = await GetVacanciesPostedCount(PendingOnVacancyLiveDashboard.Recruiter, emp),
                JobApplicationsCount = await GetJobApplicationsCount(PendingOnVacancyLiveDashboard.Recruiter, emp),
                AppsInCurrentManagerApprovalStageCount = 0,
                AppsInRecruiterScreeningStageCount = await GetAppsInRecruiterScreeningStageCount(PendingOnVacancyLiveDashboard.Recruiter, emp),
                AppsInInterviewStageCount = await GetAppsInInterviewStageCount(PendingOnVacancyLiveDashboard.Recruiter, emp),
                AppsInAssesmentStageCount = 0,
                AppsInBusinessLineApprovalStageCount = await GetAppsInBusinessLineApprovalStageCount(PendingOnVacancyLiveDashboard.Recruiter, emp),
                AppsInSecurityClearanceStageCount = await GetAppsInSecurityClearanceStageCount(PendingOnVacancyLiveDashboard.Recruiter, emp),
                AppsInCompensationStageCount = 0,
                AppsInFinalApprovalStageCount = await GetAppsInFinalApprovalStageCount(PendingOnVacancyLiveDashboard.Recruiter, emp),
                HandoverRequestCount = (await _jobApplicationRepository.FindAllAsync(x => x.IsApplicationAccepted == true && x.HandoverDate != null)).Count()
            };
            return result;
        }
        private async Task<InternalJobLiveDashboardListCounts> GetAllCardsLiveDashboardCountsForGMOfHiringManager(string userEmail)
        {
            var emp = _empProfileRepository.Get(x => x.EmployeeEmail == userEmail);

            var result = new InternalJobLiveDashboardListCounts()
            {
                OpenedVacanciesCount = await GetOpenedVacanciesCount(PendingOnVacancyLiveDashboard.GMOfHiringManager, emp),
                VacanciesRequestedForHiringCount = await GetVacanciesRequestedForHiringCount(PendingOnVacancyLiveDashboard.GMOfHiringManager, emp),
                VacanciesPostedCount = await GetVacanciesPostedCount(PendingOnVacancyLiveDashboard.GMOfHiringManager, emp),
                JobApplicationsCount = await GetJobApplicationsCount(PendingOnVacancyLiveDashboard.GMOfHiringManager, emp),
                AppsInCurrentManagerApprovalStageCount = 0,
                AppsInRecruiterScreeningStageCount = 0,
                AppsInInterviewStageCount = 0,
                AppsInAssesmentStageCount = await GetAppsInAssesmentStageCount(PendingOnVacancyLiveDashboard.GMOfHiringManager, emp),
                AppsInBusinessLineApprovalStageCount = 0,
                AppsInSecurityClearanceStageCount = 0,
                AppsInCompensationStageCount = 0,
                AppsInFinalApprovalStageCount = 0,
                HandoverRequestCount = (await _jobApplicationRepository.FindAllAsync(x => x.IsApplicationAccepted == true && x.HandoverDate != null)).Count()
            };
            return result;
        }
        private async Task<InternalJobLiveDashboardListCounts> GetAllCardsLiveDashboardCountsForDeputyGovernorOfHiringManager(string userEmail)
        {
            var emp = _empProfileRepository.Get(x => x.EmployeeEmail == userEmail);

            var result = new InternalJobLiveDashboardListCounts()
            {
                OpenedVacanciesCount = await GetOpenedVacanciesCount(PendingOnVacancyLiveDashboard.DeputyGovernorOfHiringManager, emp),
                VacanciesRequestedForHiringCount = await GetVacanciesRequestedForHiringCount(PendingOnVacancyLiveDashboard.DeputyGovernorOfHiringManager, emp),
                VacanciesPostedCount = await GetVacanciesPostedCount(PendingOnVacancyLiveDashboard.DeputyGovernorOfHiringManager, emp),
                JobApplicationsCount = await GetJobApplicationsCount(PendingOnVacancyLiveDashboard.DeputyGovernorOfHiringManager, emp),
                AppsInCurrentManagerApprovalStageCount = 0,
                AppsInRecruiterScreeningStageCount = 0,
                AppsInInterviewStageCount = 0,
                AppsInAssesmentStageCount = await GetAppsInAssesmentStageCount(PendingOnVacancyLiveDashboard.DeputyGovernorOfHiringManager, emp),
                AppsInBusinessLineApprovalStageCount = 0,
                AppsInSecurityClearanceStageCount = 0,
                AppsInCompensationStageCount = 0,
                AppsInFinalApprovalStageCount = 0,
                HandoverRequestCount = (await _jobApplicationRepository.FindAllAsync(x => x.IsApplicationAccepted == true && x.HandoverDate != null)).Count()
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
                JobApplicationsCount = 0,
                AppsInCurrentManagerApprovalStageCount = 0,
                AppsInRecruiterScreeningStageCount = 0,
                AppsInInterviewStageCount = 0,
                AppsInAssesmentStageCount = await GetAppsInAssesmentStageCount(PendingOnVacancyLiveDashboard.ZatcaAcademy, emp),
                AppsInBusinessLineApprovalStageCount = 0,
                AppsInSecurityClearanceStageCount = 0,
                AppsInCompensationStageCount = 0,
                AppsInFinalApprovalStageCount = 0,
                HandoverRequestCount = (await _jobApplicationRepository.FindAllAsync(x => x.IsApplicationAccepted == true && x.HandoverDate != null)).Count()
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
                AppsInSecurityClearanceStageCount = await GetAppsInSecurityClearanceStageCount(PendingOnVacancyLiveDashboard.SecurityUnit, emp),
                AppsInCompensationStageCount = 0,
                AppsInFinalApprovalStageCount = 0,
                HandoverRequestCount = (await _jobApplicationRepository.FindAllAsync(x => x.IsApplicationAccepted == true && x.HandoverDate != null)).Count()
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
                AppsInSecurityClearanceStageCount = 0,
                AppsInCompensationStageCount = await GetAppsInCompensationStageCount(PendingOnVacancyLiveDashboard.EMSCompensation, emp),
                AppsInFinalApprovalStageCount = 0,
                HandoverRequestCount = (await _jobApplicationRepository.FindAllAsync(x => x.IsApplicationAccepted == true && x.HandoverDate != null)).Count()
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
                AppsInCompensationStageCount = await GetAppsInCompensationStageCount(PendingOnVacancyLiveDashboard.EMSCompensationTeamManager, emp),
                AppsInFinalApprovalStageCount = 0,
                HandoverRequestCount = (await _jobApplicationRepository.FindAllAsync(x => x.IsApplicationAccepted == true && x.HandoverDate != null)).Count()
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
                AppsInAssesmentStageCount = await GetAppsInAssesmentStageCount(PendingOnVacancyLiveDashboard.EMSGMTalentManagementAndPerformance, emp),
                AppsInBusinessLineApprovalStageCount = 0,
                AppsInSecurityClearanceStageCount = 0,
                AppsInCompensationStageCount = await GetAppsInCompensationStageCount(PendingOnVacancyLiveDashboard.EMSGMTalentManagementAndPerformance, emp),
                AppsInFinalApprovalStageCount = 0,
                HandoverRequestCount = (await _jobApplicationRepository.FindAllAsync(x => x.IsApplicationAccepted == true && x.HandoverDate != null)).Count()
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
                AppsInAssesmentStageCount = await GetAppsInAssesmentStageCount(PendingOnVacancyLiveDashboard.EMSDeputyGovernorHR, emp),
                AppsInBusinessLineApprovalStageCount = 0,
                AppsInSecurityClearanceStageCount = 0,
                AppsInCompensationStageCount = await GetAppsInCompensationStageCount(PendingOnVacancyLiveDashboard.EMSDeputyGovernorHR, emp),
                AppsInFinalApprovalStageCount = 0,
                HandoverRequestCount = (await _jobApplicationRepository.FindAllAsync(x => x.IsApplicationAccepted == true && x.HandoverDate != null)).Count()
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
                AppsInCompensationStageCount = await GetAppsInCompensationStageCount(PendingOnVacancyLiveDashboard.Governor, emp),
                AppsInFinalApprovalStageCount = 0,
                HandoverRequestCount = (await _jobApplicationRepository.FindAllAsync(x => x.IsApplicationAccepted == true && x.HandoverDate != null)).Count()
            };
            return result;
        }

        private async Task<int> GetOpenedVacanciesCount(string role, EmployeeProfile emp)
        {
            int openedVacanciesCount = (await _jobVacancyRepository.FindAllAsync(el =>
            el.RequestStatusId == (int)Status.New &&
                (el.SectorCode != null && emp.SectorCode != null && el.SectorCode == emp.SectorCode) && // end sector condition 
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
               )).Count();
            return openedVacanciesCount;
        }
        private async Task<int> GetVacanciesRequestedForHiringCount(string role, EmployeeProfile emp)
        {
            int vacanciesRequestedForHiringCount = (await _jobVacancyRepository.FindAllAsync(el =>
                el.RequestStatusId == (int)Status.Requested
                && (el.SectorCode != null && emp.SectorCode != null && el.SectorCode == emp.SectorCode) && // end sector condition 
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
           )).Count();
            return vacanciesRequestedForHiringCount;
        }
        private async Task<int> GetVacanciesPostedCount(string role, EmployeeProfile emp)
        {
            int vacanciesPostedCount = (await _jobVacancyRepository.FindAllAsync(el =>
                el.StartDatePosting.HasValue && el.EndDatePosting.HasValue && el.RequestStatusId == (int)Status.InProgress
                 && (el.SectorCode != null && emp.SectorCode != null && el.SectorCode == emp.SectorCode) && // end sector condition 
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
               , null, src => src.Include(j => j.RequestPendingOn))).Count();
            return vacanciesPostedCount;
        }
        private async Task<int> GetJobApplicationsCount(string role, EmployeeProfile emp)
        {
            int jobApplicationsCount = (await _jobApplicationRepository.FindAllAsync(el =>
            (el.JobVacancy.SectorCode != null && emp.SectorCode != null && el.JobVacancy.SectorCode == emp.SectorCode) && // end sector condition 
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
               )).Count();
            return jobApplicationsCount;
        }
        private async Task<int> GetAppsInCurrentManagerApprovalStageCount(string role, EmployeeProfile emp)
        {
            int jobApplicationsCount = (await _jobApplicationRepository.FindAllAsync(el =>
            el.RequestPendingOn.PendingOnCode == PendingOn.DIRECTMANAGER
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
              )).Count();
            return jobApplicationsCount;
        }
        private async Task<int> GetAppsInRecruiterScreeningStageCount(string role, EmployeeProfile emp)
        {
            int appsInRecruiterScreeningStageCount = (await _jobVacancyRepository.FindAllAsync(el =>
                el.RequestPendingOn.PendingOnCode == PendingOn.Recruiter && el.ToBeRecruited.HasValue && el.ToBeRecruited.Value && el.RecruiterMode == RecruiterMode.Screening
                && (el.SectorCode != null && emp.SectorCode != null && el.SectorCode == emp.SectorCode) && // end sector condition 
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
              , include: src => src.Include(p => p.RequestPendingOn))).Count();
            return appsInRecruiterScreeningStageCount;
        }
        private async Task<int> GetAppsInInterviewStageCount(string role, EmployeeProfile emp)
        {
            int appsInInterviewStageCount = (await _jobApplicationRepository.FindAllAsync(el =>
            el.JobVacancy.RequestPendingOn.PendingOnCode == PendingOn.Recruiter && el.JobVacancy.Interview.HasValue && el.JobVacancy.Interview.Value && el.JobApplicationInterview != null &&
            (el.JobVacancy.SectorCode != null && emp.SectorCode != null && el.JobVacancy.SectorCode == emp.SectorCode) && // end sector condition 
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
                , include: src => src.Include(j => j.JobVacancy).ThenInclude(p => p.RequestPendingOn))).Count();
            return appsInInterviewStageCount;
        }
        private async Task<int> GetAppsInAssesmentStageCount(string role, EmployeeProfile emp)
        {
            int appsInAssesmentStageCount = (await _jobApplicationRepository.FindAllAsync(el =>
            el.JobVacancy.RequestPendingOn.PendingOnCode == PendingOn.Recruiter && el.JobVacancy.Assessment.HasValue && el.JobVacancy.Assessment.Value &&
            (el.JobVacancy.SectorCode != null && emp.SectorCode != null && el.JobVacancy.SectorCode == emp.SectorCode) && // end sector condition 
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
               , include: src => src.Include(j => j.JobVacancy).ThenInclude(p => p.RequestPendingOn))).Count();
            return appsInAssesmentStageCount;
        }
        private async Task<int> GetAppsInBusinessLineApprovalStageCount(string role, EmployeeProfile emp)
        {
            int appsInBusinessLineApprovalStageCount = (await _jobApplicationRepository.FindAllAsync(el =>
            (el.JobVacancy.RequestPendingOn.PendingOnCode == PendingOn.HiringManager ||
            el.JobVacancy.RequestPendingOn.PendingOnCode == PendingOn.DeputyGovernorOfHiringManager ||
            el.JobVacancy.RequestPendingOn.PendingOnCode == PendingOn.GMOfHiringManager) &&
                 (el.JobVacancy.SectorCode != null && emp.SectorCode != null && el.JobVacancy.SectorCode == emp.SectorCode) && // end sector condition 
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
                , include: src => src.Include(j => j.JobVacancy).ThenInclude(p => p.RequestPendingOn))).Count();
            return appsInBusinessLineApprovalStageCount;
        }
        private async Task<int> GetAppsInSecurityClearanceStageCount(string role, EmployeeProfile emp)
        {
            int appsInSecurityClearanceStageCount = (await _jobApplicationRepository.FindAllAsync(el =>
            el.JobVacancy.RequestPendingOn.PendingOnCode == PendingOn.SecurityUnit &&
               (el.JobVacancy.SectorCode != null && emp.SectorCode != null && el.JobVacancy.SectorCode == emp.SectorCode) && // end sector condition 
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
                , include: src => src.Include(j => j.JobVacancy).ThenInclude(p => p.RequestPendingOn))).Count();
            return appsInSecurityClearanceStageCount;
        }
        private async Task<int> GetAppsInCompensationStageCount(string role, EmployeeProfile emp)
        {
            int appsInCompensationStageCount = (await _jobApplicationRepository.FindAllAsync(el =>
            el.JobVacancy.RequestPendingOn.PendingOnCode == PendingOn.EMSCompensation || el.JobVacancy.RequestPendingOn.PendingOnCode == PendingOn.EMSCompensationTeamManager &&
            (el.JobVacancy.SectorCode != null && emp.SectorCode != null && el.JobVacancy.SectorCode == emp.SectorCode) && // end sector condition 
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
                , include: src => src.Include(j => j.JobVacancy).ThenInclude(p => p.RequestPendingOn))).Count();
            return appsInCompensationStageCount;
        }
        private async Task<int> GetAppsInFinalApprovalStageCount(string role, EmployeeProfile emp)
        {
            int appsInFinalApprovalStageCount = (await _jobApplicationRepository.FindAllAsync(el =>
            (el.JobVacancy.RequestPendingOn.PendingOnCode == PendingOn.EMSGMTalentManagementAndPerformance ||
            el.JobVacancy.RequestPendingOn.PendingOnCode == PendingOn.EMSDeputyGovernorHR ||
            el.JobVacancy.RequestPendingOn.PendingOnCode == PendingOn.Governor) &&
            (el.JobVacancy.SectorCode != null && emp.SectorCode != null && el.JobVacancy.SectorCode == emp.SectorCode) && // end sector condition 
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
               , include: src => src.Include(j => j.JobVacancy).ThenInclude(p => p.RequestPendingOn))).Count();
            return appsInFinalApprovalStageCount;
        }


        #endregion
    }
}
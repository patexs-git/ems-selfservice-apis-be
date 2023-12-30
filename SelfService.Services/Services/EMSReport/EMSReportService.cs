using AutoMapper;
using SelfService.Domain.Abstraction;
using SelfService.Domain.DTO.EmsReport;
using SelfService.Domain.Enum;
using SelfService.Entities.Entities;
using SelfService.Integration.Repositories.EMSRepository;
using ServiceStack;
using System.Linq;
using System.Threading.Tasks;
using System.Transactions;
using Youxel.BaseServices;
using Youxel.BaseServices.Models;
using IUnitOfWork = Youxel.EntityFramework.IUnitOfWork;

namespace SelfService.Services.Services.EMSReport
{
    public class EMSReportService : ServiceResponse, IEMSReportService
    {
        private readonly IMapper _mapper;
        private readonly IIRequestRepository _requestRepository;
        private readonly IEMSTransferProcessDashboardRepositoy _transferProcessDashboardRepositoy;
        private readonly IEMSTempAssignmentRequestsDashboardsRepository _empAssignmentRequestsDashboardsRepository;
        private readonly IEMSExceptionalTransferRequestsDashboardsRepository _exceptionalTransferRequestsDashboardsRepository;
        private readonly IEMSRotationExtensionRequestsDashboardRepository _rotationExtensionRequestsDashboardRepository;
        private readonly IUnitOfWork _uow;
        private readonly IEMSMobilityFillVacancyRepository _emsMobilityFillVacancyRepository;
        private readonly IEMSRotationRequestRepository _emsRotationFlowRepository;
        private readonly IEMSMobilityFillVacancyCandidateRepository _emsMobilityFillVacancyCandidateRepository;
        private readonly IEmployeeProfileRepository _employeeProfileRepository;
        public EMSReportService(IEMSRepository emsRepository,
            IAdminDashboardRequestRepository adminDashboardRequestRepository,
            IMapper mapper,
            Youxel.EntityFramework.IRepository<Request> repository,
            IJobVacancyRepository jobVacancyRepository,
            IIRequestRepository requestRepository,
            IEMSTransferProcessDashboardRepositoy transferProcessDashboardRepositoy,
            IEMSTempAssignmentRequestsDashboardsRepository empAssignmentRequestsDashboardsRepository,
            IEMSExceptionalTransferRequestsDashboardsRepository exceptionalTransferRequestsDashboardsRepository,
            IEMSRotationExtensionRequestsDashboardRepository rotationExtensionRequestsDashboardRepository,
            IEMSMobilityFillVacancyRepository emsMobilityFillVacancyRepository,
            IUnitOfWork uow,
            IEMSRotationRequestRepository emsRotationFlowRepository,
            IEMSMobilityFillVacancyCandidateRepository emsMobilityFillVacancyCandidateRepository,
            IEmployeeProfileRepository employeeProfileRepository)
        {
            _mapper = mapper;
            _requestRepository = requestRepository;
            _transferProcessDashboardRepositoy = transferProcessDashboardRepositoy;
            _empAssignmentRequestsDashboardsRepository = empAssignmentRequestsDashboardsRepository;
            _exceptionalTransferRequestsDashboardsRepository = exceptionalTransferRequestsDashboardsRepository;
            _emsMobilityFillVacancyRepository = emsMobilityFillVacancyRepository;
            _uow = uow;
            _rotationExtensionRequestsDashboardRepository = rotationExtensionRequestsDashboardRepository;
            _emsRotationFlowRepository = emsRotationFlowRepository;
            _emsMobilityFillVacancyCandidateRepository = emsMobilityFillVacancyCandidateRepository;
            _employeeProfileRepository = employeeProfileRepository;
        }

        public ServiceOutput GetRequestsForLogReportInternalJobPosting(InternalJobPostingDto dto)
        {
            var Result = _requestRepository.GetRequestsForInternalJobPosting(dto);

            if (Result.Count() <= 0)
            {
                return GetResponse(null, "ERR_EMS_Internal_47", false);
            }

            var Mapping = Result.Select(x => new InternalJobPostingOutDto()
            {
                RequestOrder = x.RequestOrder,
                ReqStatusNameEn = x.Status.NameEn,
                ReqStatusNameAr = x.Status.NameAr,
                CreatedByEmail = x.CreatedByEmail,
                CreatedByNameAr = x.CreatedByNameAr,
                CreatedDate = x.CreatedDate,
                RequestPendingOnEn = x.RequestPendingOn.NameEn,
                RequestPendingOnAr = x.RequestPendingOn.NameAr,

                JobVacancyJobCode = x.JobApplication.JobVacancy.Code,
                JobVacancyJobTitle = x.JobApplication.JobVacancy.JobTitleEN,
                SectorId = x.JobApplication.JobVacancy.SectorCode,
                SectorAR = x.JobApplication.JobVacancy.SectorAR,
                SectorEN = x.JobApplication.JobVacancy.SectorEN,
                GeneralDepartmentId = x.JobApplication.JobVacancy.GeneralDepartmentCode,
                GeneralDepartmentAR = x.JobApplication.JobVacancy.GeneralDepartmentAR,
                GeneralDepartmentEN = x.JobApplication.JobVacancy.GeneralDepartmentEN,
                LocationId = x.JobApplication.JobVacancy.LocationCode,
                LocationAR = x.JobApplication.JobVacancy.LocationAR,
                LocationEN = x.JobApplication.JobVacancy.LocationEN,
                Grade = x.JobApplication.JobVacancy.PayGradCode,

                ApplicantRequestId = x.JobApplication.RequestOrder,
                EmployeeCode = x.CreatedByPersonId,
                EmployeeNameEn = x.CreatedForNameEn,
                EmployeeEmail = x.JobApplication.EmployeeProfile.EmployeeEmail,
                ApplicantJobCode = x.JobApplication.JobCode,
                ApplicantJobTitle = x.JobApplication.JobTitleEn,
                SectorDeputyship = x.JobApplication.SectorEn,
                ApplicantGeneralDepartmentId = x.JobApplication.GeneralDepartmentId,
                ApplicantGeneralDepartmentAr = x.JobApplication.GeneralDepartmentAr,
                ApplicantGeneralDepartmentEn = x.JobApplication.GeneralDepartmentEn,
                ApplicantLocationEn = x.JobApplication.LocationEn,
                ApplicantLocationAr = x.JobApplication.LocationAr,
                InternalJobScore = x.JobApplication.InternalJobScoring,
                SpecialCaseScore = x.JobApplication.SpecialCaseScoring,
                Assessment = x.JobApplication.AssessmentResult,
                Interview = x.JobApplication.InterviewResult,
                TotalScore = (x.JobApplication.InternalJobScoring == null ? (double?)0 : x.JobApplication.InternalJobScoring)
                    + (x.JobApplication.SpecialCaseScoring == null ? (double?)0 : x.JobApplication.SpecialCaseScoring)
                    + (x.JobApplication.AssessmentResult == null ? (double?)0 : x.JobApplication.AssessmentResult)
                    + (x.JobApplication.InterviewResult == null ? (double?)0 : x.JobApplication.InterviewResult),
                Match = x.JobApplication.ProfileMatchingResult,
                ReasonForNotSelecting = x.JobApplication.ReasonForChangingRank,
                Rank = x.JobApplication.Rank,
                RankReason = x.JobApplication.ReasonForChangingRank,
                YearsOfExperience = x.JobVacancy.TotalYearsOfExperience,
                JobGrade = x.JobApplication.JobGrade,
                //specialization = x.JobApplication.SpecialCaseScoring
                Competencies = x.JobApplication.Competency,
                Qualification = x.JobApplication.Qualification,
                LinkedInProfile = x.JobApplication.LinkedInLink,
                HasRelatives = x.JobApplication.HasRelatives,

                HiringManagerActionAr = x.JobApplication.JobVacancy.Request.Tasks
                    .Where(t => t.RequestPendingOn.PendingOnCode == PendingOn.HiringManager && t.IsCompleted)
                    .OrderByDescending(t => t.CreatedDate).FirstOrDefault().TakenAction.LabelAr,
                HiringManagerActionEn = x.JobApplication.JobVacancy.Request.Tasks
                    .Where(t => t.RequestPendingOn.PendingOnCode == PendingOn.HiringManager && t.IsCompleted)
                    .OrderByDescending(t => t.CreatedDate).FirstOrDefault().TakenAction.LabelEn,
                HiringManagerActionNote = x.JobApplication.JobVacancy.Request.Tasks
                    .Where(t => t.RequestPendingOn.PendingOnCode == PendingOn.HiringManager && t.IsCompleted)
                    .FirstOrDefault().Comment,
                HiringManagerActionDate = x.JobApplication.JobVacancy.Request.Tasks
                    .Where(t => t.RequestPendingOn.PendingOnCode == PendingOn.HiringManager && t.IsCompleted)
                    .FirstOrDefault().CreatedDate,
                depGovHiringManagerActionAr = x.JobApplication.JobVacancy.Request.Tasks
                    .Where(t => t.RequestPendingOn.PendingOnCode == PendingOn.DeputyGovernorOfHiringManager && t.IsCompleted)
                    .OrderByDescending(t => t.CreatedDate).FirstOrDefault().TakenAction.LabelAr,
                depGovHiringManagerActionEn = x.JobApplication.JobVacancy.Request.Tasks
                    .Where(t => t.RequestPendingOn.PendingOnCode == PendingOn.DeputyGovernorOfHiringManager && t.IsCompleted)
                    .OrderByDescending(t => t.CreatedDate).FirstOrDefault().TakenAction.LabelEn,
                depGovHiringManagerActionNote = x.JobApplication.JobVacancy.Request.Tasks
                    .Where(t => t.RequestPendingOn.PendingOnCode == PendingOn.DeputyGovernorOfHiringManager && t.IsCompleted)
                    .OrderByDescending(t => t.CreatedDate).FirstOrDefault().Comment,
                depGovHiringManagerActionDate = x.JobApplication.JobVacancy.Request.Tasks
                    .Where(t => t.RequestPendingOn.PendingOnCode == PendingOn.DeputyGovernorOfHiringManager && t.IsCompleted)
                    .OrderByDescending(t => t.CreatedDate).FirstOrDefault().CreatedDate,
                HrbpActionAr = x.JobApplication.JobVacancy.Request.Tasks
                    .Where(t => t.RequestPendingOn.PendingOnCode == PendingOn.EMSHRBusinessPartner && t.IsCompleted)
                    .OrderByDescending(t => t.CreatedDate).FirstOrDefault().TakenAction.LabelAr,
                HrbpActionEn = x.JobApplication.JobVacancy.Request.Tasks
                    .Where(t => t.RequestPendingOn.PendingOnCode == PendingOn.EMSHRBusinessPartner && t.IsCompleted)
                    .OrderByDescending(t => t.CreatedDate).FirstOrDefault().TakenAction.LabelEn,
                HrbpActionNote = x.JobApplication.JobVacancy.Request.Tasks
                    .Where(t => t.RequestPendingOn.PendingOnCode == PendingOn.EMSHRBusinessPartner && t.IsCompleted)
                    .FirstOrDefault().Comment,
                HrbpActionDate = x.JobApplication.JobVacancy.Request.Tasks
                    .Where(t => t.RequestPendingOn.PendingOnCode == PendingOn.EMSHRBusinessPartner && t.IsCompleted)
                    .FirstOrDefault().CreatedDate,
                RecruiterActionAr = x.JobApplication.JobVacancy.Request.Tasks
                    .Where(t => t.RequestPendingOn.PendingOnCode == PendingOn.Recruiter && t.IsCompleted)
                    .OrderByDescending(t => t.CreatedDate).FirstOrDefault().TakenAction.LabelAr,
                RecruiterActionEn = x.JobApplication.JobVacancy.Request.Tasks
                    .Where(t => t.RequestPendingOn.PendingOnCode == PendingOn.Recruiter && t.IsCompleted)
                    .OrderByDescending(t => t.CreatedDate).FirstOrDefault().TakenAction.LabelEn,
                RecruiterActionNote = x.JobApplication.JobVacancy.Request.Tasks
                    .Where(t => t.RequestPendingOn.PendingOnCode == PendingOn.Recruiter && t.IsCompleted)
                    .FirstOrDefault().Comment,
                RecruiterActionDate = x.JobApplication.JobVacancy.Request.Tasks
                    .Where(t => t.RequestPendingOn.PendingOnCode == PendingOn.Recruiter && t.IsCompleted)
                    .FirstOrDefault().CreatedDate,
                DeputyGovernorActionActionAr = x.JobApplication.JobVacancy.Request.Tasks
                    .Where(t => t.RequestPendingOn.PendingOnCode == PendingOn.EMSDeputyGovernorHR && t.IsCompleted)
                    .OrderByDescending(t => t.CreatedDate).FirstOrDefault().TakenAction.LabelAr,
                DeputyGovernorActionActionEn = x.JobApplication.JobVacancy.Request.Tasks
                    .Where(t => t.RequestPendingOn.PendingOnCode == PendingOn.EMSDeputyGovernorHR && t.IsCompleted)
                    .OrderByDescending(t => t.CreatedDate).FirstOrDefault().TakenAction.LabelEn,
                DeputyGovernorActionActionNote = x.JobApplication.JobVacancy.Request.Tasks
                    .Where(t => t.RequestPendingOn.PendingOnCode == PendingOn.EMSDeputyGovernorHR && t.IsCompleted)
                    .FirstOrDefault().Comment,
                DeputyGovernorActionActionDate = x.JobApplication.JobVacancy.Request.Tasks
                    .Where(t => t.RequestPendingOn.PendingOnCode == PendingOn.EMSDeputyGovernorHR && t.IsCompleted)
                    .FirstOrDefault().CreatedDate,
                GovernorActionActionAr = x.JobApplication.JobVacancy.Request.Tasks
                    .Where(t => t.RequestPendingOn.PendingOnCode == PendingOn.Governor && t.IsCompleted)
                    .OrderByDescending(t => t.CreatedDate).FirstOrDefault().TakenAction.LabelAr,
                GovernorActionActionEn = x.JobApplication.JobVacancy.Request.Tasks
                    .Where(t => t.RequestPendingOn.PendingOnCode == PendingOn.Governor && t.IsCompleted)
                    .OrderByDescending(t => t.CreatedDate).FirstOrDefault().TakenAction.LabelEn,
                GovernorActionActionNote = x.JobApplication.JobVacancy.Request.Tasks
                    .Where(t => t.RequestPendingOn.PendingOnCode == PendingOn.Governor && t.IsCompleted)
                    .FirstOrDefault().Comment,
                GovernorActionActionDate = x.JobApplication.JobVacancy.Request.Tasks
                    .Where(t => t.RequestPendingOn.PendingOnCode == PendingOn.Governor && t.IsCompleted)
                    .FirstOrDefault().CreatedDate,
                SecurityTeamActionActionAr = x.JobApplication.JobVacancy.Request.Tasks
                    .Where(t => t.RequestPendingOn.PendingOnCode == PendingOn.SecurityUnit && t.IsCompleted)
                    .OrderByDescending(t => t.CreatedDate).FirstOrDefault().TakenAction.LabelAr,
                SecurityTeamActionActionEn = x.JobApplication.JobVacancy.Request.Tasks
                    .Where(t => t.RequestPendingOn.PendingOnCode == PendingOn.SecurityUnit && t.IsCompleted)
                    .OrderByDescending(t => t.CreatedDate).FirstOrDefault().TakenAction.LabelEn,
                SecurityTeamActionActionNote = x.JobApplication.JobVacancy.Request.Tasks
                    .Where(t => t.RequestPendingOn.PendingOnCode == PendingOn.SecurityUnit && t.IsCompleted)
                    .FirstOrDefault().Comment,
                SecurityTeamActionActionDate = x.JobApplication.JobVacancy.Request.Tasks
                    .Where(t => t.RequestPendingOn.PendingOnCode == PendingOn.SecurityUnit && t.IsCompleted)
                    .FirstOrDefault().CreatedDate,
                CompensationTeamActionActionAr = x.JobApplication.JobVacancy.Request.Tasks
                    .Where(t => t.RequestPendingOn.PendingOnCode == PendingOn.EMSCompensation && t.IsCompleted)
                    .OrderByDescending(t => t.CreatedDate).FirstOrDefault().TakenAction.LabelAr,
                CompensationTeamActionActionEn = x.JobApplication.JobVacancy.Request.Tasks
                    .Where(t => t.RequestPendingOn.PendingOnCode == PendingOn.EMSCompensation && t.IsCompleted)
                    .OrderByDescending(t => t.CreatedDate).FirstOrDefault().TakenAction.LabelEn,
                CompensationTeamActionActionNote = x.JobApplication.JobVacancy.Request.Tasks
                    .Where(t => t.RequestPendingOn.PendingOnCode == PendingOn.EMSCompensation && t.IsCompleted)
                    .FirstOrDefault().Comment,
                CompensationTeamActionActionDate = x.JobApplication.JobVacancy.Request.Tasks
                    .Where(t => t.RequestPendingOn.PendingOnCode == PendingOn.EMSCompensation && t.IsCompleted)
                    .FirstOrDefault().CreatedDate,
                CompensationManagerActionActionAr = x.JobApplication.JobVacancy.Request.Tasks
                    .Where(t => t.RequestPendingOn.PendingOnCode == PendingOn.MANAGER && t.IsCompleted)
                    .OrderByDescending(t => t.CreatedDate).FirstOrDefault().TakenAction.LabelAr,
                CompensationManagerActionActionEn = x.JobApplication.JobVacancy.Request.Tasks
                    .Where(t => t.RequestPendingOn.PendingOnCode == PendingOn.MANAGER && t.IsCompleted)
                    .OrderByDescending(t => t.CreatedDate).FirstOrDefault().TakenAction.LabelEn,
                CompensationManagerActionActionNote = x.JobApplication.JobVacancy.Request.Tasks
                    .Where(t => t.RequestPendingOn.PendingOnCode == PendingOn.MANAGER && t.IsCompleted)
                    .FirstOrDefault().Comment,
                CompensationManagerActionActionDate = x.JobApplication.JobVacancy.Request.Tasks
                    .Where(t => t.RequestPendingOn.PendingOnCode == PendingOn.MANAGER && t.IsCompleted)
                    .FirstOrDefault().CreatedDate,
                GMOfTalentPerformanceActionActionAr = x.JobApplication.JobVacancy.Request.Tasks
                    .Where(t => t.RequestPendingOn.PendingOnCode == PendingOn.EMSGMTalentManagementAndPerformance && t.IsCompleted)
                    .OrderByDescending(t => t.CreatedDate).FirstOrDefault().TakenAction.LabelAr,
                GMOfTalentPerformanceActionActionEn = x.JobApplication.JobVacancy.Request.Tasks
                    .Where(t => t.RequestPendingOn.PendingOnCode == PendingOn.EMSGMTalentManagementAndPerformance && t.IsCompleted)
                    .OrderByDescending(t => t.CreatedDate).FirstOrDefault().TakenAction.LabelEn,
                GMOfTalentPerformanceActionActionNote = x.JobApplication.JobVacancy.Request.Tasks
                    .Where(t => t.RequestPendingOn.PendingOnCode == PendingOn.EMSGMTalentManagementAndPerformance && t.IsCompleted)
                    .FirstOrDefault().Comment,
                GMOfTalentPerformanceActionActionDate = x.JobApplication.JobVacancy.Request.Tasks
                    .Where(t => t.RequestPendingOn.PendingOnCode == PendingOn.EMSGMTalentManagementAndPerformance && t.IsCompleted)
                    .FirstOrDefault().CreatedDate,
            });
            return GetResponse(Mapping.ToList());
        }

        // --------------------------------------- Phase 3 -------------------------------------------

        public async Task<ServiceOutput> GetRequestsForLogReportTransferProcess(EMSReportTransferProcessRequest dto)
        {
            var Requests = await _transferProcessDashboardRepositoy.GetRequestsOfTransferProcessByLog(dto);

            if (Requests.Count() == 0)
                return GetResponse(null, "ERR_EMS_Internal_47", false);

            var Result = Requests
            .Select(R => new EMSReportTransferProcessResponse()
            {
                StatusId = R.Requests.StatusId,
                StatusAr = R.Requests.Status.NameAr,
                StatusEn = R.Requests.Status.NameEn,
                GradeEn = R.GradeEn,
                GradeAr = R.GradeAr,
                SectorId = R.SectorId,
                SectorAr = R.SectorAr,
                SectorEn = R.SectorEn,
                SourcePortId = R.SourcePortId,
                SourcePortAr = R.SourcePortAr,
                SourcePortEn = R.SourcePortEn,
                DestinsionPortId = R.DestinsionPortId,
                DestinsionPortAr = R.DestinsionPortAr,
                DestinsionPortEn = R.DestinsionPortEn,
                FinanicalImpact = R.FinanicalImpact,
                JobTitle = R.JobTitle,
                CurrentJobCode = R.CurrentJobCode,

                RequestId = R.RequestId,
                EmployeeId = R.EmployeeId,
                EmployeeName = R.EmployeeName,
                EnrollDate = R.EnrollDate,

                CurrentSectorEn = R.CurrentSectorEn,
                CurrentSectorAr = R.CurrentSectorAr,
                CurrentGeneralDepartmentEn = R.CurrentGeneralDepartmentEn,
                CurrentGeneralDepartmentAr = R.CurrentGeneralDepartmentAr,
                CurrentDepartmentEn = R.CurrentDepartmentEn,
                CurrentDepartmentAr = R.CurrentDepartmentAr,
                CurrentDivisionEn = R.CurrentDivisionEn,
                CurrentDivisionAr = R.CurrentDivisionAr,
                CurrentSectionEn = R.CurrentSectionEn,
                CurrentSectionAr = R.CurrentSectionAr,
                CurrentUnitEn = R.CurrentUnitEn,
                CurrentUnitAr = R.CurrentUnitAr,
                CurrentManagerId = R.CurrentManagerId,

                UpComingSectorEn = R.UpComingSectorEn,
                UpComingSectorAr = R.UpComingSectorAr,
                UpComingDepartmentEn = R.UpComingDepartmentEn,
                UpComingDepartmentAr = R.UpComingDepartmentAr,
                UpComingGeneralDepartmentEn = R.UpComingGeneralDepartmentEn,
                UpComingGeneralDepartmentAr = R.UpComingGeneralDepartmentAr,
                UpComingDivisionAr = R.UpComingDivisionAr,
                UpComingDivisionEn = R.UpComingDivisionEn,
                UpComingSectionAr = R.UpComingSectionAr,
                UpComingSectionEn = R.UpComingSectionEn,
                UpComingUnitAr = R.UpComingUnitAr,
                UpComingUnitEn = R.UpComingUnitEn,

                Justification = R.Justification,

                SecondManagerActionAr = R.Requests.Tasks
                        .Where(t => t.RequestPendingOn.PendingOnCode == PendingOn.EMSSecondManager && t.IsCompleted)
                        .OrderByDescending(t => t.CreatedDate).FirstOrDefault()?.TakenAction?.LabelAr ?? null,
                SecondManagerActionEn = R.Requests.Tasks
                        .Where(t => t.RequestPendingOn.PendingOnCode == PendingOn.EMSSecondManager && t.IsCompleted)
                        .OrderByDescending(t => t.CreatedDate).FirstOrDefault()?.TakenAction?.LabelEn ?? null,
                SecondManager2ActionAr = R.Requests.Tasks
                        .Where(t => t.RequestPendingOn.PendingOnCode == PendingOn.EMSSecondManagerN2 && t.IsCompleted)
                        .OrderByDescending(t => t.CreatedDate).FirstOrDefault()?.TakenAction?.LabelAr ?? null,
                SecondManager2ActionEn = R.Requests.Tasks
                        .Where(t => t.RequestPendingOn.PendingOnCode == PendingOn.EMSSecondManagerN2 && t.IsCompleted)
                        .OrderByDescending(t => t.CreatedDate).FirstOrDefault()?.TakenAction?.LabelEn ?? null,
                SecondManager3ActionAr = R.Requests.Tasks
                        .Where(t => t.RequestPendingOn.PendingOnCode == PendingOn.EMSSecondManagerN3 && t.IsCompleted)
                        .OrderByDescending(t => t.CreatedDate).FirstOrDefault()?.TakenAction?.LabelAr ?? null,
                SecondManager3ActionEn = R.Requests.Tasks
                        .Where(t => t.RequestPendingOn.PendingOnCode == PendingOn.EMSSecondManagerN3 && t.IsCompleted)
                        .OrderByDescending(t => t.CreatedDate).FirstOrDefault()?.TakenAction?.LabelEn ?? null,
                SecondManagerActionDate = R.Requests.Tasks
                        .Where(t => t.RequestPendingOn.PendingOnCode == PendingOn.EMSSecondManager && t.IsCompleted)
                        .OrderByDescending(t => t.CreatedDate).FirstOrDefault()?.CreatedDate,
                SecondManagerNote = R.Requests.Tasks
                        .Where(t => t.RequestPendingOn.PendingOnCode == PendingOn.EMSSecondManager && t.IsCompleted)
                        .OrderByDescending(t => t.CreatedDate).FirstOrDefault()?.Comment,

                FutureManagerGmbun1ActionAr = R.Requests.Tasks
                        .Where(t => t.RequestPendingOn.PendingOnCode == PendingOn.EMSFutureManagerGMBUN1 && t.IsCompleted)
                        .OrderByDescending(t => t.CreatedDate).FirstOrDefault()?.TakenAction?.LabelAr ?? null,
                FutureManagerGmbun1ActionEn = R.Requests.Tasks
                        .Where(t => t.RequestPendingOn.PendingOnCode == PendingOn.EMSFutureManagerGMBUN1 && t.IsCompleted)
                        .OrderByDescending(t => t.CreatedDate).FirstOrDefault()?.TakenAction?.LabelEn ?? null,
                FutureManagerGmbun2ActionAr = R.Requests.Tasks
                        .Where(t => t.RequestPendingOn.PendingOnCode == PendingOn.EMSFutureManagerGMBUN2 && t.IsCompleted)
                        .OrderByDescending(t => t.CreatedDate).FirstOrDefault()?.TakenAction?.LabelAr ?? null,
                FutureManagerGmbun2ActionEn = R.Requests.Tasks
                        .Where(t => t.RequestPendingOn.PendingOnCode == PendingOn.EMSFutureManagerGMBUN2 && t.IsCompleted)
                        .OrderByDescending(t => t.CreatedDate).FirstOrDefault()?.TakenAction?.LabelEn ?? null,
                FutureManagerGmbun3ActionAr = R.Requests.Tasks
                        .Where(t => t.RequestPendingOn.PendingOnCode == PendingOn.EMSFutureManagerGMBUN3 && t.IsCompleted)
                        .OrderByDescending(t => t.CreatedDate).FirstOrDefault()?.TakenAction?.LabelAr ?? null,
                FutureManagerGmbun3ActionEn = R.Requests.Tasks
                        .Where(t => t.RequestPendingOn.PendingOnCode == PendingOn.EMSFutureManagerGMBUN3 && t.IsCompleted)
                        .OrderByDescending(t => t.CreatedDate).FirstOrDefault()?.TakenAction?.LabelEn ?? null,
                FutureManagerActionDate = R.Requests.Tasks
                        .Where(t => t.RequestPendingOn.PendingOnCode == PendingOn.EMSFutureManagerGMBUN1 && t.IsCompleted)
                        .OrderByDescending(t => t.CreatedDate).FirstOrDefault()?.CreatedDate,
                FutureManagerNote = R.Requests.Tasks
                        .Where(t => t.RequestPendingOn.PendingOnCode == PendingOn.EMSFutureManagerGMBUN1 && t.IsCompleted)
                        .OrderByDescending(t => t.CreatedDate).FirstOrDefault()?.Comment,

            }).ToList();

            return GetResponse(Result);
        }
        public async Task<ServiceOutput> GetRequestsForLogReportTempAssign(EMSReportTempAssignRequest dto)
        {
            var Requests = await _empAssignmentRequestsDashboardsRepository.GetRequestsOfTemporaryAssignForLog(dto);

            if (Requests.Count() == 0)
                return GetResponse(null, "ERR_EMS_Internal_47", false);

            var Result = Requests
                .Select(R => new EMSReportTempAssignResponse()
                {
                    RequestId = R.RequestId,
                    RequestNo = R.Requests.RequestOrder,
                    RequestDate = R.Requests.CreatedDate,
                    PendingOnRoleEn = R.Requests.RequestPendingOn.NameEn,
                    PendingOnRoleAr = R.Requests.RequestPendingOn.NameAr,
                    statusId = R.Requests.StatusId,
                    statusAr = R.Requests.Status.NameAr,
                    statusEn = R.Requests.Status.NameEn,
                    EmployeeId = R.Requests.CreatedForPersonId,
                    EmployeeName = R.EmployeeName,
                    EnrollDate = R.EnrollDate,
                    CurrentDeptEn = R.CurrentDepartmentEn,
                    CurrentDeptAr = R.CurrentDepartmentAr,
                    CurrentSectionAr = R.CurrentSectionAr,
                    CurrentSectionEn = R.CurrentSectionEn,
                    CurrentLocEn = R.CurrentLocationEn,
                    CurrentLocAr = R.CurrentLocationAr,
                    CurrentLineManager = R.CurrentLineManager,
                    CurrentJobCode = R.CurrentJobCode,

                    UpComingDepartmentAr = R.CurrentDepartmentAr,
                    UpComingDepartmentEn = R.CurrentDepartmentEn,
                    UpComingSectionAr = R.CurrentSectionAr,
                    UpComingSectionEn = R.CurrentSectionEn,

                    MovingFromDate = R.MovingFromDate,
                    MovingToDate = R.MovingToDate,
                    Justification = R.Justification,
                    ReqLastUpdateDate = R.Requests.Tasks.OrderByDescending(x => x.CreatedDate).FirstOrDefault()?.CreatedDate ?? null,

                    RequesterManagerActionAr = R.Requests.Tasks
                        .Where(t => t.RequestPendingOn.PendingOnCode == PendingOn.LineManager && t.IsCompleted)
                        .OrderByDescending(t => t.CreatedDate).FirstOrDefault()?.TakenAction?.LabelAr ?? null,
                    RequesterManagerActionEn = R.Requests.Tasks
                        .Where(t => t.RequestPendingOn.PendingOnCode == PendingOn.LineManager && t.IsCompleted)
                        .OrderByDescending(t => t.CreatedDate).FirstOrDefault()?.TakenAction?.LabelEn ?? null,
                    RequesterManagerActionDate = R.Requests.Tasks
                        .Where(t => t.RequestPendingOn.PendingOnCode == PendingOn.LineManager && t.IsCompleted)
                        .OrderByDescending(t => t.CreatedDate).FirstOrDefault()?.CreatedDate,
                    RequesterManagerActionNote = R.Requests.Tasks
                        .Where(t => t.RequestPendingOn.PendingOnCode == PendingOn.EMSSecondManager && t.IsCompleted)
                        .OrderByDescending(t => t.CreatedDate).FirstOrDefault()?.Comment,

                    FutureManagerActionAr = R.Requests.Tasks
                        .Where(t => t.RequestPendingOn.PendingOnCode == PendingOn.FutureManager && t.IsCompleted)
                        .OrderByDescending(t => t.CreatedDate).FirstOrDefault()?.TakenAction?.LabelAr ?? null,
                    FutureManagerActionEn = R.Requests.Tasks
                        .Where(t => t.RequestPendingOn.PendingOnCode == PendingOn.FutureManager && t.IsCompleted)
                        .OrderByDescending(t => t.CreatedDate).FirstOrDefault()?.TakenAction?.LabelEn ?? null,
                    FutureManagerActionDate = R.Requests.Tasks
                        .Where(t => t.RequestPendingOn.PendingOnCode == PendingOn.FutureManager && t.IsCompleted)
                        .OrderByDescending(t => t.CreatedDate).FirstOrDefault()?.CreatedDate,
                    FutureManagerActionNote = R.Requests.Tasks
                        .Where(t => t.RequestPendingOn.PendingOnCode == PendingOn.FutureManager && t.IsCompleted)
                        .OrderByDescending(t => t.CreatedDate).FirstOrDefault()?.Comment,

                    SecondManagerActionAr = R.Requests.Tasks
                        .Where(t => t.RequestPendingOn.PendingOnCode == PendingOn.ManagerOfFutureManager && t.IsCompleted)
                        .OrderByDescending(t => t.CreatedDate).FirstOrDefault()?.TakenAction?.LabelAr ?? null,
                    SecondManagerActionEn = R.Requests.Tasks
                        .Where(t => t.RequestPendingOn.PendingOnCode == PendingOn.ManagerOfFutureManager && t.IsCompleted)
                        .OrderByDescending(t => t.CreatedDate).FirstOrDefault()?.TakenAction?.LabelEn ?? null,
                    SecondManagerActionDate = R.Requests.Tasks
                        .Where(t => t.RequestPendingOn.PendingOnCode == PendingOn.ManagerOfFutureManager && t.IsCompleted)
                        .OrderByDescending(t => t.CreatedDate).FirstOrDefault()?.CreatedDate,
                    SecondManagerActionNote = R.Requests.Tasks
                        .Where(t => t.RequestPendingOn.PendingOnCode == PendingOn.ManagerOfFutureManager && t.IsCompleted)
                        .OrderByDescending(t => t.CreatedDate).FirstOrDefault()?.Comment,

                    PortManagerActionEn = R.Requests.Tasks
                        .Where(t => t.RequestPendingOn.PendingOnCode == PendingOn.PortManager && t.IsCompleted)
                        .OrderByDescending(t => t.CreatedDate).FirstOrDefault()?.TakenAction?.LabelEn ?? null,
                    PortManagerActionAr = R.Requests.Tasks
                        .Where(t => t.RequestPendingOn.PendingOnCode == PendingOn.PortManager && t.IsCompleted)
                        .OrderByDescending(t => t.CreatedDate).FirstOrDefault()?.TakenAction?.LabelAr ?? null,
                    PortManagerActionDate = R.Requests.Tasks
                        .Where(t => t.RequestPendingOn.PendingOnCode == PendingOn.PortManager && t.IsCompleted)
                        .OrderByDescending(t => t.CreatedDate).FirstOrDefault()?.CreatedDate,
                    PortManagerActionNote = R.Requests.Tasks
                        .Where(t => t.RequestPendingOn.PendingOnCode == PendingOn.PortManager && t.IsCompleted)
                        .OrderByDescending(t => t.CreatedDate).FirstOrDefault()?.Comment,
                }).ToList();


            return GetResponse(Result);
        }
        public async Task<ServiceOutput> GetRequestsForLogReportExceptionalTransfer(EMSReportExceptionalTransferRequest dto)
        {
            var Requests = await _exceptionalTransferRequestsDashboardsRepository.GetRequestsOfExceptionalTransferForLog(dto);

            if (Requests.Count() == 0)
                return GetResponse(null, "ERR_EMS_Internal_47", false);

            var Result = Requests

            .Select(R => new EMSReportExceptionalTransferResponse()
            {
                RequestId = R.RequestId,
                RequestNo = R.Requests.RequestOrder,
                RequestDate = R.Requests.CreatedDate,
                PendingOnRoleAr = R.Requests.RequestPendingOn.NameAr,
                PendingOnRoleEn = R.Requests.RequestPendingOn.NameEn,
                statusId = R.Requests.StatusId,
                statusAr = R.Requests.Status.NameAr,
                statusEn = R.Requests.Status.NameEn,
                EmployeeId = R.Requests.CreatedForPersonId,
                EmployeeName = R.EmployeeName,
                EnrollDate = R.EnrollDate,
                CurrentSectorId = R.CurrentSectorId,
                CurrentSectorAr = R.CurrentSectorAr,
                CurrentSectorEn = R.CurrentSectorEn,
                CurrentGeneralDepartmentAr = R.CurrentGeneralDepartmentAr,
                CurrentGeneralDepartmentEn = R.CurrentGeneralDepartmentEn,
                CurrentLocationEn = R.CurrentLocationEn,
                CurrentLocationAr = R.CurrentLocationAr,
                CurrentLocationId = R.CurrentLocationId,
                CurrentLineManager = R.CurrentLineManager,
                CurrentJobCode = R.CurrentJobCode,
                CurrentJobTitle = R.CurrentJobTitle,
                FutureSectorAr = R.FutureSectorAr,
                FutureSectorEn = R.FutureSectorEn,
                FutureGeneralDepartmentAr = R.FutureGeneralDepartmentAr,
                FutureGeneralDepartmentEn = R.FutureGeneralDepartmentEn,
                FutureLocationId = R.FutureLocationId,
                FutureLocationAr = R.FutureLocationAr,
                FutureLocationEn = R.FutureLocationEn,
                MovingDate = R.MovingDate,
                Justification = R.Justification,
                RequesterLastUpdateDate = R.RequesterLastUpdateDate,

                HrbpActionAr = R.Requests.Tasks
                                .Where(t => t.RequestPendingOn.PendingOnCode == PendingOn.EMSHRBusinessPartner && t.IsCompleted)
                                .OrderByDescending(t => t.CreatedDate).FirstOrDefault()?.TakenAction?.LabelAr ?? null,
                HrbpActionEn = R.Requests.Tasks
                                .Where(t => t.RequestPendingOn.PendingOnCode == PendingOn.EMSHRBusinessPartner && t.IsCompleted)
                                .OrderByDescending(t => t.CreatedDate).FirstOrDefault()?.TakenAction?.LabelEn ?? null,
                HrbpActionDate = R.Requests.Tasks
                                .Where(t => t.RequestPendingOn.PendingOnCode == PendingOn.EMSHRBusinessPartner && t.IsCompleted)
                                .OrderByDescending(t => t.CreatedDate).FirstOrDefault()?.CreatedDate,
                HrbpActionNote = R.Requests.Tasks
                                .Where(t => t.RequestPendingOn.PendingOnCode == PendingOn.EMSHRBusinessPartner && t.IsCompleted)
                                .OrderByDescending(t => t.CreatedDate).FirstOrDefault()?.Comment,

                HrbpDirectorActionAr = R.Requests.Tasks
                                .Where(t => t.RequestPendingOn.PendingOnCode == PendingOn.EMSHRBusinessPartnerDirector && t.IsCompleted)
                                .OrderByDescending(t => t.CreatedDate).FirstOrDefault()?.TakenAction?.LabelAr ?? null,
                HrbpDirectorActionEn = R.Requests.Tasks
                                .Where(t => t.RequestPendingOn.PendingOnCode == PendingOn.EMSHRBusinessPartnerDirector && t.IsCompleted)
                                .OrderByDescending(t => t.CreatedDate).FirstOrDefault()?.TakenAction?.LabelEn ?? null,
                HrbpDirectorActionDate = R.Requests.Tasks
                                .Where(t => t.RequestPendingOn.PendingOnCode == PendingOn.EMSHRBusinessPartnerDirector && t.IsCompleted)
                                .OrderByDescending(t => t.CreatedDate).FirstOrDefault()?.CreatedDate,
                HrbpDirectorActionNote = R.Requests.Tasks
                                .Where(t => t.RequestPendingOn.PendingOnCode == PendingOn.EMSHRBusinessPartnerDirector && t.IsCompleted)
                                .OrderByDescending(t => t.CreatedDate).FirstOrDefault()?.Comment,

                GMOfHiringActionAr = R.Requests.Tasks
                                .Where(t => t.RequestPendingOn.PendingOnCode == PendingOn.EMSHRBusinessPartnerGM && t.IsCompleted)
                                .OrderByDescending(t => t.CreatedDate).FirstOrDefault()?.TakenAction?.LabelAr ?? null,
                GMOfHiringActionEn = R.Requests.Tasks
                                .Where(t => t.RequestPendingOn.PendingOnCode == PendingOn.EMSHRBusinessPartnerGM && t.IsCompleted)
                                .OrderByDescending(t => t.CreatedDate).FirstOrDefault()?.TakenAction?.LabelEn ?? null,
                GMOfHiringActionDate = R.Requests.Tasks
                                .Where(t => t.RequestPendingOn.PendingOnCode == PendingOn.EMSHRBusinessPartnerGM && t.IsCompleted)
                                .OrderByDescending(t => t.CreatedDate).FirstOrDefault()?.CreatedDate,
                GMOfHiringActionNote = R.Requests.Tasks
                                .Where(t => t.RequestPendingOn.PendingOnCode == PendingOn.EMSHRBusinessPartnerGM && t.IsCompleted)
                                .OrderByDescending(t => t.CreatedDate).FirstOrDefault()?.Comment,

                OdTeamActionAr = R.Requests.Tasks
                                .Where(t => t.RequestPendingOn.PendingOnCode == PendingOn.EMSODTeam && t.IsCompleted)
                                .OrderByDescending(t => t.CreatedDate).FirstOrDefault()?.TakenAction?.LabelAr ?? null,
                OdTeamActionEn = R.Requests.Tasks
                                .Where(t => t.RequestPendingOn.PendingOnCode == PendingOn.EMSODTeam && t.IsCompleted)
                                .OrderByDescending(t => t.CreatedDate).FirstOrDefault()?.TakenAction?.LabelEn ?? null,
                OdTeamActionDate = R.Requests.Tasks
                                .Where(t => t.RequestPendingOn.PendingOnCode == PendingOn.EMSODTeam && t.IsCompleted)
                                .OrderByDescending(t => t.CreatedDate).FirstOrDefault()?.CreatedDate,
                OdTeamActionNote = R.Requests.Tasks
                                .Where(t => t.RequestPendingOn.PendingOnCode == PendingOn.EMSODTeam && t.IsCompleted)
                                .OrderByDescending(t => t.CreatedDate).FirstOrDefault()?.Comment,

                OdDirectorActionAr = R.Requests.Tasks
                                .Where(t => t.RequestPendingOn.PendingOnCode == PendingOn.EMSODDirector && t.IsCompleted)
                                .OrderByDescending(t => t.CreatedDate).FirstOrDefault()?.TakenAction?.LabelAr ?? null,
                OdDirectorActionEn = R.Requests.Tasks
                                .Where(t => t.RequestPendingOn.PendingOnCode == PendingOn.EMSODDirector && t.IsCompleted)
                                .OrderByDescending(t => t.CreatedDate).FirstOrDefault()?.TakenAction?.LabelEn ?? null,
                OdDirectorActionDate = R.Requests.Tasks
                                .Where(t => t.RequestPendingOn.PendingOnCode == PendingOn.EMSODDirector && t.IsCompleted)
                                .OrderByDescending(t => t.CreatedDate).FirstOrDefault()?.CreatedDate,
                OdDirectorActionNote = R.Requests.Tasks
                                .Where(t => t.RequestPendingOn.PendingOnCode == PendingOn.EMSODDirector && t.IsCompleted)
                                .OrderByDescending(t => t.CreatedDate).FirstOrDefault()?.Comment,

                CompensationTeamActionAr = R.Requests.Tasks
                                .Where(t => t.RequestPendingOn.PendingOnCode == PendingOn.EMSCompensation && t.IsCompleted)
                                .OrderByDescending(t => t.CreatedDate).FirstOrDefault()?.TakenAction?.LabelAr ?? null,
                CompensationTeamActionEn = R.Requests.Tasks
                                .Where(t => t.RequestPendingOn.PendingOnCode == PendingOn.EMSCompensation && t.IsCompleted)
                                .OrderByDescending(t => t.CreatedDate).FirstOrDefault()?.TakenAction?.LabelEn ?? null,
                CompensationTeamActionDate = R.Requests.Tasks
                                .Where(t => t.RequestPendingOn.PendingOnCode == PendingOn.EMSCompensation && t.IsCompleted)
                                .OrderByDescending(t => t.CreatedDate).FirstOrDefault()?.CreatedDate,
                CompensationTeamActionNote = R.Requests.Tasks
                                .Where(t => t.RequestPendingOn.PendingOnCode == PendingOn.EMSCompensation && t.IsCompleted)
                                .OrderByDescending(t => t.CreatedDate).FirstOrDefault()?.Comment,

                CompensationDirectorActionAr = R.Requests.Tasks
                                .Where(t => t.RequestPendingOn.PendingOnCode == PendingOn.EMSCompensationDirector && t.IsCompleted)
                                .OrderByDescending(t => t.CreatedDate).FirstOrDefault()?.TakenAction?.LabelAr ?? null,
                CompensationDirectorActionEn = R.Requests.Tasks
                                .Where(t => t.RequestPendingOn.PendingOnCode == PendingOn.EMSCompensationDirector && t.IsCompleted)
                                .OrderByDescending(t => t.CreatedDate).FirstOrDefault()?.TakenAction?.LabelEn ?? null,
                CompensationDirectorActionDate = R.Requests.Tasks
                                .Where(t => t.RequestPendingOn.PendingOnCode == PendingOn.EMSCompensationDirector && t.IsCompleted)
                                .OrderByDescending(t => t.CreatedDate).FirstOrDefault()?.CreatedDate,
                CompensationDirectorActionNote = R.Requests.Tasks
                                .Where(t => t.RequestPendingOn.PendingOnCode == PendingOn.EMSCompensationDirector && t.IsCompleted)
                                .OrderByDescending(t => t.CreatedDate).FirstOrDefault()?.Comment,

                ViceDeputyGovernorOfCurrSectorActionAr = R.Requests.Tasks
                                .Where(t => t.RequestPendingOn.PendingOnCode == PendingOn.DeputyGovernorOfCurrentSector && t.IsCompleted)
                                .OrderByDescending(t => t.CreatedDate).FirstOrDefault()?.TakenAction?.LabelAr ?? null,
                ViceDeputyGovernorOfCurrSectorActionEn = R.Requests.Tasks
                                .Where(t => t.RequestPendingOn.PendingOnCode == PendingOn.DeputyGovernorOfCurrentSector && t.IsCompleted)
                                .OrderByDescending(t => t.CreatedDate).FirstOrDefault()?.TakenAction?.LabelEn ?? null,
                ViceDeputyGovernorOfCurrSectorActionDate = R.Requests.Tasks
                                .Where(t => t.RequestPendingOn.PendingOnCode == PendingOn.DeputyGovernorOfCurrentSector && t.IsCompleted)
                                .OrderByDescending(t => t.CreatedDate).FirstOrDefault()?.CreatedDate,
                ViceDeputyGovernorOfCurrSectorActionNote = R.Requests.Tasks
                                .Where(t => t.RequestPendingOn.PendingOnCode == PendingOn.DeputyGovernorOfCurrentSector && t.IsCompleted)
                                .OrderByDescending(t => t.CreatedDate).FirstOrDefault()?.Comment,

                ViceDeputyGovernorOfFutureSectorActionAr = R.Requests.Tasks
                                .Where(t => t.RequestPendingOn.PendingOnCode == PendingOn.DeputyGovernorOfNewSector && t.IsCompleted)
                                .OrderByDescending(t => t.CreatedDate).FirstOrDefault()?.TakenAction?.LabelAr ?? null,
                ViceDeputyGovernorOfFutureSectorActionEn = R.Requests.Tasks
                                .Where(t => t.RequestPendingOn.PendingOnCode == PendingOn.DeputyGovernorOfNewSector && t.IsCompleted)
                                .OrderByDescending(t => t.CreatedDate).FirstOrDefault()?.TakenAction?.LabelEn ?? null,
                ViceDeputyGovernorOfFutureSectorActionDate = R.Requests.Tasks
                                .Where(t => t.RequestPendingOn.PendingOnCode == PendingOn.DeputyGovernorOfNewSector && t.IsCompleted)
                                .OrderByDescending(t => t.CreatedDate).FirstOrDefault()?.CreatedDate,
                ViceDeputyGovernorOfFutureSectorActionNote = R.Requests.Tasks
                                .Where(t => t.RequestPendingOn.PendingOnCode == PendingOn.DeputyGovernorOfNewSector && t.IsCompleted)
                                .OrderByDescending(t => t.CreatedDate).FirstOrDefault()?.Comment,

                DeputyGovernorOfHCActionAr = R.Requests.Tasks
                                .Where(t => t.RequestPendingOn.PendingOnCode == PendingOn.HCDeputyGovernor && t.IsCompleted)
                                .OrderByDescending(t => t.CreatedDate).FirstOrDefault()?.TakenAction?.LabelAr ?? null,
                DeputyGovernorOfHCActionEn = R.Requests.Tasks
                                .Where(t => t.RequestPendingOn.PendingOnCode == PendingOn.HCDeputyGovernor && t.IsCompleted)
                                .OrderByDescending(t => t.CreatedDate).FirstOrDefault()?.TakenAction?.LabelEn ?? null,
                DeputyGovernorOfHCActionDate = R.Requests.Tasks
                                .Where(t => t.RequestPendingOn.PendingOnCode == PendingOn.HCDeputyGovernor && t.IsCompleted)
                                .OrderByDescending(t => t.CreatedDate).FirstOrDefault()?.CreatedDate,
                DeputyGovernorOfHCActionNote = R.Requests.Tasks
                                .Where(t => t.RequestPendingOn.PendingOnCode == PendingOn.HCDeputyGovernor && t.IsCompleted)
                                .OrderByDescending(t => t.CreatedDate).FirstOrDefault()?.Comment,

                GovernorOfHCActionAr = R.Requests.Tasks
                                .Where(t => t.RequestPendingOn.PendingOnCode == PendingOn.EMSGoverner && t.IsCompleted)
                                .OrderByDescending(t => t.CreatedDate).FirstOrDefault()?.TakenAction?.LabelAr ?? null,
                GovernorOfHCActionEn = R.Requests.Tasks
                                .Where(t => t.RequestPendingOn.PendingOnCode == PendingOn.EMSGoverner && t.IsCompleted)
                                .OrderByDescending(t => t.CreatedDate).FirstOrDefault()?.TakenAction?.LabelEn ?? null,
                GovernorOfHCActionDate = R.Requests.Tasks
                                .Where(t => t.RequestPendingOn.PendingOnCode == PendingOn.EMSGoverner && t.IsCompleted)
                                .OrderByDescending(t => t.CreatedDate).FirstOrDefault()?.CreatedDate,
                GovernorOfHCActionNote = R.Requests.Tasks
                                .Where(t => t.RequestPendingOn.PendingOnCode == PendingOn.EMSGoverner && t.IsCompleted)
                                .OrderByDescending(t => t.CreatedDate).FirstOrDefault()?.Comment,
            });
            return GetResponse(Result);
        }
        public async Task<ServiceOutput> GetRequestsForLogReportRotationExtension(EMSReportRotationExtensionRequest dto)
        {
            var Requests = await _rotationExtensionRequestsDashboardRepository.GetRequestsOfRotationExtensionForLog(dto);

            if (Requests.Count() == 0)
                return GetResponse(null, "ERR_EMS_Internal_47", false);

            var Result = Requests
            .Select(R => new EMSReportRotationExtensionResponse()
            {
                RequestNo = R.Requests.RequestOrder,
                RequestDate = R.Requests.CreatedDate,
                PendingOnRoleAr = R.Requests.RequestPendingOn.NameAr,
                PendingOnRoleEn = R.Requests.RequestPendingOn.NameEn,
                statusAr = R.Requests.Status.NameAr,
                statusEn = R.Requests.Status.NameEn,
                EmployeeId = R.EmployeeId,
                EmployeeName = R.EmployeeName,
                EnrollDate = R.EnrollDate,
                CurrentSectorAr = R.CurrentSectorAr,
                CurrentSectorEn = R.CurrentSectorEn,
                CurrentGeneralDepartmentAr = R.CurrentGeneralDepartmentAr,
                CurrentGeneralDepartmentEn = R.CurrentGeneralDepartmentEn,
                CurrentLocationEn = R.CurrentLocationEn,
                CurrentLocationAr = R.CurrentLocationAr,
                CurrentLineManager = R.CurrentLineManager,
                CurrentJobCode = R.CurrentJobCode,
                CurrentJobTitleEn = R.CurrentJobNameEn,
                CurrentJobTitleAr = R.CurrentJobNameAr,

                ExtensionDate = R.ExtensionDate,
                Justification = R.Justification,
                RequesterLastUpdateDate = R.RequesterLastUpdateDate,

                SecondManagerActionAr = R.Requests.Tasks
                                .Where(t => t.RequestPendingOn.PendingOnCode == PendingOn.EMSSecondManagerN3 && t.IsCompleted)
                                .OrderByDescending(t => t.CreatedDate).FirstOrDefault()?.TakenAction?.LabelAr ?? null,
                SecondManagerActionEn = R.Requests.Tasks
                                .Where(t => t.RequestPendingOn.PendingOnCode == PendingOn.EMSSecondManagerN3 && t.IsCompleted)
                                .OrderByDescending(t => t.CreatedDate).FirstOrDefault()?.TakenAction?.LabelEn ?? null,
                SecondManagerActionDate = R.Requests.Tasks.Where(t => t.RequestPendingOn.PendingOnCode == PendingOn.EMSSecondManagerN3 && t.IsCompleted)
                                .OrderByDescending(t => t.CreatedDate).FirstOrDefault()?.CreatedDate,
                SecondManagerNote = R.Requests.Tasks.Where(t => t.RequestPendingOn.PendingOnCode == PendingOn.EMSSecondManagerN3 && t.IsCompleted)
                                .OrderByDescending(t => t.CreatedDate).FirstOrDefault()?.Comment,

                GMOfBUActionAr = R.Requests.Tasks
                                .Where(t => t.RequestPendingOn.PendingOnCode == PendingOn.EMSSecondManagerN2 && t.IsCompleted)
                                .OrderByDescending(t => t.CreatedDate).FirstOrDefault()?.TakenAction?.LabelAr ?? null,
                GMOfBUActionEn = R.Requests.Tasks
                                .Where(t => t.RequestPendingOn.PendingOnCode == PendingOn.EMSSecondManagerN2 && t.IsCompleted)
                                .OrderByDescending(t => t.CreatedDate).FirstOrDefault()?.TakenAction?.LabelEn ?? null,
                GMOfBUActionDate = R.Requests.Tasks
                                .Where(t => t.RequestPendingOn.PendingOnCode == PendingOn.EMSSecondManagerN2 && t.IsCompleted)
                                .OrderByDescending(t => t.CreatedDate).FirstOrDefault()?.CreatedDate,
                GMOfBUActionNote = R.Requests.Tasks
                                .Where(t => t.RequestPendingOn.PendingOnCode == PendingOn.EMSSecondManagerN2 && t.IsCompleted)
                                .OrderByDescending(t => t.CreatedDate).FirstOrDefault()?.Comment,

                OdTeamActionAr = R.Requests.Tasks
                                .Where(t => t.RequestPendingOn.PendingOnCode == PendingOn.EMSODTeam && t.IsCompleted)
                                .OrderByDescending(t => t.CreatedDate).FirstOrDefault()?.TakenAction?.LabelAr ?? null,
                OdTeamActionEn = R.Requests.Tasks
                                .Where(t => t.RequestPendingOn.PendingOnCode == PendingOn.EMSODTeam && t.IsCompleted)
                                .OrderByDescending(t => t.CreatedDate).FirstOrDefault()?.TakenAction?.LabelEn ?? null,
                OdTeamActionDate = R.Requests.Tasks
                                .Where(t => t.RequestPendingOn.PendingOnCode == PendingOn.EMSODTeam && t.IsCompleted)
                                .OrderByDescending(t => t.CreatedDate).FirstOrDefault()?.CreatedDate,
                OdTeamActionNote = R.Requests.Tasks
                                .Where(t => t.RequestPendingOn.PendingOnCode == PendingOn.EMSODTeam && t.IsCompleted)
                                .OrderByDescending(t => t.CreatedDate).FirstOrDefault()?.Comment,

                OdDirectorActionAr = R.Requests.Tasks
                                .Where(t => t.RequestPendingOn.PendingOnCode == PendingOn.EMSODDirector && t.IsCompleted)
                                .OrderByDescending(t => t.CreatedDate).FirstOrDefault()?.TakenAction?.LabelAr ?? null,
                OdDirectorActionEn = R.Requests.Tasks
                                .Where(t => t.RequestPendingOn.PendingOnCode == PendingOn.EMSODDirector && t.IsCompleted)
                                .OrderByDescending(t => t.CreatedDate).FirstOrDefault()?.TakenAction?.LabelEn ?? null,
                OdDirectorActionDate = R.Requests.Tasks
                                .Where(t => t.RequestPendingOn.PendingOnCode == PendingOn.EMSODDirector && t.IsCompleted)
                                .OrderByDescending(t => t.CreatedDate).FirstOrDefault()?.CreatedDate,
                OdDirectorActionNote = R.Requests.Tasks
                                .Where(t => t.RequestPendingOn.PendingOnCode == PendingOn.EMSODDirector && t.IsCompleted)
                                .OrderByDescending(t => t.CreatedDate).FirstOrDefault()?.Comment,

                HrbpActionAr = R.Requests.Tasks
                                .Where(t => t.RequestPendingOn.PendingOnCode == PendingOn.EMSHRBusinessPartner && t.IsCompleted)
                                .OrderByDescending(t => t.CreatedDate).FirstOrDefault()?.TakenAction?.LabelAr ?? null,
                HrbpActionEn = R.Requests.Tasks
                                .Where(t => t.RequestPendingOn.PendingOnCode == PendingOn.EMSHRBusinessPartner && t.IsCompleted)
                                .OrderByDescending(t => t.CreatedDate).FirstOrDefault()?.TakenAction?.LabelEn ?? null,
                HrbpActionDate = R.Requests.Tasks
                                .Where(t => t.RequestPendingOn.PendingOnCode == PendingOn.EMSHRBusinessPartner && t.IsCompleted)
                                .OrderByDescending(t => t.CreatedDate).FirstOrDefault()?.CreatedDate,
                HrbpActionNote = R.Requests.Tasks
                                .Where(t => t.RequestPendingOn.PendingOnCode == PendingOn.EMSHRBusinessPartner && t.IsCompleted)
                                .OrderByDescending(t => t.CreatedDate).FirstOrDefault()?.Comment,

                HrbpDirectorActionAr = R.Requests.Tasks
                                .Where(t => t.RequestPendingOn.PendingOnCode == PendingOn.EMSHRBusinessPartnerDirector && t.IsCompleted)
                                .OrderByDescending(t => t.CreatedDate).FirstOrDefault()?.TakenAction?.LabelAr ?? null,
                HrbpDirectorActionEn = R.Requests.Tasks
                                .Where(t => t.RequestPendingOn.PendingOnCode == PendingOn.EMSHRBusinessPartnerDirector && t.IsCompleted)
                                .OrderByDescending(t => t.CreatedDate).FirstOrDefault()?.TakenAction?.LabelEn ?? null,
                HrbpDirectorActionDate = R.Requests.Tasks
                                .Where(t => t.RequestPendingOn.PendingOnCode == PendingOn.EMSHRBusinessPartnerDirector && t.IsCompleted)
                                .OrderByDescending(t => t.CreatedDate).FirstOrDefault()?.CreatedDate,
                HrbpDirectorActionNote = R.Requests.Tasks
                                .Where(t => t.RequestPendingOn.PendingOnCode == PendingOn.EMSHRBusinessPartnerDirector && t.IsCompleted)
                                .OrderByDescending(t => t.CreatedDate).FirstOrDefault()?.Comment,

                CompensationTeamActionAr = R.Requests.Tasks
                                .Where(t => t.RequestPendingOn.PendingOnCode == PendingOn.EMSCompensation && t.IsCompleted)
                                .OrderByDescending(t => t.CreatedDate).FirstOrDefault()?.TakenAction?.LabelAr ?? null,
                CompensationTeamActionEn = R.Requests.Tasks
                                .Where(t => t.RequestPendingOn.PendingOnCode == PendingOn.EMSCompensation && t.IsCompleted)
                                .OrderByDescending(t => t.CreatedDate).FirstOrDefault()?.TakenAction?.LabelEn ?? null,
                CompensationTeamActionDate = R.Requests.Tasks
                                .Where(t => t.RequestPendingOn.PendingOnCode == PendingOn.EMSCompensation && t.IsCompleted)
                                .OrderByDescending(t => t.CreatedDate).FirstOrDefault()?.CreatedDate,
                CompensationTeamActionNote = R.Requests.Tasks
                                .Where(t => t.RequestPendingOn.PendingOnCode == PendingOn.EMSCompensation && t.IsCompleted)
                                .OrderByDescending(t => t.CreatedDate).FirstOrDefault()?.Comment,

                CompensationDirectorActionAr = R.Requests.Tasks
                                .Where(t => t.RequestPendingOn.PendingOnCode == PendingOn.EMSCompensationDirector && t.IsCompleted)
                                .OrderByDescending(t => t.CreatedDate).FirstOrDefault()?.TakenAction?.LabelAr ?? null,
                CompensationDirectorActionEn = R.Requests.Tasks
                                .Where(t => t.RequestPendingOn.PendingOnCode == PendingOn.EMSCompensationDirector && t.IsCompleted)
                                .OrderByDescending(t => t.CreatedDate).FirstOrDefault()?.TakenAction?.LabelEn ?? null,
                CompensationDirectorActionDate = R.Requests.Tasks
                                .Where(t => t.RequestPendingOn.PendingOnCode == PendingOn.EMSCompensationDirector && t.IsCompleted)
                                .OrderByDescending(t => t.CreatedDate).FirstOrDefault()?.CreatedDate,
                CompensationDirectorActionNote = R.Requests.Tasks
                                .Where(t => t.RequestPendingOn.PendingOnCode == PendingOn.EMSCompensationDirector && t.IsCompleted)
                                .OrderByDescending(t => t.CreatedDate).FirstOrDefault()?.Comment,

                CurrentDeputyGovernorOfBUActionAr = R.Requests.Tasks
                                .Where(t => t.RequestPendingOn.PendingOnCode == PendingOn.EMSDeputyGovernerCurrentSector && t.IsCompleted)
                                .OrderByDescending(t => t.CreatedDate).FirstOrDefault()?.TakenAction?.LabelAr ?? null,
                CurrentDeputyGovernorOfBUActionEn = R.Requests.Tasks
                                .Where(t => t.RequestPendingOn.PendingOnCode == PendingOn.EMSDeputyGovernerCurrentSector && t.IsCompleted)
                                .OrderByDescending(t => t.CreatedDate).FirstOrDefault()?.TakenAction?.LabelEn ?? null,
                CurrentDeputyGovernorOfBUActionDate = R.Requests.Tasks
                                .Where(t => t.RequestPendingOn.PendingOnCode == PendingOn.EMSDeputyGovernerCurrentSector && t.IsCompleted)
                                .OrderByDescending(t => t.CreatedDate).FirstOrDefault()?.CreatedDate,
                CurrentDeputyGovernorOfBUActionNote = R.Requests.Tasks
                                .Where(t => t.RequestPendingOn.PendingOnCode == PendingOn.EMSDeputyGovernerCurrentSector && t.IsCompleted)
                                .OrderByDescending(t => t.CreatedDate).FirstOrDefault()?.Comment,

                DeputyGovernorOfHCActionAr = R.Requests.Tasks
                                .Where(t => t.RequestPendingOn.PendingOnCode == PendingOn.HCDeputyGovernor && t.IsCompleted)
                                .OrderByDescending(t => t.CreatedDate).FirstOrDefault()?.TakenAction?.LabelAr ?? null,
                DeputyGovernorOfHCActionEn = R.Requests.Tasks
                                .Where(t => t.RequestPendingOn.PendingOnCode == PendingOn.HCDeputyGovernor && t.IsCompleted)
                                .OrderByDescending(t => t.CreatedDate).FirstOrDefault()?.TakenAction?.LabelEn ?? null,
                DeputyGovernorOfHCActionDate = R.Requests.Tasks
                                .Where(t => t.RequestPendingOn.PendingOnCode == PendingOn.HCDeputyGovernor && t.IsCompleted)
                                .OrderByDescending(t => t.CreatedDate).FirstOrDefault()?.CreatedDate,
                DeputyGovernorOfHCActionNote = R.Requests.Tasks
                                .Where(t => t.RequestPendingOn.PendingOnCode == PendingOn.HCDeputyGovernor && t.IsCompleted)
                                .OrderByDescending(t => t.CreatedDate).FirstOrDefault()?.Comment,

                GovernorActionAr = R.Requests.Tasks
                                .Where(t => t.RequestPendingOn.PendingOnCode == PendingOn.Governor && t.IsCompleted)
                                .OrderByDescending(t => t.CreatedDate).FirstOrDefault()?.TakenAction?.LabelAr ?? null,
                GovernorActionEn = R.Requests.Tasks
                                .Where(t => t.RequestPendingOn.PendingOnCode == PendingOn.Governor && t.IsCompleted)
                                .OrderByDescending(t => t.CreatedDate).FirstOrDefault()?.TakenAction?.LabelEn ?? null,
                GovernorActionDate = R.Requests.Tasks
                                .Where(t => t.RequestPendingOn.PendingOnCode == PendingOn.Governor && t.IsCompleted)
                                .OrderByDescending(t => t.CreatedDate).FirstOrDefault()?.CreatedDate,
                GovernorActionNote = R.Requests.Tasks
                                .Where(t => t.RequestPendingOn.PendingOnCode == PendingOn.Governor && t.IsCompleted)
                                .OrderByDescending(t => t.CreatedDate).FirstOrDefault()?.Comment,
            });

            return GetResponse(Result);
        }
        public async Task<ServiceOutput> AddTempAssignRequestAsync(EMSTempAssignReportDto model)
        {
            var dto = _mapper.Map<EMSTempAssignmentRequestsDashboard>(model);
            var Result = await _empAssignmentRequestsDashboardsRepository.AddAsync(dto);
            await _uow.CommitAsync();
            return GetResponse(Result);
        }
        public async Task<ServiceOutput> GetRequestsForLogReportFillVacancy(EMSReportFillVacancyRequest dto)
        {
            var Requests = await _emsMobilityFillVacancyCandidateRepository.GetRequestsOfFillVacancyCandidateForLog(dto);

            //var EmployeeProfileEntity = _employeeProfileRepository.Get(x => x.EmployeeEmail == dto.EmployeeEmail);

            if (Requests.Count() == 0)
                return GetResponse(null, "ERR_EMS_Internal_47", false);

            var Result = Requests
            .Select(R => new EMSReportFillVacancyResponse()
            {
                RequestOrder = R.RequestOrder,
                StatusId = R.EMSMobilityFillVacancies?.Requests?.StatusId,
                StatusEn = R.EMSMobilityFillVacancies?.Requests?.Status?.NameEn,
                StatusAr = R.EMSMobilityFillVacancies?.Requests?.Status?.NameAr,
                PendingOnRoleAr = R.EMSMobilityFillVacancies?.Requests?.RequestPendingOn?.NameAr,
                PendingOnRoleEn = R.EMSMobilityFillVacancies?.Requests?.RequestPendingOn?.NameEn,
                RequesterName = R.EMSMobilityFillVacancies?.RequesterName,
                RequestDate = R.EMSMobilityFillVacancies?.Requests?.CreatedDate,

                VacancyCode = R.EMSMobilityFillVacancies?.VacancyCode,
                VacancyJobTitleCode = R.EMSMobilityFillVacancies?.VacancyJobTitleCode,
                VacancyJobTitleAR = R.EMSMobilityFillVacancies?.VacancyJobTitleAR == null ? R.EMSMobilityFillVacancies?.VacancyJobTitleEN : R.EMSMobilityFillVacancies?.VacancyJobTitleAR,
                VacancyJobTitleEN = R.EMSMobilityFillVacancies?.VacancyJobTitleEN,
                VacancyGrade = R.EMSMobilityFillVacancies?.VacancyGrade,
                SectorCode = R.SectorCode,
                SectorAR = R.SectorAR == null ? R.SectorEN : R.SectorAR,
                SectorEN = R.SectorEN,

                EmployeeId = R.EmployeeId,
                EmployeeNameEn = R.EmployeeNameEn,
                EmployeeNameAr = R.EmployeeNameAr,
                EmployeeJobCode = R.JobCode,
                EmployeeJobTitleEn = R.JobTitleEN,
                EmployeeJobTitleAr = R.LocationAR,
                EmployeeGeneralDepartmentEn = R.GeneralDepartmentEN,
                EmployeeGeneralDepartmentAr = R.GeneralDepartmentAR,
                EmployeeMobilityIndex = R.MobilityIndex,
                EmployeeSeizureScore = R.Score,
                EmployeeSpecialCaseScore = R.SpecialCaseScore,
                EmployeeTotalScore = R.TotaleScore,
                ReasonForNotSelecting = R.UnSelectReason,
                //EmployeeTotalYearsOfExperience = EmployeeProfileEntity.TotalYearsOfExperience,
                //EmployeeQualification = EmployeeProfileEntity.Qualification,
                //EmployeeCompetencies,
                //EmployeeSpecialization

                EmployeeGrade = R.EMSMobilityFillVacancies?.EmployeeGrade,
                EmployeeSectorId = R.SectorCode,
                EmployeeSectorAR = R.SectorAR == null ? R.SectorEN : R.SectorAR,
                EmployeeSectorEN = R.SectorEN,
                EmployeeLocationEN = R.LocationEN,
                EmployeeLocationAR = R.LocationAR,
                EmployeeLocationCode = R.LocationCode,

                CandidateStatusCode = R.EMSMobilityFillVacancies?.CandidateStatusCode,
                LocationCode = R.EMSMobilityFillVacancies?.LocationCode,
                LocationAR = R.EMSMobilityFillVacancies?.LocationAR == null ? R.EMSMobilityFillVacancies.LocationEN : R.EMSMobilityFillVacancies.LocationAR,
                LocationEN = R.EMSMobilityFillVacancies?.LocationEN,
                HasFinancialImpact = R.EMSMobilityFillVacancies?.HasFinancialImpact,
                FutureManagerId = R.EMSMobilityFillVacancies?.FutureManagerId,
                FutureManagerName = R.EMSMobilityFillVacancies?.FutureManagerName,
                EffectiveDate = R.EMSMobilityFillVacancies?.EffectiveDate,

                MobilitySpecialistActionAr = R.EMSMobilityFillVacancies?.Requests?.Tasks
                    .Where(t => t.RequestPendingOn.PendingOnCode == PendingOn.EMSMobilityTeam && t.IsCompleted)
                    .OrderByDescending(t => t.CreatedDate).FirstOrDefault()?.TakenAction?.LabelAr ?? null,
                MobilitySpecialistActionEn = R.EMSMobilityFillVacancies?.Requests?.Tasks
                    .Where(t => t.RequestPendingOn.PendingOnCode == PendingOn.EMSMobilityTeam && t.IsCompleted)
                    .OrderByDescending(t => t.CreatedDate).FirstOrDefault()?.TakenAction?.LabelEn ?? null,
                MobilitySpecialistActionDate = R.EMSMobilityFillVacancies?.Requests?.Tasks
                    .Where(t => t.RequestPendingOn.PendingOnCode == PendingOn.EMSMobilityTeam && t.IsCompleted)
                    .OrderByDescending(t => t.CreatedDate).FirstOrDefault()?.CreatedDate,
                MobilitySpecialistActionNote = R.EMSMobilityFillVacancies?.Requests?.Tasks
                    .Where(t => t.RequestPendingOn.PendingOnCode == PendingOn.EMSMobilityTeam && t.IsCompleted)
                    .OrderByDescending(t => t.CreatedDate).FirstOrDefault()?.Comment,

                MobilityDirectorActionAr = R.EMSMobilityFillVacancies?.Requests?.Tasks
                    .Where(t => t.RequestPendingOn.PendingOnCode == PendingOn.EMSMobilityDirector && t.IsCompleted)
                    .OrderByDescending(t => t.CreatedDate).FirstOrDefault()?.TakenAction?.LabelAr ?? null,
                MobilityDirectorActionEn = R.EMSMobilityFillVacancies?.Requests?.Tasks
                    .Where(t => t.RequestPendingOn.PendingOnCode == PendingOn.EMSMobilityDirector && t.IsCompleted)
                    .OrderByDescending(t => t.CreatedDate).FirstOrDefault()?.TakenAction?.LabelEn ?? null,
                MobilityDirectorActionDate = R.EMSMobilityFillVacancies?.Requests?.Tasks
                    .Where(t => t.RequestPendingOn.PendingOnCode == PendingOn.EMSMobilityDirector && t.IsCompleted)
                    .OrderByDescending(t => t.CreatedDate).FirstOrDefault()?.CreatedDate,
                MobilityDirectorActionNote = R.EMSMobilityFillVacancies?.Requests?.Tasks
                    .Where(t => t.RequestPendingOn.PendingOnCode == PendingOn.EMSMobilityDirector && t.IsCompleted)
                    .OrderByDescending(t => t.CreatedDate).FirstOrDefault()?.Comment,

                HrbpActionAr = R.EMSMobilityFillVacancies?.Requests?.Tasks
                                .Where(t => t.RequestPendingOn.PendingOnCode == PendingOn.EMSHRBusinessPartner && t.IsCompleted)
                                .OrderByDescending(t => t.CreatedDate).FirstOrDefault()?.TakenAction?.LabelAr ?? null,
                HrbpActionEn = R.EMSMobilityFillVacancies?.Requests?.Tasks
                                .Where(t => t.RequestPendingOn.PendingOnCode == PendingOn.EMSHRBusinessPartner && t.IsCompleted)
                                .OrderByDescending(t => t.CreatedDate).FirstOrDefault()?.TakenAction?.LabelEn ?? null,
                HrbpActionDate = R.EMSMobilityFillVacancies?.Requests?.Tasks
                                .Where(t => t.RequestPendingOn.PendingOnCode == PendingOn.EMSHRBusinessPartner && t.IsCompleted)
                                .OrderByDescending(t => t.CreatedDate).FirstOrDefault()?.CreatedDate,
                HrbpActionNote = R.EMSMobilityFillVacancies.Requests.Tasks
                                .Where(t => t.RequestPendingOn.PendingOnCode == PendingOn.EMSHRBusinessPartner && t.IsCompleted)
                                .OrderByDescending(t => t.CreatedDate).FirstOrDefault()?.Comment,

                CompensationTeamActionAr = R.EMSMobilityFillVacancies.Requests.Tasks
                                .Where(t => t.RequestPendingOn.PendingOnCode == PendingOn.EMSCompensation && t.IsCompleted)
                                .OrderByDescending(t => t.CreatedDate).FirstOrDefault()?.TakenAction?.LabelAr ?? null,
                CompensationTeamActionEn = R.EMSMobilityFillVacancies.Requests.Tasks
                                .Where(t => t.RequestPendingOn.PendingOnCode == PendingOn.EMSCompensation && t.IsCompleted)
                                .OrderByDescending(t => t.CreatedDate).FirstOrDefault()?.TakenAction?.LabelEn ?? null,
                CompensationTeamActionDate = R.EMSMobilityFillVacancies.Requests.Tasks
                                .Where(t => t.RequestPendingOn.PendingOnCode == PendingOn.EMSCompensation && t.IsCompleted)
                                .OrderByDescending(t => t.CreatedDate).FirstOrDefault()?.CreatedDate,
                CompensationTeamActionNote = R.EMSMobilityFillVacancies.Requests.Tasks
                                .Where(t => t.RequestPendingOn.PendingOnCode == PendingOn.EMSCompensation && t.IsCompleted)
                                .OrderByDescending(t => t.CreatedDate).FirstOrDefault()?.Comment,

                CompensationDirectorActionAr = R.EMSMobilityFillVacancies.Requests.Tasks
                                .Where(t => t.RequestPendingOn.PendingOnCode == PendingOn.EMSCompensationDirector && t.IsCompleted)
                                .OrderByDescending(t => t.CreatedDate).FirstOrDefault()?.TakenAction?.LabelAr ?? null,
                CompensationDirectorActionEn = R.EMSMobilityFillVacancies.Requests.Tasks
                                .Where(t => t.RequestPendingOn.PendingOnCode == PendingOn.EMSCompensationDirector && t.IsCompleted)
                                .OrderByDescending(t => t.CreatedDate).FirstOrDefault()?.TakenAction?.LabelEn ?? null,
                CompensationDirectorActionDate = R.EMSMobilityFillVacancies.Requests.Tasks
                                .Where(t => t.RequestPendingOn.PendingOnCode == PendingOn.EMSCompensationDirector && t.IsCompleted)
                                .OrderByDescending(t => t.CreatedDate).FirstOrDefault()?.CreatedDate,
                CompensationDirectorActionNote = R.EMSMobilityFillVacancies.Requests.Tasks
                                .Where(t => t.RequestPendingOn.PendingOnCode == PendingOn.EMSCompensationDirector && t.IsCompleted)
                                .OrderByDescending(t => t.CreatedDate).FirstOrDefault()?.Comment,

                GMOfTalentPerformanceActionActionAr = R.EMSMobilityFillVacancies.Requests.Tasks
                                .Where(t => t.RequestPendingOn.PendingOnCode == PendingOn.EMSGMTalentManagementAndPerformance && t.IsCompleted)
                                .OrderByDescending(t => t.CreatedDate).FirstOrDefault()?.TakenAction?.LabelAr ?? null,
                GMOfTalentPerformanceActionActionEn = R.EMSMobilityFillVacancies.Requests.Tasks
                                .Where(t => t.RequestPendingOn.PendingOnCode == PendingOn.EMSGMTalentManagementAndPerformance && t.IsCompleted)
                                .OrderByDescending(t => t.CreatedDate).FirstOrDefault()?.TakenAction?.LabelEn ?? null,
                GMOfTalentPerformanceActionActionDate = R.EMSMobilityFillVacancies.Requests.Tasks
                                .Where(t => t.RequestPendingOn.PendingOnCode == PendingOn.EMSGMTalentManagementAndPerformance && t.IsCompleted)
                                .OrderByDescending(t => t.CreatedDate).FirstOrDefault()?.CreatedDate,
                GMOfTalentPerformanceActionActionNote = R.EMSMobilityFillVacancies.Requests.Tasks
                                .Where(t => t.RequestPendingOn.PendingOnCode == PendingOn.EMSGMTalentManagementAndPerformance && t.IsCompleted)
                                .OrderByDescending(t => t.CreatedDate).FirstOrDefault()?.Comment,

                ViceDeputyGovernorOfSectorActionAr = R.EMSMobilityFillVacancies.Requests.Tasks
                                .Where(t => t.RequestPendingOn.PendingOnCode == PendingOn.EMSDeputyViceGovernorBusiness && t.IsCompleted)
                                .OrderByDescending(t => t.CreatedDate).FirstOrDefault()?.TakenAction?.LabelAr ?? null,
                ViceDeputyGovernorOfSectorActionEn = R.EMSMobilityFillVacancies.Requests.Tasks
                                .Where(t => t.RequestPendingOn.PendingOnCode == PendingOn.EMSDeputyViceGovernorBusiness && t.IsCompleted)
                                .OrderByDescending(t => t.CreatedDate).FirstOrDefault()?.TakenAction?.LabelEn ?? null,
                ViceDeputyGovernorOfSectorActionDate = R.EMSMobilityFillVacancies.Requests.Tasks
                                .Where(t => t.RequestPendingOn.PendingOnCode == PendingOn.EMSDeputyViceGovernorBusiness && t.IsCompleted)
                                .OrderByDescending(t => t.CreatedDate).FirstOrDefault()?.CreatedDate,
                ViceDeputyGovernorOfSectorActionNote = R.EMSMobilityFillVacancies.Requests.Tasks
                                .Where(t => t.RequestPendingOn.PendingOnCode == PendingOn.EMSDeputyViceGovernorBusiness && t.IsCompleted)
                                .OrderByDescending(t => t.CreatedDate).FirstOrDefault()?.Comment,

                DeputyGovernorOfHCActionAr = R.EMSMobilityFillVacancies.Requests.Tasks
                            .Where(t => t.RequestPendingOn.PendingOnCode == PendingOn.EMSDeputyGovernorHR && t.IsCompleted)
                            .OrderByDescending(t => t.CreatedDate).FirstOrDefault()?.TakenAction?.LabelAr ?? null,
                DeputyGovernorOfHCActionEn = R.EMSMobilityFillVacancies.Requests.Tasks
                            .Where(t => t.RequestPendingOn.PendingOnCode == PendingOn.EMSDeputyGovernorHR && t.IsCompleted)
                            .OrderByDescending(t => t.CreatedDate).FirstOrDefault()?.TakenAction?.LabelEn ?? null,
                DeputyGovernorOfHCActionDate = R.EMSMobilityFillVacancies.Requests.Tasks
                            .Where(t => t.RequestPendingOn.PendingOnCode == PendingOn.EMSDeputyGovernorHR && t.IsCompleted)
                            .OrderByDescending(t => t.CreatedDate).FirstOrDefault()?.CreatedDate,
                DeputyGovernorOfHCActionNote = R.EMSMobilityFillVacancies.Requests.Tasks
                            .Where(t => t.RequestPendingOn.PendingOnCode == PendingOn.EMSDeputyGovernorHR && t.IsCompleted)
                            .OrderByDescending(t => t.CreatedDate).FirstOrDefault()?.Comment,

                GovernorActionAr = R.EMSMobilityFillVacancies.Requests.Tasks
                            .Where(t => t.RequestPendingOn.PendingOnCode == PendingOn.EMSGoverner && t.IsCompleted)
                            .OrderByDescending(t => t.CreatedDate).FirstOrDefault()?.TakenAction?.LabelAr ?? null,
                GovernorActionEn = R.EMSMobilityFillVacancies.Requests.Tasks
                            .Where(t => t.RequestPendingOn.PendingOnCode == PendingOn.EMSGoverner && t.IsCompleted)
                            .OrderByDescending(t => t.CreatedDate).FirstOrDefault()?.TakenAction?.LabelEn ?? null,
                GovernorActionDate = R.EMSMobilityFillVacancies.Requests.Tasks
                            .Where(t => t.RequestPendingOn.PendingOnCode == PendingOn.EMSGoverner && t.IsCompleted)
                            .OrderByDescending(t => t.CreatedDate).FirstOrDefault()?.CreatedDate,
                GovernorActionNote = R.EMSMobilityFillVacancies.Requests.Tasks
                            .Where(t => t.RequestPendingOn.PendingOnCode == PendingOn.EMSGoverner && t.IsCompleted)
                            .OrderByDescending(t => t.CreatedDate).FirstOrDefault()?.Comment,
            });
            return GetResponse(Result);
        }
        public async Task<ServiceOutput> AddRotationExtentionAsync(EMSReportRotationExtentionDashDto model)
        {
            var dto = _mapper.Map<EMSRotationExtensionRequestsDashboard>(model);
            var Result = await _rotationExtensionRequestsDashboardRepository.AddAsync(dto);
            await _uow.CommitAsync();
            return GetResponse(Result);
        }
        public async Task<ServiceOutput> GetRequestsForLogReportRotation(EMSReportRotationRequest dto)
        {
            var Requests = await _emsRotationFlowRepository.GetRequestsOfFRotationProcessForLog(dto);

            if (Requests.Count() == 0)
                return GetResponse(null, "ERR_EMS_Internal_47", false);

            var Result = Requests.Select(R => new EMSReportRotationResponse()
            {
                RequestNo = R.RequestOrder,
                RequestDate = R.Request.CreatedDate,
                PendingOnRoleEn = R.Request.RequestPendingOn.NameEn,
                PendingOnRoleAr = R.Request.RequestPendingOn.NameAr,
                StatusAr = R.Request.Status.NameAr,
                StatusEn = R.Request.Status.NameEn,
                SectorEn = R.SectorEn,    
                SectorAr = R.SectorAr,
                EffectiveDate = R.EffectiveDate,

                MobilityDirectorActionAr = R.Request.Tasks
                    .Where(t => t.RequestPendingOn.PendingOnCode == PendingOn.EMSMobilityDirector && t.IsCompleted)
                    .OrderByDescending(t => t.CreatedDate).FirstOrDefault()?.TakenAction?.LabelAr ?? null,
                MobilityDirectorActionEn = R.Request.Tasks
                    .Where(t => t.RequestPendingOn.PendingOnCode == PendingOn.EMSMobilityDirector && t.IsCompleted)
                    .OrderByDescending(t => t.CreatedDate).FirstOrDefault()?.TakenAction?.LabelEn ?? null,
                MobilityDirectorActionDate = R.Request.Tasks
                    .Where(t => t.RequestPendingOn.PendingOnCode == PendingOn.EMSMobilityDirector && t.IsCompleted)
                    .OrderByDescending(t => t.CreatedDate).FirstOrDefault()?.CreatedDate,
                MobilityDirectorActionNote = R.Request.Tasks
                    .Where(t => t.RequestPendingOn.PendingOnCode == PendingOn.EMSMobilityDirector && t.IsCompleted)
                    .OrderByDescending(t => t.CreatedDate).FirstOrDefault()?.Comment,

                HrbpActionAr = R.Request.Tasks
                    .Where(t => t.RequestPendingOn.PendingOnCode == PendingOn.EMSHRBusinessPartner && t.IsCompleted)
                    .OrderByDescending(t => t.CreatedDate).FirstOrDefault()?.TakenAction?.LabelAr ?? null,
                HrbpActionEn = R.Request.Tasks
                    .Where(t => t.RequestPendingOn.PendingOnCode == PendingOn.EMSHRBusinessPartner && t.IsCompleted)
                    .OrderByDescending(t => t.CreatedDate).FirstOrDefault()?.TakenAction?.LabelEn ?? null,
                HrbpActionNote = R.Request.Tasks
                    .Where(t => t.RequestPendingOn.PendingOnCode == PendingOn.EMSHRBusinessPartner && t.IsCompleted)
                    .OrderByDescending(t => t.CreatedDate).FirstOrDefault()?.Comment ?? null,
                HrbpActionDate = R.Request.Tasks
                    .Where(t => t.RequestPendingOn.PendingOnCode == PendingOn.EMSHRBusinessPartner && t.IsCompleted)
                    .OrderByDescending(t => t.CreatedDate).FirstOrDefault()?.CreatedDate ?? null,

                CompensationTeamActionAr = R.Request.Tasks
                    .Where(t => t.RequestPendingOn.PendingOnCode == PendingOn.EMSCompensation && t.IsCompleted)
                    .OrderByDescending(t => t.CreatedDate).FirstOrDefault()?.TakenAction?.LabelAr ?? null,
                CompensationTeamActionEn = R.Request.Tasks
                    .Where(t => t.RequestPendingOn.PendingOnCode == PendingOn.EMSCompensation && t.IsCompleted)
                    .OrderByDescending(t => t.CreatedDate).FirstOrDefault()?.TakenAction?.LabelEn ?? null,
                CompensationTeamActionNote = R.Request.Tasks
                    .Where(t => t.RequestPendingOn.PendingOnCode == PendingOn.EMSCompensation && t.IsCompleted)
                    .OrderByDescending(t => t.CreatedDate).FirstOrDefault()?.Comment ?? null,
                CompensationTeamActionDate = R.Request.Tasks
                    .Where(t => t.RequestPendingOn.PendingOnCode == PendingOn.EMSCompensation && t.IsCompleted)
                    .OrderByDescending(t => t.CreatedDate).FirstOrDefault()?.CreatedDate ?? null,

                CompensationDirectorActionAr = R.Request.Tasks
                    .Where(t => t.RequestPendingOn.PendingOnCode == PendingOn.EMSCompensationDirector && t.IsCompleted)
                    .OrderByDescending(t => t.CreatedDate).FirstOrDefault()?.TakenAction?.LabelAr ?? null,
                CompensationDirectorActionEn = R.Request.Tasks
                    .Where(t => t.RequestPendingOn.PendingOnCode == PendingOn.EMSCompensationDirector && t.IsCompleted)
                    .OrderByDescending(t => t.CreatedDate).FirstOrDefault()?.TakenAction?.LabelEn ?? null,
                CompensationDirectorActionDate = R.Request.Tasks
                    .Where(t => t.RequestPendingOn.PendingOnCode == PendingOn.EMSCompensationDirector && t.IsCompleted)
                    .OrderByDescending(t => t.CreatedDate).FirstOrDefault()?.CreatedDate ?? null,
                CompensationDirectorActionNote = R.Request.Tasks
                    .Where(t => t.RequestPendingOn.PendingOnCode == PendingOn.EMSCompensationDirector && t.IsCompleted)
                    .OrderByDescending(t => t.CreatedDate).FirstOrDefault()?.Comment ?? null,

                GMOfTalentPerformanceActionActionAr = R.Request.Tasks
                    .Where(t => t.RequestPendingOn.PendingOnCode == PendingOn.EMSGMTalentManagementAndPerformance && t.IsCompleted)
                    .OrderByDescending(t => t.CreatedDate).FirstOrDefault()?.TakenAction?.LabelAr ?? null,
                GMOfTalentPerformanceActionActionEn = R.Request.Tasks
                    .Where(t => t.RequestPendingOn.PendingOnCode == PendingOn.EMSGMTalentManagementAndPerformance && t.IsCompleted)
                    .OrderByDescending(t => t.CreatedDate).FirstOrDefault()?.TakenAction?.LabelEn ?? null,
                GMOfTalentPerformanceActionActionNote = R.Request.Tasks
                    .Where(t => t.RequestPendingOn.PendingOnCode == PendingOn.EMSGMTalentManagementAndPerformance && t.IsCompleted)
                    .OrderByDescending(t => t.CreatedDate).FirstOrDefault()?.Comment ?? null,
                GMOfTalentPerformanceActionActionDate = R.Request.Tasks
                    .Where(t => t.RequestPendingOn.PendingOnCode == PendingOn.EMSGMTalentManagementAndPerformance && t.IsCompleted)
                    .OrderByDescending(t => t.CreatedDate).FirstOrDefault()?.CreatedDate ?? null,

                GMOfBUActionAr = R.Request.Tasks
                    .Where(t => t.RequestPendingOn.PendingOnCode == PendingOn.EMSDeputyViceGovernorBusiness && t.IsCompleted)
                    .OrderByDescending(t => t.CreatedDate).FirstOrDefault()?.TakenAction?.LabelAr ?? null,
                GMOfBUActionEn = R.Request.Tasks
                    .Where(t => t.RequestPendingOn.PendingOnCode == PendingOn.EMSDeputyViceGovernorBusiness && t.IsCompleted)
                    .OrderByDescending(t => t.CreatedDate).FirstOrDefault()?.TakenAction?.LabelEn ?? null,
                GMOfBUActionDate = R.Request.Tasks
                    .Where(t => t.RequestPendingOn.PendingOnCode == PendingOn.EMSDeputyViceGovernorBusiness && t.IsCompleted)
                    .OrderByDescending(t => t.CreatedDate).FirstOrDefault()?.CreatedDate ?? null,
                GMOfBUActionNote = R.Request.Tasks
                    .Where(t => t.RequestPendingOn.PendingOnCode == PendingOn.EMSDeputyViceGovernorBusiness && t.IsCompleted)
                    .OrderByDescending(t => t.CreatedDate).FirstOrDefault()?.Comment ?? null,

                DeputyGovernorOfHCActionAr = R.Request.Tasks
                    .Where(t => t.RequestPendingOn.PendingOnCode == PendingOnVacancyLiveDashboard.EMSDeputyGovernorHR && t.IsCompleted)
                    .OrderByDescending(t => t.CreatedDate).FirstOrDefault()?.TakenAction?.LabelAr ?? null,
                DeputyGovernorOfHCActionEn = R.Request.Tasks
                    .Where(t => t.RequestPendingOn.PendingOnCode == PendingOnVacancyLiveDashboard.EMSDeputyGovernorHR && t.IsCompleted)
                    .OrderByDescending(t => t.CreatedDate).FirstOrDefault()?.TakenAction?.LabelEn ?? null,
                DeputyGovernorOfHCActionDate = R.Request.Tasks
                    .Where(t => t.RequestPendingOn.PendingOnCode == PendingOnVacancyLiveDashboard.EMSDeputyGovernorHR && t.IsCompleted)
                    .OrderByDescending(t => t.CreatedDate).FirstOrDefault()?.CreatedDate ?? null,
                DeputyGovernorOfHCActionNote = R.Request.Tasks
                    .Where(t => t.RequestPendingOn.PendingOnCode == PendingOnVacancyLiveDashboard.EMSDeputyGovernorHR && t.IsCompleted)
                    .OrderByDescending(t => t.CreatedDate).FirstOrDefault()?.Comment ?? null,

                GovernorActionAr = R.Request.Tasks
                    .Where(t => t.RequestPendingOn.PendingOnCode == PendingOn.EMSGoverner && t.IsCompleted)
                    .OrderByDescending(t => t.CreatedDate).FirstOrDefault()?.TakenAction?.LabelAr ?? null,
                GovernorActionEn = R.Request.Tasks
                    .Where(t => t.RequestPendingOn.PendingOnCode == PendingOn.EMSGoverner && t.IsCompleted)
                    .OrderByDescending(t => t.CreatedDate).FirstOrDefault()?.TakenAction?.LabelEn ?? null,
                GovernorActionDate = R.Request.Tasks
                    .Where(t => t.RequestPendingOn.PendingOnCode == PendingOn.EMSGoverner && t.IsCompleted)
                    .OrderByDescending(t => t.CreatedDate).FirstOrDefault()?.CreatedDate ?? null,
                GovernorActionNote = R.Request.Tasks
                    .Where(t => t.RequestPendingOn.PendingOnCode == PendingOn.EMSGoverner && t.IsCompleted)
                    .OrderByDescending(t => t.CreatedDate).FirstOrDefault()?.Comment ?? null,
            });

            return GetResponse(Result);
        }
        public async Task<ServiceOutput> GetRequestsForGridLogReportRotation(EMSReportGridRotationRequest dto)
        {
            var (totalCount, Requests) = await _emsRotationFlowRepository.GetRequestsOfFGridRotationProcessForLog(dto);

            if (Requests.Count() == 0)
                return GetResponse(null, "ERR_EMS_Internal_47", false);

            var result = Requests. Select(x => new EMSReporGridtRotationResponse
            {
                RequestNo = x.RequestOrder,
                EmployeeCode = x.EMSRotationCandidates.FirstOrDefault()?.EmployeeId ?? null,
                RotationPeriod = x.RotationPeriodType,
                SectorAr = x.EMSRotationCandidates.FirstOrDefault()?.SectorAr ?? null,
                SectorEn = x.EMSRotationCandidates.FirstOrDefault()?.SectorEn ?? null,
                CurrentPort = x.EMSRotationCandidates.FirstOrDefault()?.LocationEn ?? null,
                NewPort = x.EMSRotationCandidates.FirstOrDefault()?.EMSRotationCandidateDestination?.LocationEn ?? null,
                EffectiveDate = x.EffectiveDate,
                RequestDate = x.Request.CreatedDate,
                StatusEn = x.Request.Status.NameEn,
                StatusAr = x.Request.Status.NameAr,
                StatusCode = x.Request.Status.StatusCode
            });

            return GetPaginatedResponse(result, totalCount, totalCount/ dto.Take);
        }
    }
}

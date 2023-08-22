using AutoMapper;
using SelfService.Domain.Abstraction;
using SelfService.Entities.Entities;
using SelfService.Integration.Repositories.EMSRepository;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using Youxel.BaseServices;
using Youxel.BaseServices.Models;
using Youxel.EntityFramework;
using Youxel.UnitOfWork;
using System.Linq;
using System.Transactions;
using Microsoft.EntityFrameworkCore;
using SelfService.Domain.DTO.EmsReport;
using DocumentFormat.OpenXml.Wordprocessing;
using SelfService.Domain.Enum;
using SelfService.Services.Helpers.EMS.EMSReport;
using ServiceStack;
using DocumentFormat.OpenXml.Drawing;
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
            IEMSRotationExtensionRequestsDashboardRepository _rotationExtensionRequestsDashboardRepository,
            IUnitOfWork uow)
        {
            _mapper = mapper;
            _requestRepository = requestRepository;
            _transferProcessDashboardRepositoy = transferProcessDashboardRepositoy;
            _empAssignmentRequestsDashboardsRepository = empAssignmentRequestsDashboardsRepository;
            _exceptionalTransferRequestsDashboardsRepository = exceptionalTransferRequestsDashboardsRepository;
            _rotationExtensionRequestsDashboardRepository = rotationExtensionRequestsDashboardRepository;
            _emsMobilityFillVacancyRepository = emsMobilityFillVacancyRepository;
            _uow = uow;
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
                YearsOfExperience = x.JobVacancy.Yearsofexperience.Value,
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
            List<EMSReportTransferProcessResponse> Result = new List<EMSReportTransferProcessResponse>();

            var Requests = await _transferProcessDashboardRepositoy.GetRequestsOfTransferProcessByLog(dto.DateFrom, dto.DateTo);

            foreach (var R in Requests)
            {
                var request = R.Requests.Tasks
                .Select(x => new EMSReportTransferProcessResponse()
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

                    RequesterManagerActionAr = R.Requests.Tasks
                            .Where(t => t.RequestPendingOn.PendingOnCode == PendingOn.LineManager && t.IsCompleted)
                            .OrderByDescending(t => t.CreatedDate).FirstOrDefault()?.TakenAction != null ?
                            R.Requests.Tasks
                            .Where(t => t.RequestPendingOn.PendingOnCode == PendingOn.LineManager && t.IsCompleted)
                            .OrderByDescending(t => t.CreatedDate).FirstOrDefault()?.TakenAction.LabelAr : "قيد التنفيذ" ,
                    RequesterManagerActionEn = R.Requests.Tasks
                            .Where(t => t.RequestPendingOn.PendingOnCode == PendingOn.LineManager && t.IsCompleted)
                            .OrderByDescending(t => t.CreatedDate).FirstOrDefault()?.TakenAction != null ?
                            R.Requests.Tasks
                            .Where(t => t.RequestPendingOn.PendingOnCode == PendingOn.LineManager && t.IsCompleted)
                            .OrderByDescending(t => t.CreatedDate).FirstOrDefault()?.TakenAction?.LabelEn : "In Progress",
                    RequesterManagerActionDate = x.CreatedDate,
                    RequesterManagerNote = x.Comment,

                    FutureManagerActionAr = R.Requests.Tasks
                            .Where(t => t.RequestPendingOn.PendingOnCode == PendingOn.FutureManager && t.IsCompleted)
                            .OrderByDescending(t => t.CreatedDate).FirstOrDefault()?.TakenAction?.LabelAr ?? null,
                    FutureManagerActionEn = R.Requests.Tasks
                            .Where(t => t.RequestPendingOn.PendingOnCode == PendingOn.FutureManager && t.IsCompleted)
                            .OrderByDescending(t => t.CreatedDate).FirstOrDefault()?.TakenAction?.LabelEn ?? null,
                    FutureManagerActionDate = x.CreatedDate,
                    FutureManagerNote = x.Comment,

                    SecondManagerActionAr = R.Requests.Tasks
                            .Where(t => t.RequestPendingOn.PendingOnCode == PendingOn.ManagerOfFutureManager && t.IsCompleted)
                            .OrderByDescending(t => t.CreatedDate).FirstOrDefault()?.TakenAction?.LabelAr ?? null,
                    SecondManagerActionEn = R.Requests.Tasks
                            .Where(t => t.RequestPendingOn.PendingOnCode == PendingOn.ManagerOfFutureManager && t.IsCompleted)
                            .OrderByDescending(t => t.CreatedDate).FirstOrDefault()?.TakenAction?.LabelEn ?? null,
                    SecondManagerActionDate = x.CreatedDate,
                    SecondManagerNote = x.Comment,

                }).ToList();
                foreach (var req in request)
                {
                    Result.Add(req);
                }
            }
            return GetResponse(Result);
        }
        public async Task<ServiceOutput> GetRequestsForLogReportTempAssign(EMSReportTempAssignRequest dto)
        {
            IEnumerable<EMSReportTempAssignResponse> Result = null;

            var Requests = await _empAssignmentRequestsDashboardsRepository.GetRequestsOfTemporaryAssignForLog(dto.DateFrom, dto.DateTo);

            foreach (var R in Requests)
            {
                var request = R.Requests.Tasks
                    .Select(x => new EMSReportTempAssignResponse()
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

                        //EmployeeName 
                        //EnrollDate 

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
                        ReqLastUpdateDate = R.RequesterLastUpdateDate,

                        RequesterManagerActionAr = R.Requests.Tasks
                            .Where(t => t.RequestPendingOn.PendingOnCode == PendingOn.LineManager && t.IsCompleted)
                            .OrderByDescending(t => t.CreatedDate).FirstOrDefault()?.TakenAction?.LabelAr ?? null,
                        RequesterManagerActionEn = R.Requests.Tasks
                            .Where(t => t.RequestPendingOn.PendingOnCode == PendingOn.LineManager && t.IsCompleted)
                            .OrderByDescending(t => t.CreatedDate).FirstOrDefault()?.TakenAction?.LabelAr ?? null,
                        RequesterManagerActionDate = x.CreatedDate,
                        RequesterManagerActionNote = x.Comment,

                        FutureManagerActionAr = R.Requests.Tasks
                            .Where(t => t.RequestPendingOn.PendingOnCode == PendingOn.FutureManager && t.IsCompleted)
                            .OrderByDescending(t => t.CreatedDate).FirstOrDefault()?.TakenAction?.LabelAr ?? null,
                        FutureManagerActionEn = R.Requests.Tasks
                            .Where(t => t.RequestPendingOn.PendingOnCode == PendingOn.FutureManager && t.IsCompleted)
                            .OrderByDescending(t => t.CreatedDate).FirstOrDefault()?.TakenAction?.LabelEn ?? null,
                        FutureManagerActionDate = x.CreatedDate,
                        FutureManagerActionNote = x.Comment,

                        SecondManagerActionAr = R.Requests.Tasks
                            .Where(t => t.RequestPendingOn.PendingOnCode == PendingOn.ManagerOfFutureManager && t.IsCompleted)
                            .OrderByDescending(t => t.CreatedDate).FirstOrDefault()?.TakenAction?.LabelAr ?? null,
                        SecondManagerActionEn = R.Requests.Tasks
                            .Where(t => t.RequestPendingOn.PendingOnCode == PendingOn.ManagerOfFutureManager && t.IsCompleted)
                            .OrderByDescending(t => t.CreatedDate).FirstOrDefault()?.TakenAction?.LabelEn ?? null,
                        SecondManagerActionDate = x.CreatedDate,
                        SecondManagerActionNote = x.Comment,

                        PortManagerActionEn = R.Requests.Tasks
                            .Where(t => t.RequestPendingOn.PendingOnCode == PendingOn.PortManager && t.IsCompleted)
                            .OrderByDescending(t => t.CreatedDate).FirstOrDefault()?.TakenAction?.LabelEn ?? null,
                        PortManagerActionAr = R.Requests.Tasks
                            .Where(t => t.RequestPendingOn.PendingOnCode == PendingOn.PortManager && t.IsCompleted)
                            .OrderByDescending(t => t.CreatedDate).FirstOrDefault()?.TakenAction?.LabelAr ?? null,
                        PortManagerActionDate = x.CreatedDate,
                        PortManagerActionNote = x.Comment,
                    });
                if (Result == null)
                    Result = request;
                else
                    Result.Concat(request);
            }
            return GetResponse(Result);
        }
        public async Task<ServiceOutput> GetRequestsForLogReportExceptionalTransfer(EMSReportExceptionalTransferRequest dto)
        {
            IEnumerable<EMSReportExceptionalTransferResponse> Result = null;

            var Requests = await _exceptionalTransferRequestsDashboardsRepository.GetRequestsOfExceptionalTransferForLog(dto.DateFrom, dto.DateTo);

            foreach (var R in Requests)
            {
                var request = R.Requests.Tasks
                .Select(x => new EMSReportExceptionalTransferResponse()
                {
                    RequestId = x.RequestId,
                    RequestNo = x.Request.RequestOrder,
                    RequestDate = x.Request.CreatedDate,
                    PendingOnRoleAr = x.Request.RequestPendingOn.NameAr,
                    PendingOnRoleEn = x.Request.RequestPendingOn.NameEn,
                    statusId = x.Request.StatusId,
                    statusAr = x.Request.Status.NameAr,
                    statusEn = x.Request.Status.NameEn,
                    EmployeeId = x.Request.CreatedForPersonId,
                    //EmployeeName = x.Request.
                    //EnrollDate = x.Request.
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
                    HrbpActionDate = x.CreatedDate,
                    HrbpActionNote = x.Comment,

                    HrbpDirectorActionAr = R.Requests.Tasks
                                    .Where(t => t.RequestPendingOn.PendingOnCode == PendingOn.EMSHRBusinessPartnerDirector && t.IsCompleted)
                                    .OrderByDescending(t => t.CreatedDate).FirstOrDefault()?.TakenAction?.LabelAr ?? null,
                    HrbpDirectorActionEn = R.Requests.Tasks
                                    .Where(t => t.RequestPendingOn.PendingOnCode == PendingOn.EMSHRBusinessPartnerDirector && t.IsCompleted)
                                    .OrderByDescending(t => t.CreatedDate).FirstOrDefault()?.TakenAction?.LabelEn ?? null,
                    HrbpDirectorActionDate = x.CreatedDate,
                    HrbpDirectorActionNote = x.Comment,

                    GMOfHiringActionAr = R.Requests.Tasks
                                    .Where(t => t.RequestPendingOn.PendingOnCode == PendingOn.EMSHRBusinessPartnerGM && t.IsCompleted)
                                    .OrderByDescending(t => t.CreatedDate).FirstOrDefault()?.TakenAction?.LabelAr ?? null,
                    GMOfHiringActionEn = R.Requests.Tasks
                                    .Where(t => t.RequestPendingOn.PendingOnCode == PendingOn.EMSHRBusinessPartnerGM && t.IsCompleted)
                                    .OrderByDescending(t => t.CreatedDate).FirstOrDefault()?.TakenAction?.LabelEn ?? null,
                    GMOfHiringActionDate = x.CreatedDate,
                    GMOfHiringActionNote = x.Comment,

                    OdTeamActionAr = R.Requests.Tasks
                                    .Where(t => t.RequestPendingOn.PendingOnCode == PendingOn.EMSODTeam && t.IsCompleted)
                                    .OrderByDescending(t => t.CreatedDate).FirstOrDefault()?.TakenAction?.LabelAr ?? null,
                    OdTeamActionEn = R.Requests.Tasks
                                    .Where(t => t.RequestPendingOn.PendingOnCode == PendingOn.EMSODTeam && t.IsCompleted)
                                    .OrderByDescending(t => t.CreatedDate).FirstOrDefault()?.TakenAction?.LabelEn ?? null,
                    OdTeamActionDate = x.CreatedDate,
                    OdTeamActionNote = x.Comment,

                    OdDirectorActionAr = R.Requests.Tasks
                                    .Where(t => t.RequestPendingOn.PendingOnCode == PendingOn.EMSODDirector && t.IsCompleted)
                                    .OrderByDescending(t => t.CreatedDate).FirstOrDefault()?.TakenAction?.LabelAr ?? null,
                    OdDirectorActionEn = R.Requests.Tasks
                                    .Where(t => t.RequestPendingOn.PendingOnCode == PendingOn.EMSODDirector && t.IsCompleted)
                                    .OrderByDescending(t => t.CreatedDate).FirstOrDefault()?.TakenAction?.LabelEn ?? null,
                    OdDirectorActionDate = x.CreatedDate,
                    OdDirectorActionNote = x.Comment,

                    CompensationTeamActionAr = R.Requests.Tasks
                                    .Where(t => t.RequestPendingOn.PendingOnCode == PendingOn.EMSCompensation && t.IsCompleted)
                                    .OrderByDescending(t => t.CreatedDate).FirstOrDefault()?.TakenAction?.LabelAr ?? null,
                    CompensationTeamActionEn = R.Requests.Tasks
                                    .Where(t => t.RequestPendingOn.PendingOnCode == PendingOn.EMSCompensation && t.IsCompleted)
                                    .OrderByDescending(t => t.CreatedDate).FirstOrDefault()?.TakenAction?.LabelEn ?? null,
                    CompensationTeamActionDate = x.CreatedDate,
                    CompensationTeamActionNote = x.Comment,

                    CompensationDirectorActionAr = R.Requests.Tasks
                                    .Where(t => t.RequestPendingOn.PendingOnCode == PendingOn.EMSCompensationDirector && t.IsCompleted)
                                    .OrderByDescending(t => t.CreatedDate).FirstOrDefault()?.TakenAction?.LabelAr ?? null,
                    CompensationDirectorActionEn = R.Requests.Tasks
                                    .Where(t => t.RequestPendingOn.PendingOnCode == PendingOn.EMSCompensationDirector && t.IsCompleted)
                                    .OrderByDescending(t => t.CreatedDate).FirstOrDefault()?.TakenAction?.LabelEn ?? null,
                    CompensationDirectorActionDate = x.CreatedDate,
                    CompensationDirectorActionNote = x.Comment,

                    ViceDeputyGovernorOfCurrSectorActionAr = R.Requests.Tasks
                                    .Where(t => t.RequestPendingOn.PendingOnCode == PendingOn.DeputyGovernorOfCurrentSector && t.IsCompleted)
                                    .OrderByDescending(t => t.CreatedDate).FirstOrDefault()?.TakenAction?.LabelAr ?? null,
                    ViceDeputyGovernorOfCurrSectorActionEn = R.Requests.Tasks
                                    .Where(t => t.RequestPendingOn.PendingOnCode == PendingOn.DeputyGovernorOfCurrentSector && t.IsCompleted)
                                    .OrderByDescending(t => t.CreatedDate).FirstOrDefault()?.TakenAction?.LabelEn ?? null,
                    ViceDeputyGovernorOfCurrSectorActionDate = x.CreatedDate,
                    ViceDeputyGovernorOfCurrSectorActionNote = x.Comment,

                    ViceDeputyGovernorOfFutureSectorActionAr = R.Requests.Tasks
                                    .Where(t => t.RequestPendingOn.PendingOnCode == PendingOn.DeputyGovernorOfNewSector && t.IsCompleted)
                                    .OrderByDescending(t => t.CreatedDate).FirstOrDefault()?.TakenAction?.LabelAr ?? null,
                    ViceDeputyGovernorOfFutureSectorActionEn = R.Requests.Tasks
                                    .Where(t => t.RequestPendingOn.PendingOnCode == PendingOn.DeputyGovernorOfNewSector && t.IsCompleted)
                                    .OrderByDescending(t => t.CreatedDate).FirstOrDefault()?.TakenAction?.LabelEn ?? null,
                    ViceDeputyGovernorOfFutureSectorActionDate = x.CreatedDate,
                    ViceDeputyGovernorOfFutureSectorActionNote = x.Comment,

                    DeputyGovernorOfHCActionAr = R.Requests.Tasks
                                    .Where(t => t.RequestPendingOn.PendingOnCode == PendingOn.HCDeputyGovernor && t.IsCompleted)
                                    .OrderByDescending(t => t.CreatedDate).FirstOrDefault()?.TakenAction?.LabelAr ?? null,
                    DeputyGovernorOfHCActionEn = R.Requests.Tasks
                                    .Where(t => t.RequestPendingOn.PendingOnCode == PendingOn.HCDeputyGovernor && t.IsCompleted)
                                    .OrderByDescending(t => t.CreatedDate).FirstOrDefault()?.TakenAction?.LabelEn ?? null,
                    DeputyGovernorOfHCActionDate = x.CreatedDate,
                    DeputyGovernorOfHCActionNote = x.Comment,

                    GovernorOfHCActionAr = R.Requests.Tasks
                                    .Where(t => t.RequestPendingOn.PendingOnCode == PendingOn.EMSGoverner && t.IsCompleted)
                                    .OrderByDescending(t => t.CreatedDate).FirstOrDefault()?.TakenAction?.LabelAr ?? null,
                    GovernorOfHCActionEn = R.Requests.Tasks
                                    .Where(t => t.RequestPendingOn.PendingOnCode == PendingOn.EMSGoverner && t.IsCompleted)
                                    .OrderByDescending(t => t.CreatedDate).FirstOrDefault()?.TakenAction?.LabelEn ?? null,
                    GovernorOfHCActionDate = x.CreatedDate,
                    GovernorOfHCActionNote = x.Comment
                });

                if (Result == null)
                    Result = request;
                else
                    Result.Concat(request);
            }
            return GetResponse(Result);
        }
        public async Task<ServiceOutput> GetRequestsForLogReportRotationExtension(EMSReportRotationExtensionRequest dto)
        {
            //var Result = await _rotationExtensionRequestsDashboardRepository.FindAllAsync(x =>
            //    x.CreatedDate >= dto.DateFrom
            //    && x.CreatedDate <= dto.DateTo);

            //var Mapping = _mapper.Map<IEnumerable<EMSReportRotationExtensionResponse>>(Result);

            //return GetResponse(Mapping);

            // ------------------------------------------------------------------

            IEnumerable<EMSReportRotationExtensionResponse> Result = null;

            var Requests = await _rotationExtensionRequestsDashboardRepository.GetRequestsOfRotationExtensionForLog(dto.DateFrom, dto.DateTo);

            foreach (var R in Requests)
            {
                var request = R.Requests.Tasks
                .Select(x => new EMSReportRotationExtensionResponse()
                {
                    RequestId = x.RequestId,
                    RequestNo = x.Request.RequestOrder,
                    RequestDate = x.Request.CreatedDate,
                    PendingOnRoleAr = x.Request.RequestPendingOn.NameAr,
                    PendingOnRoleEn = x.Request.RequestPendingOn.NameEn,
                    statusId = x.Request.StatusId,
                    statusAr = x.Request.Status.NameAr,
                    statusEn = x.Request.Status.NameEn,
                    EmployeeId = x.Request.CreatedForPersonId,
                    //EmployeeName = x.Request.
                    //EnrollDate = x.Request.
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
                    CurrentJobTitleEn = R.CurrentJobNameEn,
                    CurrentJobTitleAr = R.CurrentJobNameAr,

                    ExtensionDate = R.ExtensionDate,
                    Justification = R.Justification,
                    RequesterLastUpdateDate = R.RequesterLastUpdateDate,

                    SecondManagerActionAr = R.Requests.Tasks
                                    .Where(t => t.RequestPendingOn.PendingOnCode == PendingOn.ManagerOfFutureManager && t.IsCompleted)
                                    .OrderByDescending(t => t.CreatedDate).FirstOrDefault()?.TakenAction?.LabelAr ?? null,
                    SecondManagerActionEn = R.Requests.Tasks
                                    .Where(t => t.RequestPendingOn.PendingOnCode == PendingOn.ManagerOfFutureManager && t.IsCompleted)
                                    .OrderByDescending(t => t.CreatedDate).FirstOrDefault()?.TakenAction?.LabelEn ?? null,
                    SecondManagerActionDate = x.CreatedDate,
                    SecondManagerNote = x.Comment,
                    
                    GMOfBUActionAr = R.Requests.Tasks
                                    .Where(t => t.RequestPendingOn.PendingOnCode == PendingOn.EMSFutureManagerGMBU && t.IsCompleted)
                                    .OrderByDescending(t => t.CreatedDate).FirstOrDefault()?.TakenAction?.LabelAr ?? null,
                    GMOfBUActionEn = R.Requests.Tasks
                                    .Where(t => t.RequestPendingOn.PendingOnCode == PendingOn.EMSFutureManagerGMBU && t.IsCompleted)
                                    .OrderByDescending(t => t.CreatedDate).FirstOrDefault()?.TakenAction?.LabelEn ?? null,
                    GMOfBUActionDate = x.CreatedDate,
                    GMOfBUActionNote = x.Comment,

                    OdTeamActionAr = R.Requests.Tasks
                                    .Where(t => t.RequestPendingOn.PendingOnCode == PendingOn.EMSODTeam && t.IsCompleted)
                                    .OrderByDescending(t => t.CreatedDate).FirstOrDefault()?.TakenAction?.LabelAr ?? null,
                    OdTeamActionEn = R.Requests.Tasks
                                    .Where(t => t.RequestPendingOn.PendingOnCode == PendingOn.EMSODTeam && t.IsCompleted)
                                    .OrderByDescending(t => t.CreatedDate).FirstOrDefault()?.TakenAction?.LabelEn ?? null,
                    OdTeamActionDate = x.CreatedDate,
                    OdTeamActionNote = x.Comment,

                    OdDirectorActionAr = R.Requests.Tasks
                                    .Where(t => t.RequestPendingOn.PendingOnCode == PendingOn.EMSODDirector && t.IsCompleted)
                                    .OrderByDescending(t => t.CreatedDate).FirstOrDefault()?.TakenAction?.LabelAr ?? null,
                    OdDirectorActionEn = R.Requests.Tasks
                                    .Where(t => t.RequestPendingOn.PendingOnCode == PendingOn.EMSODDirector && t.IsCompleted)
                                    .OrderByDescending(t => t.CreatedDate).FirstOrDefault()?.TakenAction?.LabelEn ?? null,
                    OdDirectorActionDate = x.CreatedDate,
                    OdDirectorActionNote = x.Comment,

                    HrbpActionAr = R.Requests.Tasks
                                    .Where(t => t.RequestPendingOn.PendingOnCode == PendingOn.EMSHRBusinessPartner && t.IsCompleted)
                                    .OrderByDescending(t => t.CreatedDate).FirstOrDefault()?.TakenAction?.LabelAr ?? null,
                    HrbpActionEn = R.Requests.Tasks
                                    .Where(t => t.RequestPendingOn.PendingOnCode == PendingOn.EMSHRBusinessPartner && t.IsCompleted)
                                    .OrderByDescending(t => t.CreatedDate).FirstOrDefault()?.TakenAction?.LabelEn ?? null,
                    HrbpActionDate = x.CreatedDate,
                    HrbpActionNote = x.Comment,

                    HrbpDirectorActionAr = R.Requests.Tasks
                                    .Where(t => t.RequestPendingOn.PendingOnCode == PendingOn.EMSHRBusinessPartnerDirector && t.IsCompleted)
                                    .OrderByDescending(t => t.CreatedDate).FirstOrDefault()?.TakenAction?.LabelAr ?? null,
                    HrbpDirectorActionEn = R.Requests.Tasks
                                    .Where(t => t.RequestPendingOn.PendingOnCode == PendingOn.EMSHRBusinessPartnerDirector && t.IsCompleted)
                                    .OrderByDescending(t => t.CreatedDate).FirstOrDefault()?.TakenAction?.LabelEn ?? null,
                    HrbpDirectorActionDate = x.CreatedDate,
                    HrbpDirectorActionNote = x.Comment,

                    CompensationTeamActionAr = R.Requests.Tasks
                                    .Where(t => t.RequestPendingOn.PendingOnCode == PendingOn.EMSCompensation && t.IsCompleted)
                                    .OrderByDescending(t => t.CreatedDate).FirstOrDefault()?.TakenAction?.LabelAr ?? null,
                    CompensationTeamActionEn = R.Requests.Tasks
                                    .Where(t => t.RequestPendingOn.PendingOnCode == PendingOn.EMSCompensation && t.IsCompleted)
                                    .OrderByDescending(t => t.CreatedDate).FirstOrDefault()?.TakenAction?.LabelEn ?? null,
                    CompensationTeamActionDate = x.CreatedDate,
                    CompensationTeamActionNote = x.Comment,

                    CompensationDirectorActionAr = R.Requests.Tasks
                                    .Where(t => t.RequestPendingOn.PendingOnCode == PendingOn.EMSCompensationDirector && t.IsCompleted)
                                    .OrderByDescending(t => t.CreatedDate).FirstOrDefault()?.TakenAction?.LabelAr ?? null,
                    CompensationDirectorActionEn = R.Requests.Tasks
                                    .Where(t => t.RequestPendingOn.PendingOnCode == PendingOn.EMSCompensationDirector && t.IsCompleted)
                                    .OrderByDescending(t => t.CreatedDate).FirstOrDefault()?.TakenAction?.LabelEn ?? null,
                    CompensationDirectorActionDate = x.CreatedDate,
                    CompensationDirectorActionNote = x.Comment,

                    CurrentDeputyGovernorOfBUActionAr = R.Requests.Tasks
                                    .Where(t => t.RequestPendingOn.PendingOnCode == PendingOn.EMSDeputyViceGovernorBusiness && t.IsCompleted)
                                    .OrderByDescending(t => t.CreatedDate).FirstOrDefault()?.TakenAction?.LabelAr ?? null,
                    CurrentDeputyGovernorOfBUActionEn = R.Requests.Tasks
                                    .Where(t => t.RequestPendingOn.PendingOnCode == PendingOn.EMSDeputyViceGovernorBusiness && t.IsCompleted)
                                    .OrderByDescending(t => t.CreatedDate).FirstOrDefault()?.TakenAction?.LabelEn ?? null,
                    CurrentDeputyGovernorOfBUActionDate = x.CreatedDate,
                    CurrentDeputyGovernorOfBUActionNote = x.Comment,    

                    DeputyGovernorOfHCActionAr = R.Requests.Tasks
                                    .Where(t => t.RequestPendingOn.PendingOnCode == PendingOn.HCDeputyGovernor && t.IsCompleted)
                                    .OrderByDescending(t => t.CreatedDate).FirstOrDefault()?.TakenAction?.LabelAr ?? null,
                    DeputyGovernorOfHCActionEn = R.Requests.Tasks
                                    .Where(t => t.RequestPendingOn.PendingOnCode == PendingOn.HCDeputyGovernor && t.IsCompleted)
                                    .OrderByDescending(t => t.CreatedDate).FirstOrDefault()?.TakenAction?.LabelEn ?? null,
                    DeputyGovernorOfHCActionDate = x.CreatedDate,
                    DeputyGovernorOfHCActionNote = x.Comment,

                    GovernorActionAr = R.Requests.Tasks
                                    .Where(t => t.RequestPendingOn.PendingOnCode == PendingOn.Governor && t.IsCompleted)
                                    .OrderByDescending(t => t.CreatedDate).FirstOrDefault()?.TakenAction?.LabelAr ?? null,
                    GovernorActionEn = R.Requests.Tasks
                                    .Where(t => t.RequestPendingOn.PendingOnCode == PendingOn.Governor && t.IsCompleted)
                                    .OrderByDescending(t => t.CreatedDate).FirstOrDefault()?.TakenAction?.LabelEn ?? null,
                    GovernorActionDate = x.CreatedDate,
                    GovernorActionNote = x.Comment,

                });

                if (Result == null)
                    Result = request;
                else
                    Result.Concat(request);
            }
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
            var Result = await _emsMobilityFillVacancyRepository.FindAllAsync(x =>
                x.CreatedDate >= dto.DateFrom
                && x.CreatedDate <= dto.DateTo);

            var Mapping = _mapper.Map<IEnumerable<EMSReportFillVacancyResponse>>(Result);

            return GetResponse(Mapping);
        }

        public async Task<ServiceOutput> AddRotationExtentionAsync(EMSReportRotationExtentionDashDto model)
        {
            var dto = _mapper.Map<EMSRotationExtensionRequestsDashboard>(model);
            var Result = await _rotationExtensionRequestsDashboardRepository.AddAsync(dto);
            await _uow.CommitAsync();
            return GetResponse(Result);
        }
    }
}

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
            var Result = await _transferProcessDashboardRepositoy.FindAllAsync(x =>
                x.CreatedDate >= dto.DateFrom
                && x.CreatedDate <= dto.DateTo);

            var Mapping = _mapper.Map<IEnumerable<EMSReportTransferProcessResponse>>(Result);

            return GetResponse(Mapping);
        }


        public async Task<ServiceOutput> GetRequestsForLogReportTempAssign(EMSReportTempAssignRequest dto)
        {
            var Result = await _empAssignmentRequestsDashboardsRepository.FindAllAsync(x =>
                x.CreatedDate >= dto.DateFrom
                && x.CreatedDate <= dto.DateTo);

            var Mapping = _mapper.Map<IEnumerable<EMSReportTempAssignResponse>>(Result);

            return GetResponse(Mapping);
        }

        public async Task<ServiceOutput> GetRequestsForLogReportExceptionalTransfer(EMSReportExceptionalTransferRequest dto)
        {
            var Result = await _exceptionalTransferRequestsDashboardsRepository.FindAllAsync(x =>
                x.CreatedDate >= dto.DateFrom
                && x.CreatedDate <= dto.DateTo);
            
            var Mapping = _mapper.Map<IEnumerable<EMSReportExceptionalTransferResponse>>(Result);

            return GetResponse(Mapping);
        }
        public async Task<ServiceOutput> GetRequestsForLogReportRotationExtension(EMSReportRotationExtensionRequest dto)
        {
            var Result = await _rotationExtensionRequestsDashboardRepository.FindAllAsync(x =>
                x.CreatedDate >= dto.DateFrom
                && x.CreatedDate <= dto.DateTo);

            var Mapping = _mapper.Map<IEnumerable<EMSReportRotationExtensionResponse>>(Result);

            return GetResponse(Mapping);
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
    }
}

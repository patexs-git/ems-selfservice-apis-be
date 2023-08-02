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

namespace SelfService.Services.Services.EMSReport
{
    public class EMSReportService : ServiceResponse, IEMSReportService
    {
        private readonly IMapper _mapper;
        private readonly IIRequestRepository _requestRepository;
        private readonly IEMSTransferProcessDashboardRepositoy _transferProcessDashboardRepositoy;
        private readonly IEMSTempAssignmentRequestsDashboardsRepository _empAssignmentRequestsDashboardsRepository;

        public EMSReportService(IEMSRepository emsRepository,
            IAdminDashboardRequestRepository adminDashboardRequestRepository,
            IMapper mapper,
            Youxel.EntityFramework.IRepository<Request> repository,
            IJobVacancyRepository jobVacancyRepository,
            IIRequestRepository requestRepository,
            IEMSTransferProcessDashboardRepositoy transferProcessDashboardRepositoy,
            IEMSTempAssignmentRequestsDashboardsRepository empAssignmentRequestsDashboardsRepository)
        {
            _mapper = mapper;
            _requestRepository = requestRepository;
            _transferProcessDashboardRepositoy = transferProcessDashboardRepositoy;
            _empAssignmentRequestsDashboardsRepository = empAssignmentRequestsDashboardsRepository;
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
                NameEn = x.Status.NameEn,
                NameAr = x.Status.NameAr,
                CreatedByEmail = x.CreatedByEmail,
                CreatedByNameAr = x.CreatedByNameAr,
                CreatedDate = x.CreatedDate,
                SectorId = x.JobVacancy.SectorCode,
                SectorAR = x.JobVacancy.SectorAR,
                SectorEN = x.JobVacancy.SectorEN,
                RequestPendingOnEn = x.JobVacancy.RequestPendingOn.NameEn,
                RequestPendingOnAr = x.JobVacancy.RequestPendingOn.NameAr,
                GeneralDepartmentId = x.JobVacancy.GeneralDepartmentCode,
                GeneralDepartmentAR = x.JobVacancy.GeneralDepartmentAR,
                GeneralDepartmentEN = x.JobVacancy.GeneralDepartmentEN,
                LocationId = x.JobVacancy.LocationCode,
                LocationAR = x.JobVacancy.LocationAR,
                LocationEN = x.JobVacancy.LocationEN,
                ApplicantJobCode = x.JobApplication.JobCode,
                ApplicantJobTitle = x.JobApplication.JobTitleEn,
                ApplicantLocationEn = x.JobApplication.LocationEn,
                ApplicantLocationAr = x.JobApplication.LocationAr,
                Grade = x.JobVacancy.PayGradCode,
                Code = x.JobVacancy.Code,
                Title = x.JobVacancy.JobTitleAR,
                EmployeeNameEn = x.CreatedForNameEn,
                EmployeeEmail = x.JobApplication.EmployeeProfile.EmployeeEmail,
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
                HiringManagerActionAr = x.Tasks
                    .Where(t => t.RequestPendingOn.PendingOnCode == PendingOn.HiringManager && t.IsCompleted)
                    .OrderByDescending(t => t.CreatedDate).FirstOrDefault().TakenAction.LabelAr,
                HiringManagerActionEn = x.Tasks
                    .Where(t => t.RequestPendingOn.PendingOnCode == PendingOn.HiringManager && t.IsCompleted)
                    .OrderByDescending(t => t.CreatedDate).FirstOrDefault().TakenAction.LabelEn,
                HiringManagerActionNote = x.Tasks
                    .Where(t => t.RequestPendingOn.PendingOnCode == PendingOn.HiringManager && t.IsCompleted)
                    .FirstOrDefault().Comment,
                HiringManagerActionDate = x.Tasks
                    .Where(t => t.RequestPendingOn.PendingOnCode == PendingOn.HiringManager && t.IsCompleted)
                    .FirstOrDefault().CreatedDate,
                depGovHiringManagerActionAr = x.Tasks
                    .Where(t => t.RequestPendingOn.PendingOnCode == PendingOn.DeputyGovernorOfHiringManager && t.IsCompleted)
                    .OrderByDescending(t => t.CreatedDate).FirstOrDefault().TakenAction.LabelAr,
                depGovHiringManagerActionEn = x.Tasks
                    .Where(t => t.RequestPendingOn.PendingOnCode == PendingOn.DeputyGovernorOfHiringManager && t.IsCompleted)
                    .OrderByDescending(t => t.CreatedDate).FirstOrDefault().TakenAction.LabelEn,
                depGovHiringManagerActionNote = x.Tasks
                    .Where(t => t.RequestPendingOn.PendingOnCode == PendingOn.DeputyGovernorOfHiringManager && t.IsCompleted)
                    .OrderByDescending(t => t.CreatedDate).FirstOrDefault().Comment,
                depGovHiringManagerActionDate = x.Tasks
                    .Where(t => t.RequestPendingOn.PendingOnCode == PendingOn.DeputyGovernorOfHiringManager && t.IsCompleted)
                    .OrderByDescending(t => t.CreatedDate).FirstOrDefault().CreatedDate,
                HrbpActionAr = x.Tasks
                    .Where(t => t.RequestPendingOn.PendingOnCode == PendingOn.EMSHRBusinessPartner && t.IsCompleted)
                    .OrderByDescending(t => t.CreatedDate).FirstOrDefault().TakenAction.LabelAr,
                HrbpActionEn = x.Tasks
                    .Where(t => t.RequestPendingOn.PendingOnCode == PendingOn.EMSHRBusinessPartner && t.IsCompleted)
                    .OrderByDescending(t => t.CreatedDate).FirstOrDefault().TakenAction.LabelEn,
                HrbpActionNote = x.Tasks
                    .Where(t => t.RequestPendingOn.PendingOnCode == PendingOn.EMSHRBusinessPartner && t.IsCompleted)
                    .FirstOrDefault().Comment,
                HrbpActionDate = x.Tasks
                    .Where(t => t.RequestPendingOn.PendingOnCode == PendingOn.EMSHRBusinessPartner && t.IsCompleted)
                    .FirstOrDefault().CreatedDate,
                RecruiterActionAr = x.Tasks
                    .Where(t => t.RequestPendingOn.PendingOnCode == PendingOn.Recruiter && t.IsCompleted)
                    .OrderByDescending(t => t.CreatedDate).FirstOrDefault().TakenAction.LabelAr,
                RecruiterActionEn = x.Tasks
                    .Where(t => t.RequestPendingOn.PendingOnCode == PendingOn.Recruiter && t.IsCompleted)
                    .OrderByDescending(t => t.CreatedDate).FirstOrDefault().TakenAction.LabelEn,
                RecruiterActionNote = x.Tasks
                    .Where(t => t.RequestPendingOn.PendingOnCode == PendingOn.Recruiter && t.IsCompleted)
                    .FirstOrDefault().Comment,
                RecruiterActionDate = x.Tasks
                    .Where(t => t.RequestPendingOn.PendingOnCode == PendingOn.Recruiter && t.IsCompleted)
                    .FirstOrDefault().CreatedDate,
                DeputyGovernorActionActionAr = x.Tasks
                    .Where(t => t.RequestPendingOn.PendingOnCode == PendingOn.EMSDeputyGovernorHR && t.IsCompleted)
                    .OrderByDescending(t => t.CreatedDate).FirstOrDefault().TakenAction.LabelAr,
                DeputyGovernorActionActionEn = x.Tasks
                    .Where(t => t.RequestPendingOn.PendingOnCode == PendingOn.EMSDeputyGovernorHR && t.IsCompleted)
                    .OrderByDescending(t => t.CreatedDate).FirstOrDefault().TakenAction.LabelEn,
                DeputyGovernorActionActionNote = x.Tasks
                    .Where(t => t.RequestPendingOn.PendingOnCode == PendingOn.EMSDeputyGovernorHR && t.IsCompleted)
                    .FirstOrDefault().Comment,
                DeputyGovernorActionActionDate = x.Tasks
                    .Where(t => t.RequestPendingOn.PendingOnCode == PendingOn.EMSDeputyGovernorHR && t.IsCompleted)
                    .FirstOrDefault().CreatedDate,
                GovernorActionActionAr = x.Tasks
                    .Where(t => t.RequestPendingOn.PendingOnCode == PendingOn.Governor && t.IsCompleted)
                    .OrderByDescending(t => t.CreatedDate).FirstOrDefault().TakenAction.LabelAr,
                GovernorActionActionEn = x.Tasks
                    .Where(t => t.RequestPendingOn.PendingOnCode == PendingOn.Governor && t.IsCompleted)
                    .OrderByDescending(t => t.CreatedDate).FirstOrDefault().TakenAction.LabelEn,
                GovernorActionActionNote = x.Tasks
                    .Where(t => t.RequestPendingOn.PendingOnCode == PendingOn.Governor && t.IsCompleted)
                    .FirstOrDefault().Comment,
                GovernorActionActionDate = x.Tasks
                    .Where(t => t.RequestPendingOn.PendingOnCode == PendingOn.Governor && t.IsCompleted)
                    .FirstOrDefault().CreatedDate,
                SecurityTeamActionActionAr = x.Tasks
                    .Where(t => t.RequestPendingOn.PendingOnCode == PendingOn.SecurityUnit && t.IsCompleted)
                    .OrderByDescending(t => t.CreatedDate).FirstOrDefault().TakenAction.LabelAr,
                SecurityTeamActionActionEn = x.Tasks
                    .Where(t => t.RequestPendingOn.PendingOnCode == PendingOn.SecurityUnit && t.IsCompleted)
                    .OrderByDescending(t => t.CreatedDate).FirstOrDefault().TakenAction.LabelEn,
                SecurityTeamActionActionNote = x.Tasks
                    .Where(t => t.RequestPendingOn.PendingOnCode == PendingOn.SecurityUnit && t.IsCompleted)
                    .FirstOrDefault().Comment,
                SecurityTeamActionActionDate = x.Tasks
                    .Where(t => t.RequestPendingOn.PendingOnCode == PendingOn.SecurityUnit && t.IsCompleted)
                    .FirstOrDefault().CreatedDate,
                CompensationTeamActionActionAr = x.Tasks
                    .Where(t => t.RequestPendingOn.PendingOnCode == PendingOn.EMSCompensation && t.IsCompleted)
                    .OrderByDescending(t => t.CreatedDate).FirstOrDefault().TakenAction.LabelAr,
                CompensationTeamActionActionEn = x.Tasks
                    .Where(t => t.RequestPendingOn.PendingOnCode == PendingOn.EMSCompensation && t.IsCompleted)
                    .OrderByDescending(t => t.CreatedDate).FirstOrDefault().TakenAction.LabelEn,
                CompensationTeamActionActionNote = x.Tasks
                    .Where(t => t.RequestPendingOn.PendingOnCode == PendingOn.EMSCompensation && t.IsCompleted)
                    .FirstOrDefault().Comment,
                CompensationTeamActionActionDate = x.Tasks
                    .Where(t => t.RequestPendingOn.PendingOnCode == PendingOn.EMSCompensation && t.IsCompleted)
                    .FirstOrDefault().CreatedDate,
                CompensationManagerActionActionAr = x.Tasks
                    .Where(t => t.RequestPendingOn.PendingOnCode == PendingOn.MANAGER && t.IsCompleted)
                    .OrderByDescending(t => t.CreatedDate).FirstOrDefault().TakenAction.LabelAr,
                CompensationManagerActionActionEn = x.Tasks
                    .Where(t => t.RequestPendingOn.PendingOnCode == PendingOn.MANAGER && t.IsCompleted)
                    .OrderByDescending(t => t.CreatedDate).FirstOrDefault().TakenAction.LabelEn,
                CompensationManagerActionActionNote = x.Tasks
                    .Where(t => t.RequestPendingOn.PendingOnCode == PendingOn.MANAGER && t.IsCompleted)
                    .FirstOrDefault().Comment,
                CompensationManagerActionActionDate = x.Tasks
                    .Where(t => t.RequestPendingOn.PendingOnCode == PendingOn.MANAGER && t.IsCompleted)
                    .FirstOrDefault().CreatedDate,
                GMOfTalentPerformanceActionActionAr = x.Tasks
                    .Where(t => t.RequestPendingOn.PendingOnCode == PendingOn.EMSGMTalentManagementAndPerformance && t.IsCompleted)
                    .OrderByDescending(t => t.CreatedDate).FirstOrDefault().TakenAction.LabelAr,
                GMOfTalentPerformanceActionActionEn = x.Tasks
                    .Where(t => t.RequestPendingOn.PendingOnCode == PendingOn.EMSGMTalentManagementAndPerformance && t.IsCompleted)
                    .OrderByDescending(t => t.CreatedDate).FirstOrDefault().TakenAction.LabelEn,
                GMOfTalentPerformanceActionActionNote = x.Tasks
                    .Where(t => t.RequestPendingOn.PendingOnCode == PendingOn.EMSGMTalentManagementAndPerformance && t.IsCompleted)
                    .FirstOrDefault().Comment,
                GMOfTalentPerformanceActionActionDate = x.Tasks
                    .Where(t => t.RequestPendingOn.PendingOnCode == PendingOn.EMSGMTalentManagementAndPerformance && t.IsCompleted)
                    .FirstOrDefault().CreatedDate,
            });
            return GetResponse(Mapping.ToList());
        }

        // --------------------------------------- Phase 3 -------------------------------------------
        
        public async Task<ServiceOutput> GetRequestsForLogReportTransferProcess(EMSReportTransferProcessRequest dto)
        {
            var Result = await _transferProcessDashboardRepositoy.FindAllAsync(x=> 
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
    }
}

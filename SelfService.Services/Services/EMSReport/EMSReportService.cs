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
using SelfService.Services.Services.EMSReport.Enum;
using System.Linq;
using System.Transactions;
using Microsoft.EntityFrameworkCore;
using SelfService.Domain.DTO.EmsReport;
using DocumentFormat.OpenXml.Wordprocessing;
using SelfService.Domain.Enum;

namespace SelfService.Services.Services.EMSReport
{
    public class EMSReportService : ServiceResponse, IEMSReportService
    {
        private readonly IMapper _mapper;
        private readonly IIRequestRepository _requestRepository;

        public EMSReportService(IEMSRepository emsRepository, IAdminDashboardRequestRepository adminDashboardRequestRepository, IMapper mapper, Youxel.EntityFramework.IRepository<Request> repository, IJobVacancyRepository jobVacancyRepository, IIRequestRepository requestRepository)
        {
            _mapper = mapper;
            _requestRepository = requestRepository;
        }
      
        public ServiceOutput GetRequestsForLogReport_InternalJobPosting(InternalJobPostingDto dto)
        {
            var Result = _requestRepository.GetRequestsForInternalJobPosting(dto);
            var Mapping = Result.Select(x => new InternalJobPostingOutDto()
            {
                RequestOrder = x.RequestOrder,
                NameEn = x.Status.NameEn,
                NameAr = x.Status.NameAr,
                CreatedByEmail = x.CreatedByEmail,
                CreatedByNameAr = x.CreatedByNameAr,
                CreatedByNameEn = x.CreatedByNameEn,
                CreatedDate = x.CreatedDate,
                SectorId = x.JobVacancy.SectorId,
                SectorAR = x.JobVacancy.SectorAR,
                SectorEN = x.JobVacancy.SectorEN,
                RequestPendingOnId = x.JobVacancy.RequestPendingOnId,
                GeneralDepartmentId = x.JobVacancy.GeneralDepartmentId,
                GeneralDepartmentAR = x.JobVacancy.GeneralDepartmentAR,
                GeneralDepartmentEN = x.JobVacancy.GeneralDepartmentEN,
                LocationId = x.JobVacancy.LocationId,
                LocationAR = x.JobVacancy.LocationAR,
                LocationEN = x.JobVacancy.LocationEN,
                Grade = x.JobVacancy.Grade,
                Code = x.JobVacancy.Code,
                Title = x.JobVacancy.Title,
                EmployeeNameEn = x.CreatedForNameEn,
                EmployeeNameAr = x.CreatedForNameAr,

                internalJobScore = x.JobApplication.InternalJobScoring,
                specialCaseScore = x.JobApplication.SpecialCaseScoring,
                assessment = x.JobApplication.AssessmentResult,
                interview = x.JobApplication.InterviewResult,

                totalScore = (x.JobApplication.InternalJobScoring == null ? (double?)0 : x.JobApplication.InternalJobScoring)
                            + (x.JobApplication.SpecialCaseScoring == null ? (double?)0 : x.JobApplication.SpecialCaseScoring)
                            + (x.JobApplication.AssessmentResult == null ? (double?)0 : x.JobApplication.AssessmentResult)
                            + (x.JobApplication.InterviewResult == null ? (double?)0 : x.JobApplication.InterviewResult),

                match = x.JobApplication.ProfileMatchingResult,
                reasonForNotSelecting = x.JobApplication.ReasonForChangingRank,
                rank = x.JobApplication.Rank,
                rankReason = x.JobApplication.ReasonForChangingRank,
                yearsOfExperience = x.JobVacancy.Yearsofexperience,
                jobGrade = x.JobApplication.JobGrade,
                //specialization = x.JobApplication.SpecialCaseScoring
                competencies = x.JobApplication.Competency,
                qualification = x.JobApplication.Qualification,
                linkedInProfile = x.JobApplication.LinkedInLink,
                hasRelatives = x.JobApplication.HasRelatives,

                // 1
                hiringManagerActionAr = x.Tasks
                    .Where(t => t.RequestPendingOn.PendingOnCode == PendingOn.HiringManager && t.IsCompleted)
                    .OrderByDescending(t => t.CreatedDate).FirstOrDefault().TakenAction.LabelAr,
                hiringManagerActionEn = x.Tasks
                    .Where(t => t.RequestPendingOn.PendingOnCode == PendingOn.HiringManager && t.IsCompleted)
                    .OrderByDescending(t => t.CreatedDate).FirstOrDefault().TakenAction.LabelEn,
                hiringManagerActionNote = x.Tasks
                    .Where(t => t.RequestPendingOn.PendingOnCode == PendingOn.HiringManager && t.IsCompleted)
                    .FirstOrDefault().Comment,
                hiringManagerActionDate = x.Tasks
                    .Where(t => t.RequestPendingOn.PendingOnCode == PendingOn.HiringManager && t.IsCompleted)
                    .FirstOrDefault().CreatedDate,
                // 2
                hrbpActionAr = x.Tasks
                    .Where(t => t.RequestPendingOn.PendingOnCode == PendingOn.EMSHRBusinessPartner && t.IsCompleted)
                    .OrderByDescending(t => t.CreatedDate).FirstOrDefault().TakenAction.LabelAr,
                hrbpActionEn = x.Tasks
                    .Where(t => t.RequestPendingOn.PendingOnCode == PendingOn.EMSHRBusinessPartner && t.IsCompleted)
                    .OrderByDescending(t => t.CreatedDate).FirstOrDefault().TakenAction.LabelEn,
                hrbpActionNote = x.Tasks
                    .Where(t => t.RequestPendingOn.PendingOnCode == PendingOn.EMSHRBusinessPartner && t.IsCompleted)
                    .FirstOrDefault().Comment,
                hrbpActionDate = x.Tasks
                    .Where(t => t.RequestPendingOn.PendingOnCode == PendingOn.EMSHRBusinessPartner && t.IsCompleted)
                    .FirstOrDefault().CreatedDate,
                // 3
                recruiterActionAr = x.Tasks
                    .Where(t => t.RequestPendingOn.PendingOnCode == PendingOn.Recruiter && t.IsCompleted)
                    .OrderByDescending(t => t.CreatedDate).FirstOrDefault().TakenAction.LabelAr,
                recruiterActionEn = x.Tasks
                    .Where(t => t.RequestPendingOn.PendingOnCode == PendingOn.Recruiter && t.IsCompleted)
                    .OrderByDescending(t => t.CreatedDate).FirstOrDefault().TakenAction.LabelEn,
                recruiterActionNote = x.Tasks
                    .Where(t => t.RequestPendingOn.PendingOnCode == PendingOn.Recruiter && t.IsCompleted)
                    .FirstOrDefault().Comment,
                recruiterActionDate = x.Tasks
                    .Where(t => t.RequestPendingOn.PendingOnCode == PendingOn.Recruiter && t.IsCompleted)
                    .FirstOrDefault().CreatedDate,
                // 4 
                deputyGovernorActionActionAr = x.Tasks
                    .Where(t => t.RequestPendingOn.PendingOnCode == PendingOn.EMSDeputyGovernorHR && t.IsCompleted)
                    .OrderByDescending(t => t.CreatedDate).FirstOrDefault().TakenAction.LabelAr,
                deputyGovernorActionActionEn = x.Tasks
                    .Where(t => t.RequestPendingOn.PendingOnCode == PendingOn.EMSDeputyGovernorHR && t.IsCompleted)
                    .OrderByDescending(t => t.CreatedDate).FirstOrDefault().TakenAction.LabelEn,
                deputyGovernorActionActionNote = x.Tasks
                    .Where(t => t.RequestPendingOn.PendingOnCode == PendingOn.EMSDeputyGovernorHR && t.IsCompleted)
                    .FirstOrDefault().Comment,
                deputyGovernorActionActionDate = x.Tasks
                    .Where(t => t.RequestPendingOn.PendingOnCode == PendingOn.EMSDeputyGovernorHR && t.IsCompleted)
                    .FirstOrDefault().CreatedDate,
                // 5 
                governorActionActionAr = x.Tasks
                    .Where(t => t.RequestPendingOn.PendingOnCode == PendingOn.Governor && t.IsCompleted)
                    .OrderByDescending(t => t.CreatedDate).FirstOrDefault().TakenAction.LabelAr,
                governorActionActionEn = x.Tasks
                    .Where(t => t.RequestPendingOn.PendingOnCode == PendingOn.Governor && t.IsCompleted)
                    .OrderByDescending(t => t.CreatedDate).FirstOrDefault().TakenAction.LabelEn,
                governorActionActionNote = x.Tasks
                    .Where(t => t.RequestPendingOn.PendingOnCode == PendingOn.Governor && t.IsCompleted)
                    .FirstOrDefault().Comment,
                governorActionActionDate = x.Tasks
                    .Where(t => t.RequestPendingOn.PendingOnCode == PendingOn.Governor && t.IsCompleted)
                    .FirstOrDefault().CreatedDate,
                // 6 
                securityTeamActionActionAr = x.Tasks
                    .Where(t => t.RequestPendingOn.PendingOnCode == PendingOn.SecurityUnit && t.IsCompleted)
                    .OrderByDescending(t => t.CreatedDate).FirstOrDefault().TakenAction.LabelAr,
                securityTeamActionActionEn = x.Tasks
                    .Where(t => t.RequestPendingOn.PendingOnCode == PendingOn.SecurityUnit && t.IsCompleted)
                    .OrderByDescending(t => t.CreatedDate).FirstOrDefault().TakenAction.LabelEn,
                securityTeamActionActionNote = x.Tasks
                    .Where(t => t.RequestPendingOn.PendingOnCode == PendingOn.SecurityUnit && t.IsCompleted)
                    .FirstOrDefault().Comment,
                securityTeamActionActionDate = x.Tasks
                    .Where(t => t.RequestPendingOn.PendingOnCode == PendingOn.SecurityUnit && t.IsCompleted)
                    .FirstOrDefault().CreatedDate,
                // 7 
                compensationTeamActionActionAr = x.Tasks
                    .Where(t => t.RequestPendingOn.PendingOnCode == PendingOn.EMSCompensation && t.IsCompleted)
                    .OrderByDescending(t => t.CreatedDate).FirstOrDefault().TakenAction.LabelAr,
                compensationTeamActionActionEn = x.Tasks
                    .Where(t => t.RequestPendingOn.PendingOnCode == PendingOn.EMSCompensation && t.IsCompleted)
                    .OrderByDescending(t => t.CreatedDate).FirstOrDefault().TakenAction.LabelEn,
                compensationTeamActionActionNote = x.Tasks
                    .Where(t => t.RequestPendingOn.PendingOnCode == PendingOn.EMSCompensation && t.IsCompleted)
                    .FirstOrDefault().Comment,
                compensationTeamActionActionDate = x.Tasks
                    .Where(t => t.RequestPendingOn.PendingOnCode == PendingOn.EMSCompensation && t.IsCompleted)
                    .FirstOrDefault().CreatedDate,
                // 8 
                compensationManagerActionActionAr = x.Tasks
                    .Where(t => t.RequestPendingOn.PendingOnCode == PendingOn.MANAGER && t.IsCompleted)
                    .OrderByDescending(t => t.CreatedDate).FirstOrDefault().TakenAction.LabelAr,
                compensationManagerActionActionEn = x.Tasks
                    .Where(t => t.RequestPendingOn.PendingOnCode == PendingOn.MANAGER && t.IsCompleted)
                    .OrderByDescending(t => t.CreatedDate).FirstOrDefault().TakenAction.LabelEn,
                compensationManagerActionActionNote = x.Tasks
                    .Where(t => t.RequestPendingOn.PendingOnCode == PendingOn.MANAGER && t.IsCompleted)
                    .FirstOrDefault().Comment,
                compensationManagerActionActionDate = x.Tasks
                    .Where(t => t.RequestPendingOn.PendingOnCode == PendingOn.MANAGER && t.IsCompleted)
                    .FirstOrDefault().CreatedDate,
                // 9 
                gMOfTalentPerformanceActionActionAr = x.Tasks
                    .Where(t => t.RequestPendingOn.PendingOnCode == PendingOn.EMSGMTalentManagementAndPerformance && t.IsCompleted)
                    .OrderByDescending(t => t.CreatedDate).FirstOrDefault().TakenAction.LabelAr,
                gMOfTalentPerformanceActionActionEn = x.Tasks
                    .Where(t => t.RequestPendingOn.PendingOnCode == PendingOn.EMSGMTalentManagementAndPerformance && t.IsCompleted)
                    .OrderByDescending(t => t.CreatedDate).FirstOrDefault().TakenAction.LabelEn,
                gMOfTalentPerformanceActionActionNote = x.Tasks
                    .Where(t => t.RequestPendingOn.PendingOnCode == PendingOn.EMSGMTalentManagementAndPerformance && t.IsCompleted)
                    .FirstOrDefault().Comment,
                gMOfTalentPerformanceActionActionDate = x.Tasks
                    .Where(t => t.RequestPendingOn.PendingOnCode == PendingOn.EMSGMTalentManagementAndPerformance && t.IsCompleted)
                    .FirstOrDefault().CreatedDate,
                // 10 

            });


            // 
            return GetResponse(Mapping.ToList());
        }
    }
}

using AutoMapper;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using MoreLinq;
using Newtonsoft.Json;
using SelfService.Domain.Abstraction;
using SelfService.Domain.DTO;
using SelfService.Domain.DTO.JobApplication;
using SelfService.Domain.DTO.UserDetails;
using SelfService.Domain.Enum;
using SelfService.Domain.IntegrationUrls;
using SelfService.Domain.Lookup.EMS;
using SelfService.Entities.Entities;
using SelfService.Integration.Repositories.EMSRepository;
using SelfService.Integration.Repositories.EMSRepository.Dtos.Body;
using SelfService.Integration.Repositories.ExchangeServerRepository;
using SelfService.Integration.Repositories.ExchangeServerRepository.Dtos;
using SelfService.Integration.Repositories.FileRepository;
using SelfService.Services.Common.Dtos;
using SelfService.Services.InternalServices.TasksInternalService;
using SelfService.Services.Services.JobApplication.Dto;
using SelfService.Services.Services.JobApplication.Dto.Interview;
using SelfService.Services.Services.UserServices;
using ServiceStack;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Youxel.BaseServices;
using Youxel.BaseServices.Models;
using Youxel.Dtos;
using Youxel.EntityFramework;
using Youxel.Exceptions;
using Youxel.Helpers.Regex;
using Task = SelfService.Entities.Entities.Task;


namespace SelfService.Services.Services.JobApplication
{
    public class JobApplicationService : ServiceResponse, IJobApplicationService
    {
        private readonly IUserCacheService _userCacheService;
        private readonly IEMSRepository _emsRepository;
        private readonly MicroServicesUrls _microServicesUrls;
        private readonly ITaskRepository _taskRepository;
        private readonly IJobApplicationAssessmentResultRepository _jobApplicationAssessmentResultRepository;
        private readonly IJobApplicationRepository _jobApplicationRepository;
        private readonly ITasksInternalService _tasksInternalService;
        private readonly IJobApplicationInterviewQuestionsResultRepository _jobApplicationInterviewQuestionsResultRepository;
        private readonly IJobVacancyRepository _jobVacancyRepository;
        private readonly IPendingOnRepository _pendingOnRepository;
        private readonly IEmployeeProfileRepository _employeeProfileRepository;
        private readonly IJobApplicationInterviewRepository _jobApplicationInterviewRepository;
        private readonly IGeneralSettingsConfigRepository _generalSettingsConfigRepository;
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        private readonly Language _language;
        private readonly IEmployeesJobVacanciesRepository _employeesJobVacanciesRepository;
        private readonly IFileRepository _fileRepository;
        private readonly IRepository<TaskAction> _taskActionRepository;
        private readonly IExchangeServerRepository _exchangeServerRepository;
        private readonly IConfiguration _configuration;
        private readonly IIRequestRepository _requestRepository;
        private readonly ILogger _logger;


        public JobApplicationService(IUserCacheService userCacheService, IEMSRepository emsRepository, MicroServicesUrls microServicesUrls, ITaskRepository taskRepository, IJobApplicationAssessmentResultRepository jobApplicationAssessmentResultRepository,
            IJobApplicationRepository jobApplicationRepository, ITasksInternalService tasksInternalService, IJobApplicationInterviewQuestionsResultRepository jobApplicationInterviewQuestionsResultRepository,
            IGeneralSettingsConfigRepository generalSettingsConfigRepository, IUnitOfWork unitOfWork, IMapper mapper, IEmployeesJobVacanciesRepository employeesJobVacanciesRepository, IFileRepository fileRepository,
            IEmployeeProfileRepository employeeProfileRepository, IJobApplicationInterviewRepository jobApplicationInterviewRepository, IJobVacancyRepository jobVacancyRepository, IPendingOnRepository pendingOnRepository,
            IExchangeServerRepository exchangeServerRepository, IConfiguration configuration,
            ILogger<JobApplicationService> logger,
            IIRequestRepository requestRepository)
        {
            _userCacheService = userCacheService;
            _emsRepository = emsRepository;
            _microServicesUrls = microServicesUrls;
            _taskRepository = taskRepository;
            _jobApplicationAssessmentResultRepository = jobApplicationAssessmentResultRepository;
            _jobApplicationRepository = jobApplicationRepository;
            _tasksInternalService = tasksInternalService;
            _jobApplicationInterviewQuestionsResultRepository = jobApplicationInterviewQuestionsResultRepository;
            _jobVacancyRepository = jobVacancyRepository;
            _pendingOnRepository = pendingOnRepository;
            _employeeProfileRepository = employeeProfileRepository;
            _jobApplicationInterviewRepository = jobApplicationInterviewRepository;
            _generalSettingsConfigRepository = generalSettingsConfigRepository;
            _unitOfWork = unitOfWork;
            _mapper = mapper;
            _language = Thread.CurrentThread.CurrentCulture.TwoLetterISOLanguageName == "en"
             ? Language.En
             : Language.Ar;
            _employeesJobVacanciesRepository = employeesJobVacanciesRepository;
            _fileRepository = fileRepository;
            _taskActionRepository = unitOfWork.GetRepository<IRepository<TaskAction>>();
            _exchangeServerRepository = exchangeServerRepository;
            _configuration = configuration;
            _requestRepository = requestRepository;
            _logger = logger;
        }

        /// <summary>
        /// Validation for applying to job vacancy:-
        ///     1- If candidate has less than 1 year of experience in current position, he isn’t illegible to apply.
        ///     2-A candidate can apply per year for only a defined number of applications, which is configured by the HR Admin.
        ///     3-A candidate can apply at the same time for only a defined number of applications, which is configured by the HR Admin.
        ///     4-A candidate shall not be able to apply for the same job more than once.
        /// </summary>
        /// <param name="jobVacancyId"></param>
        /// <param name="userEmail"></param>
        /// <param name="languageCode"></param>
        /// <returns></returns>
        public async Task<ServiceOutput> IsAvailableForApplyingToVacancy(Guid jobVacancyId, string userEmail, Language languageCode)
        {
            var userId = Regex.GetUserId(userEmail).ToLower();
            var employeeProfile = await _employeeProfileRepository.GetAsync(e => e.EmployeeEmail == userEmail);
            if (employeeProfile == null)
                return GetResponse(null, "ERR_EMS_Internal_42", false);

            int days = Math.Abs((DateTime.Now - employeeProfile.PositionStartDate).Days);
            double years = days / 365.25;
            if (years < 1)
                return GetResponse(null, "ERR_EMS_Internal_45", false);

            var jobApplications = await _jobApplicationRepository.GetAllAsync(j => j.CreatedByUserId.ToLower() == userId);
            if (!jobApplications.Any())
                return GetResponse(true);

            var settingsConfiguration = await _generalSettingsConfigRepository.GetAsync(s => s.IsDeleted == false);
            if (settingsConfiguration == null)
                return GetResponse(null, "ERR_INT_01", false);

            var applicationsInLastYear = jobApplications.Where(j => j.CreatedDate > DateTime.Now.AddYears(-1));
            if (applicationsInLastYear.Count() >= settingsConfiguration.AllowedNumOfJobApplication)
                return GetResponse(null, "ERR_EMS_Internal_43", false);

            var openApplications = jobApplications.Where(j => j.RequestStatusId == (int)Domain.Enum.Status.InProgress);
            if (openApplications.Count() >= settingsConfiguration.NumOfActiveApplicationAtTime)
                return GetResponse(null, "ERR_EMS_Internal_44", false);

            var applicationInSameJobVacancy = jobApplications.FirstOrDefault(j => j.JobVacancyId == jobVacancyId);
            if (applicationInSameJobVacancy != null)
                return GetResponse(null, "ERR_EMS_Internal_46", false);

            #region experienceYearNo
            //var userDetails = await _userCacheService.RestoreUserFromCache(userEmail, languageCode);
            //if (userDetails == null)
            //    return GetResponse(null, "ERR_EMS_Internal_42", false);
            //var employeeInfo = await _emsRepository.GetEmployeeInfoById(userDetails.PersonId);
            //if (employeeInfo == null)
            //    return GetResponse(null, "ERR_EMS_Internal_42", false);

            //var hiringDate = Convert.ToDateTime(employeeInfo.HiringDate);
            //var experienceYearNo = DateTime.Now.Year - hiringDate.Year;
            //if (experienceYearNo < 1)
            //    return GetResponse(null, "ERR_EMS_Internal_45", false);
            #endregion

            return GetResponse(true);
        }

        /// <summary>
        /// Get Job Application and 
        /// Update scoring Engine and tie scoring and special scoring
        /// 
        /// </summary>
        /// <returns></returns>
        public async Task<ServiceOutput> UpdateJobApplicationScoringEngine(UpdateScoringEngineDTO Dto)
        {
            var Application = await _jobApplicationRepository.FirstOrDefaultAsync(x => x.RequestOrder == Dto.requestId);

            if (Application == null) throw new YouxelException("Job Application  Not Found!");

            Application.TieBreakScoring = Dto.tieBreakScore;
            Application.SpecialCaseScoring = Dto.specialCaseScore;
            Application.InternalJobScoring = Dto.internalJobScore;
            //Application.InterviewResult = Dto.interviewScore;
            //Application.AssessmentResult = Dto.assessmentScore;


            _jobApplicationRepository.Update(Application);
            var affectedRows = await _unitOfWork.CommitAsync();

            if (affectedRows <= 0)
                throw new Exception("Error Update Job Application Request");

            return GetResponse(true);
        }

        public async Task<ServiceOutput> GetEmployeeApplicationJobVacancies(EmployeeAppJobVacencyFilterRequest filter, string userEmail)
        {
            var MyJobdata = new List<EmployeeAppJobVacancyListDto>();
            var MyJob = await _jobApplicationRepository.FindPagedAsync(x => (filter.ApplicationDateFrom == null || (x.Request != null && x.Request.CreatedDate.Date >= filter.ApplicationDateFrom.Value.Date)) &&
            (filter.ApplicationDateTo == null || (x.Request != null && x.Request.CreatedDate.Date <= filter.ApplicationDateTo.Value.Date)) &&
            (filter.Department == null || !filter.Department.Any() || filter.Department.Select(x => x.Id).Contains(x.JobVacancy.DepartmentCode)) &&
            (filter.JobTitleList == null || !filter.JobTitleList.Any() || filter.JobTitleList.Select(x => x.Id).Contains(x.JobVacancy.Code)) &&
            (filter.RequestStatusId == null || filter.RequestStatusId == (x.RequestStatusId)) &&
             (x.RequestId != null && x.Request.CreatedByEmail == userEmail),
            include:
            src => src.Include(ta => ta.Request)
            .Include(ta => ta.RequestStatus)
            .Include(ta => ta.JobVacancy),
            skip: (int)filter.Skip, take: (int)filter.Take);

            MyJobdata = _mapper.Map<List<SelfService.Entities.Entities.JobApplication>, List<EmployeeAppJobVacancyListDto>>(MyJob.Item2.ToList());

            if (MyJobdata == null)
                return GetResponse(null, null, false);

            return GetResponse(new { count = MyJob.Item1, jobData = MyJobdata });
        }

        public async Task<ServiceOutput> GetJobVacancyApplicationsForRecruiterScreening(JobVacancyApplicationsForRecruiterScreeningFilterDto filter, string userEmail)
        {
            var (totalCount, jobApplications) = await _jobApplicationRepository.GetEmployeeApplicationJobVacanciesForRecruiterScreening(filter);

            var data = _mapper.Map<List<JobVacancyApplicationsForRecruiterScreeningResponse>>(jobApplications);
            if (!data.Any())
                return GetResponse(null);

            //display tie breake score if two or more applications equal in total score
            var applicationsInSameTotalScore = data.Where(a => data.Exists(b => b.TotalScore == a.TotalScore && b.Id != a.Id));
            var result = data.Except(applicationsInSameTotalScore);
            result.ToList().ForEach(a => a.TieBreakScoring = null);

            var employeeProfileIds = jobApplications.Select(a => a.EmployeeProfileId);
            var employeesJobVacancies = await _employeesJobVacanciesRepository.FindAllAsync(ev => ev.JobVacancyId == jobApplications.First().JobVacancyId && employeeProfileIds.Contains(ev.EmployeeId));
            var tasks = await GetUserTasksPerApplications(userEmail, jobApplications.ToList());
            foreach (var jobApp in jobApplications)
            {
                var application = data.FirstOrDefault(a => a.Id == jobApp.Id);
                application.IsMatch = (employeesJobVacancies.FirstOrDefault(ev => ev.EmployeeId == jobApp?.EmployeeProfileId))?.IsMatching;
                application.BpmTaskId = (tasks.FirstOrDefault(a => a.RequestId == jobApp.RequestId))?.BpmTaskId;
                application.IsOwner = (tasks.FirstOrDefault(a => a.RequestId == jobApp.RequestId))?.IsOwner;
            }

            totalCount -= data.Count(a => a.BpmTaskId == null);
            data.RemoveAll(a => a.BpmTaskId == null);
            return GetPaginatedResponse(data, totalCount, totalCount / filter.Take);
        }

        public async Task<ServiceOutput> GetLocationsByJobVacancy(string jobVacancyRequestOrder)
        {
            var applications = await _jobApplicationRepository.GetAllAsync(c => c.JobVacancyRequestOrder == jobVacancyRequestOrder);
            if (!applications.Any())
                return GetResponse(null);

            var applicationsBasedOnLocation = applications.GroupBy(a => a.LocationId).Select(a => a.FirstOrDefault());
            var data = applicationsBasedOnLocation.Select(a => new DropDownDto
            {
                Id = a.LocationId,
                Name = _language == Language.En ? a.LocationEn : a.LocationAr
            });

            return GetResponse(data);
        }

        public async Task<ServiceOutput> GetJobTitlesByJobVacancy(string jobVacancyRequestOrder)
        {
            var applications = await _jobApplicationRepository.GetAllAsync(c => c.JobVacancyRequestOrder == jobVacancyRequestOrder);
            if (!applications.Any())
                return GetResponse(null);

            var applicationsBasedOnJobCode = applications.GroupBy(a => a.JobCode).Select(a => a.FirstOrDefault());
            var data = applicationsBasedOnJobCode.Select(a => new DropDownDto
            {
                Id = a.JobCode,
                Name = _language == Language.En ? a.JobTitleEn : a.JobTitleAr
            });

            return GetResponse(data);
        }

        public async Task<ServiceOutput> GetUnselectedTheHighestScoreApplicationsFromRecruiter(SelectedJobApplicationsFromRecruiterDto selectedApplications)
        {
            if (!selectedApplications.ApplicationIds.Any())
                return GetResponse(null, null, false);

            var jobApplications = await _jobApplicationRepository.FindAllAsync(c => c.JobVacancyRequestOrder == selectedApplications.JobVacancyRequestOrder
                && c.IsRecruiterSelected != true && !c.IsWithdrawal && c.RequestStatusId != (int)SelfService.Domain.Enum.Status.Rejected && c.IsClear != false);
            if (!jobApplications.Any())
                return GetResponse(null, null, false);

            var jobAppsOrderdByScore = jobApplications.OrderByDescending(a => a.InternalJobScoring + a.SpecialCaseScoring).ThenByDescending(a => a.TieBreakScoring).ToList();
            var selectedApps = jobAppsOrderdByScore.Where(a => selectedApplications.ApplicationIds.Contains(a.Id)).ToList();
            // get the index of the last application selected
            int theLastSelectedAppIndex = jobAppsOrderdByScore.FindIndex(a => a.Id == selectedApps.LastOrDefault().Id);
            // get the applications that its index smaller than the last selected application index &&
            // not selected from recruiter
            var unSelectedApps = jobAppsOrderdByScore.Where(app =>
                    jobAppsOrderdByScore.IndexOf(app) < theLastSelectedAppIndex &&
                    !selectedApps.Contains(app)).ToList();

            if (!unSelectedApps.Any())
                return GetResponse(null, null, false);

            var data = _mapper.Map<List<GetUnselectedTheHighestScoreApplicationsFromRecruiterDto>>(unSelectedApps);
            var employeesJobVacancies = await _employeesJobVacanciesRepository.FindAllAsync(ev => ev.JobVacancyId == jobApplications.First().JobVacancyId);
            foreach (var empJobApp in data)
            {
                var unSelectedApp = unSelectedApps.FirstOrDefault(a => a.Id == empJobApp.Id);
                empJobApp.IsMatching = (employeesJobVacancies.FirstOrDefault(ev => ev.EmployeeId == unSelectedApp?.EmployeeProfileId))?.IsMatching;
            }

            return GetResponse(data);
        }

        public async Task<ServiceOutput> UpdateApplicationsAfterRecruiterScreening(SelectedAndUnselectedJobApplicationsFromRecruiterDto dto)
        {
            var jobVacancy = await _jobVacancyRepository.GetAsync(j => j.RequestOrder == dto.JobVacancyRequestOrder);
            if (jobVacancy == null)
                return GetResponse(null, "ERR_EMS_Internal_42", false);
            jobVacancy.RecruiterMode = Entities.Enum.RecruiterMode.SettingInterview;
            await _jobVacancyRepository.UpdateAsync(jobVacancy);

            await _jobApplicationRepository.UpdateApplicationsAfterRecruiterScreening(dto);
            var affectedRows = await _unitOfWork.CommitAsync();
            if (affectedRows <= 0)
                throw new YouxelException("Error Update Applications");

            //remove send back action after recruiter screening
            var task = await _taskRepository.FirstOrDefaultAsync(x => x.BpmTaskId == dto.BpmTaskId);
            if (task != null)
            {
                var taskaction = await _taskActionRepository.FirstOrDefaultAsync(a => a.TaskId == task.Id && a.Action.ActionCode == Domain.Enum.Action.SendBack, null, src => src.Include(ta => ta.Action));
                if (taskaction != null)
                {
                    _taskActionRepository.Delete(taskaction);
                    await _unitOfWork.CommitAsync();
                }
            }

            return GetResponse(true);
        }

        public async Task<ServiceOutput> GetJobApplication(Guid id)
        {
            var application = await _jobApplicationRepository.FirstOrDefaultAsync(a => a.Id == id, null,
                src => src.Include(s => s.RelativesDeclarations).Include(r => r.EmployeeProfile));
            if (application == null)
                return GetResponse(null, null, false);

            var data = _mapper.Map<GetJobApplicationDto>(application);
            data.Photo = _microServicesUrls.GetUserImageByMail + "/?userMail=" + data.Email;
            await GetAttachmentTokens(data.Attachments);
            return GetResponse(data);
        }

        public async Task<ServiceOutput> GetJobVacancyApplicationsForRecruiterSettingInterview(JobVacancyApplicationsForRecruiterSettingInterviewFilterDto filter, string userEmail)
        {
            var jobApplications = await _jobApplicationRepository.GetEmployeeApplicationJobVacanciesForRecruiterSettingInterview(filter);
            if (!jobApplications.Any())
                return GetResponse(null);

            var jobApplicationsTaken = jobApplications.Skip(filter.Skip).Take(filter.Take);
            var data = _mapper.Map<List<JobVacancyApplicationsForRecruiterSettingInterview>>(jobApplicationsTaken);
            var tasks = await GetUserTasksPerApplications(userEmail, jobApplicationsTaken.ToList());
            foreach (var jobApp in jobApplicationsTaken)
            {
                var application = data.FirstOrDefault(a => a.Id == jobApp.Id);
                application.InterviewDate = jobApp.JobApplicationInterview != null ? jobApp?.JobApplicationInterview?.Date.Date + jobApp?.JobApplicationInterview?.FromTime : null;
                application.IsMatch = (jobApp.JobVacancy?.EmployeesJobVacancies?.FirstOrDefault(ev => ev.EmployeeId == jobApp?.EmployeeProfileId))?.IsMatching;
                application.BpmTaskId = (tasks.FirstOrDefault(a => a.RequestId == jobApp.RequestId))?.BpmTaskId;
                application.IsOwner = (tasks.FirstOrDefault(a => a.RequestId == jobApp.RequestId))?.IsOwner;
            }

            bool canRecruiterApprove = true;
            if (jobApplications.First().JobVacancy?.Interview == true && jobApplications.First().JobVacancy?.Assessment == true)
                canRecruiterApprove = jobApplications.All(a => a.InterviewResult != null && a.AssessmentResult != null);
            else if (jobApplications.First().JobVacancy?.Interview == true)
                canRecruiterApprove = jobApplications.All(a => a.InterviewResult != null);
            else if (jobApplications.First().JobVacancy?.Assessment == true)
                canRecruiterApprove = jobApplications.All(a => a.AssessmentResult != null);

            var responseData = new JobVacancyApplicationsForRecruiterSettingInterviewResponse
            {
                HasJobVacancyInterview = jobApplications.First().JobVacancy?.Interview,
                HasJobVacancyAssessment = jobApplications.First().JobVacancy?.Assessment,
                CanRecruiterApprove = canRecruiterApprove,
                JobVacancyApplicationsForRecruiterSettingInterview = data
            };

            return GetPaginatedResponse(responseData, jobApplications.Count(), jobApplications.Count() / filter.Take);
        }

        public async Task<ServiceOutput> GetJobVacancyApplicationsForHiringManager(string jobVacancyRequestOrder, string userEmail)
        {
            var jobApplications = await _jobApplicationRepository.GetjobVacancyApplicationsOrderByNewRank(jobVacancyRequestOrder);
            if (!jobApplications.Any())
                return GetResponse(null, null, false);

            var data = _mapper.Map<List<GetJobApplicationForHiringManager>>(jobApplications);
            foreach (var jobApp in jobApplications)
            {
                var application = data.FirstOrDefault(a => a.Id == jobApp.Id);
                application.IsMatch = (jobApp.JobVacancy?.EmployeesJobVacancies?.FirstOrDefault(ev => ev.EmployeeId == jobApp?.EmployeeProfileId))?.IsMatching;
            }
            return GetResponse(data);
        }
        public async Task<ServiceOutput> UpdateJobApplicationRank(UpdateJobApplicationRankDto dto)
        {
            var jobApplication = await _jobApplicationRepository.FirstOrDefaultAsync(a => a.Id == dto.Id);
            if (jobApplication == null)
                return GetResponse(null, "ERR_Internal_23", false);

            if (jobApplication.NewRank == dto.NewRank)
                return GetResponse(null, "ERR_Internal_23", false);

            var jobApps = await _jobApplicationRepository.GetAllAsync(a => a.JobVacancyRequestOrder == jobApplication.JobVacancyRequestOrder
                    && a.IsRecruiterSelected == true && !a.IsWithdrawal && a.RequestStatusId != (int)Domain.Enum.Status.Rejected && a.IsClear != false);

            jobApps.OrderByDescending(a => a.NewRank);

            if (jobApplication.NewRank < dto.NewRank) // 1 --> 3
            {
                jobApps = jobApps.Where(a => a.NewRank >= jobApplication.NewRank && a.NewRank <= dto.NewRank);
                foreach (var app in jobApps)
                    if (app.Id == dto.Id)
                        app.NewRank = dto.NewRank;
                    else
                        app.NewRank = --app.NewRank;
            }
            else if (jobApplication.NewRank > dto.NewRank) // 3 --> 1
            {
                jobApps = jobApps.Where(a => a.NewRank <= jobApplication.NewRank && a.NewRank >= dto.NewRank);
                foreach (var app in jobApps)
                    if (app.Id == dto.Id)
                        app.NewRank = dto.NewRank;
                    else
                        app.NewRank = ++app.NewRank;
            }

            jobApps.FirstOrDefault(a => a.Id == dto.Id).ReasonForChangingRank = dto.ReasonForChangingRank;
            _jobApplicationRepository.UpdateRange(jobApps);
            var affectedRows = await _unitOfWork.CommitAsync();
            if (affectedRows <= 0)
                return GetResponse(null, "ERR_Internal_23", false);

            return GetResponse(true, "SUCCESS_15", true);
        }
        public async Task<ServiceOutput> RejectJobApplication(RejectJobApplicationDto dto, string userEmail, Language languageCode)
        {
            var jobApplication = await _jobApplicationRepository.GetAsync(a => a.Id == dto.Id);
            if (jobApplication == null)
                return GetResponse(null, "ERR_Internal_23", false);

            // call bpm to reject application
            var rejectJobApplicationBody = new RejectJobApplicationBody
            {
                ApplicationRequestOrder = jobApplication.RequestOrder,
                RejectionReason = dto.RejectionReason,
                VacancyRequestOrder = jobApplication.JobVacancyRequestOrder
            };
            var bpmResult = await _emsRepository.RejectJobApplication(rejectJobApplicationBody);
            if (!bpmResult) throw new YouxelException("Bpm-Error : Error Reject Application In Bpm");

            jobApplication.RequestStatusId = (int)Domain.Enum.Status.Rejected;
            jobApplication.RejectionReason = dto.RejectionReason;

            // update rank 
            var jobApps = await _jobApplicationRepository.GetAllAsync(a => a.JobVacancyRequestOrder == jobApplication.JobVacancyRequestOrder
                    && a.IsRecruiterSelected == true && !a.IsWithdrawal && a.RequestStatusId != (int)Domain.Enum.Status.Rejected && a.IsClear != false
                    && a.NewRank > jobApplication.NewRank);
            if (jobApps.Any())
            {
                jobApps.OrderByDescending(a => a.NewRank);
                jobApps.ForEach(a => a.NewRank = --a.NewRank);
                _jobApplicationRepository.UpdateRange(jobApps);
            }

            var employeeData = await GetEmployeeData(userEmail, languageCode);

            jobApplication.NewRank = null;
            jobApplication.RejectedByNameEn = employeeData?.CreatedByNameEn;
            jobApplication.RejectedByNameAr = employeeData?.CreatedByNameAr;

            var hiringMnagerPendingOn = await _pendingOnRepository.GetAsync(p => p.PendingOnCode == PendingOn.HiringManager);
            jobApplication.RequestPendingOnId = hiringMnagerPendingOn?.Id;
            await _jobApplicationRepository.UpdateAsync(jobApplication);
            var affectedRows = await _unitOfWork.CommitAsync();
            if (affectedRows <= 0)
                return GetResponse(null, "ERR_Internal_23", false);

            return GetResponse(true);
        }
        public async Task<ServiceOutput> GetJobApplicationByRequestOrder(string requestOrder)
        {
            var jobApplication = await _jobApplicationRepository.FirstOrDefaultAsync(a => a.RequestOrder == requestOrder, null,
                            src => src.Include(s => s.JobApplicationInterview));
            if (jobApplication == null)
                throw new YouxelException("Job Application Not Found!");

            var data = _mapper.Map<GetJobApplicationInfoDto>(jobApplication);
            return GetResponse(data);
        }
        /// <summary>
        /// Get First Candidates
        /// </summary>
        /// <param name="jobVacancyRequestOrder"></param>
        /// <returns></returns>
        /// <exception cref="YouxelException"></exception>
        public async Task<ServiceOutput> GetFirstApplication(string jobVacancyRequestOrder)
        {
            var jobApplication = await _jobApplicationRepository.GetFirstJobApplication(jobVacancyRequestOrder);
            if (jobApplication == null)
                throw new YouxelException("Job Application Not Found!");

            var data = _mapper.Map<GetFirstJobApplicationDto>(jobApplication);
            return GetResponse(data);
        }
        /// <summary>
        /// Get Other Candidates (without the first)
        /// </summary>
        /// <param name="jobVacancyRequestOrder"></param>
        /// <returns></returns>
        public async Task<ServiceOutput> GetOtherApplications(string jobVacancyRequestOrder)
        {
            var jobApplications = await _jobApplicationRepository.GetjobVacancyApplicationsOrderByNewRank(jobVacancyRequestOrder);
            if (jobApplications?.Count() <= 1)
                return GetResponse(null);

            jobApplications.RemoveAt(0);
            var data = _mapper.Map<List<GetOtherJobApplicationsDto>>(jobApplications);
            foreach (var jobApp in jobApplications)
            {
                var application = data.FirstOrDefault(a => a.Id == jobApp.Id);
                application.IsMatch = (jobApp.JobVacancy?.EmployeesJobVacancies?.FirstOrDefault(ev => ev.EmployeeId == jobApp?.EmployeeProfileId))?.IsMatching;
            }
            return GetResponse(data);
        }
        public async Task<ServiceOutput> AddSecurityForm(AddSecurityFormDto dto)
        {
            var jobApplication = await _jobApplicationRepository.GetFirstJobApplication(dto.JobVacancyRequestOrder);
            if (jobApplication == null)
                throw new YouxelException("Job Application Not Found!");

            jobApplication.SecurityForm = dto.SecurityForm;
            await _jobApplicationRepository.UpdateAsync(jobApplication);
            var affectedRows = await _unitOfWork.CommitAsync();
            if (affectedRows <= 0)
                return GetResponse(null, "ERR_Internal_23", false);

            return GetResponse(true, "SUCCESS_15", true);
        }
        public async Task<ServiceOutput> GetSecurityForm(string jobVacancyRequestOrder)
        {
            var jobApplication = await _jobApplicationRepository.GetFirstJobApplication(jobVacancyRequestOrder);
            if (jobApplication == null)
                throw new YouxelException("Job Application Not Found!");

            return GetResponse(jobApplication.SecurityForm);
        }

        #region JobApplicationInterview
        public async Task<ServiceOutput> AddJobApplicationInterview(AddJobApplicationInterviewDto dto)
        {
            try
            {
                var jobApplicationInterview = await _jobApplicationInterviewRepository.GetAsync(a => a.JobApplicationId == dto.JobApplicationId);
                if (jobApplicationInterview != null)
                    return GetResponse(null, "ERR_Internal_23", false);

                var data = _mapper.Map<JobApplicationInterview>(dto);
                jobApplicationInterview = await _jobApplicationInterviewRepository.AddAsync(data);

                var affectedRows = await _unitOfWork.CommitAsync();
                if (affectedRows <= 0)
                    return GetResponse(null, "ERR_Internal_23", false);

                var jobApplication = await _jobApplicationRepository.FirstOrDefaultAsync(x => x.Id == dto.JobApplicationId,
                    include: src => src.Include(a => a.Request).Include(a => a.JobVacancy));

                var interviewPanelEmails = jobApplication.JobVacancy.InterviewPanel.Split(",").ToList();
                var hrbpEmail = jobApplication.JobVacancy.HRBPEmail;
                if (!hrbpEmail.Contains("@"))
                    hrbpEmail = hrbpEmail + _configuration["MailDomainName"];
                var applicantEmail = jobApplication.Request.CreatedByEmail;

                var emails = new List<string>();
                emails.AddRange(interviewPanelEmails);
                emails.Add(hrbpEmail);
                emails.Add(applicantEmail);

                var subtract = dto.ToTime.Subtract(dto.FromTime);
                var lis = new List<string>();

                var emailSettings = new SendMailDto
                {
                    RequiredAttendees = emails,
                    Period = Convert.ToInt16(subtract.TotalHours),
                    StartDate = dto.Date.Add(dto.FromTime),
                    EndDate = dto.Date.Add(dto.ToTime),
                    Subject = $"Interview invitation with {jobApplication.CreatedByNameEn}",
                    Location = "Online",
                    OptionalAttendees = lis,
                    Body = dto.Description + "<br>" + dto.WebexLink,
                    WebexLink = dto.WebexLink
                };

                var meetingId = await _exchangeServerRepository.SendMailAsync(emailSettings);
                if (meetingId is null)
                    return GetResponse(null, "ERR_EMS_Internal_Job_App_Add_Interview", false);

                jobApplicationInterview.MeetingId = meetingId;
                await _jobApplicationInterviewRepository.UpdateAsync(jobApplicationInterview);
                affectedRows = await _unitOfWork.CommitAsync();
                if (affectedRows <= 0)
                    return GetResponse(null, "ERR_Internal_23", false);

                return GetResponse(true, "SUCCESS_15", true);
            }
            catch (Exception ex)
            {
                var emsRunTimeObject = new EMSLoggerModel();
                emsRunTimeObject.Model = dto;
                emsRunTimeObject.Exception = ex;

                _logger.LogError("EMS Log Error Add interview, BPM Integration " + JsonConvert.SerializeObject(emsRunTimeObject));
                return GetResponse(null, "ERR_Internal_23", false);
            }

        }
        public async Task<ServiceOutput> EditJobApplicationInterview(EditJobApplicationInterviewDto dto)
        {
            try
            {
                var jobApplicationInterview = await _jobApplicationInterviewRepository.GetAsync(a => a.JobApplicationId == dto.JobApplicationId);
                if (jobApplicationInterview == null)
                    return GetResponse(null, "ERR_Internal_23", false);

                var data = _mapper.Map<JobApplicationInterview>(dto);
                data.Id = jobApplicationInterview.Id;
                await _jobApplicationInterviewRepository.UpdateAsync(data);

                var affectedRows = await _unitOfWork.CommitAsync();
                if (affectedRows <= 0)
                    return GetResponse(null, "ERR_Internal_23", false);

                var subtract = dto.ToTime.Subtract(dto.FromTime);
                var emailSettings = new SendMailDto
                {
                    Period = Convert.ToInt16(subtract.TotalHours),
                    StartDate = dto.Date.Add(dto.FromTime),
                    EndDate = dto.Date.Add(dto.ToTime),
                    Location = "Online",
                    Body = dto.Description + "<br>" + dto.WebexLink,
                    WebexLink = dto.WebexLink
                };

                var meetingId = await _exchangeServerRepository.ReSendMailAsync(emailSettings, jobApplicationInterview.MeetingId);
                if (meetingId is null)
                    return GetResponse(null, "ERR_EMS_Internal_Job_App_Update_Interview", false);

                return GetResponse(true, "SUCCESS_15", true);
            }
            catch (Exception ex)
            {
                var emsRunTimeObject = new EMSLoggerModel();
                emsRunTimeObject.Model = dto;
                emsRunTimeObject.Exception = ex;

                _logger.LogError("EMS Log Error Add interview, BPM Integration " + JsonConvert.SerializeObject(emsRunTimeObject));
                return GetResponse(null, "ERR_Internal_23", false);
            }
        }
        public async Task<ServiceOutput> GetJobApplicationInterview(Guid jobApplicationId)
        {
            var jobApplicationInterview = await _jobApplicationInterviewRepository.GetAsync(a => a.JobApplicationId == jobApplicationId);
            if (jobApplicationInterview == null)
                return GetResponse(null, "ERR_Internal_23", false);

            var data = _mapper.Map<GetJobApplicationInterviewDto>(jobApplicationInterview);
            return GetResponse(data);
        }
        public async Task<ServiceOutput> AddJobApplicationInterviewQuestionsResult(AddJobApplicationInterviewQuestionsResultDto dto, string userEmail, Language languageCode)
        {
            var createdUserDetails = await _userCacheService.RestoreUserFromCache(userEmail, languageCode);
            if (createdUserDetails == null) { throw new Exception("Requester user is not found"); }

            var application = await _jobApplicationRepository.GetAsync(a => a.RequestOrder == dto.RequestOrder);
            if (application == null)
                return GetResponse(null, "ERR_Internal_23", false);

            var interviewResult = _mapper.Map<JobApplicationInterviewQuestionsResult>(dto);
            interviewResult.JobApplicationId = application.Id;
            interviewResult.CreatedByUserId = Regex.GetUserId(userEmail);
            interviewResult.CreatedByNameEn = createdUserDetails.NameEn;
            interviewResult.CreatedByNameAr = createdUserDetails.GivenName;
            interviewResult.CreatedDate = DateTime.Now;

            await _jobApplicationInterviewQuestionsResultRepository.AddAsync(interviewResult);
            var affectedRows = await _unitOfWork.CommitAsync();
            if (affectedRows <= 0)
                return GetResponse(null, "ERR_Internal_23", false);

            await UpdateInterviewResult(application.Id);
            return GetResponse(true, "SUCCESS_15", true);
        }
        public async Task<ServiceOutput> AddJobApplicationAssessmentResult(AddAssessmentResultDto dto, string userEmail, Language languageCode)
        {
            var createdUserDetails = await _userCacheService.RestoreUserFromCache(userEmail, languageCode);
            if (createdUserDetails == null) { throw new Exception("Requester user is not found"); }

            var application = await _jobApplicationRepository.GetAsync(a => a.RequestOrder == dto.RequestOrder);
            if (application == null)
                return GetResponse(null, "ERR_Internal_23", false);

            var assessmentResult = _mapper.Map<JobApplicationAssessmentResult>(dto);
            assessmentResult.JobApplicationId = application.Id;
            assessmentResult.CreatedByUserId = Regex.GetUserId(userEmail);
            assessmentResult.CreatedByNameEn = createdUserDetails.NameEn;
            assessmentResult.CreatedByNameAr = createdUserDetails.GivenName;
            assessmentResult.CreatedDate = DateTime.Now;

            await _jobApplicationAssessmentResultRepository.AddAsync(assessmentResult);
            var affectedRows = await _unitOfWork.CommitAsync();
            if (affectedRows <= 0)
                return GetResponse(null, "ERR_Internal_23", false);

            await UpdateAssessmentResult(application.Id);
            return GetResponse(true, "SUCCESS_15", true);
        }
        public async Task<ServiceOutput> GetJobApplicationInterviewAndAssessmentResults(Guid id)
        {
            var application = await _jobApplicationRepository.GetInterviewAndAssessmentResults(id);
            if (application == null)
                return GetResponse(null, "ERR_Internal_23", false);
            var data = _mapper.Map<GetJobApplicationInterviewAndAssessmentResultDto>(application);
            data.IsMatch = application.JobVacancy?.EmployeesJobVacancies?.FirstOrDefault(ev => ev.EmployeeId == application.EmployeeProfileId)?.IsMatching;
            if (application.JobApplicationAssessmentResults.Any())
            {
                var assessmentsAttachments = application.JobApplicationAssessmentResults.Select(a => a.Attachments);
                if (assessmentsAttachments.Any())
                {
                    data.AssessmentAttachments = new List<AttachmentDto>();
                    foreach (var attchments in assessmentsAttachments)
                    {
                        if (!string.IsNullOrEmpty(attchments))
                        {
                            data.AssessmentAttachments.AddRange(JsonConvert.DeserializeObject<List<AttachmentDto>>(attchments));
                            await GetAttachmentTokens(data.AssessmentAttachments);
                        }
                    }
                }
            }
            if (application.JobApplicationInterviewResults.Any())
            {
                var interviewsQuestionResultDetails = new List<InterviewQuestionResultDetails>();
                var interviewComments = new List<InterviewComment>();
                foreach (var interview in application.JobApplicationInterviewResults)
                {
                    if (string.IsNullOrEmpty(interview.InterviewQuestionsDetails)) continue;
                    var interviewQuestionsResult = JsonConvert.DeserializeObject<List<InterviewQuestionResultDto>>(interview.InterviewQuestionsDetails);
                    foreach (var interviewQuestion in interviewQuestionsResult)
                    {
                        interviewsQuestionResultDetails.Add(new InterviewQuestionResultDetails
                        {
                            Number = interviewQuestion.Number,
                            Question = interviewQuestion.Question,
                            Points = interviewQuestion.Points,
                            IsTechnical = interviewQuestion.IsTechnical,
                            Rate = interviewQuestion.Rate,
                            Note = interviewQuestion.Note,
                            UserId = interview.CreatedByUserId,
                            UserNameAr = interview.CreatedByNameAr,
                            UserNameEn = interview.CreatedByNameEn,
                        });
                    }
                    interviewComments.Add(new InterviewComment
                    {
                        Comment = interview.Comment,
                        UserId = interview.CreatedByUserId,
                        UserNameAr = interview.CreatedByNameAr,
                        UserNameEn = interview.CreatedByNameEn,
                    });
                }

                data.InterviewDetails = new InterviewDetails
                {
                    QuestionResults = interviewsQuestionResultDetails.GroupBy(a => a.Number).Select(i => new GetInterviewQuestionResultDto
                    {
                        Number = i.FirstOrDefault().Number,
                        Question = i.FirstOrDefault().Question,
                        Result = Math.Round(i.Average(c => c.Rate * c.Points), 3),
                        Notes = i.Select(c => new QuestionNote
                        {
                            Note = c.Note,
                            UserId = c.UserId,
                            UserNameEn = c.UserNameEn,
                            UserNameAr = c.UserNameAr,
                        }).ToList(),
                    }).ToList(),
                    Comments = interviewComments
                };
            }
            return GetResponse(data);
        }
        #endregion
        /// <summary>
        /// Export Job Applications (Shortlisted)
        /// There were selected by recruiter
        /// </summary>
        /// <param name="jobVacancyRequestOrder"></param>
        /// <returns></returns>
        public async Task<ServiceOutput> ExportJobApplicantsShortlisted(string jobVacancyRequestOrder)
        {
            var jobApplications = await _jobApplicationRepository.GetjobVacancyApplicationsForExportation(jobVacancyRequestOrder);
            if (!jobApplications.Any())
                return GetResponse(null, "ERR_EMS_Internal_47", false);

            var data = _mapper.Map<List<GetJobApplicationForExportationDto>>(jobApplications);
            return GetResponse(data);
        }

        #region Helper
        private async Task<List<Task>> GetUserTasksPerApplications(string userEmail, List<Entities.Entities.JobApplication> applications)
        {
            var tasks = await _tasksInternalService.GetUserTasks(userEmail);
            var requestIds = applications.Select(a => a.RequestId);
            tasks = tasks.Where(t => requestIds.Contains(t.RequestId));
            return tasks.ToList();
        }
        private async System.Threading.Tasks.Task UpdateInterviewResult(Guid jobApplicationId)
        {
            var jobApplication = await _jobApplicationRepository.FirstOrDefaultAsync(a => a.Id == jobApplicationId, null,
                            src => src.Include(s => s.JobVacancy).ThenInclude(r => r.InterviewAssessmentWeightageConfigurations));
            if (jobApplication == null) return;

            var tasksPendeingOnInterviewPanel = await _taskRepository.FindAllAsync(t => t.RequestId == jobApplication.RequestId &&
                (t.RequestPendingOn.PendingOnCode == PendingOn.InterviewPanel || t.RequestPendingOn.PendingOnCode == PendingOn.EMSHRBusinessPartner), null,
                src => src.Include(ta => ta.RequestPendingOn));

            if (!tasksPendeingOnInterviewPanel.Any()) return;

            var isAllTasksCompleted = tasksPendeingOnInterviewPanel.All(t => t.IsCompleted);
            if (!isAllTasksCompleted) return;

            var interviewsQuestionsResult = await _jobApplicationInterviewQuestionsResultRepository.FindAllAsync(j => j.JobApplicationId == jobApplication.Id);
            var interviewQuestionsResultDtos = new List<InterviewQuestionResultDto>();
            foreach (var interviewQuestions in interviewsQuestionsResult)
            {
                if (string.IsNullOrEmpty(interviewQuestions.InterviewQuestionsDetails)) continue;
                var interviewQuestionsResult = JsonConvert.DeserializeObject<List<InterviewQuestionResultDto>>(interviewQuestions.InterviewQuestionsDetails);
                interviewQuestionsResultDtos.AddRange(interviewQuestionsResult);
            }
            var questionBasedOnNumber = interviewQuestionsResultDtos.GroupBy(i => i.Number).Select(i => new
            {
                AveragePoints = i.Average(c => c.Rate * c.Points),
            });
            var totalPoints = questionBasedOnNumber.Sum(i => i.AveragePoints);

            if (jobApplication.JobVacancy.Assessment != true)
                jobApplication.InterviewResult = totalPoints;
            else
                jobApplication.InterviewResult = totalPoints * (jobApplication.JobVacancy.InterviewAssessmentWeightageConfigurations.PersonalInterviews / 100);

            jobApplication.InterviewResult = Math.Round((double)jobApplication.InterviewResult, 3);
            await _jobApplicationRepository.UpdateAsync(jobApplication);
            await _unitOfWork.CommitAsync();
        }
        private async System.Threading.Tasks.Task UpdateAssessmentResult(Guid jobApplicationId)
        {
            var jobApplication = await _jobApplicationRepository.FirstOrDefaultAsync(a => a.Id == jobApplicationId, null,
                            src => src.Include(s => s.JobVacancy).ThenInclude(r => r.InterviewAssessmentWeightageConfigurations));
            if (jobApplication == null) return;

            var tasksPendeingOnZatcaAcademy = await _taskRepository.FindAllAsync(t => t.RequestId == jobApplication.RequestId &&
                t.RequestPendingOn.PendingOnCode == PendingOn.ZatcaAcademy, null,
                 src => src.Include(ta => ta.RequestPendingOn));

            if (!tasksPendeingOnZatcaAcademy.Any()) return;

            var isAllTasksCompleted = tasksPendeingOnZatcaAcademy.All(t => t.IsCompleted);
            if (!isAllTasksCompleted) return;

            var assessmentResults = await _jobApplicationAssessmentResultRepository.FindAllAsync(j => j.JobApplicationId == jobApplication.Id);
            var totalPoints = assessmentResults.Average(i => i.AssessmentResult);

            if (jobApplication.JobVacancy.Interview != true)
                jobApplication.AssessmentResult = totalPoints;
            else
                jobApplication.AssessmentResult = totalPoints * (jobApplication.JobVacancy.InterviewAssessmentWeightageConfigurations.EvaluationsTechnicalAndBehavioral / 100);

            jobApplication.IsAssessmentDone = true;
            jobApplication.AssessmentResult = Math.Round((double)jobApplication.AssessmentResult, 3);
            await _jobApplicationRepository.UpdateAsync(jobApplication);
            await _unitOfWork.CommitAsync();
        }
        private async System.Threading.Tasks.Task GetAttachmentTokens(List<AttachmentDto> attachments)
        {
            if (!attachments.Any())
                return;
            var ids = attachments.Select(x => x.FileId ?? Guid.Empty).ToList();
            var tokens = await _fileRepository.GetTokens(ids);
            attachments.ForEach(e =>
            {
                var token = tokens.First(x => x.Id == e.FileId);
                e.Url = _microServicesUrls.DownloadFile + "/" + e.FileId + "?token=" + token.Token;
            });
        }
        private async Task<CacheEmployeeDto> GetEmployeeData(string userEmail, Language languageCode)
        {
            var fullProfile = await _userCacheService.RestoreUserFromCache(userEmail, languageCode);
            var requestEmployeeDto = new CacheEmployeeDto
            {
                BusinessGroup = "Business",
                CreatedByDepartmentNameAr =
                    fullProfile?.UserProfileInfoErp?.data?.genericProfile?.jobInfo?.department?.name,
                CreatedByDepartmentNameEn =
                    fullProfile?.UserProfileInfoErp?.data?.genericProfile?.jobInfo?.department?.name,
                CreatedByEmail = fullProfile?.Mail,
                CreatedByEmpId = fullProfile?.UserProfileInfoAd?.MailNickname,
                CreatedByEmployeeNumber = fullProfile?.EmployeeId,
                CreatedByJobTitleAr =
                    fullProfile?.UserProfileInfoErp?.data?.genericProfile?.jobInfo?.position?.nameArabic,
                CreatedByJobTitleEn = fullProfile?.JobTitle,
                CreatedByNameAr = fullProfile?.GivenName,
                CreatedByNameEn = fullProfile?.NameEn,
                CreatedByPersonId = fullProfile?.PersonId,
                EmployeeCategory = fullProfile?.UserProfileInfoErp?.data?.genericProfile?.jobInfo?.employeeClass,
                IsErpUser = true,
                MobileNumber = fullProfile?.Phone,
                PersonId = fullProfile?.PersonId,
                PersonType = fullProfile?.UserProfileInfoAd?.UserType,
                UserId = fullProfile?.UserProfileInfoAd?.MailNickname,
                CreatedByEmpDomain = fullProfile?.Domain
            };
            return requestEmployeeDto;
        }
        #endregion


    }
}

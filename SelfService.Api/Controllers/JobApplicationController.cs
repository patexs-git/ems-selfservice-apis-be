using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using SelfService.Domain.DTO.JobApplication;
using SelfService.Services.Services.JobApplication;
using SelfService.Services.Services.JobApplication.Dto;
using SelfService.Services.Services.JobApplication.Dto.Interview;
using System;
using System.Threading.Tasks;
using Youxel;
using Youxel.Dtos.RequestAndResponse;
using Youxel.Responses;

namespace SelfService.Api.Controllers
{
    /// <summary>
    /// Job Application Controller
    /// </summary>
    [Route("api/job-application")]
    [Authorize]
    [ApiController]
    public class JobApplicationController : IJusoorController
    {
        private readonly IJobApplicationService _jobApplicationService;
        private readonly IConfiguration _configuration;

        public JobApplicationController(IJobApplicationService jobApplicationService, IConfiguration configuration)
        {
            _jobApplicationService = jobApplicationService;
            _configuration = configuration;
        }

        /// <summary>
        /// Validation for applying to job vacancy
        /// </summary>
        /// <param name="jobVacancyId"></param>
        /// <returns></returns>
        [HttpGet("is-available-for-applying-to-vacancy/{jobVacancyId}")]
        public async Task<IActionResult> IsAvailableForApplyingToVacancy(Guid jobVacancyId)
        {
            var userEmail = GetUserClaimByValue("user");
            userEmail = userEmail + _configuration["MailDomainName"];
            var result = await _jobApplicationService.IsAvailableForApplyingToVacancy(jobVacancyId, userEmail, Language);
            return Ok(new ApiResponse(result));
        }

        /// <summary>
        /// Used By BPM to Notify self-service backend to Update Scoring (Basic Authorization)
        /// </summary>
        /// <param name="dto"></param>
        /// <returns></returns>
        [HttpPost("update-job-application-scoring-engine")]
        [Authorize(AuthenticationSchemes = "BasicAuthentication")]
        [ProducesResponseType(typeof(GenericGlobalResponse<object>), 200)]
        public async Task<IActionResult> UpdateJobApplicationScoringEngine([FromBody] UpdateScoringEngineDTO dto)
        {
            var result = await _jobApplicationService.UpdateJobApplicationScoringEngine(dto);
            return Success(result);
        }

        [HttpPost("get-employee-application-job-vacancies")]
        public async Task<ActionResult> GetEmployeeApplicationJobVacancies(EmployeeAppJobVacencyFilterRequest filter)
        {
            var userEmail = GetUserClaimByValue("user");
            userEmail = userEmail + _configuration["MailDomainName"];
            var result = await _jobApplicationService.GetEmployeeApplicationJobVacancies(filter, userEmail);
            return Ok(result);
        }

        /// <summary>
        /// Get Job Vacancy Applications For Recruiter Screening With BPM Tasks
        /// </summary>
        /// <param name="filter"></param>
        /// <returns></returns>
        [HttpPost("get-job-vacancy-apps-for-recruiter-screening")]
        public async Task<ActionResult> GetJobVacancyApplicationsForRecruiterScreening(JobVacancyApplicationsForRecruiterScreeningFilterDto filter)
        {
            var userEmail = GetUserClaimByValue("user");
            userEmail = userEmail + _configuration["MailDomainName"];
            var result = await _jobApplicationService.GetJobVacancyApplicationsForRecruiterScreening(filter, userEmail);
            return Ok(new ApiResponse(result));
        }

        /// <summary>
        /// Get Locations By Job Vacancy
        /// </summary>
        /// <param name="jobVacancyRequestOrder"></param>
        /// <returns></returns>
        [HttpGet("get-locations/{jobVacancyRequestOrder}")]
        public async Task<IActionResult> GetLocationsByJobVacancy(string jobVacancyRequestOrder)
        {
            var result = await _jobApplicationService.GetLocationsByJobVacancy(jobVacancyRequestOrder);
            return Ok(new ApiResponse(result));
        }

        /// <summary>
        /// Get Job Titles By Job Vacancy
        /// </summary>
        /// <param name="jobVacancyRequestOrder"></param>
        /// <returns></returns>
        [HttpGet("get-job-titles/{jobVacancyRequestOrder}")]
        public async Task<IActionResult> GetJobTitlesByJobVacancy(string jobVacancyRequestOrder)
        {
            var result = await _jobApplicationService.GetJobTitlesByJobVacancy(jobVacancyRequestOrder);
            return Ok(new ApiResponse(result));
        }

        /// <summary>
        /// Get Unselected The Highest Score Applications From Recruiter 
        /// To Enter The Reason For Not Choosing
        /// </summary>
        /// <param name="dto"></param>
        /// <returns></returns>
        [HttpPost("get-unselected-the-highest-score-applications-from-recruiter")]
        public async Task<ActionResult> GetUnselectedTheHighestScoreApplicationsFromRecruiter(SelectedJobApplicationsFromRecruiterDto dto)
        {
            var result = await _jobApplicationService.GetUnselectedTheHighestScoreApplicationsFromRecruiter(dto);
            return Ok(new ApiResponse(result));
        }

        /// <summary>
        /// Get Application Details By Id
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        [HttpGet("get/{id}")]
        public async Task<ActionResult> GetJobApplication(Guid id)
        {
            var result = await _jobApplicationService.GetJobApplication(id);
            return Ok(new ApiResponse(result));
        }

        /// <summary>
        /// Update Applications From Recruiter After Screening
        /// Update Select And Unselect Application 
        /// </summary>
        /// <param name="dto"></param>
        /// <returns></returns>
        [HttpPost("update-applications-after-recruiter-screening")]
        public async Task<ActionResult> UpdateApplicationsAfterRecruiterScreening(SelectedAndUnselectedJobApplicationsFromRecruiterDto dto)
        {
            var result = await _jobApplicationService.UpdateApplicationsAfterRecruiterScreening(dto);
            return Ok(new ApiResponse(result));
        }

        /// <summary>
        /// Get Job Vacancy Applications For Recruiter Setting Interview With BPM Tasks
        /// </summary>
        /// <param name="filter"></param>
        /// <returns></returns>
        [HttpPost("get-job-vacancy-apps-for-recruiter-setting-interview")]
        public async Task<ActionResult> GetJobVacancyApplicationsForRecruiterSettingInterview(JobVacancyApplicationsForRecruiterSettingInterviewFilterDto filter)
        {
            var userEmail = GetUserClaimByValue("user");
            userEmail = userEmail + _configuration["MailDomainName"];
            var result = await _jobApplicationService.GetJobVacancyApplicationsForRecruiterSettingInterview(filter, userEmail);
            return Ok(new ApiResponse(result));
        }

        /// <summary>
        /// Add Job Application Interview
        /// </summary>
        /// <param name="dto"></param>
        /// <returns></returns>
        [HttpPost("add-interview")]
        public async Task<ActionResult> AddJobApplicationInterview(AddJobApplicationInterviewDto dto)
        {
            var result = await _jobApplicationService.AddJobApplicationInterview(dto);
            return Ok(new ApiResponse(result));
        }

        /// <summary>
        /// Edit Job Application Interview
        /// </summary>
        /// <param name="dto"></param>
        /// <returns></returns>
        [HttpPost("edit-interview")]
        public async Task<ActionResult> EditJobApplicationInterview(EditJobApplicationInterviewDto dto)
        {
            var result = await _jobApplicationService.EditJobApplicationInterview(dto);
            return Ok(new ApiResponse(result));
        }

        /// <summary>
        /// Get Job Application Interview Details
        /// </summary>
        /// <param name="jobApplicationId"></param>
        /// <returns></returns>
        [HttpGet("get-interview-details/{jobApplicationId}")]
        public async Task<ActionResult> GetJobApplicationInterview(Guid jobApplicationId)
        {
            var result = await _jobApplicationService.GetJobApplicationInterview(jobApplicationId);
            return Ok(new ApiResponse(result));
        }

        /// <summary>
        /// Add Job Application Interview Questions Result
        /// </summary>
        /// <param name="dto"></param>
        /// <returns></returns>
        [HttpPost("add-interview-questions-result")]
        public async Task<ActionResult> AddInterviewQuestionsResult(AddJobApplicationInterviewQuestionsResultDto dto)
        {
            var userEmail = GetUserClaimByValue("user");
            userEmail = userEmail + _configuration["MailDomainName"];
            var result = await _jobApplicationService.AddJobApplicationInterviewQuestionsResult(dto, userEmail, Language);
            return Ok(new ApiResponse(result));
        }

        /// <summary>
        /// Add Job Application Assessment Result
        /// </summary>
        /// <param name="dto"></param>
        /// <returns></returns>
        [HttpPost("add-assessment-result")]
        public async Task<ActionResult> AddAssessmentResult(AddAssessmentResultDto dto)
        {
            var userEmail = GetUserClaimByValue("user");
            userEmail = userEmail + _configuration["MailDomainName"];
            var result = await _jobApplicationService.AddJobApplicationAssessmentResult(dto, userEmail, Language);
            return Ok(new ApiResponse(result));
        }

        /// <summary>
        /// Get Job Application Interviews And Assessments Results
        /// </summary>
        /// <param name="jobApplicationId"></param>
        /// <returns></returns>
        [HttpGet("get-interview-and-assessment-results/{jobApplicationId}")]
        public async Task<ActionResult> GetInterviewAndAssessmentResults(Guid jobApplicationId)
        {
            var result = await _jobApplicationService.GetJobApplicationInterviewAndAssessmentResults(jobApplicationId);
            return Ok(new ApiResponse(result));
        }

        /// <summary>
        /// Get Job Applications For Hiring Manager
        /// </summary>
        /// <param name="jobVacancyRequestOrder"></param>
        /// <returns></returns>
        [HttpGet("get-job-vacancy-apps-for-hiring-manager/{jobVacancyRequestOrder}")]
        public async Task<ActionResult> GetJobVacancyApplicationsForHiringManager(string jobVacancyRequestOrder)
        {
            var userEmail = GetUserClaimByValue("user");
            userEmail = userEmail + _configuration["MailDomainName"];
            var result = await _jobApplicationService.GetJobVacancyApplicationsForHiringManager(jobVacancyRequestOrder, userEmail);
            return Ok(new ApiResponse(result));
        }

        /// <summary>
        /// Update Job Application Rank (From Hiring Manager)
        /// </summary>
        /// <param name="dto"></param>
        /// <returns></returns>
        [HttpPost("update-rank")]
        public async Task<ActionResult> UpdateJobApplicationRank(UpdateJobApplicationRankDto dto)
        {
            var result = await _jobApplicationService.UpdateJobApplicationRank(dto);
            return Ok(new ApiResponse(result));
        }

        /// <summary>
        /// Get Job Application By Request Order
        /// </summary>
        /// <param name="requestOrder"></param>
        /// <returns></returns>
        [HttpGet("get-job-application-by-request-order/{requestOrder}")]
        public async Task<ActionResult> GetByRequestOrder(string requestOrder)
        {
            var result = await _jobApplicationService.GetJobApplicationByRequestOrder(requestOrder);
            return Ok(new ApiResponse(result));
        }

        /// <summary>
        /// Reject Job Application (From Hiring Manager) 
        /// Call BPM
        /// </summary>
        /// <param name="dto"></param>
        /// <returns></returns>
        [HttpPost("reject")]
        public async Task<ActionResult> RejectJobApplication(RejectJobApplicationDto dto)
        {
            var userEmail = GetUserClaimByValue("user");
            userEmail = userEmail + _configuration["MailDomainName"];
            var result = await _jobApplicationService.RejectJobApplication(dto, userEmail, Language);
            return Ok(new ApiResponse(result));
        }

        /// <summary>
        /// Get First Job Application By Job Vacancy Request Order
        /// </summary>
        /// <param name="jobVacancyRequestOrder"></param>
        /// <returns></returns>
        [HttpGet("get-first-job-application/{jobVacancyRequestOrder}")]
        public async Task<ActionResult> GetFirstApplication(string jobVacancyRequestOrder)
        {
            var result = await _jobApplicationService.GetFirstApplication(jobVacancyRequestOrder);
            return Ok(new ApiResponse(result));
        }

        /// <summary>
        /// Get Other Job Applications By Job Vacancy Request Order (Without The First)
        /// </summary>
        /// <param name="jobVacancyRequestOrder"></param>
        /// <returns></returns>
        [HttpGet("get-other-job-applications/{jobVacancyRequestOrder}")]
        public async Task<ActionResult> GetOtherApplications(string jobVacancyRequestOrder)
        {
            var result = await _jobApplicationService.GetOtherApplications(jobVacancyRequestOrder);
            return Ok(new ApiResponse(result));
        }

        /// <summary>
        /// Employee Add Security Form
        /// </summary>
        /// <param name="dto"></param>
        /// <returns></returns>
        [HttpPost("add-security-form")]
        public async Task<ActionResult> AddSecurityForm(AddSecurityFormDto dto)
        {
            var result = await _jobApplicationService.AddSecurityForm(dto);
            return Ok(new ApiResponse(result));
        }

        /// <summary>
        /// Get Security Form To Security Team
        /// </summary>
        /// <param name="jobVacancyRequestOrder"></param>
        /// <returns></returns>
        [HttpGet("get-security-form/{jobVacancyRequestOrder}")]
        public async Task<ActionResult> GetSecurityForm(string jobVacancyRequestOrder)
        {
            var result = await _jobApplicationService.GetSecurityForm(jobVacancyRequestOrder);
            return Ok(new ApiResponse(result));
        }

        /// <summary>
        /// Export Job Applications (Shortlisted)
        /// </summary>
        /// <param name="jobVacancyRequestOrder"></param>
        /// <returns></returns>
        [HttpGet("export-job-applications/{jobVacancyRequestOrder}")]
        public async Task<ActionResult> ExportJobApplications(string jobVacancyRequestOrder)
        {
            var result = await _jobApplicationService.ExportJobApplicantsShortlisted(jobVacancyRequestOrder);
            return Ok(new ApiResponse(result));
        }
    }
}

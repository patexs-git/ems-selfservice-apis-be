using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using SelfService.Domain.DTO.CompensationJobVacancyApplications;
using SelfService.Domain.DTO.JobInternal;
using SelfService.Domain.DTO.JobVacancy;
using SelfService.Services.Services.JobInternal;
using System;
using System.Reflection.Emit;
using System.Threading.Tasks;
using Youxel;
using Youxel.Responses;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace SelfService.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class InternalJobController : IJusoorController
    {
        private readonly IInternalJobService _internalJobService;
        private readonly IConfiguration _configuration;

        /// <summary>
        /// Constructor
        /// </summary>
        public InternalJobController(IInternalJobService jobInternalService, IConfiguration configuration)
        {
            _internalJobService = jobInternalService;
            _configuration = configuration;
        }


        /// <summary>
        /// Get Hirring Manger Job Vaccancies
        /// </summary>
        /// <returns></returns>
        [HttpPost("get-all-job-vacancies")]
        public async Task<ActionResult> GetAllJobVacancies(JobVacencyFilterRequest filter)
        {
            var userEmail = GetUserClaimByValue("user");
            filter.UserEmail = userEmail + _configuration["MailDomainName"];
            var result = await _internalJobService.GetAllJobVacancies(filter);
            return Ok(result);
        }

        /// <summary>
        /// Get Job Vaccancy By Code
        /// </summary>
        /// <returns></returns>
        [HttpGet("get-job-by-code/{jobCode}")]
        public async Task<ActionResult> GetJobByCode(string jobCode)
        {
            var result = await _internalJobService.GetJobVacancyByCode(jobCode);
            return Ok(result);
        }

        [HttpPost("get-employee-job-vacancies")]
        public async Task<ActionResult> GetEmployeeJobVacancies(EmployeeJobVacencyFilterRequest filter)
        {
            var userEmail = GetUserClaimByValue("user");
            userEmail = userEmail + _configuration["MailDomainName"];
            var result = await _internalJobService.GetEmployeeJobVacancies(filter, userEmail);
            return Ok(result);

        }

        /// <summary>
        /// Get Job Vacancy Interview Panel
        /// Committee Usernames And HR Username In Set Interview PopUp
        /// </summary>
        /// <param name="requestOrder"></param>
        /// <returns></returns>
        [HttpGet("get-interview-panel-details/{requestOrder}")]
        public async Task<ActionResult> GetInterviewPanel(string requestOrder)
        {
            var result = await _internalJobService.GetJobVacancyInterviewPanel(requestOrder);
            return Ok(result);
        }

        /// <summary>
        /// Get Job Vacancy Interview Questions For HR (non tec ques) and Committees (all ques)
        /// </summary>
        /// <param name="requestOrder"></param>
        /// <returns></returns>
        [HttpGet("get-interview-questions/{requestOrder}")]
        public async Task<ActionResult> GetJobVacancyInterviewQuestions(string requestOrder)
        {
            var userEmail = GetUserClaimByValue("user");
            userEmail = userEmail + _configuration["MailDomainName"];
            var result = await _internalJobService.GetJobVacancyInterviewQuestions(requestOrder, userEmail);
            return Ok(result);
        }

        /// <summary>
        /// Get Job Vacancy Details By Request Order
        /// </summary>
        /// <param name="requestOrder"></param>
        /// <returns></returns>
        [HttpGet("get-job-vacancy-details/{requestOrder}")]
        public async Task<ActionResult> GetJobVacancyDetails(string requestOrder)
        {
            var result = await _internalJobService.GetJobVacancyByRequestOrder(requestOrder);
            return Ok(result);
        }

        /// <summary>
        /// Get Job Vacancy Details By Id (For Dashboard)
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        [HttpGet("get-job-vacancy-details-by-id/{id}")]
        public async Task<ActionResult> GetJobVacancyDetailsById(Guid id)
        {
            var result = await _internalJobService.GetJobVacancyById(id);
            return Ok(result);
        }
        [HttpGet("get-job-app-for-compensation/{requestOrder}")]
        public async Task<ActionResult> GetJobVacancyApplicationsForCompansation(string requestOrder)
        {
            var result = await _internalJobService.GetJobVacancyApplicationsForCompansation(requestOrder);
            return Ok(result);
        }

       
        //[HttpGet("get-compansation-for-manager/{jobAppId}")]
        //public async Task<ActionResult> GetJobVacancyApplicationsCompansationForManagerOrAfterManagerSendBack(Guid jobAppId)
        //{
        //    var result = await _internalJobService.GetJobVacancyApplicationsCompansationForManagerOrAfterManagerSendBack(jobAppId);
        //    return Ok(result);
        //}
        //[HttpPost("save-compansation")]
        //public async Task<ActionResult> AddCompensationJobVacancyApplications(CompensationJobVacancyApplicationsSubmitRequest compensationJobVacancyApplications)
        //{
        //    var result = await _internalJobService.AddCompensationJobVacancyApplications(compensationJobVacancyApplications);
        //    return Ok(result);
        //}
        //[HttpPost("edite-compansation")]
        //public async Task<ActionResult> UpdateCompensationJobVacancyApplications(CompensationJobVacancyApplicationsUpdateRequest compensationJobVacancyApplications)
        //{
        //    var result = await _internalJobService.UpdateCompensationJobVacancyApplications(compensationJobVacancyApplications);
        //    return Ok(result);
        //}

        [AllowAnonymous]
        [HttpPost("add-or-edit-job-vacancy")]
        public async Task<IActionResult> AddOrEditJobVacancy(JobVacacnyDataBPMModel jobVacancAddOrUpdateDto)
        {
            var result = await _internalJobService.AddOrEditJobVacancy(jobVacancAddOrUpdateDto);
            return Ok(new ApiResponse(result));
        }
        [AllowAnonymous]
        [HttpDelete("delete-job-vacancy/{jobCode}")]
        public async Task<IActionResult> DeleteJobVacancy(string jobCode)
        {
            var result = await _internalJobService.DeleteJobVacancy(jobCode);
            return Ok(new ApiResponse(result));
        }
        [AllowAnonymous]
        [HttpPost("bpm-job-vacancy-schedular")]
        public async Task<IActionResult> BpmJobVacancySchedular()
        {
            var result = await _internalJobService.BpmJobVacancySchedular();
            return Ok(new ApiResponse(result));
        }
    }
}

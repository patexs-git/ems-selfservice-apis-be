using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using SelfService.Domain.DTO.JobInternal;
using SelfService.Domain.DTO.JobVacancy;
using SelfService.Services.Services.JobInternal;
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
        [HttpGet("get-job-by-code/{jobcode}")]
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

        [AllowAnonymous]
        [HttpPost("add-or-edit-job-vacancy")]
        public async Task<IActionResult> AddOrEditJobVacancy(JobVacancyAddOrUpdateDto jobVacancAddOrUpdateDto)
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
    }
}

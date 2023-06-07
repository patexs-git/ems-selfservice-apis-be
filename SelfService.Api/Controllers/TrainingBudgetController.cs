using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Net;
using System.Threading.Tasks;
using Youxel.Dtos.RequestAndResponse;
using Youxel.Responses;
using SelfService.Services.Services.TrainingBudgetService;
using SelfService.Services.Services.SystemConfigurationsService.Dto;
using SelfService.Services.Services.TrainingBudgetService.Dto;

namespace SelfService.Api.Controllers
{
    /// <summary>
    /// Training Budget Controller
    /// </summary>
    [Route("Api/[Controller]")]
    [Authorize]
    [ApiController]
    public class TrainingBudgetController : ControllerBase
    {
        private readonly ITrainingBudgetService _trainingBudget;

        /// <summary>
        /// Constructor
        /// </summary>
        /// <param name="trainingBudget"></param>
        public TrainingBudgetController(ITrainingBudgetService trainingBudget)
        {
            _trainingBudget = trainingBudget;
        }

        /// <summary>
        /// Get Employee Training Budget (Portal JWT)
        /// </summary>
        /// <param name="userId"></param>
        /// <returns></returns>
        [HttpGet("GetEmployeeTrainingBudget/{userId}")]
        public async Task<IActionResult> GetEmployeeTrainingBudget(string userId)
        {
            var result = await _trainingBudget.GetEmployeeTrainingBudget(userId);
            return Ok(new ApiResponse(result));
        }

        /// <summary>
        /// Validate Submit Of Training Budget Request (Portal JWT)
        /// </summary>
        /// <param name="validateSubmitOfTrainingBudgetRequest"></param>
        /// <returns></returns>
        [HttpPost("Validate-Submit-Of-TrainingBudget-Request")]
        public async Task<IActionResult> ValidateSubmitOfTrainingBudgetRequest([FromBody] ValidateSubmitOfTrainingBudgetRequest validateSubmitOfTrainingBudgetRequest)
        {
            var result = await _trainingBudget.ValidateSubmitOfTrainingBudgetRequest(validateSubmitOfTrainingBudgetRequest);
            return Ok(new ApiResponse(result));
        }

        /// <summary>
        /// Get Course List (Portal JWT)
        /// </summary>
        /// <returns></returns>
        [HttpGet("GetCourseList")]
        public async Task<IActionResult> GetCourseList()
        {
            var result = await _trainingBudget.GetCourseList();
            return Ok(new ApiResponse(result));
        }

        /// <summary>
        /// Get Course List (Portal JWT)
        /// </summary>
        /// <param name="userId"></param>
        /// <returns></returns>
        [HttpGet("GetApprovedRequests/{userId}")]
        public async Task<IActionResult> GetApprovedRequests(string userId)
        {
            var result = await _trainingBudget.GetApprovedRequests(userId);
            return Ok(new ApiResponse(result));
        }

        /// <summary>
        /// Used By BPM to Update Employee Request And Budget (Basic Authorization)
        /// </summary>
        /// <param name="updateEmployeeRequestBudget"></param>
        /// <returns></returns>
        [HttpPost("UpdateEmployeeRequestAndBudget")]
        [Authorize(AuthenticationSchemes = "BasicAuthentication")]
        public async Task<IActionResult> UpdateEmployeeRequestAndBudget([FromBody] UpdateEmployeeRequestBudget updateEmployeeRequestBudget)
        {
            var result = await _trainingBudget.UpdateEmployeeRequestAndBudget(updateEmployeeRequestBudget);
            return Ok(new ApiResponse(result));
        }
    }
}

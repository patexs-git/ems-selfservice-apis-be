using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Threading.Tasks;
using SelfService.Api.Controllers.Base;
using SelfService.Services.Services.EmployeeEvaluationService;
using SelfService.Services.Services.EmployeeEvaluationService.Dto;
using Youxel.Dtos.RequestAndResponse;
using Youxel.Responses;

namespace SelfService.Api.Controllers
{
    /// <summary>
    /// EmployeeEvaluation Controller
    /// </summary>
      [Route("api/employee-evaluation")]
    public class EmployeeEvaluationController : BaseController
    {
        private readonly IEmployeeEvaluationService _employeeEvaluationService;
        /// <summary>
        /// Constructor
        /// </summary>
        public EmployeeEvaluationController(IEmployeeEvaluationService employeeEvaluationService)
        {
            _employeeEvaluationService = employeeEvaluationService;
        }

        /// <summary>
        /// Get By EmployeeId (Portal JWT)
        /// </summary>
        /// <returns></returns>
        [HttpGet("employee-evaluations/{employeeId}")]

        [ProducesResponseType(typeof(GenericGlobalResponse<EmployeeEvaluationDto>), (int)HttpStatusCode.OK)]
        public async Task<IActionResult> GetAsync(string employeeId)
        {
            var result = await _employeeEvaluationService.GetEmployeeEvaluations(employeeId);
            return Ok(new ApiResponse(result));
        }
        /// <summary>
        /// Validate Employee Grievance And Complains (Portal JWT)
        /// </summary>
        /// <returns></returns>
        [HttpGet("validate-employee-grievance-and-complains/{employeeId}")]
        [ProducesResponseType(typeof(GenericGlobalResponse<EmployeeEvaluationDto>), (int)HttpStatusCode.OK)]
        public async Task<IActionResult> ValidateEmployeeGrievanceAndComplains(string employeeId)
        {
            var result = await _employeeEvaluationService.ValidateEmployeeGrievanceAndComplains(employeeId);
            return Ok(new ApiResponse(result));
        }


        /// <summary>
        /// Add Employee Evaluations
        /// </summary>
        /// <param name="dto"></param>
        /// <returns></returns>
        [HttpPost("add-employee-evaluations")]
        [ProducesResponseType(typeof(AddEmployeeEvaluationDto), (int)HttpStatusCode.OK)]
        public async Task<IActionResult> AddEmployeeEvaluationsAsyncTask([FromBody]List<AddEmployeeEvaluationDto> dto)
        {
            var result = await _employeeEvaluationService.AddListAsync(dto);
            return Ok(new ApiResponse(result));
        }
    }
}

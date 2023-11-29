using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using SelfService.Domain.DTO.EmployeeExemption;
using SelfService.Services.Services.EmployeeExemptionService;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Youxel;
using Youxel.Responses;

namespace SelfService.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class EmployeeExemptionController : IJusoorController
    {
        private readonly IEmployeeExemptionService _employeeExemptionService;

        public EmployeeExemptionController(IEmployeeExemptionService employeeExemptionService)
        {
            _employeeExemptionService = employeeExemptionService;
        }

        /// <summary>
        /// Upload Employee Exemption Excel Sheet
        /// Include Employee Ids
        /// </summary>
        /// <param name="file"></param>
        /// <returns></returns>
        [HttpPost("upload-file")]
        public async Task<IActionResult> UploadFile(IFormFile file)
        {
            var result = _employeeExemptionService.UploadFile(file);
            return Ok(new ApiResponse(result));
        }

        /// <summary>
        /// Get All Employee Exemptions That End Date Not Expired
        /// </summary>
        /// <param name="filter"></param>
        /// <returns></returns>
        [HttpPost("get-all")]
        public async Task<IActionResult> GetAll(EmployeeExemptionFilter filter)
        {
            var result = await _employeeExemptionService.GetAllAsync(filter);
            return Ok(new ApiResponse(result));
        }

        /// <summary>
        /// Get Employee Exemption Details By Id
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        [HttpGet("get-by-id/{id}")]
        public async Task<IActionResult> GetById(Guid id)
        {
            var result = await _employeeExemptionService.GetByIdAsync(id);
            return Ok(new ApiResponse(result));
        }

        /// <summary>
        /// Delete Employee Exemption By Id
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        [HttpDelete("delete-by-id/{id}")]
        public async Task<IActionResult> DeleteById(Guid id)
        {
            var result = await _employeeExemptionService.DeleteByIdAsync(id);
            return Ok(new ApiResponse(result));
        }

        /// <summary>
        /// Add Employee Exemptions From Mobility Dirictor In Rotation Process
        /// </summary>
        /// <param name="employeeIds"></param>
        /// <returns></returns>
        [HttpPost("add-employee-exemptions/{requestOrder}")]
        public async Task<IActionResult> AddEmployeeExemptions([FromBody] List<string> employeeIds, string requestOrder)
        {
            var result = await _employeeExemptionService.AddEmployeeExemptions(employeeIds, requestOrder);
            return Ok(new ApiResponse(result));
        }

        /// <summary>
        /// Export Employee Exemptions
        /// </summary>
        /// <param name="filter"></param>
        /// <returns></returns>
        [HttpGet("export-employee-exemptions")]
        public async Task<IActionResult> ExportEmployeeExemptions(ExportEmployeeExemptionsFilter filter)
        {
            var result = await _employeeExemptionService.ExportEmployeeExemptions(filter);
            return Ok(new ApiResponse(result));
        }
    }
}

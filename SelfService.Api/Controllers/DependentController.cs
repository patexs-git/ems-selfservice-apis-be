using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SelfService.Services.Services.DependentService;
using SelfService.Services.Services.DependentService.Dto;
using System.Collections.Generic;
using System.Threading.Tasks;
using Youxel.Responses;

namespace SelfService.Api.Controllers
{
    [Route("Api/[Controller]")]
    [Authorize]
    [ApiController]
    public class DependentController : Controller
    {
        private readonly IDependentService _dependent;

        /// <summary>
        /// Constructor
        /// </summary>
        /// <param name="dependent"></param>
        public DependentController(IDependentService dependent)
        {
            _dependent = dependent;
        }

        /// <summary>
        /// Get Dependents By RelatedPersonIdExternalList (Portal JWT)
        /// </summary>
        /// <returns></returns>
        [HttpGet("GetDependents")]
        public async Task<IActionResult> GetDependents([FromQuery] string employeeId)
        {
            var result = await _dependent.GetDependents(employeeId);
            return Ok(new ApiResponse(result));
        }

        /// <summary>
        /// Get Dependents By RelatedPersonIdExternalList (Portal JWT)
        /// </summary>
        /// <returns></returns>
        [HttpPost("GetDependentList")]
        public async Task<IActionResult> GetDependentList([FromBody] RelatedPersonIdExternalListDto dto)
        {
            var result = await _dependent.GetDependentList(dto);
            return Ok(new ApiResponse(result));
        }

        /// <summary>
        /// Add New Dependents (Portal JWT)
        /// </summary>
        /// <returns></returns>
        [HttpPost("AddNewDependent")]
        [Authorize(AuthenticationSchemes = "BasicAuthentication")]
        public async Task<IActionResult> AddNewDependent([FromBody] DependentDto dto)
        {
            var result = await _dependent.AddNewDependent(dto);
            return Ok(new ApiResponse(result));
        }

        /// <summary>
        /// Update Dependent (Portal JWT)
        /// </summary>
        /// <returns></returns>
        [HttpPut("UpdateDependent")]
        [Authorize(AuthenticationSchemes = "BasicAuthentication")]
        public async Task<IActionResult> UpdateDependent([FromBody] DependentDto dto)
        {
            var result = await _dependent.UpdateDependent(dto);
            return Ok(new ApiResponse(result));
        }

        /// <summary>
        /// Delete Dependent (Portal JWT)
        /// </summary>
        /// <returns></returns>
        [HttpDelete("DeleteDependent")]
        [Authorize(AuthenticationSchemes = "BasicAuthentication")]
        public async Task<IActionResult> DeleteDependent([FromBody] DependentDto dto)
        {
            var result = await _dependent.DeleteDependent(dto);
            return Ok(new ApiResponse(result));
        }
    }
}

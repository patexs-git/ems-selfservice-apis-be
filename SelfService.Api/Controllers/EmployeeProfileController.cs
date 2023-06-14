using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SelfService.Domain.DTO.EmployeeProfile;
using SelfService.Domain.DTO.JobVacancy;
using SelfService.Services.Services.EmployeeProfileService;
using System.Threading.Tasks;
using Youxel;
using Youxel.Responses;

namespace SelfService.Api.Controllers
{
    [Route("api/employee-profile")]
    [ApiController]
    [Authorize]
    public class EmployeeProfileController : IJusoorController
    {
        private readonly IEmployeeProfileService _employeeProfileService;

        public EmployeeProfileController(IEmployeeProfileService employeeProfileService)
        {
            _employeeProfileService = employeeProfileService;
        }

        [HttpGet("get-employee-profile")]
        public async Task<IActionResult> GetEmployeeProfile(string employeeEmail)
        {
            var result = await _employeeProfileService.GetEmployeeProfile(employeeEmail);
            return Ok(new ApiResponse(result));
        }
        [AllowAnonymous]
        [HttpPost("add-or-edit-emp-profile")]
        public async Task<IActionResult> AddEmployeeProfile(EmployeeProfileAddOrEditDto dto)
        {
            var result = await _employeeProfileService.CreatEmployeeProfile(dto);
            return Ok(new ApiResponse(result));
        }
        [AllowAnonymous]
        [HttpDelete("delete-emp-profile/{empCode}")]
        public async Task<IActionResult> DeleteEmployeeProfile(string empCode)
        {
            var result = await _employeeProfileService.DeleteEmployeeProfile(empCode);
            return Ok(new ApiResponse(result));
        }

    }
}

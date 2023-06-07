using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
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
    }
}

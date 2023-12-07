using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using SelfService.Services.Services.EmployeesJobVacancies;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection.Emit;
using System.Threading.Tasks;
using Youxel;
using Youxel.Responses;

namespace SelfService.Api.Controllers
{
    [Route("api/emp-job-vacancy-matching")]
    [ApiController]
    public class EmployeeJobVacanciesMatchingController : ControllerBase
    {
        private readonly IEmployeesJobVacanciesService _empJobVacancyService;

        public EmployeeJobVacanciesMatchingController(IEmployeesJobVacanciesService empJobVacancyService)
        {
            _empJobVacancyService = empJobVacancyService;
        }
        [AllowAnonymous]
        [HttpPost("match-job-for-each-emp")]
        public async Task<IActionResult> MatchJobForeachEmp(string jobCode)
        {
            var result = await _empJobVacancyService.MatchJobForeachEmp(jobCode);
            return Ok(new ApiResponse(result));
        }
        [AllowAnonymous]
        [HttpPost("match-emp-for-job")]
        public async Task<IActionResult> MatchEmpForeachJob(string empCode)
        {
            var result = await _empJobVacancyService.MatchEmpForeachJob(empCode);
            return Ok(new ApiResponse(result));
        }
        [AllowAnonymous]
        [HttpPost("get-list-of-employees-matched")]
        public async Task<IActionResult> GetListOfEmployeesMatched(string jobCode)
        {
            var result = await _empJobVacancyService.GetListOfEmployeesMatched(jobCode);
            return Ok(new ApiResponse(result));
        }
    }
}

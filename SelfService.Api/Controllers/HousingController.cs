using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SelfService.Api.Controllers.Base;
using SelfService.Integration.Repositories.HousingRepository.Dto;
using SelfService.Services.Services.HousingRequestService;
using System;
using System.Net;
using System.Threading.Tasks;
using Youxel.Dtos.RequestAndResponse;
using Youxel.Responses;

namespace SelfService.Api.Controllers
{
    [Route("Api/[Controller]")]
    [Authorize]
    [ApiController]
    public class HousingController : BaseController
    {
        private readonly IHousingRequestService IHousingRequestService;

        public HousingController(IHousingRequestService IHousingRequestService)
        {
            this.IHousingRequestService = IHousingRequestService;
        }

        [HttpGet("GetEmployeePerformanceEvaluationInformation/{EmployeeId}")]
        public async Task<IActionResult> GetEmployeePerformanceEvaluationInformation(String  EmployeeId)
        {
            var user  = GetUserClaimByValue("user");

            var result = await IHousingRequestService.GetHousingEmployeePerformanceEvaluationInformation(EmployeeId, user);
            return Ok(new ApiResponse(result));
        }
        [HttpGet("GetEmployeeDisciplinarySanctionsInformation/{EmployeeId}")]
        public async Task<IActionResult> GetEmployeeDisciplinarySanctionsInformation(string EmployeeId)
        {
            var user  = GetUserClaimByValue("user");

            var result = await IHousingRequestService.GetEmployeeDisciplinarySanctionsInformation(EmployeeId, user);
            return Ok(new ApiResponse(result));
        }

        [HttpGet("GetEmployeeEvaluations/{EmployeeId}")]
        public async Task<IActionResult> GetEmployeeEvaluations(string EmployeeId)
        {
            var result = await IHousingRequestService.GetEmployeeEvaluations(EmployeeId);
            return Ok(new ApiResponse(result));
        }

    }
}

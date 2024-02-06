using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Youxel.Responses;
using SelfService.Api.Controllers.Base;
using SelfService.Services.Services.DashboardService;
using System;
using Youxel.BaseServices.Models;
using SelfService.Services.Services.DashboardService.Dto;
using SelfService.Services.Common.Dtos;
using System.Net;
using Youxel.Dtos.RequestAndResponse;
using SelfService.Services.Services.RequestServices;
using SelfService.Services.Services.SeizureService;
using SelfService.Services.Services.SeizureService.Dto;
using SelfService.Entities.Entities;

namespace SelfService.Api.Controllers
{
    [Route("Api/[Controller]")]
    [Authorize]
    [ApiController]
    public class SeizureController : BaseController
    {
        private readonly ISeizureService _seizureService;
        private readonly IRequestService _requestService;

        public SeizureController(ISeizureService seizureService, IRequestService requestService)
        {
            _seizureService = seizureService;
            _requestService = requestService;
            //_configuration = configuration;
        }

        /// <summary>
        /// Check For Seizure Special Number
        /// </summary>
        /// <param name="violationType"></param>
        /// <param name="seizureNumber"></param>
        /// <returns></returns> 
        [HttpGet("CheckForSeizureSpecialNumber")]
        public async Task<IActionResult> CheckForSeizureSpecialNumber(string seizureNumber, string violationType)
        {
            var result = await _seizureService.CheckForSeizureSpecialNumber(seizureNumber, violationType);
            return Ok(new ApiResponse(result));
        }

        /// <summary>
        /// Get All Seizure Monthly Reports 
        /// </summary>
        /// <returns></returns> 
        [HttpGet("GetAllSeizureReportsByMonth")]
        public async Task<IActionResult> GetAllSeizureReportsByMonth()
        {
            var result = await _seizureService.GetAllSeizureReportsByMonth();
            return Ok(new ApiResponse(result));
        }

        /// <summary>
        /// Get Monthly Seizure Approved DDL
        /// </summary>
        /// <returns></returns> 
        [HttpGet("GetMonthlySeizureApprovedDDL")]
        public async Task<IActionResult> GetMonthlySeizureApproveDDL()
        {
            var result = await _seizureService.GetMonthlySeizureApprovedDDL();
            return Ok(new ApiResponse(result));
        }
        
        /// <summary>
        /// Get Approved Seizures
        /// </summary>
        /// <returns></returns> 
        [HttpGet("GetApprovedRequestsAsync")]
        public async Task<IActionResult> GetApprovedRequestsAsync(int year, int month)
        {
            var result = await _seizureService.GetApprovedRequestsAsync(year,month);
            return Ok(new ApiResponse(result));
        }
        
        /// <summary>
        /// Update Seizure Reward
        /// </summary>
        /// <returns></returns> 
        [HttpGet("UpdateReward")]
        public async Task<IActionResult> UpdateReward(decimal reward, Guid seizureId, string notes)
        {
            var result = await _seizureService.UpdateReward(reward, seizureId, notes);
            return Ok(new ApiResponse(result));
        }

        /// <summary>
        /// execute action to seizure request
        /// </summary>
        /// <returns></returns> 
        [HttpGet("ExecuteSeizureAction")]
        public async Task<IActionResult> ExecuteSeizureAction(Actions action, Guid seizureId)
        {
            var userName = GetUserClaimByValue("user");
            var result = await _seizureService.ExecuteSeizureAction(action, seizureId,userName);
            return Ok(new ApiResponse(result));
        }

        /// <summary>
        /// Check Employee Role In Seizures Application
        /// </summary>
        /// <returns></returns> 
        [HttpGet("CheckEmployeeRole")]
        public async Task<IActionResult> CheckEmployeeRole()
        {
            var userName = GetUserClaimByValue("user");
            var result = await _seizureService.CheckEmployeeRole(userName);
            return Ok(new ApiResponse(result));
        }

        /// <summary>
        /// Get Paged Seizures
        /// </summary>
        /// <returns></returns> 
        [HttpPost("GetPagedAsync")]
        public async Task<IActionResult> GetPagedAsync(BaseParam<SiezureFilterDto> filter)
        {
            var result = await _seizureService.GetPagedAsync(filter);
            return Ok(new ApiResponse(result));
        }

    }
}

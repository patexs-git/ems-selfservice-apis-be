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

namespace SelfService.Api.Controllers
{
    [Route("Api/[Controller]")]
    [Authorize]
    [ApiController]
    public class DashboardController : BaseController
    {
        private readonly IDashboardService _dashboardService;
        private readonly IRequestService _requestService;

        public DashboardController(IDashboardService dashboardService, IRequestService requestService)
        {
            _dashboardService = dashboardService;
            _requestService = requestService;
            //_configuration = configuration;
        }


        [HttpPost("GetMyTeamRequestsCounts")]
        public async Task<IActionResult> teamCategorizedRequests([FromBody] DashboardRequestsBody DatesFromTo)
        {
            var userId = GetUserClaimByValue("user");
            var result = await _dashboardService.teamCategorizedRequests(DatesFromTo, userId);
            return Ok(new ApiResponse(result));
        }

        [HttpPost("AllRequestsStatusesCounts")]
        public async Task<IActionResult> GetRequestsStatusesCounts([FromBody] DashboardRequestsBody DatesFromTo)
        {
            var userName = GetUserClaimByValue("user");
            var result = await _dashboardService.GetRequestsStatusesCounts( DatesFromTo, userName);
            return Ok(new ApiResponse(result));
        }

        [HttpPost("GetMyTeamLastRequests")]
        public async Task<IActionResult> GetMyTeamRequestsWithStatus([FromBody] DashboardRequestsBody DatesFromTo)
        {
            var userName = GetUserClaimByValue("user");
            var result = await _dashboardService.GetMyTeamRequestsWithStatus(DatesFromTo, userName);
            return Ok(new ApiResponse(result));
        }
        
        [HttpGet("GetMainCategoryServicesList")]
        public async Task<IActionResult> GetMainCategoryServicesList()
        {
            var userName = GetUserClaimByValue("user");
            var result = await _dashboardService.GetMainCategoryServicesList(userName);
            return Ok(new ApiResponse(result));
        }
        
        [HttpGet("GetRolesForService/{serviceId}")]
        public async Task<IActionResult> GetRolesPerService(Guid serviceId)
        {
            var result = await _dashboardService.GetApprovalGroups(serviceId);
            return Ok(new ApiResponse(result));
        }

        [HttpPost("GetMainServiceSummary")]
        public async Task<IActionResult> GetMainServiceSummaryAsync([FromBody] SelfService.Integration.Repositories.BpmRepository.Dtos.Dashboard.MainServiceSummaryDto input)
        {
            var result = await _dashboardService.GetMainDashboardStatistics(input);
            return Ok(new ApiResponse(result));
        }

        [HttpPost("requestPerStatus")]
        public async Task<IActionResult> requestPerStatus([FromBody] SelfService.Integration.Repositories.BpmRepository.Dtos.Dashboard.RequestSearchChartDto requestsearchdto)
        {
            var result = await _dashboardService.requestPerStatus(requestsearchdto);
            return Ok(new ApiResponse(result));
            //return Ok();
        }
        [HttpPost("subCategoryChart")]
        public async Task<IActionResult> subCategoryChart([FromBody] SelfService.Integration.Repositories.BpmRepository.Dtos.Dashboard.RequestSearchChartDto requestsearchdto)
        {
            var result = await _dashboardService.GetsubCategoryChart(requestsearchdto);
            return Ok(new ApiResponse(result));
            //return Ok();
        }

        [HttpGet("GetSubCategories/{id}")]
        public async Task<IActionResult> GetSubCategories(Guid id)
        {
            var result = await _dashboardService.GetSubCategories(id);
            return Ok(new ApiResponse(result));
        }

        [HttpGet("GetServicesByCatId/{id}")]
        public async Task<IActionResult> GetServicesByCatId(Guid id)
        {
            var result = await _dashboardService.GetServicesByCatId(id);
            return Ok(new ApiResponse(result));
        }

        [HttpPost("RequestSearch")]
        public async Task<IActionResult> RequestSearch([FromBody] BaseParam<RequestSearchDto> input)
        {
            var result = await _dashboardService.RequestSearch(input);
            return Ok(new ApiResponse(result));
        }

        [HttpGet("GetRequestDetails/{requestOrder}")]

        [ProducesResponseType(typeof(GenericGlobalResponse<RequestDetailDto>), (int)HttpStatusCode.OK)]
        public async Task<IActionResult> GetRequestDetails(string requestOrder)
        {
            var result = await _requestService.GetByIdForAdminAsync(requestOrder);
            return Ok(new ApiResponse(result));
        }

        [HttpGet("GetDepartmentGroupsFromKey/{categoryKey}")]
        public async Task<IActionResult> GetDepartmentGroupsFromKey(string categoryKey)
        {
            var result = await _dashboardService.GetDepartmentGroupsFromKey(categoryKey);
            return Ok(new ApiResponse(result));
        } 
        
        [HttpGet("GetUserAssets")]
        public async Task<IActionResult> GetUserAssets()
        {
            var userName = GetUserClaimByValue("user");
            var result = await _dashboardService.GetUserAssets(userName);
            return Ok(new ApiResponse(result));
        }
    }
}

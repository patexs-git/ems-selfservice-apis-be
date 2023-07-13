using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using SelfService.Domain.DTO.AdminDashboard;
using SelfService.Integration.Repositories.OracleRepository.Dtos.SpecialCircumstancesTransferRequest;
using SelfService.Services.Services.AdminDashboard;
using SelfService.Services.Services.AdminDashboard.Dto;
using System.Net;
using System.Threading.Tasks;
using Youxel;
using Youxel.Responses;

namespace SelfService.Api.Controllers
{
    [Route("api/admin-dashboard-checklist-req")]
    [ApiController]
    public class AdminDashboardRequestListController : IJusoorController
    {
        private readonly IAdminDashboardService _adminDashboardService;
        private readonly IConfiguration _configuration;

        public AdminDashboardRequestListController(IAdminDashboardService adminDashboardService, IConfiguration configuration)
        {
            _adminDashboardService = adminDashboardService;
            _configuration = configuration;
        }

        [AllowAnonymous]
        [HttpPost("add-admin-dashboard-checklist-req")]
        [ProducesResponseType(typeof(AddAdminDashboardRequestListDto), (int)HttpStatusCode.OK)]
        public async Task<IActionResult> AddAdminDashboardtRequest([FromBody] AddAdminDashboardRequestListDto dto)
        {
            var userEmail = GetUserClaimByValue("user");
            userEmail = userEmail + _configuration["MailDomainName"];
            var result = await _adminDashboardService.AddAdminDashboardRequestAsync(dto, userEmail, Language);
            return Ok(new ApiResponse(result));
        }

        [HttpPost("edit-admin-dashboard-checklist-req")]
        public async Task<IActionResult> EditAdminDashboardtRequest([FromBody] EditAdminDashboardRequestListDto dto)
        {
            var result = await _adminDashboardService.EditAdminDashboardRequestAsync(dto);
            return Ok(new ApiResponse(result));
        }

        [AllowAnonymous]
        [HttpPost("get-admin-dashboard-checklist-req")]
        [ProducesResponseType(typeof(GetAdminDashboardDtoRequestListDto), (int)HttpStatusCode.OK)]
        public async Task<IActionResult> GetAdminDashboardRequestListRequest(AdminDashboardRequestPaginationFilterDto model)
        {
            var result = await _adminDashboardService.GetAllRequestItems(model);
            return Ok(new ApiResponse(result));
        }

        [AllowAnonymous]
        [HttpPost("get-governer-dashboard-checklist-req-governer")]
        [ProducesResponseType(typeof(GetGovernerDashboardRequestListDto), (int)HttpStatusCode.OK)]
        public async Task<IActionResult> GetAllRequestItems(AdminDashboardGovernorRequestPaginationFilterDto model)
        {
            var result = await _adminDashboardService.GetAllRequestItemsGoverner(model);
            return Ok(new ApiResponse(result));
        }

        /// <summary>
        /// Get Statistics For All Requests
        /// </summary>
        /// <returns></returns>
        [HttpGet("get-statistics")]
        public async Task<IActionResult> GetStatistics()
        {
            var result = await _adminDashboardService.GetStatistics();
            return Ok(new ApiResponse(result));
        }

        /// <summary>
        /// Get Statistics For All Requests PendingOn Governor
        /// </summary>
        /// <returns></returns>
        [HttpGet("get-statistics-for-governor")]
        public async Task<IActionResult> GetStatisticsForGovernor()
        {
            var result = await _adminDashboardService.GetStatisticsForGovernor();
            return Ok(new ApiResponse(result));
        }

        [AllowAnonymous]
        [HttpPost("gov-excel-export-filter")]
        public async Task<IActionResult> GovExcelExportWithFilter([FromBody] AdminDashboardGovernorRequestFilterDto filter)
        {
            var result = await _adminDashboardService.GovExcelExportWithFilter(filter);

            return Ok(new ApiResponse(result));
        }

        /// <summary>
        /// Export Excel sheet for AdminDashboards in service-management page for Specific Service  (Admin JWT)
        /// </summary>
        /// <param name="filter"></param>
        /// <returns></returns>
        [AllowAnonymous]
        [HttpPost("exp-dashboard-admin")]
        public async Task<IActionResult> ExportAdminDashboardsForAdminAsync([FromBody] AdminDashboardRequestFilterDto filter)
        {
            var result = await _adminDashboardService.ExportRequestsForAdminDashboard(filter);

            return Ok(new ApiResponse(result));
        }

        [HttpPost("update-score-for-admin-dashboard-checklist-req")]
        public async Task<IActionResult> UpdateScoreAdminDashboardtRequest([FromBody] UpdateScoreForSpecialCircumstancesTransferRequestDto dto)
        {
            var result = await _adminDashboardService.UpdateScoreForAdminDashboardRequestAsync(dto);
            return Ok(new ApiResponse(result));
        }
    }
}

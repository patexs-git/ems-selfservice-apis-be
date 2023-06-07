using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SelfService.Services.Services.AdminDashboard;
using SelfService.Services.Services.AdminDashboard.Dto;
using System.Net;
using System.Threading.Tasks;
using Youxel.Responses;

namespace SelfService.Api.Controllers
{
    [Route("api/governer-dashboard-checklist-req")]
    [ApiController]
    public class GovernerDashboardRequestListController : ControllerBase
    {
        private readonly IAdminDashboardService _adminDashboardService;

        public GovernerDashboardRequestListController(IAdminDashboardService adminDashboardService)
        {
            _adminDashboardService = adminDashboardService;
        }

        //[AllowAnonymous]
        //[HttpPost("get-governer-dashboard-checklist-req-governer")]
        //[ProducesResponseType(typeof(GovernerDashboardRequestListDto), (int)HttpStatusCode.OK)]
        //public async Task<IActionResult> GetAllRequestItems(GovernerDashboardRequestModel model)
        //{
        //    var result = await _adminDashboardService.GetAllRequestItemsGoverner(model);
        //    return Ok(new ApiResponse(result));
        //}
    }
}

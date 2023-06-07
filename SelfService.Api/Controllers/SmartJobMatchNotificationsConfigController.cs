using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SelfService.Services.Services.SLARequirementsConfigService;
using SelfService.Services.Services.SLARequirementsConfigService.Dto;
using SelfService.Services.Services.SmartJobMatchNotificationsConfigService;
using SelfService.Services.Services.SmartJobMatchNotificationsConfigService.Dto;
using System.Net;
using System.Threading.Tasks;
using Youxel.Responses;

namespace SelfService.Api.Controllers
{
    [Route("api/smart-job-match-notifications-config")]
    [ApiController]
    public class SmartJobMatchNotificationsConfigController : Controller
    {
        private readonly ISmartJobMatchNotificationsConfigService _smartJobMatchNotificationsConfigService;
        /// <summary>
        /// Constructor
        /// </summary>
        public SmartJobMatchNotificationsConfigController(ISmartJobMatchNotificationsConfigService smartJobMatchNotificationsConfigService)
        {
            _smartJobMatchNotificationsConfigService = smartJobMatchNotificationsConfigService;
        }

        [AllowAnonymous]
        [HttpPost("edit-smart-job-match-notifications-config")]
        [ProducesResponseType(typeof(EditSmartJobMatchNotificationsConfigDto), (int)HttpStatusCode.OK)]
        public async Task<IActionResult> EditSmartJobMatchNotificationsConfig([FromBody] EditSmartJobMatchNotificationsConfigDto dto)
        {
            var result = await _smartJobMatchNotificationsConfigService.EditSmartJobMatchNotificationsConfig(dto);
            return Ok(new ApiResponse(result));
        }

        [AllowAnonymous]
        [HttpGet("get-smart-job-match-notifications-config")]
        [ProducesResponseType(typeof(SmartJobMatchNotificationsConfigDto), (int)HttpStatusCode.OK)]
        public async Task<IActionResult> GetAllSmartJobMatchNotificationsConfig()
        {
            var result = await _smartJobMatchNotificationsConfigService.GetAllSmartJobMatchNotificationsConfig();
            return Ok(new ApiResponse(result));
        }
    }
}

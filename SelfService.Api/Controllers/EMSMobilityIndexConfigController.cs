using DocumentFormat.OpenXml.Office2021.DocumentTasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.DependencyInjection;
using SelfService.Services.Services.EMSMobIndexConfigService;
using SelfService.Services.Services.EMSMobIndexConfigService.DTO;
using System.Net;
using System.Threading.Tasks;
using Youxel.Responses;

namespace SelfService.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class EMSMobilityIndexConfigController : ControllerBase
    {
        private readonly IEMSMobIndexConfigService _emsMobIndexConfigService;
        public EMSMobilityIndexConfigController(IEMSMobIndexConfigService emsMobIndexConfigService)
        {
            _emsMobIndexConfigService = emsMobIndexConfigService;
        }
        [AllowAnonymous]
        [HttpGet("get-ems-mobility-index-configuration")]
        [ProducesResponseType(typeof(EMSMobIndexConfigResponse), (int)HttpStatusCode.OK)]
        public async Task<IActionResult> GetEmsMobilityIndexConfiguration()
        {
            var result = await _emsMobIndexConfigService.GetAllMobIndexConfig();
            return Ok(new ApiResponse(result));
        }

        [AllowAnonymous]
        [HttpPost("edit-ems-mobility-index-configuration")]
        [ProducesResponseType(typeof(EMSMobIndexConfigResponse), (int)HttpStatusCode.OK)]
        public async Task<IActionResult> EditEmsMobilityIndexConfiguration(EMSMobIndexConfigRequest model)
        {
            var result = await _emsMobIndexConfigService.EditMobIndexConfig(model);
            return Ok(new ApiResponse(result));
        }
    }
}

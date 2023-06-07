using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SelfService.Api.Controllers.Base;
  using SelfService.Services.Services.SLARequirementsConfigService;
using SelfService.Services.Services.SLARequirementsConfigService.Dto;
using System.Net;
using System.Threading.Tasks;
using Youxel.Responses;

namespace SelfService.Api.Controllers
{
    [Route("api/sla-requirements-config")]
    [ApiController]
    public class SLARequirementsConfigController : BaseController
    {
        private readonly ISLARequirementsConfigService _sLARequirementsConfigService;
        /// <summary>
        /// Constructor
        /// </summary>
        public SLARequirementsConfigController(ISLARequirementsConfigService sLARequirementsConfigService)
        {
            _sLARequirementsConfigService = sLARequirementsConfigService;
        }

        [AllowAnonymous]
        [HttpPost("edit-sla-requirements-config")]
        [ProducesResponseType(typeof(EditSLARequirementsConfigDto), (int)HttpStatusCode.OK)]
        public async Task<IActionResult> EditSLARequirementsConfig([FromBody] EditSLARequirementsConfigDto dto)
        {
            var result = await _sLARequirementsConfigService.EditSLARequirementsConfig(dto);
            return Ok(new ApiResponse(result));
        }

        [AllowAnonymous]
        [HttpGet("get-sla-requirements-config")]
        [ProducesResponseType(typeof(SLARequirementsConfigDto), (int)HttpStatusCode.OK)]
        public async Task<IActionResult> GetAllSLARequirementsConfig()
        {
            var result = await _sLARequirementsConfigService.GetAllSLARequirementsConfig();
            return Ok(new ApiResponse(result));
        }

    }
}

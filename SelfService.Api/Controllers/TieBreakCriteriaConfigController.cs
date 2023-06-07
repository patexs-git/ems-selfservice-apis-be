using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
  using SelfService.Services.Services.TieBreakCriteriaConfig;
using SelfService.Services.Services.TieBreakCriteriaConfig.Dto;
using System.Net;
using System.Threading.Tasks;
using Youxel.Responses;

namespace SelfService.Api.Controllers
{
    [Route("api/tie-break-config")]
    [ApiController]
    public class TieBreakCriteriaConfigController : Controller
    {
        private readonly ITieBreakCriteriaConfigService _tieBreakConfigService;
        /// <summary>
        /// Constructor
        /// </summary>
        public TieBreakCriteriaConfigController(ITieBreakCriteriaConfigService tieBreakEngineConfigService)
        {
            _tieBreakConfigService = tieBreakEngineConfigService;
        }


        [AllowAnonymous]
        [HttpPost("edit-tie-break-configuration")]
        [ProducesResponseType(typeof(EditTieBreakCriteriaConfigDto), (int)HttpStatusCode.OK)]
        public async Task<IActionResult> EditTieBreakCriteriaConfig([FromBody] EditTieBreakCriteriaConfigDto dto)
        {
            var result = await _tieBreakConfigService.EditTieBreakCriteriaConfig(dto);
            return Ok(new ApiResponse(result));
        }

        [AllowAnonymous]
        [HttpGet("get-tie-break-configuration")]
        [ProducesResponseType(typeof(TieBreakCriteriaConfigDto), (int)HttpStatusCode.OK)]
        public async Task<IActionResult> GetAllTieBreakCriteriaConfig()
        {
            var result = await _tieBreakConfigService.GetAllTieBreakCriteriaConfig();
            return Ok(new ApiResponse(result));
        }

    }
}

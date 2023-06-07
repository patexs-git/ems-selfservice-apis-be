using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SelfService.Api.Controllers.Base;
using SelfService.Services.Services.ScoringEngineConfig;
using SelfService.Services.Services.ScoringEngineConfig.Dto;
using System.Net;
using System.Threading.Tasks;
using Youxel.Responses;

namespace SelfService.Api.Controllers
{
    [Route("api/scoring-engine-config")]
    [ApiController]
    public class ScoringEngineConfigController : BaseController
    {
        private readonly IScoringEngineConfigService _scoringEngineConfigService;
        /// <summary>
        /// Constructor
        /// </summary>
        public ScoringEngineConfigController(IScoringEngineConfigService scoringEngineConfigService)
        {
            _scoringEngineConfigService = scoringEngineConfigService;
        }


        [AllowAnonymous]
        [HttpPost("edit-scoring-engine-configuration")]
        [ProducesResponseType(typeof(AddScoringEngineConfigDto), (int)HttpStatusCode.OK)]
        public async Task<IActionResult> EditScoringEngineConfig([FromBody] AddScoringEngineConfigDto dto)
        {
            var result = await _scoringEngineConfigService.EditScoringEngineConfig(dto);
            return Ok(new ApiResponse(result));
        }

        [AllowAnonymous]
        [HttpGet("get-scoring-config-configuration")]
        [ProducesResponseType(typeof(ScoringEngineConfigDto), (int)HttpStatusCode.OK)]
        public async Task<IActionResult> GetAllScoringEngineConfiguration()
        {
            var result = await _scoringEngineConfigService.GetAllScoringEngineConfig();
            return Ok(new ApiResponse(result));
        }



    }
  
}

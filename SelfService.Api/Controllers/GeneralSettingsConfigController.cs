using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SelfService.Api.Controllers.Base;
using SelfService.Services.Services.GeneralSettingsConfigService;
using SelfService.Services.Services.GeneralSettingsConfigService.Dto;
using System.Net;
using System.Threading.Tasks;
using Youxel.Responses;

namespace SelfService.Api.Controllers
{
    [Route("api/general-settings-config")]
    [ApiController]
    public class GeneralSettingsConfigController : BaseController
    {
        private readonly IGeneralSettingsConfigService _generalSettingsConfigService;
        /// <summary>
        /// Constructor
        /// </summary>
        public GeneralSettingsConfigController(IGeneralSettingsConfigService generalSettingsConfigService)
        {
            _generalSettingsConfigService = generalSettingsConfigService;
        }

        [AllowAnonymous]
        [HttpPost("edit-general-settings-config")]
        [ProducesResponseType(typeof(EditGeneralSettingsConfigDto), (int)HttpStatusCode.OK)]
        public async Task<IActionResult> EditGeneralSettingsConfig([FromBody] EditGeneralSettingsConfigDto dto)
        {
            var result = await _generalSettingsConfigService.EditGeneralSettingsConfig(dto);
            return Ok(new ApiResponse(result));
        }

        [AllowAnonymous]
        [HttpGet("get-general-settings-config")]
        [ProducesResponseType(typeof(GeneralSettingsConfigDto), (int)HttpStatusCode.OK)]
        public async Task<IActionResult> GetAllGeneralSettingsConfig()
        {
            var result = await _generalSettingsConfigService.GetAllGeneralSettingsConfig();
            return Ok(new ApiResponse(result));
        }


    }
}

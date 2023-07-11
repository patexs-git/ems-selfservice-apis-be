using DocumentFormat.OpenXml.Office2021.DocumentTasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using SelfService.Services.Services.GeneralConfigService;
using SelfService.Services.Services.GeneralConfigService.DTO;
using System.Net;
using Youxel.Responses;
using System.Threading.Tasks;

namespace SelfService.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class GeneralConfigurationController : ControllerBase
    {
        private readonly IGeneralConfigService generalConfigService;
        public GeneralConfigurationController(IGeneralConfigService generalConfigService)
        {
            this.generalConfigService = generalConfigService;
        }
        [AllowAnonymous]
        [HttpGet("get-general-configurations")]
        [ProducesResponseType(typeof(GeneralConfigDTO), (int)HttpStatusCode.OK)]
        public async Task<IActionResult> GetGeneralConfigurations()
        {
            var result = await generalConfigService.GetGeneralConfiguration();
            return Ok(new ApiResponse(result));
        }
        [AllowAnonymous]
        [HttpPost("save-general-configurations")]
        [ProducesResponseType(typeof(GeneralConfigDTO), (int)HttpStatusCode.OK)]
        public async Task<IActionResult> SaveGeneralConfiguration(GeneralConfigDTO dto)
        {
            var result = await generalConfigService.SaveGeneralConfiguration(dto);
            return Ok(new ApiResponse(result));
        }
    }
}

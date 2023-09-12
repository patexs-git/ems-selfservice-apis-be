using DocumentFormat.OpenXml.Office2021.DocumentTasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using SelfService.Services.Services.MobilityEngineConfigurationService;
using SelfService.Services.Services.MobilityEngineConfigurationService.DTO;
using System.Net;
using System.Threading.Tasks;
using Youxel.Responses;

namespace SelfService.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class MobilityEngineConfigurationController : ControllerBase
    {
        private readonly IMobilityEngineConfigurationService mobilityEngineConfigurationService;
        public MobilityEngineConfigurationController(IMobilityEngineConfigurationService mobilityEngineConfigurationService)
        {
            this.mobilityEngineConfigurationService = mobilityEngineConfigurationService;
        }
        [AllowAnonymous]
        [HttpGet("get-mobility-engine-configurations")]
        [ProducesResponseType(typeof(MobilityEngineConfigResponse), (int)HttpStatusCode.OK)]
        public async Task<IActionResult> GetMobilityEngineConfiguration()
        {
            var result = await mobilityEngineConfigurationService.GetConfigrations();
            return Ok(new ApiResponse(result));
        }
        [AllowAnonymous]
        [HttpPost("save-mobility-engine-configuration")]
        [ProducesResponseType(typeof(MobilityEngineConfigResponse), (int)HttpStatusCode.OK)]
        public async Task<IActionResult> SaveMobilityEngineConfiguration(MobilityEngineConfigRequest model)
        {
            var result = await mobilityEngineConfigurationService.SaveConfigrations(model);
            return Ok(new ApiResponse(result));
        }
        
        [AllowAnonymous]
        [HttpPost("save-mobility-engine-configuration-sheet")]
        public async Task<IActionResult> SaveMobilityEngineConfigurationSheet([FromForm]IFormFile File)
        {
            var result = await mobilityEngineConfigurationService.SaveMobilityEngineConfigurationSheet(File);
            return Ok(new ApiResponse(result));
        }
        
        [AllowAnonymous]
        [HttpGet("get-mobility-engine-Violations")]
        public async Task<IActionResult> GetMobilityEngineViolations()
        {
            var result = await mobilityEngineConfigurationService.GetMobilityEngineViolations();
            return Ok(new ApiResponse(result));
        }
    }
}

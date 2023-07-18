using DocumentFormat.OpenXml.Office2021.DocumentTasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Net;
using Youxel.Responses;
using System.Threading.Tasks;
using SelfService.Services.Services.GeneralConfigService;
using SelfService.Services.Services.GeneralConfigService.DTO;
using SelfService.Services.Services.EMSGeneralConfigService.DTO;

namespace SelfService.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class EMSGeneralConfigurationController : ControllerBase
    {
        private readonly IEMSGeneralConfigService emsgeneralConfigService;
        public EMSGeneralConfigurationController(IEMSGeneralConfigService emsgeneralConfigService)
        {
            this.emsgeneralConfigService = emsgeneralConfigService;
        }
        [AllowAnonymous]
        [HttpGet("get-general-configurations")]
        [ProducesResponseType(typeof(EMSGeneralConfigResponse), (int)HttpStatusCode.OK)]
        public async Task<IActionResult> GetGeneralConfigurations()
        {
            var result = await emsgeneralConfigService.GetEMSGeneralConfiguration();
            return Ok(new ApiResponse(result));
        }
        [AllowAnonymous]
        [HttpPost("save-general-configurations")]
        [ProducesResponseType(typeof(EMSGeneralConfigResponse), (int)HttpStatusCode.OK)]
        public async Task<IActionResult> SaveEMSGeneralConfiguration(EMSGeneralConfigRequest dto)
        {
            var result = await emsgeneralConfigService.SaveEMSGeneralConfiguration(dto);
            return Ok(new ApiResponse(result));
        }
    }
}

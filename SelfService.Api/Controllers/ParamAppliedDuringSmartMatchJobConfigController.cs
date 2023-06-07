using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SelfService.Api.Controllers.Base;
using SelfService.Services.Services.ParamAppliedDuringSmartMatchJobConfigService;
using SelfService.Services.Services.ParamAppliedDuringSmartMatchJobConfigService.Dto;
using System.Net;
using System.Threading.Tasks;
using Youxel.Responses;

namespace SelfService.Api.Controllers
{
    [Route("api/param-applied-job-config")]
    [ApiController]
    public class ParamAppliedDuringSmartMatchJobConfigController : BaseController
    {
        private readonly IParamAppliedDuringSmartMatchJobConfigService _paramAppliedDuringSmartMatchJobConfigService;
        /// <summary>
        /// Constructor
        /// </summary>
        public ParamAppliedDuringSmartMatchJobConfigController(IParamAppliedDuringSmartMatchJobConfigService paramAppliedDuringSmartMatchJobConfigService)
        {
            _paramAppliedDuringSmartMatchJobConfigService = paramAppliedDuringSmartMatchJobConfigService;
        }

        [AllowAnonymous]
        [HttpPost("edit-param-applied-job-config")]
        [ProducesResponseType(typeof(EditParamAppliedDuringSmartMatchJobConfigDto), (int)HttpStatusCode.OK)]
        public async Task<IActionResult> EditParamAppliedDuringSmartMatchJobConfig([FromBody] EditParamAppliedDuringSmartMatchJobConfigDto dto)
        {
            var result = await _paramAppliedDuringSmartMatchJobConfigService.EditParamAppliedDuringSmartMatchJobConfig(dto);
            return Ok(new ApiResponse(result));
        }

        [AllowAnonymous]
        [HttpGet("get-param-applied-job-config")]
        [ProducesResponseType(typeof(ParamAppliedDuringSmartMatchJobConfigDto), (int)HttpStatusCode.OK)]
        public async Task<IActionResult> GetAllParamAppliedDuringSmartMatchJobConfig()
        {
            var result = await _paramAppliedDuringSmartMatchJobConfigService.GetAllParamAppliedDuringSmartMatchJobConfig();
            return Ok(new ApiResponse(result));
        }


    }
}

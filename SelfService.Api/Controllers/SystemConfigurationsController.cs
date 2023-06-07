using Youxel;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Net;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using SelfService.Api.Controllers.Base;
using SelfService.Services.Services.SelfServicesService;
using Youxel.Responses;
using SelfService.Services.Services.SelfServicesService.Dto;
using Swashbuckle.AspNetCore.Annotations;
using Youxel.BaseServices.Models;
using Youxel.Pagination;
using Youxel.Dtos.RequestAndResponse;
using SelfService.Services.Services.PrintServicesService;
using SelfService.Services.Services.PrintServicesService.ServiceFactory;
using SelfService.Services.Services.SystemConfigurationsService;
using SelfService.Services.Services.SystemConfigurationsService.Dto;

namespace SelfService.Api.Controllers
{
    /// <summary>
    /// System Configurations Controller
    /// </summary>
    [Route("Api/[Controller]")]
    [Authorize]
    [ApiController]
    public class SystemConfigurationsController : BaseController
    {
        private readonly ISystemConfigurationsService _systemConfigurations;

        /// <summary>
        /// Constructor
        /// </summary>
        /// <param name="systemConfigurations"></param>
        public SystemConfigurationsController(ISystemConfigurationsService systemConfigurations)
        {
            _systemConfigurations = systemConfigurations;
        }

        /// <summary>
        /// Get System Configurations (Portal JWT)
        /// </summary>
        /// <param name="configurationKey"></param>
        /// <returns></returns>
        [HttpPost("GetSystemConfigurationByKey")]
        [ProducesResponseType(typeof(GenericGlobalResponse<SystemConfigurationDto>), (int)HttpStatusCode.OK)]
        public async Task<IActionResult> GetSystemConfigurationByKeyAsync([FromBody] SystemConfigurationKey configurationKey)
        {
            var result = await _systemConfigurations.GetSystemConfigurationByKey(configurationKey.Key);
            return Ok(new ApiResponse(result));
        }
    }
}

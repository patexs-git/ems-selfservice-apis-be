using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using SelfService.Services.Services.ITReceiveRequestConfigurationService;
using SelfService.Services.Services.ITReceiveRequestConfigurationService.Dto;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Threading.Tasks;
using Youxel.Responses;

namespace SelfService.Api.Controllers
{
    [Route("api/it-receive-req-config")]
    [ApiController]
    public class ITReceiveRequestConfigurationController : ControllerBase
    {
        private readonly IITReceiveRequestConfigurationService _itReceiveReqConfigurationService;

        public ITReceiveRequestConfigurationController(IITReceiveRequestConfigurationService itReceiveReqConfigurationService)
        {
            _itReceiveReqConfigurationService = itReceiveReqConfigurationService;
        }

        [AllowAnonymous]
        [HttpPost("add-it-receive-req-configuration")]
        [ProducesResponseType(typeof(AddITReceiveChecklistConfigurationDto), (int)HttpStatusCode.OK)]
        public async Task<IActionResult> AddITReceiveRequestConfiguration([FromBody] AddITReceiveChecklistConfigurationDto dto)
        {
            var result = await _itReceiveReqConfigurationService.AddITReceiveRequestConfiguration(dto);
            return Ok(new ApiResponse(result));
        }

        [AllowAnonymous]
        [HttpPut("update-it-receive-req-configuration")]
        [ProducesResponseType(typeof(AddITReceiveChecklistConfigurationDto), (int)HttpStatusCode.OK)]
        public async Task<IActionResult> UpdateITReceiveConfiguration([FromBody] AddITReceiveChecklistConfigurationDto dto)//model need to be separate update model
        {
            var result = await _itReceiveReqConfigurationService.UpdateITReceiveRequestConfiguration(dto);
            return Ok(new ApiResponse(result));
        }

       

        [AllowAnonymous]
        [HttpDelete("delete-it-receive-req-configuration/{id}")]
        [ProducesResponseType(typeof(AddITReceiveChecklistConfigurationDto), (int)HttpStatusCode.OK)]
        public async Task<IActionResult> DeleteITReceiveConfiguration(Guid id)
        {
            var result = await _itReceiveReqConfigurationService.DeleteITReceiveRequestConfiguration(id);
            return Ok(new ApiResponse(result));
        }

        [AllowAnonymous]
        [HttpPost("get-it-receive-req-configuration")]
        [ProducesResponseType(typeof(ITReceiveChecklistConfigurationDto), (int)HttpStatusCode.OK)]
        public async Task<IActionResult> GetITReceiveRequestConfiguration(ITReceiveChecklistFilterRequestModel model)
        {
            var result = await _itReceiveReqConfigurationService.GetAllITReceiveRequestItems(model);
            return Ok(new ApiResponse(result));
        }

        [AllowAnonymous]
        [HttpGet("get-it-receive-req-configuration/{id}")]
        [ProducesResponseType(typeof(ITReceiveChecklistConfigurationDto), (int)HttpStatusCode.OK)]
        public async Task<IActionResult> GetITReceiveRequestConfigurationById(Guid id)
        {
            var result = await _itReceiveReqConfigurationService.GetByIdAsync(id);
            return Ok(new ApiResponse(result));
        }
    }
}

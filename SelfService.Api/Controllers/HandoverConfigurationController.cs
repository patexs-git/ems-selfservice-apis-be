using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using SelfService.Services.Services.HandoverChecklistConfigurationService;
using SelfService.Services.Services.HandoverChecklistConfigurationService.Dto;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Threading.Tasks;
using Youxel.Responses;

namespace SelfService.Api.Controllers
{
    [Route("api/handover-configuration")]
    [ApiController]
    public class HandoverConfigurationController : ControllerBase
    {
        private readonly IHandoverChecklistConfigurationService _handoverConfigurationService;

        public HandoverConfigurationController(IHandoverChecklistConfigurationService handoverConfigurationService)
        {
            _handoverConfigurationService = handoverConfigurationService;
        }

        [AllowAnonymous]
        [HttpPost("add-handover-configuration")]
        [ProducesResponseType(typeof(AddHandoverChecklistConfigurationDto), (int)HttpStatusCode.OK)]
        public async Task<IActionResult> AddHandoverConfiguration([FromBody] AddHandoverChecklistConfigurationDto dto)
        {
            var result = await _handoverConfigurationService.AddHandoverAsync(dto);
            return Ok(new ApiResponse(result));
        }

        [AllowAnonymous]
        [HttpPut("update-hanover-configuration")]
        [ProducesResponseType(typeof(AddHandoverChecklistConfigurationDto), (int)HttpStatusCode.OK)]
        public async Task<IActionResult> UpdateHandoverConfiguration([FromBody] AddHandoverChecklistConfigurationDto dto)//model need to be separate update model
        {
            var result = await _handoverConfigurationService.UpdateHandoverAsync(dto);
            return Ok(new ApiResponse(result));
        }

        [AllowAnonymous]
        [HttpDelete("delete-handover-configuration/{id}")]
        [ProducesResponseType(typeof(AddHandoverChecklistConfigurationDto), (int)HttpStatusCode.OK)]
        public async Task<IActionResult> DeleteHanoverConfiguration(Guid id)
        {
            var result = await _handoverConfigurationService.DeleteHandoverAsync(id);
            return Ok(new ApiResponse(result));
        }

        [AllowAnonymous]
        [HttpPost("get-hanover-configuration")]
        [ProducesResponseType(typeof(HandoverChecklistConfigurationDto), (int)HttpStatusCode.OK)]
        public async Task<IActionResult> GetHanoverConfiguration(HandoverChecklistFilterRequestModel model)
        {
            var result = await _handoverConfigurationService.GetAllHandoverItems(model);
            return Ok(new ApiResponse(result));
        }

        [AllowAnonymous]
        [HttpGet("get-hanover-configuration-req/{id}")]
        [ProducesResponseType(typeof(HandoverChecklistConfigurationDto), (int)HttpStatusCode.OK)]
        public async Task<IActionResult> GetHandoverConfigurationRequestById(Guid id)
        {
            var result = await _handoverConfigurationService.GetByIdAsync(id);
            return Ok(new ApiResponse(result));
        }

    }
}

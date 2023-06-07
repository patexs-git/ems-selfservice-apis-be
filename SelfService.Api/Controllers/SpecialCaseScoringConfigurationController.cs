using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SelfService.Api.Controllers.Base;
using SelfService.Entities.Entities;
using SelfService.Services.Services.SpecialCaseScoringConfigurationService;
using System.Net;
using System.Threading.Tasks;
using System;
using Youxel.Responses;
using SelfService.Services.Services.SpecialCaseScoringConfigurationService.Dto;
using SelfService.Services.Services.SpecialCircuTransferRequestService.Dto;

namespace SelfService.Api.Controllers
{
    [Route("api/special-case-scoring-configuration-req")]
    [ApiController]
    public class SpecialCaseScoringConfigurationController : BaseController
    {
        private readonly ISpecialCaseScoringConfigurationService _specialCaseScoringConfigurationService;

        /// <summary>
        /// Constructor
        /// </summary>
        public SpecialCaseScoringConfigurationController(ISpecialCaseScoringConfigurationService specialCaseScoringConfigurationService)
        {
            _specialCaseScoringConfigurationService = specialCaseScoringConfigurationService;
        }

        /// <summary>
        /// add-spic-circle-trans-req
        /// </summary>
        /// <param name="dto"></param>
        /// <returns></returns>
        [AllowAnonymous]
        [HttpPost("add-special-case-scoring-configuration-req")]
        [ProducesResponseType(typeof(AddSpecialCaseScoringConfigurationDto), (int)HttpStatusCode.OK)]
        public async Task<IActionResult> AddspecialCaseScoringConfigurationRequest([FromBody] AddSpecialCaseScoringConfigurationDto dto)
        {
            var result = await _specialCaseScoringConfigurationService.AddSpecialCaseScoring(dto);
            return Ok(new ApiResponse(result));
        }

        [AllowAnonymous]
        [HttpPut("update-special-case-scoring-configuration-req")]
        [ProducesResponseType(typeof(AddSpecialCaseScoringConfigurationDto), (int)HttpStatusCode.OK)]
        public async Task<IActionResult> UpdateSpecialCircuTransferRequest([FromBody] AddSpecialCaseScoringConfigurationDto dto)
        {
            var result = await _specialCaseScoringConfigurationService.UpdateSpecialCaseScoring(dto);
            return Ok(new ApiResponse(result));
        }

        [AllowAnonymous]
        [HttpDelete("delete-special-case-scoring-configuration-req/{id}")]
        [ProducesResponseType(typeof(AddSpecialCaseScoringConfigurationDto), (int)HttpStatusCode.OK)]
        public async Task<IActionResult> DeleteSspecialCaseScoringConfigurationRequest(Guid id)
        {
            var result = await _specialCaseScoringConfigurationService.DeleteSpecialCaseScoring(id);
            return Ok(new ApiResponse(result));
        }

        [AllowAnonymous]
        [HttpPost("get-special-case-scoring-configuration-req")]
        [ProducesResponseType(typeof(AddSpecialCaseScoringConfigurationDto), (int)HttpStatusCode.OK)]
        public async Task<IActionResult> GetspecialCaseScoringConfigurationRequest(SpecialCircuTrasnferReqFilter filter)
        {
            var result = await _specialCaseScoringConfigurationService.GetAllSpecialCaseScoringConfigurationRequest(filter);
            return Ok(new ApiResponse(result));
        }
        [AllowAnonymous]
        [HttpGet("get-special-case-scoring-configuration-req/{id}")]
        [ProducesResponseType(typeof(AddSpecialCaseScoringConfigurationDto), (int)HttpStatusCode.OK)]
        public async Task<IActionResult> GetspecialCaseScoringConfigurationRequestById(Guid id)
        {
            var result = await _specialCaseScoringConfigurationService.GetByIdAsync(id);
            return Ok(new ApiResponse(result));
        }
    }

}

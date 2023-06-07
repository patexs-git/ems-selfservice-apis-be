using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using SelfService.Services.Services.OnboardingChecklistConfigurationService;
using SelfService.Services.Services.OnboardingChecklistConfigurationService.Dto;
using SelfService.Services.Services.SpecialCaseScoringConfigurationService.Dto;
using System;
using System.Net;
using System.Threading.Tasks;
using Youxel.Responses;

namespace SelfService.Api.Controllers
{
    [Route("api/onboarding-checklist-configuration-req")]
    [ApiController]
    public class OnboardingChecklistConfigurationController : ControllerBase
    {
        private readonly IOnboardingChecklistConfigurationService _onboardingChecklistConfigurationService;

        public OnboardingChecklistConfigurationController(IOnboardingChecklistConfigurationService onboardingChecklistConfigurationService)
        {
            _onboardingChecklistConfigurationService = onboardingChecklistConfigurationService;
        }

        /// <summary>
        /// add-spic-circle-trans-req
        /// </summary>
        /// <param name="dto"></param>
        /// <returns></returns>
        [AllowAnonymous]
        [HttpPost("add-onboarding-checklist-configuration-req")]
        [ProducesResponseType(typeof(AddOnboardingChecklistConfigurationDto), (int)HttpStatusCode.OK)]
        public async Task<IActionResult> AddOnboardingChecklistConfigurationRequest([FromBody] AddOnboardingChecklistConfigurationDto dto)
        {
            var result = await _onboardingChecklistConfigurationService.AddOnboardingConfig(dto);
            return Ok(new ApiResponse(result));
        }
        [AllowAnonymous]
        [HttpPut("update-onboarding-checklist-configuration-req")]
        [ProducesResponseType(typeof(AddOnboardingChecklistConfigurationDto), (int)HttpStatusCode.OK)]
        public async Task<IActionResult> UpdateSpecialCircuTransferRequest([FromBody] AddOnboardingChecklistConfigurationDto dto)//model need to be separate update model
        {
            var result = await _onboardingChecklistConfigurationService.UpdateOnboardingConfig(dto);
            return Ok(new ApiResponse(result));
        }

        [AllowAnonymous]
        [HttpDelete("delete-onboarding-checklist-configuration-req/{id}")]
        [ProducesResponseType(typeof(AddSpecialCaseScoringConfigurationDto), (int)HttpStatusCode.OK)]
        public async Task<IActionResult> DeleteOnboardingChecklistConfigurationRequest(Guid id)
        {
            var result = await _onboardingChecklistConfigurationService.DeleteOnboardingConfig(id);
            return Ok(new ApiResponse(result));
        }

        [AllowAnonymous]
        [HttpPost("get-onboarding-checklist-configuration-req")]
        [ProducesResponseType(typeof(OnboardingChecklistConfigurationDto), (int)HttpStatusCode.OK)]
        public async Task<IActionResult> GetOnboardingChecklistConfigurationRequest(OnboardingFilterRequestModel model)
        {
            var result = await _onboardingChecklistConfigurationService.GetAllOnboardingConfig(model);
            return Ok(new ApiResponse(result));
        }
        [AllowAnonymous]
        [HttpGet("get-onboarding-checklist-configuration-req-by-id/{id}")]
        [ProducesResponseType(typeof(OnboardingChecklistConfigurationDto), (int)HttpStatusCode.OK)]
        public async Task<IActionResult> GetOnboardingChecklistConfigurationRequestById(Guid id)
        {
            var result = await _onboardingChecklistConfigurationService.GetByIdAsync(id);
            return Ok(new ApiResponse(result));
        }
    }
}

using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using SelfService.Services.Services.EMSExpireEmpWorkingPeriodService;
using SelfService.Services.Services.EMSExpireEmpWorkingPeriodService.DTO;
using SelfService.Services.Services.EMSFlowsDashboardService.DTO;
using System;
using System.Net;
using System.Threading.Tasks;
using Youxel;
using Youxel.Responses;

namespace SelfService.Api.Controllers
{


    [Route("api/[controller]")]
    [ApiController]
    public class EMSRotationTenureExtensionController : IJusoorController
    {
        private readonly IEMSCandidateRotationDurationExtensionService _expireEmpWorkingPeriodService;
        private readonly IConfiguration _configuration;

        public EMSRotationTenureExtensionController(IEMSCandidateRotationDurationExtensionService expireEmpWorkingPeriodService,
            IConfiguration configuration)
        {
            _expireEmpWorkingPeriodService = expireEmpWorkingPeriodService;
            _configuration = configuration;
        }

        [HttpGet("rotation-tenure-ending-notifcation-list")]
        [ProducesResponseType(typeof(EMSCandidateRotationDurationExtensionResponse), (int)HttpStatusCode.OK)]
        public async Task<IActionResult> RotationTenureEndingNotificationList()
        {
            var Result = await _expireEmpWorkingPeriodService.RotationTenureEndingNotificationList();
            return Ok(Result);
        }

        [HttpPost("rotation-tenure-ending-grid-view")]
        [ProducesResponseType(typeof(EMSCandidateRotationDurationExtensionResponse), (int)HttpStatusCode.OK)]
        public async Task<IActionResult> RotationTenureEndingGridView(EMSCandidateRotationDurationExtensionGridRequest model)
        {
            var userId = GetUserClaimByValue("user");
            var domain = _configuration["MailDomainName"];

            model.UserId = userId;
            model.Domain = domain;
            model.Language = Language;

            var Result = await _expireEmpWorkingPeriodService.RotationTenureEndingGridView(model);
            return Ok(Result);
        }

        [HttpPost("update-tenure-rotation-extension-status")]
        public async Task<IActionResult> UpdateTenureRotationExtensionStauts(EMSExtendRotationRequest model)
        {
            var Result = await _expireEmpWorkingPeriodService.UpdateTenureRotationExtensionStauts(model);
            return Ok(Result);
        }

        [HttpPost("is-rotation-extension-request-valid")]
        public async Task<IActionResult> IsRotationExtensionRequestValid(RotationExtensionRequestValidationDto dto)
        {
            var userEmail = GetUserClaimByValue("user");
            userEmail = userEmail + _configuration["MailDomainName"];
            var result = await _expireEmpWorkingPeriodService.IsRotationExtensionRequestValid(dto, userEmail, Language);
            return Ok(new ApiResponse(result));
        }
    }
    
}

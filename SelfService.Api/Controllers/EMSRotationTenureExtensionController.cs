using Microsoft.AspNetCore.Mvc;
using SelfService.Services.Services.EMSExpireEmpWorkingPeriodService;
using SelfService.Services.Services.EMSExpireEmpWorkingPeriodService.DTO;
using SelfService.Services.Services.EMSFlowsDashboardService.DTO;
using System;
using System.Net;
using System.Threading.Tasks;
using Youxel;

namespace SelfService.Api.Controllers
{


    [Route("api/[controller]")]
    [ApiController]
    public class EMSRotationTenureExtensionController : IJusoorController
    {
        private readonly IEMSCandidateRotationDurationExtensionService _expireEmpWorkingPeriodService;
        public EMSRotationTenureExtensionController(IEMSCandidateRotationDurationExtensionService expireEmpWorkingPeriodService)
        {
            _expireEmpWorkingPeriodService = expireEmpWorkingPeriodService;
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
            model.UserId = userId;
            var Result = await _expireEmpWorkingPeriodService.RotationTenureEndingGridView(model);
            return Ok(Result);
        }

        [HttpPut("update-tenure-rotation-extension-status/{Id}")]
        public async Task<IActionResult> UpdateTenureRotationExtensionStauts(Guid Id)
        {
            var Result = await _expireEmpWorkingPeriodService.UpdateTenureRotationExtensionStauts(Id);
            return Ok(Result);
        }
    }
    
}

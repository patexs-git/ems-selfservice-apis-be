using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using SelfService.Services.Services.EMSTempAssignmentDashboardService.DTO;
using SelfService.Services.Services.EMSTempAssignmentService;
using System.Net;
using System.Threading.Tasks;
using Youxel.Responses;

namespace SelfService.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class EMSTemporaryAssignmentDashboardController : ControllerBase
    {
        private readonly IEMSTempAssignmentDashboardService _emstempAssignmentDashboardService;
        public EMSTemporaryAssignmentDashboardController(IEMSTempAssignmentDashboardService emstempAssignmentDashboardService)
        {
            _emstempAssignmentDashboardService = emstempAssignmentDashboardService;
        }

        [AllowAnonymous]
        [HttpPost("requests-based-years")]
        [ProducesResponseType(typeof(TempAssignmentBasedYearsResponse), (int)HttpStatusCode.OK)]
        public async Task<IActionResult> RequestsBasedYears(TempAssignmentBasedYearsRequest request)
        {
            var result = await _emstempAssignmentDashboardService.GetRequestsBasedYears(request);
            return Ok(new ApiResponse(result));
        }

        [AllowAnonymous]
        [HttpPost("requests-based-status")]
        [ProducesResponseType(typeof(TempAssignmentBasedStatusResponse), (int)HttpStatusCode.OK)]
        public async Task<IActionResult> RequestsBasedStatus(TempAssignmentDashboardRequest request)
        {
            var result = await _emstempAssignmentDashboardService.GetRequestsBasedStatus(request);
            return Ok(new ApiResponse(result));
        }

        [AllowAnonymous]
        [HttpPost("requests-based-grade")]
        [ProducesResponseType(typeof(TempAssignmentBasedGradeResponse), (int)HttpStatusCode.OK)]
        public async Task<IActionResult> RequestsBasedGrade(TempAssignmentDashboardRequest request)
        {
            var result = await _emstempAssignmentDashboardService.GetRequestsBasedGrade(request);
            return Ok(new ApiResponse(result));
        }

        [AllowAnonymous]
        [HttpPost("requests-based-sector")]
        [ProducesResponseType(typeof(TempAssignmentBasedSectorResponse), (int)HttpStatusCode.OK)]
        public async Task<IActionResult> RequestsBasedSector(TempAssignmentDashboardRequest request)
        {
            var result = await _emstempAssignmentDashboardService.GetRequestsBasedSector(request);
            return Ok(new ApiResponse(result));
        }

        [AllowAnonymous]
        [HttpPost("requests-based-job-title")]
        [ProducesResponseType(typeof(TempAssignmentBasedJobTitleResponse), (int)HttpStatusCode.OK)]
        public async Task<IActionResult> RequestsBasedJobTitle(TempAssignmentDashboardRequest request)
        {
            var result = await _emstempAssignmentDashboardService.GetRequestsBasedJobTitle(request);
            return Ok(new ApiResponse(result));
        }

        [AllowAnonymous]
        [HttpPost("requests-based-location")]
        [ProducesResponseType(typeof(TempAssignmentBasedLocationResponse), (int)HttpStatusCode.OK)]
        public async Task<IActionResult> RequestsBasedLocation(TempAssignmentDashboardRequest request)
        {
            var result = await _emstempAssignmentDashboardService.GetRequestsBasedLocation(request);
            return Ok(new ApiResponse(result));
        }
    }
}

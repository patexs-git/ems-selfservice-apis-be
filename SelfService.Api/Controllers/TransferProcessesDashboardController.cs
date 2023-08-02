using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using SelfService.Entities.Entities;
using SelfService.Services.Services.EMSMobIndexConfigService.DTO;
using SelfService.Services.Services.EMSTransferProcessDashboardService;
using SelfService.Services.Services.EMSTransferProcessDashboardService.DTO;
using System.Net;
using System.Threading.Tasks;
using Youxel.Responses;

namespace SelfService.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class TransferProcessesDashboardController : ControllerBase
    {
        private readonly IEMSTransferProcessDashboardService _eMSTransferProcessDashboardService;
        public TransferProcessesDashboardController(IEMSTransferProcessDashboardService eMSTransferProcessDashboardService)
        {
            _eMSTransferProcessDashboardService = eMSTransferProcessDashboardService;
        }
        [AllowAnonymous]
        [HttpPost("requests-based-years")]
        [ProducesResponseType(typeof(TransferProcessResponse), (int)HttpStatusCode.OK)]
        public async Task<IActionResult> RequestsBasedYears(TransferProcessBasedYearsRequest request)
        {
            var result = await _eMSTransferProcessDashboardService.GetRequestsBasedYears(request);
            return Ok(new ApiResponse(result)); 
        }

        [AllowAnonymous]
        [HttpPost("requests-based-status")]
        [ProducesResponseType(typeof(TransferProcessBasedStatusResponse), (int)HttpStatusCode.OK)]
        public async Task<IActionResult> RequestsBasedStatus(TransferProcessDashboardRequest request)
        {
            var result = await _eMSTransferProcessDashboardService.GetRequestsBasedStatus(request);
            return Ok(new ApiResponse(result));
        }
        
        [AllowAnonymous]
        [HttpPost("requests-based-grade")]
        [ProducesResponseType(typeof(TransferProcessBasedGradeResponse), (int)HttpStatusCode.OK)]
        public async Task<IActionResult> RequestsBasedGrade(TransferProcessDashboardRequest request)
        {
            var result = await _eMSTransferProcessDashboardService.GetRequestsBasedGrade(request);
            return Ok(new ApiResponse(result));
        }
        [AllowAnonymous]
        [HttpPost("requests-based-sector")]
        [ProducesResponseType(typeof(TransferProcessBasedSectorResponse), (int)HttpStatusCode.OK)]
        public async Task<IActionResult> RequestsBasedSector(TransferProcessDashboardRequest request)
        {
            var result = await _eMSTransferProcessDashboardService.GetRequestsBasedSector(request);
            return Ok(new ApiResponse(result));
        }

        [AllowAnonymous]
        [HttpPost("requests-based-port")]
        [ProducesResponseType(typeof(TransferProcessBasedPortResponse), (int)HttpStatusCode.OK)]
        public async Task<IActionResult> RequestsBasedPorts(TransferProcessDashboardRequest request)
        {
            var result = await _eMSTransferProcessDashboardService.GetRequestsBasedPort(request);
            return Ok(new ApiResponse(result));
        }

        [AllowAnonymous]
        [HttpPost("requests-based-job-title")]
        [ProducesResponseType(typeof(TransferProcessBasedJobTitleResponse), (int)HttpStatusCode.OK)]
        public async Task<IActionResult> RequestsBasedJobTitle(TransferProcessDashboardRequest request)
        {
            var result = await _eMSTransferProcessDashboardService.GetRequestsBasedJobTitle(request);
            return Ok(new ApiResponse(result));
        }

        [AllowAnonymous]
        [HttpPost("requests-based-finanical-impact")]
        [ProducesResponseType(typeof(TransferProcessBasedFinanicalImpactResponse), (int)HttpStatusCode.OK)]
        public async Task<IActionResult> RequestsBasedFinanicalImpact(TransferProcessDashboardRequest request)
        {
            var result = await _eMSTransferProcessDashboardService.GetRequestsBasedFinanicalImpact(request);
            return Ok(new ApiResponse(result));
        }
    }
}

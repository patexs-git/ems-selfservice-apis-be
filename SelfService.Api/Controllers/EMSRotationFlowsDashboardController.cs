using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using SelfService.Services.Services.EMSFlowsDashboardService;
using SelfService.Services.Services.EMSFlowsDashboardService.DTO;
using SelfService.Services.Services.EMSRotationSpecialDashboard;
using System;
using System.Net;
using System.Threading.Tasks;
using Youxel.Responses;

namespace SelfService.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class EMSRotationFlowsDashboardController : ControllerBase
    {
        private readonly IEMSFlowsDashboardService _eMSFlowsDashboardService;
        private readonly IEMSRotationSpecialDashboardService _emsRotationSpecialDashboardService;
        public EMSRotationFlowsDashboardController(IEMSFlowsDashboardService eMSFlowsDashboardService, IEMSRotationSpecialDashboardService emsRotationSpecialDashboardService)
        {
            _eMSFlowsDashboardService = eMSFlowsDashboardService;
            _emsRotationSpecialDashboardService = emsRotationSpecialDashboardService;
    }

        [AllowAnonymous]
        [HttpPost("requests-based-status")]
        [ProducesResponseType(typeof(FlowsBasedStatusResponse), (int)HttpStatusCode.OK)]
        public async Task<IActionResult> RequestsBasedStatus(FlowsDashboardRequest request)
        {
            var result = await _eMSFlowsDashboardService.GetRequestsBasedStatus(request);
            return Ok(new ApiResponse(result));
        }

        [AllowAnonymous]
        [HttpPost("requests-based-grade")]
        [ProducesResponseType(typeof(FlowsBasedGradeResponse), (int)HttpStatusCode.OK)]
        public async Task<IActionResult> RequestsBasedGrade(FlowsDashboardRequest request)
        {
            var result = await _eMSFlowsDashboardService.GetRequestsBasedGrade(request);
            return Ok(new ApiResponse(result));
        }

        [AllowAnonymous]
        [HttpPost("requests-based-job-title")]
        [ProducesResponseType(typeof(FlowsBasedJobTitleResponse), (int)HttpStatusCode.OK)]
        public async Task<IActionResult> RequestsBasedJobTitle(FlowsDashboardRequest request)
        {
            var result = await _eMSFlowsDashboardService.GetRequestsBasedJobTitle(request);
            return Ok(new ApiResponse(result));
        }

        [AllowAnonymous]
        [HttpPost("requests-based-sector")]
        [ProducesResponseType(typeof(FlowsBasedJobTitleResponse), (int)HttpStatusCode.OK)]
        public async Task<IActionResult> RequestsBasedSector(FlowsDashboardRequest request)
        {
            var result = await _eMSFlowsDashboardService.GetRequestsBasedSector(request);
            return Ok(new ApiResponse(result));
        }
        
        [AllowAnonymous]
        [HttpPost("requests-based-year")]
        [ProducesResponseType(typeof(FlowsBasedYearResponse), (int)HttpStatusCode.OK)]
        public async Task<IActionResult> RequestsBasedYear(FlowsBasedYearRequest request)
        {
            var result = await _eMSFlowsDashboardService.GetRequestsBasedYear(request);
            return Ok(new ApiResponse(result));
        }

        [AllowAnonymous]
        [HttpPost("requests-based-finanical-impact")]
        [ProducesResponseType(typeof(FlowsBasedFinanicalImapctResponse), (int)HttpStatusCode.OK)]
        public async Task<IActionResult> RequestsBasedFinanicalImpact(FlowsDashboardRequest request)
        {
            var result = await _eMSFlowsDashboardService.GetRequestsBasedFinanicalImapact(request);
            return Ok(new ApiResponse(result));
        }

        [AllowAnonymous]
        [HttpPost("requests-based-location")]
        [ProducesResponseType(typeof(FlowsBasedLocationResponse), (int)HttpStatusCode.OK)]
        public async Task<IActionResult> RequestsBasedLocation(FlowsDashboardRequest request)
        {
            var result = await _eMSFlowsDashboardService.GetRequestsBasedLocation(request);
            return Ok(new ApiResponse(result));
        }

        [AllowAnonymous]
        [HttpPost("requests-based-source-destination")]
        [ProducesResponseType(typeof(FlowsBasedSourceDestinationResponse), (int)HttpStatusCode.OK)]
        public async Task<IActionResult> RequestsBasedSoruceDestination(FlowsDashboardRequest request)
        {
            var result = await _eMSFlowsDashboardService.GetRequestsBasedSourceDestination(request);
            return Ok(new ApiResponse(result));
        }

        [AllowAnonymous]
        [HttpGet("years-drop-down/{processType}")]
        public async Task<IActionResult> YearsDropDown(Guid processType)
        {
            var result = await _eMSFlowsDashboardService.GetDropDownYears(processType);
            return Ok(new ApiResponse(result));
        }

        [AllowAnonymous]
        [HttpGet("get-no-employees")]
        public async Task<IActionResult> GetNoEmployees()
        {
            var result = await _emsRotationSpecialDashboardService.GetEMSRotationSpecialNoEmployeesDashboard();
            return Ok(new ApiResponse(result));
        }

        [AllowAnonymous]
        [HttpGet("satisfaction-and-not-satisfaction-score")]
        public async Task<IActionResult> SatisfactionAndNotSatisfactionScore()
        {
            var result = await _emsRotationSpecialDashboardService.GetEMSRotationSpecialTotalsatisfactionScoreDashboard();
            return Ok(new ApiResponse(result));
        }

        [AllowAnonymous]
        [HttpGet("satisfaction-and-not-satisfaction-score-per-port")]
        public async Task<IActionResult> SatisfactionAndNotSatisfactionScorePerPort()
        {
            var result = await _emsRotationSpecialDashboardService.GetEMSRotationSpecialSatisfactionScorePerPortDashboard();
            return Ok(new ApiResponse(result));
        }

        [AllowAnonymous]
        [HttpGet("top-5-port-perference")]
        public async Task<IActionResult> Top5PortPerence()
        {
            var result = await _emsRotationSpecialDashboardService.GetEMSRotationSpecialTop5PortPreferenceDashboard();
            return Ok(new ApiResponse(result));
        }
        [AllowAnonymous]
        [HttpGet("employee-distribution")]
        public async Task<IActionResult> EmployeeDistribution()
        {
            var result = await _emsRotationSpecialDashboardService.GetEMSRotationSpecialEmployeeDistributionDashboard();
            return Ok(new ApiResponse(result));
        }

        //[AllowAnonymous]
        //[HttpGet("employee-rotated-exempted")]
        //public async Task<IActionResult> EmployeeRotatedExempted()
        //{
        //    var result = await _emsRotationSpecialDashboardService.GetEMSRotationSpecialEmployeesRotatedExemptedDashboard();
        //    return Ok(new ApiResponse(result));
        //}

        [AllowAnonymous]
        [HttpGet("employee-demand-supply")]
        public async Task<IActionResult> EmployeeDemandSupply()
        {
            var result = await _emsRotationSpecialDashboardService.GetEMSRotationSpecialDemandAndSupplyDashboard();
            return Ok(new ApiResponse(result));
        }

        #region old Transfer
        //[AllowAnonymous]
        //[HttpPost("requests-based-years")]
        //[ProducesResponseType(typeof(TransferProcessResponse), (int)HttpStatusCode.OK)]
        //public async Task<IActionResult> RequestsBasedYears(TransferProcessBasedYearsRequest request)
        //{
        //    var result = await _eMSTransferProcessDashboardService.GetRequestsBasedYears(request);
        //    return Ok(new ApiResponse(result));
        //}

        //[AllowAnonymous]
        //[HttpPost("requests-based-status")]
        //[ProducesResponseType(typeof(TransferProcessBasedStatusResponse), (int)HttpStatusCode.OK)]
        //public async Task<IActionResult> RequestsBasedStatus(TransferProcessDashboardRequest request)
        //{
        //    var result = await _eMSTransferProcessDashboardService.GetRequestsBasedStatus(request);
        //    return Ok(new ApiResponse(result));
        //}

        //[AllowAnonymous]
        //[HttpPost("requests-based-grade")]
        //[ProducesResponseType(typeof(TransferProcessBasedGradeResponse), (int)HttpStatusCode.OK)]
        //public async Task<IActionResult> RequestsBasedGrade(TransferProcessDashboardRequest request)
        //{
        //    var result = await _eMSTransferProcessDashboardService.GetRequestsBasedGrade(request);
        //    return Ok(new ApiResponse(result));
        //}
        //[AllowAnonymous]
        //[HttpPost("requests-based-sector")]
        //[ProducesResponseType(typeof(TransferProcessBasedSectorResponse), (int)HttpStatusCode.OK)]
        //public async Task<IActionResult> RequestsBasedSector(TransferProcessDashboardRequest request)
        //{
        //    var result = await _eMSTransferProcessDashboardService.GetRequestsBasedSector(request);
        //    return Ok(new ApiResponse(result));
        //}

        //[AllowAnonymous]
        //[HttpPost("requests-based-port")]
        //[ProducesResponseType(typeof(TransferProcessBasedPortResponse), (int)HttpStatusCode.OK)]
        //public async Task<IActionResult> RequestsBasedPorts(TransferProcessDashboardRequest request)
        //{
        //    var result = await _eMSTransferProcessDashboardService.GetRequestsBasedPort(request);
        //    return Ok(new ApiResponse(result));
        //}

        //[AllowAnonymous]
        //[HttpPost("requests-based-job-title")]
        //[ProducesResponseType(typeof(TransferProcessBasedJobTitleResponse), (int)HttpStatusCode.OK)]
        //public async Task<IActionResult> RequestsBasedJobTitle(TransferProcessDashboardRequest request)
        //{
        //    var result = await _eMSTransferProcessDashboardService.GetRequestsBasedJobTitle(request);
        //    return Ok(new ApiResponse(result));
        //}

        //[AllowAnonymous]
        //[HttpPost("requests-based-finanical-impact")]
        //[ProducesResponseType(typeof(TransferProcessBasedFinanicalImpactResponse), (int)HttpStatusCode.OK)]
        //public async Task<IActionResult> RequestsBasedFinanicalImpact(TransferProcessDashboardRequest request)
        //{
        //    var result = await _eMSTransferProcessDashboardService.GetRequestsBasedFinanicalImpact(request);
        //    return Ok(new ApiResponse(result));
        //}
        #endregion

        #region Old Temp
        //[AllowAnonymous]
        //[HttpPost("requests-based-years")]
        //[ProducesResponseType(typeof(TempAssignmentBasedYearsResponse), (int)HttpStatusCode.OK)]
        //public async Task<IActionResult> RequestsBasedYears(TempAssignmentBasedYearsRequest request)
        //{
        //    var result = await _emstempAssignmentDashboardService.GetRequestsBasedYears(request);
        //    return Ok(new ApiResponse(result));
        //}

        //[AllowAnonymous]
        //[HttpPost("requests-based-status")]
        //[ProducesResponseType(typeof(TempAssignmentBasedStatusResponse), (int)HttpStatusCode.OK)]
        //public async Task<IActionResult> RequestsBasedStatus(TempAssignmentDashboardRequest request)
        //{
        //    var result = await _emstempAssignmentDashboardService.GetRequestsBasedStatus(request);
        //    return Ok(new ApiResponse(result));
        //}

        //[AllowAnonymous]
        //[HttpPost("requests-based-grade")]
        //[ProducesResponseType(typeof(TempAssignmentBasedGradeResponse), (int)HttpStatusCode.OK)]
        //public async Task<IActionResult> RequestsBasedGrade(TempAssignmentDashboardRequest request)
        //{
        //    var result = await _emstempAssignmentDashboardService.GetRequestsBasedGrade(request);
        //    return Ok(new ApiResponse(result));
        //}

        //[AllowAnonymous]
        //[HttpPost("requests-based-sector")]
        //[ProducesResponseType(typeof(TempAssignmentBasedSectorResponse), (int)HttpStatusCode.OK)]
        //public async Task<IActionResult> RequestsBasedSector(TempAssignmentDashboardRequest request)
        //{
        //    var result = await _emstempAssignmentDashboardService.GetRequestsBasedSector(request);
        //    return Ok(new ApiResponse(result));
        //}

        //[AllowAnonymous]
        //[HttpPost("requests-based-job-title")]
        //[ProducesResponseType(typeof(TempAssignmentBasedJobTitleResponse), (int)HttpStatusCode.OK)]
        //public async Task<IActionResult> RequestsBasedJobTitle(TempAssignmentDashboardRequest request)
        //{
        //    var result = await _emstempAssignmentDashboardService.GetRequestsBasedJobTitle(request);
        //    return Ok(new ApiResponse(result));
        //}

        //[AllowAnonymous]
        //[HttpPost("requests-based-location")]
        //[ProducesResponseType(typeof(TempAssignmentBasedLocationResponse), (int)HttpStatusCode.OK)]
        //public async Task<IActionResult> RequestsBasedLocation(TempAssignmentDashboardRequest request)
        //{
        //    var result = await _emstempAssignmentDashboardService.GetRequestsBasedLocation(request);
        //    return Ok(new ApiResponse(result));
        //}
        #endregion
    }
}

using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using SelfService.Domain.DTO.EmsReport;
using SelfService.Services.Services.EMS;
using SelfService.Services.Services.EMSReport;
using Youxel.Responses;

namespace SelfService.Api.Controllers
{
    [Route("api/[controller]")]
    [Authorize]
    [ApiController]
    public class EmsReportController : ControllerBase
    {
        private readonly IEMSReportService _eMSReportService;

        /// <inheritdoc />
        public EmsReportController(IEMSReportService eMSReportService)
        {
            _eMSReportService = eMSReportService;
        }

        /// <summary>
        /// Get Requests For Internal Job Posting
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        [AllowAnonymous]
        [HttpGet("Get-Requests-For-Internal-Job-Posting")]
        public IActionResult GetRequestsForInternalJobPosting([FromQuery] InternalJobPostingDto dto)
        {
            var Response = _eMSReportService.GetRequestsForLogReport_InternalJobPosting(dto);
            return Ok(new ApiResponse(Response));
        }
    }
}

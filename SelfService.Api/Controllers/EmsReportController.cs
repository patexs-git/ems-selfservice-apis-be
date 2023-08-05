using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using SelfService.Domain.DTO.EmsReport;
using SelfService.Services.Services.EMS;
using SelfService.Services.Services.EMSReport;
using System.Threading.Tasks;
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
        [HttpPost("get-requests-for-internal-job-posting")]
        public IActionResult GetRequestsForInternalJobPosting(InternalJobPostingDto dto)
        {
            var Response = _eMSReportService.GetRequestsForLogReportInternalJobPosting(dto);
            return Ok(new ApiResponse(Response));
        }

        [AllowAnonymous]
        [HttpPost("get-requests-for-temporary-assignment")]
        public async Task<IActionResult>  GetRequestsForTempAssignment(EMSReportTempAssignRequest dto)
        {
            var Response =  await _eMSReportService.GetRequestsForLogReportTempAssign(dto);
            return Ok(new ApiResponse(Response));
        }

        /// <summary>
        /// Get Requests For Internal Job Posting
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        [AllowAnonymous]
        [HttpPost("get-requests-for-Transfer-Process")]
        public async Task<IActionResult> GetRequestsForTransferProcess(EMSReportTransferProcessRequest dto)
        {
            var Response = await _eMSReportService.GetRequestsForLogReportTransferProcess(dto);
            return Ok(new ApiResponse(Response));
        }
    }
}

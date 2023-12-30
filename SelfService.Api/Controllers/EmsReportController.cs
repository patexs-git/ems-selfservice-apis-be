using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using SelfService.Domain.DTO.EmsReport;
using SelfService.Services.Services.EMS;
using SelfService.Services.Services.EMSReport;
using System.Threading.Tasks;
using Youxel;
using Youxel.Responses;

namespace SelfService.Api.Controllers
{
    [Route("api/[controller]")]
    [Authorize]
    [ApiController]
    public class EmsReportController : IJusoorController
    {
        private readonly IEMSReportService _eMSReportService;
        private readonly IConfiguration _configuration;

        /// <inheritdoc />
        public EmsReportController(IEMSReportService eMSReportService, IConfiguration configuration)
        {
            _eMSReportService = eMSReportService;
            _configuration = configuration;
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
        /// Get Requests For transfer process
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        [AllowAnonymous]
        [HttpPost("get-requests-for-transfer-process")]
        public async Task<IActionResult> GetRequestsForTransferProcess(EMSReportTransferProcessRequest dto)
        {
            var Response = await _eMSReportService.GetRequestsForLogReportTransferProcess(dto);
            return Ok(new ApiResponse(Response));
        }


        /// <summary>
        /// Get Requests For Exceptional Transfer
        /// </summary>
        /// <param name="id"></param>m
        /// <returns></returns>
        [AllowAnonymous]
        [HttpPost("get-requests-for-exceptional-transfer")]
        public async Task<IActionResult> GetRequestsForExceptionalTransfer(EMSReportExceptionalTransferRequest dto)
        {
            var Response = await _eMSReportService.GetRequestsForLogReportExceptionalTransfer(dto);
            return Ok(new ApiResponse(Response));
        }

        /// <summary>
        /// Get Requests For Rotation Extension
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        [AllowAnonymous]
        [HttpPost("get-requests-for-rotation-extension")]
        public async Task<IActionResult> GetRequestsForRotationExtension(EMSReportRotationExtensionRequest dto)
        {
            var Response = await _eMSReportService.GetRequestsForLogReportRotationExtension(dto);
            return Ok(new ApiResponse(Response));
        }
        
        /// <summary>
        /// Get Requests For Fill Vacancy
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        [AllowAnonymous]
        [HttpPost("get-requests-for-fill-vacancy")]
        public async Task<IActionResult> GetRequestsForFillVacancy(EMSReportFillVacancyRequest dto)
        {
            //var userEmail = GetUserClaimByValue("user");
            //dto.UserEmail = userEmail + _configuration["MailDomainName"];
            var Response = await _eMSReportService.GetRequestsForLogReportFillVacancy(dto);
            return Ok(new ApiResponse(Response));
        }
        /// <summary>
        /// Get Requests For Rotation Process
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        [AllowAnonymous]
        [HttpPost("get-requests-for-rotation")]
        public async Task<IActionResult> GetRequestsForRotation(EMSReportRotationRequest dto)
        {
            var Response = await _eMSReportService.GetRequestsForLogReportRotation(dto);
            return Ok(new ApiResponse(Response));
        }

        /// <summary>
        /// Get Requests For Grid Rotation Process
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        [AllowAnonymous]
        [HttpPost("get-requests-grid-for-rotation")]
        public async Task<IActionResult> GetRequestsGridForRotation(EMSReportGridRotationRequest dto)
        {
            var Response = await _eMSReportService.GetRequestsForGridLogReportRotation(dto);
            return Ok(new ApiResponse(Response));
        }
    }
}

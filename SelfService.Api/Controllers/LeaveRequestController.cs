using System.Net;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using SelfService.Domain.DTO;
using SelfService.Domain.DTO.Leaves;
using SelfService.Services.Common.Dtos.Leaves;
using SelfService.Services.Services.LeaveRequestService;
using Youxel;
using Youxel.Responses;

namespace SelfService.Api.Controllers
{
    /// <summary>
    ///     Leave Request Controller
    /// </summary>
    [Route("api/leaves")]
    [Authorize]
    [ApiController]
    public class LeaveRequestController : IJusoorController
    {
        #region Constructors

        /// <summary>
        ///     Constructor
        /// </summary>
        /// <param name="configuration"></param>
        /// <param name="leaveRequestService"></param>
        public LeaveRequestController(IConfiguration configuration, ILeaveRequestService leaveRequestService)
        {
            _configuration = configuration;
            _leaveRequestService = leaveRequestService;
        }

        #endregion Constructors

        #region Fields

        private readonly IConfiguration _configuration;
        private readonly ILeaveRequestService _leaveRequestService;

        #endregion Fields


        #region Public Methods

        /// <summary>
        ///     Add Employee Leave Request - call SF & BPM (Portal JWT)
        /// </summary>
        /// <param name="dto"></param>
        /// <remarks>Diwan Portal</remarks>
        /// <returns></returns>
        [HttpPost("add-request")]
        [ProducesResponseType(typeof(AddEmployeeLeaveResponseDto), (int)HttpStatusCode.OK)]
        public async Task<IActionResult> AddEmployeeLeaveAsync(EmployeeLeaveRequestDto dto)
        {
            var userEmail = GetUserClaimByValue("user");
            userEmail = userEmail + _configuration["MailDomainName"];
            var result = await _leaveRequestService.AddEmployeeLeaveAsync(dto, userEmail, Language,Platform.ToString());
            return Ok(new ApiResponse(result));
        }

        /// <summary>
        ///     Edit Employee Leave Request - call SF & BPM  (Portal JWT)
        /// </summary>
        /// <param name="dto"></param>
        /// <remarks>Diwan Portal</remarks>
        /// <returns></returns>
        [HttpPost("edit-request")]
        public async Task<IActionResult> EditLeaveRequestAsync(EmployeeLeaveRequestDto dto)
        {
            var userEmail = GetUserClaimByValue("user");
            userEmail = userEmail + _configuration["MailDomainName"];
            var result = await _leaveRequestService.EditLeaveRequestAsync(dto, userEmail, Language,Platform.ToString());
            return Ok(new ApiResponse(result));
        }

        /// <summary>
        ///     Edit Employee Leave Request -call BPM  (Portal JWT)
        /// </summary>
        /// <param name="dto"></param>
        /// <remarks>Diwan Portal</remarks>
        /// <returns></returns>
        [HttpPost("cancel-request")]
        public async Task<IActionResult> CancelLeaveRequestAsync(EmployeeLeaveRequestDto dto)
        {
            var userEmail = GetUserClaimByValue("user");
            userEmail = userEmail + _configuration["MailDomainName"];
            var result = await _leaveRequestService.CancelLeaveRequestAsync(dto, userEmail, Platform.ToString(),Language);
            return Ok(new ApiResponse(result));
        }

        #endregion Public Methods


        #region Private Methods

        #endregion Private Methods
    }
}
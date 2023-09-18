using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using SelfService.Services.Services.EMSRotationRequestService;
using SelfService.Services.Services.EMSRotationRequestService.Dto;
using System.Collections.Generic;
using System.Threading.Tasks;
using Youxel;
using Youxel.Responses;

namespace SelfService.Api.Controllers
{
    [Route("api/[controller]")]
    [Authorize]
    [ApiController]

    public class EMSRotationRequestController : IJusoorController
    {
        private readonly IEMSRotationRequestService _emsRotationRequestService;
        private readonly ILogger<EMSRotationRequestController> _logger;
        public EMSRotationRequestController(IEMSRotationRequestService emsRotationRequestService, ILogger<EMSRotationRequestController> logger)
        {
            emsRotationRequestService = _emsRotationRequestService;
            _logger = logger;
        }
        /// <summary>
        /// get all rotaion candidate list with pagination and filter
        /// </summary>
        /// <param name="filter"></param>
        /// <returns></returns>

        [HttpPost("get-candidate-list")]
        public async Task<IActionResult> RotationCandidateList([FromBody] RotationCandidateListFilter filter)
        {
            var result = await _emsRotationRequestService.GetAllCandidateListAsync(filter);
            return Ok(new ApiResponse(result));
        }
        /// <summary>
        /// 
        /// </summary>
        /// <param name="requestOrder"></param>
        /// <returns></returns>

        [HttpGet("get-candidate-list-filterdata/{requestOrder}")]
        public async Task<IActionResult> RotationCandidateListFilterData(string requestOrder)
        {
            var result = await _emsRotationRequestService.GetRotationProccessFilterAsync(requestOrder);
            return Ok(new ApiResponse(result));
        }
        /// <summary>
        /// 
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        [HttpPost("add-future-data")]
        public async Task<IActionResult> SaveFutureData(FutureDataDto model)
        {
            var result = await _emsRotationRequestService.SaveFutureData(model);
            return Ok(new ApiResponse(result));
        }
        /// <summary>
        /// 
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        [HttpPost("add-compensation-data")]
        public async Task<IActionResult> SaveCompensationData(CompensationDataDto model)
        {
            var result = await _emsRotationRequestService.SaveCompensationData(model);
            return Ok(new ApiResponse(result));
        }
        /// <summary>
        /// 
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        [HttpPost("exempt-candidates")]
        public async Task<IActionResult> ExemptionCandidates(List<string> model)
        {
            var result = await _emsRotationRequestService.ExemptCandidates(model);
            return Ok(new ApiResponse(result));
        }
        /// <summary>
        /// 
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        [HttpPost("sendback-candidates")]
        public async Task<IActionResult> SendBackCandidate(List<CompensationSendBackModel> model)
        {
            var result = await _emsRotationRequestService.SendBackUpdateForCompensation(model);
            return Ok(new ApiResponse(result));
        }
    }
}

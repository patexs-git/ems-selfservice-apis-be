using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using SelfService.Domain.DTO;
using SelfService.Services.Services.EmsRotationCandidateService;
using System.Threading.Tasks;
using System;
using Youxel;
using Youxel.Responses;
using SelfService.Services.Services.EmsRotationCandidateService.Dto;
using System.Collections.Generic;

namespace SelfService.Api.Controllers
{
    [Route("api/[controller]")]
    [Authorize]
    [ApiController]
    
    public class EMSRotationPreccessController : IJusoorController
    {
        private readonly IEmsRotationCandidateService _emsRotationCandidateService;
        private readonly ILogger<EMSRotationPreccessController> _logger;
        public EMSRotationPreccessController(IEmsRotationCandidateService emsRotationCandidateService,ILogger<EMSRotationPreccessController> logger)
        {
            _emsRotationCandidateService = emsRotationCandidateService;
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
            var result = await _emsRotationCandidateService.GetAllCandidateListAsync(filter);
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
            var result = await _emsRotationCandidateService.GetRotationProccessFilterAsync(requestOrder);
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
            var result = await _emsRotationCandidateService.SaveFutureData(model);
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
            var result = await _emsRotationCandidateService.SaveCompensationData(model);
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
            var result = await _emsRotationCandidateService.ExemptCandidates(model);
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
            var result = await _emsRotationCandidateService.SendBackUpdateForCompensation(model);
            return Ok(new ApiResponse(result));
        }
    }
}

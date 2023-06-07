using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;
using SelfService.Api.Controllers.Base;
using SelfService.Services.Services.SpecialCircuTransferRequestService;
using SelfService.Services.Services.SpecialCircuTransferRequestService.Dto;
using System.Net;
using Youxel.Dtos.RequestAndResponse;
using Youxel.Responses;
using System;
using Microsoft.AspNetCore.Authorization;

namespace SelfService.Api.Controllers
{
    [Route("api/special-circut-trunsfer-req")]
    [ApiController]
    public class SpecialCircuTransferRequestController : BaseController
    {
        private readonly ISpecialCircuTransferRequestService _specialCircuTransferRequestService;
        /// <summary>
        /// Constructor
        /// </summary>
        public SpecialCircuTransferRequestController(ISpecialCircuTransferRequestService specialCircuTransferRequestService)
        {
            _specialCircuTransferRequestService = specialCircuTransferRequestService;
        }

        /// <summary>
        /// add-spic-circle-trans-req
        /// </summary>
        /// <param name="dto"></param>
        /// <returns></returns>
        [AllowAnonymous]
        [HttpPost("add-spic-circle-trans-req")]
        [ProducesResponseType(typeof(AddSpecialCircuTransferRequestDto), (int)HttpStatusCode.OK)]
        public async Task<IActionResult> AddSpecialCircuTransferRequest([FromBody] AddSpecialCircuTransferRequestDto dto)
        {
            var result = await _specialCircuTransferRequestService.creatSpecialCircuTransferRequest(dto);
            return Ok(new ApiResponse(result));
        }
        [AllowAnonymous]
        [HttpPut("update-spic-circle-trans-req")]
        [ProducesResponseType(typeof(AddSpecialCircuTransferRequestDto), (int)HttpStatusCode.OK)]
        public async Task<IActionResult> UpdateSpecialCircuTransferRequest([FromBody] AddSpecialCircuTransferRequestDto dto)//model need to be separate update model
        {
            var result = await _specialCircuTransferRequestService.UpdateSpecialCircuTransferRequest(dto);
            return Ok(new ApiResponse(result));
        }

        [AllowAnonymous]
        [HttpDelete("delete-spic-circle-trans-req/{id}")]
        [ProducesResponseType(typeof(AddSpecialCircuTransferRequestDto), (int)HttpStatusCode.OK)]
        public async Task<IActionResult> DeleteSpecialCircuTransferRequest(Guid id)
        {
            var result = await _specialCircuTransferRequestService.DeleteSpecialCircuTransferRequest(id);
            return Ok(new ApiResponse(result));
        }

        [AllowAnonymous]
        [HttpPost("get-spic-circle-trans-req")]
        [ProducesResponseType(typeof(SpecialCircuTrasnferReqListViewDto), (int)HttpStatusCode.OK)]
        public async Task<IActionResult> GetSpecialCircuTransferRequest(SpecialCircuTrasnferReqFilter filter)
        {
            var result = await _specialCircuTransferRequestService.GetSpecialCircuTransferRequest(filter);
            return Ok(new ApiResponse(result));
        }
        [AllowAnonymous]
        [HttpGet("get-spic-circle-trans-req-by-id/{id}")]
        [ProducesResponseType(typeof(SpecialCircuTransferRequestDto), (int)HttpStatusCode.OK)]
        public async Task<IActionResult> GetSpecialCircuTransferRequestById(Guid id)
        {
            var result = await _specialCircuTransferRequestService.GetSpecialCircuTransferRequestById(id);
            return Ok(new ApiResponse(result));
        }

        [AllowAnonymous]
        [HttpPost("mach-map-req")]
        [ProducesResponseType(typeof(string), (int)HttpStatusCode.OK)]
        public async Task<IActionResult> MachMapReq(MachMapReqDto mchReq)
        {
            var result = await _specialCircuTransferRequestService.MachMapReq(mchReq);
            return Ok(new ApiResponse(result));
        }
    }
}

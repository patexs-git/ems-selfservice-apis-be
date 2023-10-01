using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SelfService.Domain.DTO.RotationRequest;
using SelfService.Services.Services.EMSRotationRequestService;
using SelfService.Services.Services.EMSRotationRequestService.Dto;
using System;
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
        public EMSRotationRequestController(IEMSRotationRequestService emsRotationRequestService)
        {
            _emsRotationRequestService = emsRotationRequestService;
        }

        /// <summary>
        /// Get Rotation REquest Details
        /// </summary>
        /// <param name="requestId"></param>
        /// <returns></returns>
        [HttpGet("get-rotation-request-details/{requestId}")]
        public async Task<IActionResult> GetRotationRequestDetails(Guid requestId)
        {
            var result = await _emsRotationRequestService.GetRotationRequestDetails(requestId);
            return Ok(new ApiResponse(result));
        }

        /// <summary>
        /// Get All Rotation Request Candidates
        /// </summary>
        /// <param name="filter"></param>
        /// <returns></returns>
        [HttpPost("get-all-rotation-request-candidates")]
        public async Task<IActionResult> GetAllRotationRequestCandidates([FromBody] RotationCandidateFilterDto filter)
        {
            var result = await _emsRotationRequestService.GetAllRotationRequestCandidates(filter);
            return Ok(new ApiResponse(result));
        }

        /// <summary>
        /// Get Rotation Candidate HR Future Info 
        /// </summary>
        /// <param name="rotationCandidateId"></param>
        /// <returns></returns>
        [HttpGet("get-hr-future-info/{rotationCandidateId}")]
        public async Task<IActionResult> GetHRFutureInfo(Guid rotationCandidateId)
        {
            var result = await _emsRotationRequestService.GetHRFutureInfo(rotationCandidateId);
            return Ok(new ApiResponse(result));
        }

        /// <summary>
        /// Edit Rotation Candidate HR Future Info 
        /// </summary>
        /// <param name="dto"></param>
        /// <returns></returns>
        [HttpPost("edit-hr-future-info")]
        public async Task<IActionResult> EditHRFutureInfo([FromBody] EditHRFutureInfoDto dto)
        {
            var result = await _emsRotationRequestService.EditHRFutureInfo(dto);
            return Ok(new ApiResponse(result));
        }

        /// <summary>
        /// Edit Rotation Candidate HR Future Info 
        /// </summary>
        /// <param name="dto"></param>
        /// <returns></returns>
        [HttpPost("update-compensation-director-send-back")]
        public async Task<IActionResult> UpdateCompensationDirectorSendBack([FromBody] UpdateCompensationDirectorSendBackDto dto)
        {
            var result = await _emsRotationRequestService.UpdateCompensationDirectorSendBack(dto);
            return Ok(new ApiResponse(result));
        }

        /// <summary>
        /// Get Rotation Request Candidate Detatils
        /// </summary>
        /// <param name="rotationCandidateId"></param>
        /// <returns></returns>
        [HttpGet("get-rotation-candidate-detatils/{rotationCandidateId}")]
        public async Task<IActionResult> GetRotationCandidateDetatils(Guid rotationCandidateId)
        {
            var result = await _emsRotationRequestService.GetRotationCandidateDetatils(rotationCandidateId);
            return Ok(new ApiResponse(result));
        }

        /// <summary>
        /// Get Rotation Candidate Compensation
        /// </summary>
        /// <param name="rotationCandidateId"></param>
        /// <returns></returns>
        [HttpGet("get-rotation-candidate-compensation/{rotationCandidateId}")]
        public async Task<IActionResult> GetRotationCandidateCompensation(Guid rotationCandidateId)
        {
            var result = await _emsRotationRequestService.GetRotationCandidateCompensation(rotationCandidateId);
            return Ok(new ApiResponse(result));
        }

        /// <summary>
        /// Update Rotation Candidate Compensation
        /// </summary>
        /// <param name="dto"></param>
        /// <returns></returns>
        [HttpPost("update-rotation-candidate-compensation")]
        public async Task<IActionResult> UpdateRotationCandidateCompensation([FromBody] UpdateRotationCandidateCompensationDto dto)
        {
            var result = await _emsRotationRequestService.UpdateRotationCandidateCompensation(dto);
            return Ok(new ApiResponse(result));
        }
    }
}

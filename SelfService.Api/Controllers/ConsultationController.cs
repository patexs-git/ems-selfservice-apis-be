using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using SelfService.Services.Services.ConsultationService;
using SelfService.Services.Services.ConsultationService.Dto;
using System;
using System.Threading.Tasks;
using Youxel;
using Youxel.Responses;

namespace SelfService.Api.Controllers
{
    /// <summary>
    /// Consultation Controller
    /// </summary>
    [Route("Api/[Controller]")]
    [Authorize]
    [ApiController]
    public class ConsultationController : IJusoorController
    {
        private readonly IConsultationService _consultationService;
        private readonly IConfiguration _configuration;

        public ConsultationController(IConsultationService consultationService, IConfiguration configuration)
        {
            _consultationService = consultationService;
            _configuration = configuration;
        }

        /// <summary>
        /// Add Consultation
        /// </summary>
        /// <param name="dto"></param>
        /// <returns></returns>
        [HttpPost("Add")]
        public async Task<IActionResult> AddAsync([FromBody] AddConsultationDto dto)
        {
            var userEmail = GetUserClaimByValue("user");
            userEmail = userEmail + _configuration["MailDomainName"];
            var result = await _consultationService.AddConsultation(dto, userEmail, Language);
            return Ok(new ApiResponse(result));
        }

        /// <summary>
        /// Update Consultation
        /// </summary>
        /// <param name="dto"></param>
        /// <returns></returns>
        [HttpPost("Update")]
        public async Task<IActionResult> UpdateAsync([FromBody] UpdateConsultationDto dto)
        {
            var userEmail = GetUserClaimByValue("user");
            userEmail = userEmail + _configuration["MailDomainName"];
            var result = await _consultationService.UpdateConsultation(dto, userEmail, Language);
            return Ok(new ApiResponse(result));
        }

        /// <summary>
        /// Get Consultations
        /// </summary>
        /// <param name="requestId"></param>
        /// <returns></returns>
        [HttpGet("Get/{requestId}")]
        public async Task<IActionResult> GetAsync(Guid requestId)
        {
            var userId = GetUserClaimByValue("user");
            var result = await _consultationService.GetConsultation(requestId, userId);
            return Ok(new ApiResponse(result));
        }
    }
}

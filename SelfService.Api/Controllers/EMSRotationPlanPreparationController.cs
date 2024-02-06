using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using SelfService.Services.Services.EMSRotationPlanPreparation;
using SelfService.Services.Services.EMSRotationPlanPreparationService.Dto;
using System.Threading.Tasks;
using Youxel;
using Youxel.Responses;

namespace SelfService.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class EMSRotationPlanPreparationController : IJusoorController
    {
        private readonly IEMSRotationPlanPreparationService _emsRotationPlanPreparationervice;
        private readonly IConfiguration _configuration;
        public EMSRotationPlanPreparationController(IEMSRotationPlanPreparationService emsRotationPlanPreparationService, IConfiguration configuration)
        {
            _emsRotationPlanPreparationervice = emsRotationPlanPreparationService;
            _configuration = configuration;
        }

        /// <summary>
        /// Add New Plan Preparation
        /// Then Call Engine To Generate Plan
        /// </summary>
        /// <param name="dto"></param>
        /// <returns></returns>
        [HttpPost("add-plan-preparation")]
        public async Task<IActionResult> Add([FromBody] AddPlanPreparationDto dto)
        {
            //var userName = GetUserClaimByValue("user");
            var result = await _emsRotationPlanPreparationervice.AddAsync(dto);
            return Ok(new ApiResponse(result));
        }
        [AllowAnonymous]
        [HttpPost("grid-plan-preparation")]
        public async Task<IActionResult> GridPlanPreparation(GetGridPlanPreparation filter)
        {
            var userId = GetUserClaimByValue("user");
            var domain = _configuration["MailDomainName"];

            filter.UserId = userId;
            filter.Domain = domain;
            filter.Language = Language;
            var result = await _emsRotationPlanPreparationervice.GetAsync(filter);

            return Ok(new ApiResponse(result));
        }

        /// <summary>
        /// Update Rotation Plan File Id (calling from rotation engine)
        /// </summary>
        /// <param name="dto"></param>
        /// <returns></returns>
        [AllowAnonymous]
        [HttpPost("update-rotation-plan-file-id")]
        public async Task<IActionResult> UpdateRotationPlanFileId(UpdateRotationPlanFileIdDto dto)
        {
            var result = await _emsRotationPlanPreparationervice.UpdateRotationPlanFileId(dto);
            return Ok(new ApiResponse(result));
        }
    }
}

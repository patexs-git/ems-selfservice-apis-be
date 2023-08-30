using Microsoft.AspNetCore.Mvc;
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

        public EMSRotationPlanPreparationController(IEMSRotationPlanPreparationService emsRotationPlanPreparationService)
        {
            _emsRotationPlanPreparationervice = emsRotationPlanPreparationService;
        }

        /// <summary>
        /// Add new Rotation Plan Preparation Configuration
        /// Update The Last Configuration Was Added (Set Flag IsDeleted True)
        /// </summary>
        /// <param name="dto"></param>
        /// <returns></returns>
        [HttpPost("add")]
        public async Task<IActionResult> Add([FromBody] AddRotationPlanPreparationDto dto)
        {
            //var userName = GetUserClaimByValue("user");
            var result = await _emsRotationPlanPreparationervice.AddAsync(dto);
            return Ok(new ApiResponse(result));
        }
    }
}

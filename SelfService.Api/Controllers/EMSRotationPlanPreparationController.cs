using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SelfService.Services.Services.EMSRotationPlanPreparation;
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
        /// <param name="rotationPlanPreparation"></param>
        /// <returns></returns>
        [HttpPost("add")]
        public async Task<IActionResult> Add([FromBody] string rotationPlanPreparation)
        {
            //var userName = GetUserClaimByValue("user");
            var result = await _emsRotationPlanPreparationervice.AddAsync(rotationPlanPreparation);
            return Ok(new ApiResponse(result));
        }

        /// <summary>
        /// Get The Last Configuration Was Added
        /// </summary>
        /// <returns></returns>
        [HttpGet("get")]
        public async Task<IActionResult> Get()
        {
            var result = await _emsRotationPlanPreparationervice.GetAsync();
            return Ok(new ApiResponse(result));
        }
    }
}

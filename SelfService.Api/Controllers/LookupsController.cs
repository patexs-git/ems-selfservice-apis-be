using System;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using SelfService.Api.Controllers.Base;
using SelfService.Services.Services.LookupService;
using System;
using System.Threading.Tasks;
using Youxel.Responses;

namespace SelfService.Api.Controllers
{
    /// <summary>
    /// Cities Controller
    /// </summary>
    public class LookupsController : BaseController
    {
        private readonly ILookupService _service;
        /// <summary>
        /// Constructor
        /// </summary>
        public LookupsController(ILookupService service)
        {
            _service = service;
        }
        /// <summary>
        /// Get All Services, portal
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        public async Task<IActionResult> GetAllServicesAsync() => Ok(new ApiResponse(await _service.GetAllServicesAsync()));
        /// <summary>
        /// Get All Statuses
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        public async Task<IActionResult> GetAllStatusesAsync() => Ok(new ApiResponse(await _service.GetAllStatusesAsync()));
        /// <summary>
        /// Get All Pending Ons
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        public async Task<IActionResult> GetAllPendingOnsAsync() => Ok(new ApiResponse(await _service.GetAllPendingOnsAsync()));

        /// <summary>
        /// Get Relatives Relationship
        /// </summary>
        /// <returns></returns>
        [HttpGet("get-relative-relationship")]
        public IActionResult GetRelativeRelationship()
        {
            var result = _service.GetRelativeRelationship();
            return Ok(new ApiResponse(result));
        }

        /// Get All Actions
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        public async Task<IActionResult> GetAllActionsAsync() => Ok(new ApiResponse(await _service.GetAllActionsAsync()));

        /// <summary>
        /// Get Services For Console Screen (Operation Control)
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        public async Task<IActionResult> GetConsoleServices() {
            var userId = GetUserClaimByValue("user");
            return Ok(new ApiResponse(await _service.GetConsoleServices(userId)));
        }
        /// <summary>
        /// Get EMS Services with its Groups
        /// </summary>
        /// <returns></returns>
        [HttpGet("get-ems-services")]
        public async Task<IActionResult> GetEmsServices()
        {
            return Ok(new ApiResponse(await _service.GetEMSServices()));
        }
    }
}

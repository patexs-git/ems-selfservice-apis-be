using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System.Net;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using SelfService.Api.Controllers.Base;
using SelfService.Services.Services.EntrancePermissionRequestCheckTimesService;
using SelfService.Services.Services.EntrancePermissionRequestCheckTimesService.Dto;
using SelfService.Services.Services.EntrancePermissionService;
using SelfService.Services.Services.EntrancePermissionService.Dto;
using Youxel.BaseServices.Models;
using Youxel.Dtos.RequestAndResponse;
using Youxel.Responses;

namespace SelfService.Api.Controllers.AdminControllers.Services
{
    /// <summary>
    /// Admin Entrance Permission Service Controller
    /// </summary>
    
    [Route("api/entrance-permission")]
    public class EntrancePermissionController : BaseController
    {
        private readonly IEntrancePermissionService _entrancePermissionService;
        private readonly IEntrancePermissionRequestCheckTimesService _entrancePermissionRequestCheckTimesService;


        /// <summary>
        /// Constructor
        /// </summary>
        /// <param name="entrancePermissionService"></param>
        /// <param name="entrancePermissionRequestCheckTimesService"></param>
        public EntrancePermissionController(IEntrancePermissionService entrancePermissionService, IEntrancePermissionRequestCheckTimesService entrancePermissionRequestCheckTimesService)
        {
            _entrancePermissionService = entrancePermissionService;
            _entrancePermissionRequestCheckTimesService = entrancePermissionRequestCheckTimesService;
        }

        /// <summary>
        /// Add List Of Entrance Permission requests (Admin Basic Authentication BPM) 
        /// </summary>
        /// <param name="list"></param>
        /// <returns></returns>
        [HttpPost("add")]
        [ProducesResponseType(typeof(GenericGlobalResponse<bool>), (int)HttpStatusCode.OK)]
        [Authorize(AuthenticationSchemes = "BasicAuthentication")]
        //[AllowAnonymous]
        public async Task<IActionResult> AddAsync([FromBody] List<AddPermissionRequestDto> list)
        {
            var result = await _entrancePermissionService.AddListAsync(list);
            return Ok(new ApiResponse(result));
        }

        /// <summary>
        /// Add entrance Permission Request Check Times  (Admin JWT) 
        /// </summary>
        /// <param name="dto"></param>
        /// <returns></returns>
        [HttpPost("check-times")]
        [ProducesResponseType(typeof(GenericGlobalResponse<bool>), (int)HttpStatusCode.OK)]
        [Authorize(Policy = "IsAdmin")]
        public async Task<IActionResult> AddAsync([FromBody] AddRequestCheckTimesDto dto)
        {
            var result = await _entrancePermissionRequestCheckTimesService.AddAsync(dto);
            return Ok(new ApiResponse(result));
        }

        /// <summary>
        /// Update entrance Permission Request Check Times  (Admin JWT) 
        /// </summary>
        /// <param name="dto"></param>
        /// <returns></returns>
        [HttpPut("check-times")]
        [ProducesResponseType(typeof(GenericGlobalResponse<bool>), (int)HttpStatusCode.OK)]
        [Authorize(Policy = "IsAdmin")]
        public async Task<IActionResult> UpdateAsync([FromBody] AddRequestCheckTimesDto dto)
        {
            var result = await _entrancePermissionRequestCheckTimesService.UpdateAsync(dto);
            return Ok(new ApiResponse(result));
        }

        /// <summary>
        /// Get List Of Entrance Permission requests  (Admin JWT) 
        /// </summary>
        /// <param name="filter"></param>
        /// <returns></returns>
        [HttpPost("search")]
        [ProducesResponseType(typeof(GenericGlobalResponse<List<PermissionRequestDto>>), (int)HttpStatusCode.OK)]
        [Authorize(Policy = "IsAdmin")]
        public async Task<IActionResult> GetAllAsync(BaseParam<PermissionRequestFilter> filter)
        {
            var result = await _entrancePermissionService.GetAllPagedAsync(filter);
            return Ok(new ApiResponse(result));
        }

        /// <summary>
        /// Get List Of Entrance Permission requests Excel  (Admin JWT) 
        /// </summary>
        /// <param name="filter"></param>
        /// <returns></returns>
        [HttpPost("export-to-excel")]
        [ProducesResponseType(typeof(GenericGlobalResponse<List<PermissionRequestDto>>), (int)HttpStatusCode.OK)]
        [Authorize(Policy = "IsAdmin")]
        public async Task<IActionResult> ExportToExcelAsync(PermissionRequestFilter filter)
        {
            var result = await _entrancePermissionService.ExportToExcelAsync(filter);
            return Ok(new ApiResponse(result));
        }


        /// <summary>
        /// Get List Of Check Times Permission requests Excel  (Admin JWT) 
        /// </summary>
        /// <param name="filter"></param>
        /// <returns></returns>
        [HttpPost("export-to-excel-check-times")]
        [ProducesResponseType(typeof(GenericGlobalResponse<List<PermissionRequestDto>>), (int)HttpStatusCode.OK)]
        [Authorize(Policy = "IsAdmin")]
        public async Task<IActionResult> ExportToExcelCheckTimesAsync(PermissionRequestFilter filter)
        {
            var result = await _entrancePermissionRequestCheckTimesService.ExportToExcelCheckInTimesAsync(filter);
            return Ok(new ApiResponse(result));
        }
    }
}

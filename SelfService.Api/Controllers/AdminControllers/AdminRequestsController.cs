using System;
using System.Linq;
using System.Net;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SelfService.Api.Controllers.Base;
using SelfService.Services.Common.Dtos;
using SelfService.Services.Services.RequestServices;
using SelfService.Services.Services.RequestServices.Dto;
using SelfService.Services.Services.SelfServicesService.Dto;
using Youxel.BaseServices.Models;
using Youxel.Dtos.RequestAndResponse;
using Youxel.Responses;

namespace SelfService.Api.Controllers.AdminControllers
{
    /// <summary>
    /// Admin Requests Controller
    /// </summary>
    [Authorize(Policy = "IsAdmin")]
    public class AdminRequestsController : BaseController
    {
        private readonly IRequestService _requestService;
        /// <summary>
        /// Constructor
        /// </summary>
        public AdminRequestsController(IRequestService requestService)
        {
            _requestService = requestService;
        }

        /// <summary>
        /// Get Request Details By Id in satisfaction-survey  page (Admin JWT)
        /// </summary>
        /// <returns></returns>
        [HttpGet("{requestOrder}")]
        
        [ProducesResponseType(typeof(GenericGlobalResponse<RequestDetailDto>), (int)HttpStatusCode.OK)]
        public async Task<IActionResult> GetAsync(string requestOrder)
        {
            var result = await _requestService.GetByIdForAdminAsync(requestOrder);
            return Ok(new ApiResponse(result));
        }

        /// <summary>
        /// Get Requests list in  service-management page for Specific Service (Admin JWT)
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<IActionResult> GetRequestsForAdminAllPagedAsync([FromBody] BaseParam<RequestFilter> model)
        {
            var result = await _requestService.GetRequestsForAdminAllPagedAsync(model);
            return Ok(new ApiResponse(result));
        }

        /// <summary>
        /// Export Excel sheet for Requests in service-management page for Specific Service  (Admin JWT)
        /// </summary>
        /// <param name="filter"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<IActionResult> ExportRequestsForAdminAsync([FromBody] RequestFilter filter)
        {
            var result = await _requestService.ExportRequestsForAdminAsync(filter);
            
            return Ok(new ApiResponse(result));
        }

        /// <summary>
        /// Get All Requests For Admin in service-management page for Specific Service  (Admin JWT)
        /// </summary>
        /// <param name="filter"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<IActionResult> GetAllRequestsForAdminAsync([FromBody] RequestFilter filter)
        {
            var result = await _requestService.GetAllRequestsForAdminAsync(filter);

            return Ok(new ApiResponse(result));
        }

    }
}

using Youxel;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Net;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using SelfService.Api.Controllers.Base;
using SelfService.Services.Services.SelfServicesService;
using Youxel.Responses;
using SelfService.Services.Services.SelfServicesService.Dto;
using Swashbuckle.AspNetCore.Annotations;
using Youxel.BaseServices.Models;
using Youxel.Pagination;
using Youxel.Dtos.RequestAndResponse;
using SelfService.Services.Services.PrintServicesService;
using SelfService.Services.Services.PrintServicesService.ServiceFactory;
using Microsoft.Extensions.Configuration;
using SelfService.Services.Services.BitrixIntegrationService;

namespace SelfService.Api.Controllers
{
    /// <summary>
    /// Bitrix Integration Controller
    /// </summary>
    [Route("Api/[Controller]")]
    [Authorize]
    [ApiController]
    public class BitrixIntegrationController : BaseController
    {
        private readonly IBitrixIntegrationService _bitrixIntegrationService;
        private readonly IConfiguration _configuration;
        /// <summary>
        /// Constructor
        /// </summary>
        /// <param name="bitrixIntegrationService"></param>
        /// <param name="configuration"></param>
        public BitrixIntegrationController(IBitrixIntegrationService bitrixIntegrationService, IConfiguration configuration)
        {
            _bitrixIntegrationService = bitrixIntegrationService;
            _configuration = configuration;
        }

        /// <summary>
        /// Get Tasks List (Portal JWT)
        /// </summary>
        /// <returns></returns>
        [HttpGet("GetTasksList")]
        public async Task<IActionResult> GetTasksList(string start,string limit,string keyword)
        {
            var userId = GetUserClaimByValue("user");
            var userEmail = userId + _configuration["MailDomainName"];
            var result = await _bitrixIntegrationService.GetTasksList(userEmail, Language.ToString(), start, limit, keyword);
            return Ok(new ApiResponse(result));
        }

        /// <summary>
        /// Get Task Details (Portal JWT)
        /// </summary>
        /// <returns></returns>
        [HttpGet("GetTaskDetails")]
        public async Task<IActionResult> GetTaskDetails(string taskId)
        {
            var result = await _bitrixIntegrationService.GetTaskDetails(taskId, Language.ToString());
            return Ok(new ApiResponse(result));
        }
    }
}

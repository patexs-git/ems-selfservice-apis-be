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
using SelfService.Services.Services.IRService;
using SelfService.Services.Services.InquiryService;

namespace SelfService.Api.Controllers
{
    /// <summary>
    /// Self Service Controller
    /// </summary>
    [Route("Api/[Controller]")]
    [Authorize]
    [ApiController]
    public class InquiryController : BaseController
    {
        private readonly IInquiryService _inquiryService;
        private readonly IServiceFactory _serviceFactory;
        private readonly IConfiguration _configuration;
        /// <summary>
        /// Constructor
        /// </summary>
        /// <param name="selfServices"></param>
        /// <param name="printServicesService"></param>
        public InquiryController(IInquiryService inquiryService, IServiceFactory serviceFactory, IConfiguration configuration)
        {
            _inquiryService = inquiryService;
            _serviceFactory = serviceFactory;
            _configuration = configuration;
        }

        /// <summary>
        /// Get All Inquiry Topic (Portal JWT)
        /// </summary>
        /// <returns></returns>
        [HttpGet("GetInquiryTopic")]
        public async Task<IActionResult> GetInquiryTopic()
        {
            var userId = GetUserClaimByValue("user");
            var userEmail = userId + _configuration["MailDomainName"];
            var result = await _inquiryService.GetInquiryTopic(userEmail);
            return Ok(new ApiResponse(result));
        } 
        
        /// <summary>
        /// Get All Inquiry Based on Inquiry topic name AR (Portal JWT)
        /// </summary>
        /// <returns></returns>
        [HttpGet("GetInquiry")]
        public async Task<IActionResult> GetInquiry(string InquiryTopicValue)
        {
            var result = await _inquiryService.GetInquiry(InquiryTopicValue);
            return Ok(new ApiResponse(result));
        }
 
    }
}

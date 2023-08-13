
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using SelfService.Domain.DTO.Attatchment;
using SelfService.Services.Services.CompensationConfigService;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Youxel.Responses;
using Microsoft.Extensions.Configuration;
using Youxel;
using Youxel.Responses;

namespace SelfService.Api.Controllers
{
    [Route("api/compansation-config")]
    [ApiController]
    public class CompensationConfigController :  IJusoorController
    {
        private readonly ICompensationConfigService _compensationConfigService;
        private readonly IConfiguration _configuration;
        public CompensationConfigController(ICompensationConfigService compensationConfigService, IConfiguration configuration)
        {
            _compensationConfigService = compensationConfigService;
            _configuration = configuration;
        }
        [HttpPost("submit-file")]
        public async Task<IActionResult> SubmitFile([FromForm] UploadFileRequest file)
        {
            var userName = GetUserClaimByValue("user");
            file.UserName = userName;
            var res = await _compensationConfigService.SubmitFile(file);
            return Ok(new ApiResponse(res));
        }
        [HttpGet("get-allwanc-config")]
        public async Task<IActionResult> GetAllwancConfig()
        {
            var res = await _compensationConfigService.GetcomConfig();
            return Ok(new ApiResponse(res));
        }

        [HttpGet("fire")]
        public async Task<ActionResult> UpdateBlogFast(string blogtext)
        {
            var res = _compensationConfigService.Update();
            // Can return to the requester before the above auditing completes
            return Ok(new ApiResponse(res));
        }

    }

}

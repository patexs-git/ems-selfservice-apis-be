
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using SelfService.Domain.DTO.Attatchment;
using SelfService.Services.Services.CompensationConfigService;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Youxel.Responses;

namespace SelfService.Api.Controllers
{
    [Route("api/compansation-config")]
    [ApiController]
    public class CompensationConfigController : ControllerBase
    {
        private readonly ICompensationConfigService _compensationConfigService;
        public CompensationConfigController(ICompensationConfigService compensationConfigService)
        {
            _compensationConfigService = compensationConfigService;
        }

        [HttpPost("submit-file")]
        public async Task<IActionResult> SubmitFile([FromForm] UploadFileRequest file)
        {
            var res = await _compensationConfigService.SubmitFile(file);
            return Ok(new ApiResponse(res));
        }
      

    }

}

using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using SelfService.Api.Controllers.Base;
using SelfService.Services.Services.IRService;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Youxel.Responses;

namespace SelfService.Api.Controllers
{

    public class IRController : BaseController
    {
        private readonly IIRRequestService _service;

        public IRController(IIRRequestService service)
        {
            _service = service;
        }
        [HttpGet("{id}")]
        public async Task<IActionResult> GetAsync(Guid id)
        {
            var result = await _service.GetByIdAsync(id);
            return Ok(new ApiResponse(result));
        }

    }
}

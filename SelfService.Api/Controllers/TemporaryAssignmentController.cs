using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using SelfService.Api.Controllers.Base;
using SelfService.Services.InternalServices.TemporaryAssignmentService;
using SelfService.Services.InternalServices.TemporaryAssignmentService.DTO;
using System.Net;
using System.Threading.Tasks;
using Youxel.Responses;

namespace SelfService.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class TemporaryAssignmentController : BaseController
    {
        private readonly ITemporaryAssignmentService temporaryAssignmentService;
        public TemporaryAssignmentController(ITemporaryAssignmentService temporaryAssignmentService)
        {
            this.temporaryAssignmentService = temporaryAssignmentService;   
        }

        [AllowAnonymous]
        [HttpGet("get-temporary-assignment-configrations")]
        [ProducesResponseType(typeof(TemporaryAssignmentDTO), (int)HttpStatusCode.OK)]
        public async Task<IActionResult> GetTemporaryAssignmentConfigrations()
        {
            var result = await temporaryAssignmentService.GetConfigrations();
            return Ok(new ApiResponse(result));
        }
        
        [AllowAnonymous]
        [HttpPost("save-temporary-assignment-configrations")]
        [ProducesResponseType(typeof(TemporaryAssignmentDTO), (int)HttpStatusCode.OK)]
        public async Task<IActionResult> SaveTemporaryAssignmentConfigrations(TemporaryAssignmentDTO model)
        {
            var result = await temporaryAssignmentService.SaveConfigrations(model);
            return Ok(new ApiResponse(result));
        }
    }
}

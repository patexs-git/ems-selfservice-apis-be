using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SelfService.Api.Controllers.Base;
using SelfService.Services.Services.IRService;
using System.Threading.Tasks;
using Youxel.Responses;

namespace SelfService.Api.Controllers
{
    [Route("api/[Controller]")]
    [Authorize]
    [ApiController]
    public class NewInitialRequestController : BaseController
    {

        private readonly IIRRequestService _service;

        public NewInitialRequestController(IIRRequestService service)
        {
            _service = service;
        }

        [HttpGet("GetBusinessOwners")]
        public async Task<IActionResult> GetBusinessOwners()
        {
            var result = await _service.GetBusinessOwners();
            return Ok(new ApiResponse(result));
        }
    }
}

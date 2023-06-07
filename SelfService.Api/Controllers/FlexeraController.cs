using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SelfService.Api.Controllers.Base;
using SelfService.Integration.Repositories.FlexeraRepository;
using SelfService.Services.Services.DashboardService;
using SelfService.Services.Services.RequestServices;
using System.Threading.Tasks;
using Youxel.Responses;

namespace SelfService.Api.Controllers
{
    [Route("Api/[Controller]")]
    [Authorize]
    [ApiController]
    public class FlexeraController : BaseController
    {
        private readonly IFlexeraRepository FlexeraRepository;

        public FlexeraController(IFlexeraRepository FlexeraRepository)
        {
            this.FlexeraRepository = FlexeraRepository;
        }

        [HttpGet("GetSoftwareName")]
        public async Task<IActionResult> GetSoftwareName()
        {
            var result = await FlexeraRepository.GetSoftwareName();
            return Ok(new ApiResponse(result));
        }
        [HttpGet("GetProductName")]
        public async Task<IActionResult> GetProductName(int SoftwareId)
        {
            var result = await FlexeraRepository.GetProductName(SoftwareId);
            return Ok(new ApiResponse(result));
        }
        [HttpGet("GetDesktopName")]
        public async Task<IActionResult> GetDesktopName(string name)
        {
            var userName = GetUserClaimByValue("user");
            var result = await FlexeraRepository.GetDesktopName(name);
            return Ok(new ApiResponse(result));
        } 

    }
}

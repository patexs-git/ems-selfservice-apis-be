using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SelfService.Api.Controllers.Base;
using SelfService.Integration.Repositories.IAMRepository;
using SelfService.Services.Services.DashboardService;
using SelfService.Services.Services.RequestServices;
using System.Threading.Tasks;
using Youxel.Responses;

namespace SelfService.Api.Controllers
{
    [Route("Api/[Controller]")]
    [Authorize]
    [ApiController]
    public class IAMController : BaseController
    {
        private readonly IIAmRepository iamRepository;

        public IAMController(IIAmRepository iamRepository)
        {
            this.iamRepository = iamRepository;
        }

        [HttpGet("GetApplications")]
        public async Task<IActionResult> GetApplications()
        {
            var result = await iamRepository.GetApplications();
            return Ok(new ApiResponse(result));
        }
        [HttpGet("GetApplicationsFilter")]
        public async Task<IActionResult> GetApplicationsFilter(string applicationType)
        {
            var result = await iamRepository.GetApplicationsFilter(applicationType);
            return Ok(new ApiResponse(result));
        }
        [HttpGet("GetRequestTypes")]
        public async Task<IActionResult> GetRequestTypes(string appName)
        {
            var userName = GetUserClaimByValue("user");
            var result = await iamRepository.GetRequestTypes(appName, userName);
            return Ok(new ApiResponse(result));
        }
        [HttpGet("GetAttributes")]
        public async Task<IActionResult> GetAttributes(string appName, string requestType)
        {
            var userName = GetUserClaimByValue("user");
            var result = await iamRepository.GetAttributes(appName, requestType, userName);
            return Ok(new ApiResponse(result));
        }
        [HttpGet("GetNotAttributes")]
        public async Task<IActionResult> GetNotIntgeratedAttributes(string appName )
        {
            var userName = GetUserClaimByValue("user");
            var result = await iamRepository.GetNotIntgeratedAttributes(appName);
            return Ok(new ApiResponse(result));
        }
        [HttpGet("GetEntitlements")]
        public async Task<IActionResult> GetEntitlements(string appName, string type)
        {
            var result = await iamRepository.GetEntitlements(appName, type);
            return Ok(new ApiResponse(result));
        }
        [HttpGet("GetEntitlementsWithParent")]
        public async Task<IActionResult> GetEntitlements(string appName, string type, string parentId)
        {
            var result = await iamRepository.GetEntitlementsWithParent(appName, type, parentId);
            return Ok(new ApiResponse(result));
        }
    }
}

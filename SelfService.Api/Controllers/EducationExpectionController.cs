using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SelfService.Api.Controllers.Base;
using SelfService.Services.Services.EducationExpectionService;
using System.Threading.Tasks;
using Youxel.Responses;

namespace SelfService.Api.Controllers
{
    [Route("Api/[Controller]")]
    [Authorize]
    [ApiController]
    public class EducationExpectionController : BaseController
    {
        private readonly IEducationExpectionService _EducationExpectionRepository;

        public EducationExpectionController(IEducationExpectionService _EducationExpectionRepository)
        {
            this._EducationExpectionRepository = _EducationExpectionRepository;
        }

        [HttpGet("GetEducationExpectionForEmployeeId/{EmployeeId}")]
        public async Task<IActionResult> GetSoftwareName(string EmployeeId)
        {
            var result = await _EducationExpectionRepository.GetEducationExpectionForEmployeeId(EmployeeId);
            return Ok(new ApiResponse(result));
        }

    }
}

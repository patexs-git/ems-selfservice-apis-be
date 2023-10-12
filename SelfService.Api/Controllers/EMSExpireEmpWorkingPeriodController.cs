using Microsoft.AspNetCore.Mvc;
using SelfService.Services.Services.EMSExpireEmpWorkingPeriodService;
using SelfService.Services.Services.EMSExpireEmpWorkingPeriodService.DTO;
using SelfService.Services.Services.EMSFlowsDashboardService.DTO;
using System.Net;
using System.Threading.Tasks;

namespace SelfService.Api.Controllers
{


    [Route("api/[controller]")]
    [ApiController]
    public class EMSExpireEmpWorkingPeriodController : ControllerBase
    {
        private readonly IEMSCandidateRotationDurationExtensionService _expireEmpWorkingPeriodService;
        public EMSExpireEmpWorkingPeriodController(IEMSCandidateRotationDurationExtensionService expireEmpWorkingPeriodService)
        {
            _expireEmpWorkingPeriodService = expireEmpWorkingPeriodService;
        }
        [HttpGet("get-expire-employee-working-period")]
        [ProducesResponseType(typeof(EMSCandidateRotationDurationExtensionResponse), (int)HttpStatusCode.OK)]
        public async Task<IActionResult> GetExpireEmployeeWorkingperiod()
        {
            var Result = await _expireEmpWorkingPeriodService.GetExpirationEmployeeWorkingPeriod();
            return Ok(Result);
        }

        [HttpGet("get-expire-employee-working-period-grid")]
        [ProducesResponseType(typeof(EMSCandidateRotationDurationExtensionResponse), (int)HttpStatusCode.OK)]
        public async Task<IActionResult> GetExpireEmployeeWorkingperiodGrid()
        {
            var Result = await _expireEmpWorkingPeriodService.GetExpirationEmployeeWorkingPeriod();
            return Ok(Result);
        }
    }
    
}

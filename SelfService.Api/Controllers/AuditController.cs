using SelfService.Domain.Dto;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;
using Youxel;
using Youxel.BaseServices.Models;
using Youxel.Dtos.RequestAndResponse;
using SelfService.Services.Services.AuditService;
using SelfService.Domain.Enum;
using Microsoft.AspNetCore.Authorization;
using SelfService.Domain.DTO.Audit;
using System.Collections.Generic;

namespace SelfService.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize(Policy = "IsAdmin")]
    public class AuditController : IJusoorController
    {
        private readonly IAuditReportService _auditService;
        public AuditController(IAuditReportService auditService)
        {
            _auditService = auditService;
        }

        [HttpPost("Search")]
        [ProducesResponseType(typeof(GenericGlobalResponse<AuditDto>), 200)]
        public async Task<IActionResult> Search(BaseParam<AuditFilter> filter)
        {
            var result = await _auditService.SearchAsync(filter);
            return Ok(result);
        }

        [HttpPost("ExportExcel")]
        [ProducesResponseType(typeof(GenericGlobalResponse<ExportAuditDto>), 200)]
        public async Task<IActionResult> Export(BaseParam<AuditFilter> filter)
        {
            var result = await _auditService.ExportAsync(filter);
            return Ok(result);
        }

        [HttpGet("GetActions")]
        [ProducesResponseType(typeof(GenericGlobalResponse<List<string>>), 200)]
        public async Task<IActionResult> GetActionsAsync(AuditTabel service, string Controller)
        {
            var result = await _auditService.GetActionsAsync(service, Controller);
            return Ok(result);
        }

        [HttpGet("GetControlls")]
        [ProducesResponseType(typeof(GenericGlobalResponse<List<string>>), 200)]
        public async Task<IActionResult> GetControllsAsync(AuditTabel service)
        {
            var result = await _auditService.GetControllsAsync(service);
            return Ok(result);
        }

        [HttpGet("GetEventTypes")]
        [ProducesResponseType(typeof(GenericGlobalResponse<List<string>>), 200)]
        public async Task<IActionResult> GetEventTypesAsync(AuditTabel service, string Controller)
        {
            var result = await _auditService.GetEventTypesAsync(service, Controller);
            return Ok(result);
        }


        [HttpGet("GetDashboardCounts")]
        [ProducesResponseType(typeof(GenericGlobalResponse<DashboardCountDto>), 200)]
        public async Task<IActionResult> GetDashboardCounts(AuditTabel service)
        {
            var result = await _auditService.GetDashboardCountsAsync(service);
            return Ok(result);
        }

        [HttpGet("GetDashboardTopEventTypes")]
        [ProducesResponseType(typeof(GenericGlobalResponse<TopEventDto>), 200)]
        public async Task<IActionResult> GetDashboardTopEventTypes(AuditTabel service)
        {
            var result = await _auditService.GetDashboardTopEventTypesAsync(service);
            return Ok(result);
        }
    }
}

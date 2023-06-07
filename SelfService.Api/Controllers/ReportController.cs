using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using SelfService.Domain.DTO.Report;
using SelfService.Services.Services.Report;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Threading.Tasks;
using Youxel;
using Youxel.Dtos.RequestAndResponse;
using Youxel.Responses;

namespace SelfService.Api.Controllers
{
    [Route("api/[controller]")]
    [Authorize]
    [ApiController]
    public class ReportController : IJusoorController
    {
        private readonly IReportService _reportService;
        public ReportController(IReportService reportService)
        {
            _reportService = reportService;
        }

        /// <summary>
        /// Get By ServiceName  (Admin JWT)
        /// </summary>
        /// <returns></returns>
        [HttpPost("{serviceName}")]
        //[ProducesResponseType(typeof(GenericGlobalResponse<AdminServiceDto>), (int)HttpStatusCode.OK)]
        public async Task<IActionResult> GetAsync(string serviceName)
        {
            var result = await _reportService.GetReport(serviceName);
            return Success(result?.Result);
        }

        [HttpPost("ExportReport")]
        public async Task<IActionResult> ExportReport(string serviceName,[FromBody] object ServiceObject)
        {
            var result = await _reportService.ExportReportToExcel(ServiceObject);
            return Success(result);
        }

        /// <summary>
        /// Get Training Budgets Report  (Admin JWT)
        /// </summary>
        /// <returns></returns>
        [HttpPost("GetTrainingBudgetsReport")]
        public async Task<IActionResult> GetTrainingBudgetsReport([FromBody] TrainingBudgetRequestDto trainingBudgetRequestDto)
        {
            var result = await _reportService.GetTrainingBudgetsReport(trainingBudgetRequestDto);
            return Success(result?.Result);
        }

        /// <summary>
        /// Export Training Budgets Report  (Admin JWT)
        /// </summary>
        /// <returns></returns>
        [HttpPost("ExportTrainingBudgetsReport")]
        public async Task<IActionResult> ExportTrainingBudgetsReport([FromBody] object ServiceObject)
        {
            var result = await _reportService.ExportTrainingBudgetsReportToExcel(ServiceObject);
            return Success(result);
        }
    }
}

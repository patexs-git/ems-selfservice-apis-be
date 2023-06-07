using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SelfService.Api.Controllers.Base;
using SelfService.Integration.Repositories.SalaryDemociliationRepository.Dto;
using SelfService.Services.Services.SalaryDemociliationRequestService;
using System;
using System.Net;
using System.Threading.Tasks;
using Youxel.Dtos.RequestAndResponse;
using Youxel.Responses;

namespace SelfService.Api.Controllers
{
    [Route("Api/[Controller]")]
    [Authorize]
    [ApiController]
    public class SalaryDemociliationController : BaseController
    {
        private readonly ISalaryDemociliationRequestService ISalaryDemociliationRequestService;

        public SalaryDemociliationController(ISalaryDemociliationRequestService ISalaryDemociliationRequestService)
        {
            this.ISalaryDemociliationRequestService = ISalaryDemociliationRequestService;
        }

        [HttpGet("GetBankAccountList")]
        public async Task<IActionResult> GetBankAccountList( )
        {

            var result = await ISalaryDemociliationRequestService.GetBankAccountList( );
            return Ok(new ApiResponse(result));
        }
      

    }
}

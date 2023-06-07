using DocumentFormat.OpenXml.Office2010.Excel;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using Newtonsoft.Json;
using SelfService.Api.Controllers.Base;
using SelfService.Domain.DTO;
using SelfService.Integration.Repositories.SAPRepository;
using SelfService.Integration.Repositories.SAPRepository.Dto;
using SelfService.Services.Services.TasksService;
using SelfService.Services.Services.TasksService.Dto;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Threading.Tasks;
using Youxel.Dtos.RequestAndResponse;
using Youxel.Responses;

namespace SelfService.Api.Controllers
{
    [Route("Api/[Controller]")]
    [Authorize]
    [ApiController]
    public class SAPController : BaseController
    {
        private readonly ISAPRepository sapRepository;

        private readonly ITasksService _tasksService;
        private readonly IConfiguration _configuration;

        public SAPController(ISAPRepository sapRepository, ITasksService tasksService, IConfiguration configuration)
        {
            this.sapRepository = sapRepository;

            _tasksService = tasksService;
            _configuration = configuration;
        }

        [HttpGet("GetRFPDocumentTypes")]
        public async Task<IActionResult> GetRFPDocumentTypes()
        {
            var result = await sapRepository.GetRFPDocumentTypes();
            return Ok(new ApiResponse(result));
        }

        [HttpGet("GetRFPMaterial")]
        public async Task<IActionResult> GetRFPMaterial()
        {
            var result = await sapRepository.GetRFPMaterial();
            return Ok(new ApiResponse(result));
        }

        [HttpGet("GetRFPPurchase")]
        public async Task<IActionResult> GetRFPPurchase()
        {
            var result = await sapRepository.GetRFPPurchase();    
            return Ok(new ApiResponse(result));
        }

        [HttpGet("GetRFPUnitMeasures")]
        public async Task<IActionResult> GetRFPUnitMeasures()
        {
            var result = await sapRepository.GetRFPUnitMeasures();
            return Ok(new ApiResponse(result));
        }
        [HttpGet("GetPurchaseRequestDetails")]
        public async Task<IActionResult> GetPurchaseRequestDetails(string id)
        {
            var result = await sapRepository.GetPurchaseRequestDetails(id);
            return Ok(new ApiResponse(result));
        }
        [HttpGet("GetPurchaseOrderDetails")]
        public async Task<IActionResult> GetPurchaseOrderDetails(string id)
        {
            var result = await sapRepository.GetPurchaseOrderDetails(id);
            return Ok(new ApiResponse(result));
        }
        

        [HttpPost("SetRfpPrNumber")]
        [Authorize(AuthenticationSchemes = "BasicAuthentication")]
        public async Task<IActionResult> SetRfpPrNumber(PrNumebrInitiate dto)
        {
            var result = await sapRepository.SetRfpPrNumber(dto);

            if (!String.IsNullOrEmpty(dto.TaskID) && ( dto.Step == "PR_WithAction" || dto.Step == "PO_WithAction" ) )
            {
                var actionDto = new ExecuteActionFromBpmDto
                {
                    ActionId = new Guid("8ccb301a-6ec2-4cf2-820b-b3fbda94b5bd"),
                    BpmTaskId = dto.TaskID,
                    IsOwner = true,
                    Payload = new InitiateRequestPayload
                    {
                        Payload = JsonConvert.DeserializeObject<InitiateRequestDto[]>(result.Result.Data.ToString()),
                        Comment = ""
                    },
                    Attachments = new Collection<AddTaskAttachmentDto>()
                };
                var exA = await _tasksService.ExecuteActionFromBpm(actionDto, dto.UserEmail, Language);
            }
            
            return Ok(new ApiResponse(result));
        }

        [HttpPost("SubmitRFPPurchaseRequest")]
        [Authorize(AuthenticationSchemes = "BasicAuthentication")]
        public async Task<IActionResult> SubmitRFPPurchaseRequest(CreatePRDto dto)
        {
            var result = await sapRepository.SubmitRFPPurchaseRequest(dto);
            return Ok(new ApiResponse(result));
        }

        [HttpPost("GetRfpRequestNumber")]
        [Authorize(AuthenticationSchemes = "BasicAuthentication")]
        public async Task<IActionResult> GetRfpRequestNumber(string prNumber)
        {
            var result = await sapRepository.GetRfpRequestNumber(prNumber);
            return Ok(new ApiResponse(result));
        }

        [HttpPost("GetPRPORequestNumber")]
        public async Task<IActionResult> GetPRPORequestNumber(GetPRPORequestNumberRequest getPRPORequestNumber)
        {
            var result = await sapRepository.GetPRPORequestNumber(getPRPORequestNumber);
            return Ok(new ApiResponse(result));
        }

    }
}

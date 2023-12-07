using System;
using System.Net;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using SelfService.Api.Controllers.Base;
using SelfService.Integration.Repositories.BpmRepository.Dtos.DelegateTask;
using SelfService.Services.Services.DelegationsService;
using SelfService.Services.Services.DelegationsService.Dto;
using SelfService.Services.Services.TasksService.Dto;
using Youxel.BaseServices.Models;
using Youxel.Dtos.RequestAndResponse;
using Youxel.Responses;

namespace SelfService.Api.Controllers
{
    /// <summary>
    ///     Delegation Service
    /// </summary>
    [Route("api/delegations")]
    public class DelegationsController : BaseController
    {
        private readonly IDelegationsService _delegationsService;
        private readonly IConfiguration _configuration;

        /// <summary>
        ///     Constructor for APU Controller
        /// </summary>
        /// <param name="delegationsService"></param>
        public DelegationsController(IDelegationsService delegationsService, IConfiguration configuration)
        {
            _delegationsService = delegationsService;
            _configuration = configuration;
        }

        /// <summary>
        ///    Add Update Delegation (Basic Authentication BPM)
        /// </summary>
        /// <param name="delegationDto"></param>
        /// <returns></returns>
        [HttpPost("add-update-bpm")]
        [ProducesResponseType(typeof(GenericGlobalResponse<bool>), (int) HttpStatusCode.OK)]
        [Authorize(AuthenticationSchemes = "BasicAuthentication")]
        public async Task<IActionResult> AddUpdateBpmAsync([FromBody] AddDelegationDto delegationDto)
        {
            ServiceOutput result;
            if (string.IsNullOrEmpty(delegationDto.DelegationId))
                result = await _delegationsService.AddDelegateAdminAsync(delegationDto);
            else
            {
                delegationDto.Id=Guid.Parse(delegationDto.DelegationId);
                result = await _delegationsService.UpdateDelegateAdminAsync(delegationDto);
            }
            return Ok(new ApiResponse(result));
        }

        /// <summary>
        ///   Add Update Delegation (Portal JWT)
        /// </summary>
        /// <param name="delegationDto"></param>
        /// <returns></returns>
        [HttpPost("add-update-portal")]
        [ProducesResponseType(typeof(GenericGlobalResponse<bool>), (int)HttpStatusCode.OK)]
        public async Task<IActionResult> AddUpdatePortalAsync([FromBody] AddDelegationDto delegationDto)
        {
            var userName = GetUserClaimByValue("user");
            ServiceOutput result;
            if (delegationDto.Id == null)
                result = await _delegationsService.AddDelegatePortalAsync(delegationDto,userName);
            else
                result = await _delegationsService.UpdateDelegatePortalAsync(delegationDto, userName);
            return Ok(new ApiResponse(result));
        }

        /// <summary>
        ///   Get User Delegation (Portal JWT)
        /// </summary>
        /// <returns></returns>
        [HttpGet("user-delegations")]
        [ProducesResponseType(typeof(GenericGlobalResponse<bool>), (int)HttpStatusCode.OK)]
        public async Task<IActionResult> GetAllAsync()
        {
            var userName = GetUserClaimByValue("user");
            var domain = GetUserClaimByValue("userdomain");
            var result = await _delegationsService.GetAllAsync(userName , domain);
            return Ok(new ApiResponse(result));
        }

        /// <summary>
        /// Remove Delegation (Basic Authentication BPM)
        /// </summary>
        /// <param name="id">PK</param>
        /// <returns></returns>
        [HttpDelete("delete-delegation/{id}")]
        [ProducesResponseType(typeof(GenericGlobalResponse<bool>), (int)HttpStatusCode.OK)]
        [Authorize(AuthenticationSchemes = "BasicAuthentication")]
        public async Task<IActionResult> DeleteDelegation(string id)
        {
            var result = await _delegationsService.DeleteAsync(Guid.Parse(id));
            return Ok(new ApiResponse(result));
        }

        /// <summary> 
        /// Delegate Task (Portal JWT)
        /// </summary>
        /// <param name="dto"></param>
        /// <returns></returns>
        [HttpPost("Delegate")]
        [ProducesResponseType(typeof(GenericGlobalResponse<bool>), 200)]
        public async Task<IActionResult> DelegateTask([FromBody] DelegateTaskDto dto)
        {
            var assignFromUsername = GetUserClaimByValue("user");
            var userEmail = assignFromUsername + _configuration["MailDomainName"]; ;

            var domain = GetUserClaimByValue("userdomain");
            var result = await _delegationsService.DelegateTask(dto,domain, assignFromUsername,userEmail);

            return Ok(new ApiResponse(result));
        }

        /// <summary> 
        /// Delegate Tasks On Operation Control (Portal JWT)
        /// </summary>
        /// <param name="dto"></param>
        /// <returns></returns>
        [HttpPost("DelegateTasks")]
        [ProducesResponseType(typeof(GenericGlobalResponse<bool>), 200)]
        public async Task<IActionResult> DelegateTasks([FromBody] DelegateEmployeeTasksDto dto)
        {
            var assignFromUsername = GetUserClaimByValue("user");
            var domain = GetUserClaimByValue("userdomain");
            var result = await _delegationsService.DelegateTasks(dto, domain, assignFromUsername);

            return Ok(new ApiResponse(result));
        }

        /// <summary> 
        /// Check If User Assign Before (Portal JWT)
        /// </summary>
        /// <param name="dto"></param>
        /// <returns></returns>
        [HttpPost("CheckIfUserAssignBefore")]
        [ProducesResponseType(typeof(GenericGlobalResponse<bool>), 200)]
        public async Task<IActionResult> CheckIfUserAssignBefore([FromBody] DelegateTaskDto dto)
        {
            var assignFromUsername = GetUserClaimByValue("user");
            var userEmail = assignFromUsername + _configuration["MailDomainName"]; ;

            var domain = GetUserClaimByValue("userdomain");
            var result = await _delegationsService.CheckIfUserAssignBefore(dto, domain, assignFromUsername, userEmail);

            return Ok(new ApiResponse(result));
        }

        /// <summary> 
        /// Delegate EMS Tasks On Super Delegation Screen (Portal JWT)
        /// </summary>
        /// <param name="dto"></param>
        /// <returns></returns>
        [HttpPost("delegate-esm-tasks")]
        [ProducesResponseType(typeof(GenericGlobalResponse<bool>), 200)]
        public async Task<IActionResult> DelegateEMSTask([FromBody] DelegateEMSTasksDto dto)
        {
            var domain = GetUserClaimByValue("userdomain");
            var assignFromUsername = GetUserClaimByValue("user");
            var userEmail = assignFromUsername + _configuration["MailDomainName"]; ;
            var result = await _delegationsService.DelegateEMSTasks(dto, domain, assignFromUsername, userEmail);

            return Ok(new ApiResponse(result));
        }
    }
}
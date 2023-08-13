using System;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using SelfService.Api.Controllers.Base;
using SelfService.Integration.Repositories.SavingDeductionLookupRepository;
using SelfService.Services.Services.LookupService;
using Youxel.Responses;
using System.Linq;
using System.Collections.Generic;
using Microsoft.AspNetCore.Authorization;
using SelfService.Services.Services.TrainingBudgetService.Dto;
using Youxel.BaseServices.Models;
using SelfService.Services.Services.SavingDeductionService;
using SelfService.Domain.Abstraction;
using SelfService.Services.Profiler.MappingProfiles;
using SelfService.Services.Services.UserServices;
using Microsoft.Extensions.Configuration;
using SelfService.Entities.Enum;
using SelfService.Services.Services.RequestServices;

namespace SelfService.Api.Controllers
{
    /// <summary>
    /// SavingDeductions Controller
    /// </summary>
    public class SavingDeductionController : BaseController
    {
        private readonly ISavingDeductionLookupRepository _lookupRepository;
        private readonly ISavingDeductionService _savingDeductionService;
        private readonly IUserCacheService _userCacheService;
        private readonly IConfiguration _configuration;
        private readonly IRequestService _requestSerivce;
        /// <summary>
        /// Constructor
        /// </summary>
        public SavingDeductionController(
            ISavingDeductionLookupRepository lookupRepository,
            ISavingDeductionService savingDeductionService,
            IUserCacheService userCacheService,
            IConfiguration configuration,
            IRequestService requestSerivce)
        {
            _lookupRepository = lookupRepository;
            _savingDeductionService = savingDeductionService;
            _userCacheService = userCacheService;
            _configuration = configuration;
            _requestSerivce = requestSerivce;
        }
        /// <summary>
        /// Get All Investments
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        public async Task<IActionResult> GetSavingBankInvestment() => Ok(new ApiResponse(await _lookupRepository.GetSavingBankInvestment(GetIsArabic())));

        /// <summary>
        /// Get All Request Types
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        public async Task<IActionResult> GetSavingBankRequestType() => Ok(new ApiResponse(await _lookupRepository.GetSavingBankRequestType(GetIsArabic())));

        /// <summary>
        /// Get All Ratio Percentages
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        public async Task<IActionResult> GetSavingBankRatioPercentage() => Ok(new ApiResponse(await _lookupRepository.GetSavingBankRatioPercentage(GetIsArabic())));

        /// <summary>
        /// Get All Reasons For Withdraw
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        public async Task<IActionResult> GetSavingBankReasonForWithdraw() => Ok(new ApiResponse(await _lookupRepository.GetSavingBankReasonForWithdraw(GetIsArabic())));

        #region private helpers
        [HttpGet]
        public bool GetIsArabic()
        {
            return Language == Youxel.Dtos.Language.Ar;
        }
        #endregion

        /// <summary>
        /// Used By BPM to Update SavingDeduction Approve or reject (Basic Authorization)
        /// </summary>
        /// <param name="updateEmployeeRequestBudget"></param>
        /// <returns></returns>
        [HttpPost("UpdateSavingDeductionDecision")]
        [Authorize(AuthenticationSchemes = "BasicAuthentication")]
        public async Task<IActionResult> UpdateSavingDeductionDecision([FromBody] UpdateSavingDeductionsDecision updateEmployeeRequestBudget)
        {
            try
            {
                await _savingDeductionService.UpdateSavingDeductionDecision(updateEmployeeRequestBudget);
                ServiceOutput result = new ServiceOutput() { Result = new Result() { Data = true }, Success = true, MessageCode = "SUCCESS_08" };
                return Ok(new ApiResponse(result));
            }
            catch (Exception)
            {
                return Ok(new ApiResponse(new ServiceOutput() { MessageCode = "ERR_Internal_23", Success = false, Result = null }));
            }
        }


        /// <summary>
        /// Used to get current employee SavingDeduction info including validation over request types
        /// </summary>
        /// <param name="GetSavingDeductionItem"></param>
        /// <returns></returns>
        [HttpGet("GetSavingDeductionItem")]
        [Authorize]
        public async Task<IActionResult> GetSavingDeductionItem()
        {
            var userEmail = GetUserClaimByValue("user");
            userEmail = userEmail + _configuration["MailDomainName"];

            if (string.IsNullOrEmpty(userEmail))
            {
                throw new Exception("user could not be found");
            }

            var UserDetails = await _userCacheService.RestoreUserFromCache(userEmail, Youxel.Dtos.Language.Ar);

            if (UserDetails == null)
            {
                throw new Exception("UserDetails not found");
            }
            if (UserDetails.ERPEmployeeId == null)
            {
                throw new Exception("EmployeeId not found");
            }

            var res = await _savingDeductionService.GetAsync(UserDetails.ERPEmployeeId);

            ServiceOutput result = new ServiceOutput() { Result = new Result() { Data = res }, Success = true };
            return Ok(new ApiResponse(result));
        }

        /// <summary>
        /// Used get before last approved saving deduction request before passed request Orderd
        /// </summary>
        /// <param name="requestOrder"></param>
        /// <returns></returns>
        [HttpGet("GetPrevious/{requestOrder}")]
        [Authorize]
        public async Task<IActionResult> GetPreviousSavingDeductionAsync(string requestOrder)
        {
            var res = await _savingDeductionService.GetPreviousAsync(requestOrder);

            ServiceOutput result = new ServiceOutput() { Result = new Result() { Data = res }, Success = true };
            return Ok(new ApiResponse(result));
        }
        /// <summary>
        /// Process Requests Schedule
        /// </summary>
        /// <returns></returns>
        [HttpPost("ProcessTempStopRequests")]
        [Authorize(AuthenticationSchemes = "BasicAuthentication")]
        public async Task<IActionResult> ProcessTempStopRequests()
        {
            await _savingDeductionService.ProcessPendingTempstopRequests();
            await _savingDeductionService.ProcessPendingWithdrawRequests();
            await _savingDeductionService.ProcessPendingUpdateRatioRequests();
            await _savingDeductionService.ProcessPendingContinueProgramRequests();
           // await _requestSerivce.SendTempStopWithdrawReminderEmailAsync(GetIsArabic());
            await _savingDeductionService.ProcessTempStopToWithDrawRequests();
            return Ok(new { Success = true });
        }
        /// <summary>
        /// Process temp stop requests to withdraw
        /// </summary>
        /// <returns></returns>
        //[HttpPost]
        //[Authorize(AuthenticationSchemes = "BasicAuthentication")]
        //public async Task<IActionResult> ProcessTempStopToWithDrawRequests()
        //{
        //    return Ok(await _savingDeductionService.ProcessTempStopToWithDrawRequests());
        //}
    }
}

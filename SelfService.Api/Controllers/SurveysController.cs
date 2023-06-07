using System;
using System.Collections.Generic;
using System.Net;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SelfService.Api.Controllers.Base;
using SelfService.Domain.DTO.Surveys;
using SelfService.Services.Services.CategoryService.Dto;
using SelfService.Services.Services.SurveysService;
using SelfService.Services.Services.SurveysService.Dto;
using Youxel.BaseServices.Models;
using Youxel.Dtos.RequestAndResponse;
using Youxel.Responses;

namespace SelfService.Api.Controllers
{
    /// <summary>
    /// Survey Controller
    /// </summary>
  
    public class SurveysController : BaseController
    {
        private readonly ISurveysService _surveysService;
        /// <summary>
        /// Constructor
        /// </summary>
        /// <param name="surveysService"></param>
        public SurveysController(ISurveysService surveysService)
        {
            _surveysService = surveysService;
        }


        /// <summary>
        /// Create Survey by Request Id (Basic Authorization - Used By BPM)
        /// </summary>
        /// <param name="requestId"></param> 
        /// <returns></returns>
        [Authorize(AuthenticationSchemes = "BasicAuthentication")]
        [HttpGet("{requestId}")]
        public async Task<IActionResult> CreateSurvey(string requestId)
        {
            var result = await _surveysService.CreateSurvey(requestId);
            return Ok(new ApiResponse(result));
        }

        /// <summary>
        /// Get Survey By Id (No Authorization needed - Called By Angular to Check the Survey Status )
        /// </summary>
        /// <returns></returns>
        [AllowAnonymous]
        [HttpGet("{surveyId}")]
        public async Task<IActionResult> GetByIdAsync(Guid surveyId)
        {
            var result = await _surveysService.SurveyById(surveyId,Language);
            return Ok(new ApiResponse(result));
        }

        /// <summary>
        /// Submit Survey (No Authorization needed - Used To Submit Survey, and Submit the Survey Result to Remedy)
        /// </summary>
        /// <param name="surveyDto"></param>
        /// <returns></returns>
        [AllowAnonymous]
        [HttpPost]
        public async Task<IActionResult> SubmitFormAsync([FromBody] SubmitDto surveyDto)
        {
            var result = await _surveysService.SubmitSurvey(surveyDto);
            return Ok(new ApiResponse(result));
        }

        /// <summary>
        /// View the Filled Survey in satisfaction-survey  in action dropdown (Admin JWT)
        /// </summary>
        /// <param name="surveyId"></param>
        /// <returns></returns>
        [HttpGet("{surveyId}")]
        public async Task<IActionResult> GetSurveyDetailsByIdAsync(Guid surveyId)
        {
            var result = await _surveysService.SurveyDetails(surveyId, Language);
            return Ok(new ApiResponse(result));
        }

        /// <summary>
        /// Get Admin surveys list (Admin JWT)
        /// </summary>
        /// <returns></returns>

        [HttpPost]
        public async Task<IActionResult> GetAllPagedAsync(BaseParam<SurveyFilter> filter)
        {
            var result = await _surveysService.GetAllPagedAsync(filter);
            return Ok(new ApiResponse(result));
        }

        /// <summary>
        /// Get Survey Satisfaction Statistics in request-report page(Admin JWT)  
        /// </summary>
        /// <param name="filter"></param>
        /// <returns></returns>
        [HttpPost]
        [ProducesResponseType(typeof(GenericGlobalResponse<List<SurveyStatisticsDto>>), (int)HttpStatusCode.OK)]
        public async Task<IActionResult> GetSurveySatisfactionStatisticsAsync(SurveyFilter filter)
        {
            var result = await _surveysService.GetSurveySatisfactionStatisticsAsync(filter);
            return Ok(new ApiResponse(result));
        }
       
    }
}
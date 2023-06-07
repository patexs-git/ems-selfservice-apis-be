using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SelfService.Services.Services.InterviewAssessmentWeightageConfigurationservice;
using SelfService.Services.Services.InterviewAssessmentWeightageConfigurationservice.Dto;
using SelfService.Services.Services.ScoringEngineConfig;
using SelfService.Services.Services.ScoringEngineConfig.Dto;
using System.Net;
using System.Threading.Tasks;
using Youxel.Responses;

namespace SelfService.Api.Controllers
{
    [Route("api/interview-assessment-weightage-config")]
    [ApiController]
    public class InterviewAssessmentWeightageConfigController : Controller
    {
        private readonly IInterviewAssessmentWeightageConfigurationService _interviewAssessmentWeightageConfigService;
        /// <summary>
        /// Constructor
        /// </summary>
        public InterviewAssessmentWeightageConfigController(IInterviewAssessmentWeightageConfigurationService interviewAssessmentWeightageConfigService)
        {
            _interviewAssessmentWeightageConfigService = interviewAssessmentWeightageConfigService;
        }

        [AllowAnonymous]
        [HttpPost("edit-interview-assessment-configuration")]
        [ProducesResponseType(typeof(EditInterviewAssessmentWeightageConfigurationDto), (int)HttpStatusCode.OK)]
        public async Task<IActionResult> EditInterviewAssessmentWeightageConfig([FromBody] EditInterviewAssessmentWeightageConfigurationDto dto)
        {
            var result = await _interviewAssessmentWeightageConfigService.EditInterviewAssessmentWeightageConfig(dto);
            return Ok(new ApiResponse(result));
        }

        [AllowAnonymous]
        [HttpGet("get-interview-assessment-configuration")]
        [ProducesResponseType(typeof(InterviewAssessmentWeightageConfigurationDto), (int)HttpStatusCode.OK)]
        public async Task<IActionResult> GetAllInterviewAssessmentWeightageConfig()
        {
            var result = await _interviewAssessmentWeightageConfigService.GetAllInterviewAssessmentWeightageConfig();
            return Ok(new ApiResponse(result));
        }


    }
}

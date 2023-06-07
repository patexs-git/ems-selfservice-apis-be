using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SelfService.Api.Controllers.Base;
using SelfService.Services.Services.InterviewEvaluationTemplateService;
using SelfService.Services.Services.InterviewEvaluationTemplateService.Dto;
using SelfService.Services.Services.ParamAppliedDuringSmartMatchJobConfigService;
using SelfService.Services.Services.ParamAppliedDuringSmartMatchJobConfigService.Dto;
using System.Net;
using System.Threading.Tasks;
using Youxel.Responses;

namespace SelfService.Api.Controllers
{
    [Route("api/interview-evaluation-template-config")]
    [ApiController]
    public class InterviewEvaluationTemplateController : BaseController
    {
        private readonly IInterviewEvaluationTemplateService _interviewEvaluationTemplateService;
        /// <summary>
        /// Constructor
        /// </summary>
        public InterviewEvaluationTemplateController(IInterviewEvaluationTemplateService interviewEvaluationTemplateService)
        {
            _interviewEvaluationTemplateService = interviewEvaluationTemplateService;
        }

        [AllowAnonymous]
        [HttpPost("edit-interview-evaluation-template-config")]
        [ProducesResponseType(typeof(EditInterviewEvaluationTemplateDto), (int)HttpStatusCode.OK)]
        public async Task<IActionResult> EditInterviewEvaluationTemplateConfig([FromBody] EditInterviewEvaluationTemplateDto dto)
        {
            var result = await _interviewEvaluationTemplateService.EditInterviewEvaluationTemplateConfig(dto);
            return Ok(new ApiResponse(result));
        }

        [AllowAnonymous]
        [HttpGet("get-interview-evaluation-template-config")]
        [ProducesResponseType(typeof(InterviewEvaluationTemplateDto), (int)HttpStatusCode.OK)]
        public async Task<IActionResult> GetAllInterviewEvaluationTemplateConfig()
        {
            var result = await _interviewEvaluationTemplateService.GetAllInterviewEvaluationTemplateConfig();
            return Ok(new ApiResponse(result));
        }
    }
}

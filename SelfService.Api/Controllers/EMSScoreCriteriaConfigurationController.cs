using Microsoft.AspNetCore.Mvc;
using SelfService.Services.Services.EMSScoreCriteriaConfigurationService;
using SelfService.Services.Services.EMSScoreCriteriaConfigurationService.DTO;
using System;
using System.Threading.Tasks;
using Youxel.Responses;

namespace SelfService.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class EMSScoreCriteriaConfigurationController : ControllerBase
    {
        IEMSScoreCriteriaConfigurationService _service;
        public EMSScoreCriteriaConfigurationController(IEMSScoreCriteriaConfigurationService criteriaConfigurationService)
        {
            _service = criteriaConfigurationService;
        }
        [HttpPost("get-score-criteria-list")]
        public async Task<ActionResult> GetScoreCriteriaList(CriteriaListFilter filter)
        {
            var result = await _service.GetAllCriteria(filter);
            return Ok(new ApiResponse(result));
        }
        [HttpPost("add-score-criteria")]
        public async Task<ActionResult> AddCriteria([FromForm]AddEditCriteriaRequest addEditCriteriaRequest)
        {
            var result = await _service.AddCriteria(addEditCriteriaRequest);
            return Ok(new ApiResponse(result));
        }
        [HttpPost("edit-score-criteria")]
        public async Task<ActionResult> EditCriteria([FromForm]AddEditCriteriaRequest addEditCriteriaRequest)
        {
            var result = await _service.EditCriteria(addEditCriteriaRequest);
            return Ok(new ApiResponse(result));
        }
        [HttpDelete("delete-score-criteria/{id}")]
        public async Task<ActionResult> DeleteCriteria(Guid id)
        {
            var result = await _service.DeleteCriteria(id);
            return Ok(new ApiResponse(result));
        }
        
        
    }
}

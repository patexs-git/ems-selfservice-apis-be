using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using SelfService.DAL.Migrations;
using SelfService.Domain.DTO.EMSFillVacancy;
using SelfService.Domain.DTO.MobilityCandidatesFillingVacancyDto;
using SelfService.Integration.Repositories.BpmCandidatesFillingVacancy;
using SelfService.Services.Services.EMS;
using SelfService.Services.Services.EMSFillVacancyService;
using SelfService.Services.Services.FireForgetRepositoryHandlerService;
using System.Threading;
using System.Threading.Tasks;
using Youxel.Responses;

namespace SelfService.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class EMSFillVacancyController : ControllerBase
    {
        private readonly IEMSFillVacancyService _fillVacancyService;
        private readonly IFireForgetRepositoryHandler _fireForgetRepositoryHandler;

        private readonly ICompensationService _compensationService;
        /// <summary>
        /// Constructor
        /// </summary>
        public EMSFillVacancyController(IEMSFillVacancyService fillVacancyService, IFireForgetRepositoryHandler fireForgetRepositoryHandler, ICompensationService compensationService)
        {
            _fillVacancyService = fillVacancyService;
            _fireForgetRepositoryHandler = fireForgetRepositoryHandler;
            _compensationService = compensationService;
        }
        [HttpGet("get-vacancy-details/{jobCode}")]
        public async Task<ActionResult> GetVacancyDetails(string jobCode)
        {
            var result = await _fillVacancyService.GetVacancyDetails(jobCode);
            return Ok(result);
        }
        
        [HttpPost("get-vacancy-list")]
        public async Task<ActionResult> GetVacancyList(FillVacancyListFilterDto filter)
        {
            var result = await _fillVacancyService.GetVacancyList(filter);
            return Ok(result);
        }
        [HttpPost("bpm-fetch-vacancy-candidates")]
        public async Task<IActionResult> BpmFetchVacancyCandidates(BpmCandidatesFillingVacancyReq bpmCandidatesFillingVacancyReq)
        {
            var result = await _fillVacancyService.BpmFetchVacancyCandidates(bpmCandidatesFillingVacancyReq);
            _fillVacancyService.UpdateCadidateVacancy(bpmCandidatesFillingVacancyReq.RequestId);
            return Ok(new ApiResponse(result));
        }

        [HttpPost("bpm-get-score-candidates-by-emp-ids")]
        public async Task<IActionResult> BpmGetScoreCandidatesEmpIds([FromForm]CandidatesFillingVacancyByEmpIdsReq candidatesFillingVacancyByEmpIdsReq)
        {
            //var candidatesFillingVacancyByEmpIdsReq = new CandidatesFillingVacancyByEmpIdsReq
            //{
            //    File = file,
            //    RequestId = requestId
            //};
            var result = await _fillVacancyService.BpmGetScoreCandidatesEmpIds(candidatesFillingVacancyByEmpIdsReq);
            _fillVacancyService.UpdateCadidateVacancy(candidatesFillingVacancyByEmpIdsReq.RequestId);
            return Ok(new ApiResponse(result));
        }
        [HttpPost("get-vacancy-candidates")]
        public async Task<IActionResult> GetVacancyCandidate(GetCandidatesVacancyReq filter)
        {
            var result = await _fillVacancyService.GetVacancyCandidate(filter);
            return Ok(new ApiResponse(result));
        }
        [HttpPost("get-candidate-detials")]
        public async Task<IActionResult> GetCandidateDetials(GetCandidateDetialsReq candidateDetialsReq)
        {
            var result = await _fillVacancyService.GetCandidateDetials(candidateDetialsReq);
            return Ok(new ApiResponse(result));
        }
        
        [HttpPost("get-vacancy-Candidates-list")]
        public async Task<ActionResult> GetVacancyCandidatesList(FillVacancyCandidateFilterDto filter)
        {
            var result = await _fillVacancyService.GetVacancyCandidatesPerRequest(filter);
            return Ok(result);
        }
        [HttpGet("get-all-vacancy")]
        public async Task<ActionResult> GetAllVacancy()
        {
            var result = await _fillVacancyService.GetAllVacancy();
            return Ok(result);
        }
        [HttpGet("get-all-sector")]
        public async Task<ActionResult> GetAllSector()
        {
            var result = await _fillVacancyService.GetAllSector();
            return Ok(result);
        }
        [HttpGet("get-all-location")]
        public async Task<ActionResult> GetAllLocation()
        {
            var result = await _fillVacancyService.GetAllLocation();
            return Ok(result);
        }
        
        [HttpGet("get-all-candidates-locations/{RequestOrder}")]
        public async Task<ActionResult> GetAllCandidatesLocations( string RequestOrder)
        {
            var result = await _fillVacancyService.GetAllCandidatesLocations(RequestOrder);
            return Ok(result);
        }
        [HttpGet("get-all-candidates-jobTitles/{RequestOrder}")]
        public async Task<ActionResult> GetAllCandidatesJobTitles(string RequestOrder)
        {
            var result = await _fillVacancyService.GetAllCandidatesJobTitles(RequestOrder);
            return Ok(result);
        }
        [HttpPost("get-vacancy-unselected-candidates")]
        public async Task<ActionResult> GetUnSelectedVacancyCandidates(GetUnSelectedCandidatesReq filter)
        {
            var result = await _fillVacancyService.GetUnSelectedVacancyCandidates(filter);
            return Ok(result);
        }
        [HttpGet("get-vacancy-selected-candidate/{RequestId}")]
        public async Task<ActionResult> GetSelectedVacancyCandidate(string RequestId)
        {
            var result = await _fillVacancyService.GetSelectedVacancyCandidate(RequestId);
            return Ok(result);
        }
        [HttpPost("set-vacancy-selected-candidate")]
        public async Task<ActionResult> SetVacancySelectedCandidate(GetUnSelectedCandidatesReq req)
        {
            var result = await _fillVacancyService.SetVacancySelectedCandidate( req);
            return Ok(result);
        }
        
        [HttpPost("save-vacancy-selection-reason")]
        public async Task<ActionResult> SaveVacancyCandidatesSelectionReasons(SaveCandidatesSelectionReasons candidatesList)
        {
            var result = await _fillVacancyService.SaveVacancyCandidatesSelectionReasons(candidatesList);
            return Ok(result);
        }

        [HttpPost("export-job-vacancies")]
        public async Task<ActionResult> ExportJobVacancies(FillVacancyListFilterDto filter)
        {
            var result = await _fillVacancyService.ExportJobVacancies(filter);
            return Ok(result);
        }
        [HttpGet("export-all-candidates/{RequestOrder}")]
        public async Task<ActionResult> ExportJobVacancyCandidates(string RequestOrder)
        {
            var result = await _fillVacancyService.ExportJobVacancyCandidates(RequestOrder);
            return Ok(result);
        }

        [HttpGet("get-fillVacancy-compensation/{employeeId}/{jobCode}")]
        public async Task<ActionResult> GetFillVacancySalaryCompensation(string employeeId, string jobCode)
        {
            var result = await _compensationService.GetFillVacancySalaryCompensation(employeeId, jobCode);
            return Ok(result);
        }
    }
}

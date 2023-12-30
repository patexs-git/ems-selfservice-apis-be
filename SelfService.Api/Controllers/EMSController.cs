using DocumentFormat.OpenXml.Office2010.Excel;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using SelfService.CronJob.Jobs.EmployeeJobVacanciesMatching;
using SelfService.Integration.Repositories.EMSRepository.Dtos.Body;
using SelfService.Services.Services.EMS;
using System.Threading.Tasks;
using Youxel;
using Youxel.Responses;

namespace SelfService.Api.Controllers
{
    /// <summary>
    /// EMS Controller
    /// </summary>
    [Route("Api/[Controller]")]
    [Authorize]
    [ApiController]
    public class EMSController : IJusoorController
    {
        private readonly IEMSService _emsService;
        private readonly ICompensationService _compensationService;
        private readonly IConfiguration _configuration;


        /// <inheritdoc />
        public EMSController(IEMSService emsService, ICompensationService compensationService, IConfiguration configuration)
        {
            _emsService = emsService;
            _compensationService = compensationService;
            _configuration = configuration;
        }

        /// <summary>
        /// Get Employee Information By Id (Portal JWT - Calling BPM)
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        [HttpGet("get-employee-info/{id}")]
        public async Task<IActionResult> GetEmployeeInfo(string id)
        {
            var employeeInfo = await _emsService.GetEmployeeInfoById(id);
            return Ok(new ApiResponse(employeeInfo));
        }

        /// <summary>
        /// Get Employee Information By Id (Portal JWT - Calling BPM)
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        [HttpGet("get-employee-job-info/{id}")]
        public async Task<IActionResult> GetEmployeeJobInfo(string id)
        {
            var employeeInfo = await _emsService.GetEmployeeJobInfoById(id);
            return Ok(new ApiResponse(employeeInfo));
        }

        /// <summary>
        /// Get Location Information By Id (Portal JWT - Calling BPM)
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        [HttpGet("get-location-info/{id}")]
        public async Task<IActionResult> GetLocationInfo(string id)
        {
            var locationInfo = await _emsService.GetLocationInfoById(id);
            return Ok(new ApiResponse(locationInfo));
        }

        /// <summary>
        /// Get Vacancy Job Information By PositionId (Portal JWT - Calling BPM)
        /// </summary>
        /// <param name="positionId"></param>
        /// <returns></returns>
        [HttpGet("get-vacancy-job-info/{positionId}")]
        public async Task<IActionResult> GetVacancyJobInfo(string positionId)
        {
            var locationInfo = await _emsService.GetVacancyJobInfoByPositionId(positionId);
            return Ok(new ApiResponse(locationInfo));
        }

        /// <summary>
        /// Get Compensation Information By EmployeeId (Portal JWT - Calling BPM)
        /// </summary>
        /// <param name="employeeId"></param>
        /// <returns></returns>
        [HttpGet("get-compensation-info/{employeeId}")]
        public async Task<IActionResult> GetCompensationInfo(string employeeId)
        {
            var compensationInfo = await _emsService.GetCompensationInfoByEmployeeId(employeeId);
            return Ok(new ApiResponse(compensationInfo));
        }

        /// <summary>
        /// Get Employeee Vacation Information By Id (Portal JWT - Calling BPM)
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        [HttpGet("get-employeee-Vacation-info/{id}")]
        public async Task<IActionResult> GetEmployeeeVacationInfo(string id)
        {
            var employeeeVacationInfo = await _emsService.GetEmployeeeVacationInfoById(id);
            return Ok(new ApiResponse(employeeeVacationInfo));
        }

        /// <summary>
        /// Get Section Information By Id (Portal JWT - Calling BPM)
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        [HttpGet("get-section-info/{id}")]
        public async Task<IActionResult> GetSectionInfo(string id)
        {
            var sectionInfo = await _emsService.GetSectionInfoById(id);
            return Ok(new ApiResponse(sectionInfo));
        }

        /// <summary>
        /// Get Locations (Portal JWT - Calling BPM)
        /// </summary>
        /// <returns></returns>
        [HttpGet("get-locations")]
        public async Task<IActionResult> GetLocations() => Ok(new ApiResponse(await _emsService.GetLocations()));

        /// <summary>
        /// Get Legal Entities (Portal JWT - Calling BPM)
        /// </summary>
        /// <returns></returns>
        [HttpGet("get-legal-entities")]
        public async Task<IActionResult> GetLegalEntities() => Ok(new ApiResponse(await _emsService.GetLegalEntities()));

        /// <summary>
        /// Get Sectore By Legal Entity Id (Portal JWT - Calling BPM)
        /// </summary>
        /// <param name="legalEntityId"></param>
        /// <returns></returns>
        [HttpGet("get-sectors/{legalEntityId}")]
        public async Task<IActionResult> GetSectore(string legalEntityId) => Ok(new ApiResponse(await _emsService.GetSectors(legalEntityId)));

        /// <summary>
        /// Get General Departmenet By Sector Id (Portal JWT - Calling BPM)
        /// </summary>
        /// <param name="sectorId"></param>
        /// <returns></returns>
        [HttpGet("get-general-departmenets/{sectorId}")]
        public async Task<IActionResult> GeneralDepartmenet(string sectorId) => Ok(new ApiResponse(await _emsService.GetGeneralDepartmenets(sectorId)));

        /// <summary>
        /// Get Departmenet By General Departmenet Id (Portal JWT - Calling BPM)
        /// </summary>
        /// <param name="generalDepartmenetId"></param>
        /// <returns></returns>
        [HttpGet("get-departments/{generalDepartmenetId}")]
        public async Task<IActionResult> GetDepartment(string generalDepartmenetId) => Ok(new ApiResponse(await _emsService.GetDepartmenets(generalDepartmenetId)));

        /// <summary>
        /// Get Departmenet By General Departmenet Id (Portal JWT - Calling BPM)
        /// </summary>
        /// <param name="departmentId"></param>
        /// <returns></returns>
        [HttpGet("get-division/{departmentId}")]
        public async Task<IActionResult> GetDivision(string departmentId) => Ok(new ApiResponse(await _emsService.GetDivisions(departmentId)));

        /// <summary>
        /// Get Sections By Division Id (Portal JWT - Calling BPM)
        /// </summary>
        /// <param name="divisionId"></param>
        /// <returns></returns>
        [HttpGet("get-section/{divisionId}")]
        public async Task<IActionResult> GetSection(string divisionId) => Ok(new ApiResponse(await _emsService.GetSections(divisionId)));

        /// <summary>
        /// Get Units By Section Id (Portal JWT - Calling BPM)
        /// </summary>
        /// <param name="sectionId"></param>
        /// <returns></returns>
        [HttpGet("get-units/{sectionId}")]
        public async Task<IActionResult> GetUnits(string sectionId) => Ok(new ApiResponse(await _emsService.GetUnits(sectionId)));

        /// <summary>
        /// Get Role Members By Role Name (Portal JWT - Calling BPM)
        /// </summary>
        /// <param name="roleName"></param>
        /// <returns></returns>
        [HttpGet("get-role-members/{roleName}")]
        public async Task<IActionResult> GetRoleMembers(string roleName) => Ok(new ApiResponse(await _emsService.GetRoleMembers(roleName)));

        /// <summary>
        /// Get Login User Role  (Portal JWT - Calling BPM)
        /// </summary>
        /// <returns></returns>
        [HttpGet("get-user-role")]
        public async Task<IActionResult> GetUserRole()
        {
            var userId = GetUserClaimByValue("user");
            return Ok(new ApiResponse(await _emsService.GetUserRole(userId)));
        }

        [HttpGet("get-user-role-adv")]
        public async Task<IActionResult> GetUserRoleAdv()
        {
            var userId = GetUserClaimByValue("user");
            var domain = _configuration["MailDomainName"];
            return Ok(new ApiResponse(await _emsService.GetUserRoleAdv(userId, domain, Language)));
        }

        /// <summary>
        /// Get Login User Role For Transfer Request for Special Circumstances Service  (Portal JWT - Calling BPM)
        /// </summary>
        /// <returns></returns>
        [HttpGet("get-user-role-for-special-circumstances-request")]
        public async Task<IActionResult> GetUserRoleForSpecialCircumstancesRequest()
        {
            var userId = GetUserClaimByValue("user");
            return Ok(new ApiResponse(await _emsService.GetUserRoleForSpecialCircumstancesRequest(userId)));
        }

        /// <summary>
        /// Get Grades (Portal JWT - Calling BPM)
        /// </summary>
        /// <returns></returns>
        [HttpGet("get-grades")]
        public async Task<IActionResult> GetGrades() => Ok(new ApiResponse(await _emsService.GetGrades()));


        /// <summary>
        /// Add Employee Movement When HRBusinessPartner Fill Data (Portal JWT - Calling BPM)
        /// </summary>
        /// <param name="payload"></param>
        /// <returns></returns>
        [HttpPost("add-employee-movement")]
        public async Task<IActionResult> AddEmployeeMovement([FromBody] AddEmployeeMovementDto payload) => Ok(new ApiResponse(await _emsService.AddEmployeeMovement(payload)));

        /// <summary>
        /// Add Position When HRBusinessPartner choose No Vacant in Fill Data (Portal JWT - Calling BPM)
        /// </summary>
        /// <param name="payload"></param>
        /// <returns></returns>
        [HttpPost("add-position")]
        public async Task<IActionResult> AddPosition([FromBody] AddPositionDto payload) => Ok(new ApiResponse(await _emsService.AddPosition(payload)));

        /// <summary>
        /// Update Compensation When Future Manager Take Action OnSite (Portal JWT - Calling BPM)
        /// </summary>
        /// <param name="payload"></param>
        /// <returns></returns>
        [HttpPost("update-compensation")]
        public async Task<IActionResult> UpdateCompensation([FromBody] UpdateCompensationDto payload) => Ok(new ApiResponse(await _emsService.UpdateCompensation(payload)));


        /// <summary>
        /// Get Grades (Portal JWT - Calling BPM)
        /// </summary>
        /// <returns></returns>
        [HttpGet("get-education-level")]
        public async Task<IActionResult> GetEducationLevel()
        {
            var result = await _emsService.GetEductionLevel();
            return Ok(new ApiResponse(result));
        }


        [AllowAnonymous]

        [HttpGet("get-vacancy-list")]
        public async Task<IActionResult> GetVacancyList()
        {
            return Ok(new ApiResponse(await _emsService.GetVacancyList()));
        }
        [AllowAnonymous]

        [HttpGet("get-location-list")]
        public async Task<IActionResult> GetLocationList()
        {
            return Ok(new ApiResponse(await _emsService.GetLocationList()));
        }
        [AllowAnonymous]

        [HttpGet("get-sector-list")]
        public async Task<IActionResult> GetSectorList()
        {
            return Ok(new ApiResponse(await _emsService.GetSectorList()));
        }

        [HttpGet("get-job-title")]
        public async Task<IActionResult> GetJobTitle()
        {
            return Ok(new ApiResponse(await _emsService.GetJobTitle()));
        }

        [HttpGet("get-dept-list")]
        public async Task<IActionResult> GetDepartment()
        {
            return Ok(new ApiResponse(await _emsService.GetDepartment()));
        }

        [AllowAnonymous]
        [HttpGet("get-vacancy-posting-status")]
        public async Task<IActionResult> GetPostingVacancyStatus()
        {
            return Ok(new ApiResponse(await _emsService.GetVacancyPostingStatus()));
        }

        [AllowAnonymous]
        [HttpGet("get-vacancy-SLA-status")]
        public async Task<IActionResult> GetVacancySLAStatus()
        {
            return Ok(new ApiResponse(await _emsService.GetVacancyPostingStatus()));
        }

        [AllowAnonymous]
        [HttpGet("get-ems-dashboard-jobs-and-position-list")]
        public async Task<IActionResult> GetPositions()
        {
            return Ok(new ApiResponse(await _emsService.GetPositions()));
        }

        [AllowAnonymous]
        [HttpGet("get-dashboard-jobs-location-list")]
        public async Task<IActionResult> GetLocation()
        {
            return Ok(new ApiResponse(await _emsService.GetLocation()));
        }

        [AllowAnonymous]
        [HttpGet("get-dashboard-jobs-sector-list")]
        public async Task<IActionResult> GetSectors()
        {
            return Ok(new ApiResponse(await _emsService.GetSectors()));
        }

        [HttpGet("get-user-role-for-live-dashboard")]
        public async Task<IActionResult> GetUserRoleForLiveDashboard()
        {
            var userId = GetUserClaimByValue("user");
            return Ok(new ApiResponse(await _emsService.GetUserRoleForLiveDashboard(userId)));
        }

        //////
        [HttpGet("get-compensation-for-emp-by-jobid/{employeeId}/{jobCode}")]
        public async Task<ActionResult> GetSalaryCompensationForEmployeeByJobId(string employeeId, string jobCode)
        {
            var result = await _compensationService.GetSalaryCompensationForEmployeeByJobId(employeeId, jobCode);
            return Ok(result);
        }
        [HttpGet("get-employees-jobTitles-list")]

        public async Task<IActionResult> GetEmployeesJobTitles()
        {
            return Ok(new ApiResponse(await _emsService.GetEmployeesJobTitles()));
        }

        [HttpPost("get-employees-by-filter")]
        public async Task<ActionResult> GetEmployeesByFilter(EmployeeFilter filter)
        {
            var result = await _emsService.GetEmployeesByFilter(filter, Language);
            return Ok(result);
        }

        [HttpGet("get-numerical-grades")]
        public async Task<IActionResult> GetNumericalGrades() => Ok(new ApiResponse(await _emsService.GetNumericalGrades()));



        [AllowAnonymous]
        [HttpPost("update-score-configuration")]
        public async Task<IActionResult> UpdateScoreConfiguration(UpdateScoreBody body)
        {
            var Response = await _emsService.UpdateScoreConfiguration(body);
            return Ok(new ApiResponse(Response));
        }
        
        [HttpPost("get-employee-career-path-movement")]
        public async Task<IActionResult> GetEmployeeCareerPathMovement(EmployeeCareerPathMovmentRequest reqModel)
        {
            var empCareerPath = await _emsService.GetEmployeeCareerPathMovement(reqModel);
            return Ok(new ApiResponse(empCareerPath));
        }
    }
}

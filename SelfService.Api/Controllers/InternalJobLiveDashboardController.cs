using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using Newtonsoft.Json;
using SelfService.Domain.DTO.AppsInHandoverRequestDto;
using SelfService.Domain.DTO.LiveDashboardDto;
using SelfService.Services.Services.InternalJobLiveDashboardService;
using SelfService.Services.Services.InternalJobLiveDashboardService.AppsInAssessmentStageService;
using SelfService.Services.Services.InternalJobLiveDashboardService.AppsInAssessmentStageService.Dto;
using SelfService.Services.Services.InternalJobLiveDashboardService.AppsInBusinessLineApprovalStageService;
using SelfService.Services.Services.InternalJobLiveDashboardService.AppsInBusinessLineApprovalStageService.Dto;
using SelfService.Services.Services.InternalJobLiveDashboardService.AppsInCompensationStageService;
using SelfService.Services.Services.InternalJobLiveDashboardService.AppsInCompensationStageService.Dto;
using SelfService.Services.Services.InternalJobLiveDashboardService.AppsInCurrentManagerApprovalStageService;
using SelfService.Services.Services.InternalJobLiveDashboardService.AppsInCurrentManagerApprovalStageService.Dto;
using SelfService.Services.Services.InternalJobLiveDashboardService.AppsInFinalApprovalStageService;
using SelfService.Services.Services.InternalJobLiveDashboardService.AppsInFinalApprovalStageService.Dto;
using SelfService.Services.Services.InternalJobLiveDashboardService.AppsInHandoverRequestService;
using SelfService.Services.Services.InternalJobLiveDashboardService.AppsInInterviewStageService;
using SelfService.Services.Services.InternalJobLiveDashboardService.AppsInInterviewStageService.Dto;
using SelfService.Services.Services.InternalJobLiveDashboardService.AppsInRecruiterScreeningStageService;
using SelfService.Services.Services.InternalJobLiveDashboardService.AppsInRecruiterScreeningStageService.Dto;
using SelfService.Services.Services.InternalJobLiveDashboardService.AppsInSecurityClearanceStageService;
using SelfService.Services.Services.InternalJobLiveDashboardService.AppsInSecurityClearanceStageService.Dto;
using SelfService.Services.Services.InternalJobLiveDashboardService.Dto;
using SelfService.Services.Services.InternalJobLiveDashboardService.JobAppsService;
using SelfService.Services.Services.InternalJobLiveDashboardService.JobAppsService.Dto;
using SelfService.Services.Services.InternalJobLiveDashboardService.OpenedVacanciesService;
using SelfService.Services.Services.InternalJobLiveDashboardService.OpenedVacanciesService.Dto;
using SelfService.Services.Services.InternalJobLiveDashboardService.VacanciesPostedService;
using SelfService.Services.Services.InternalJobLiveDashboardService.VacanciesPostedService.Dto;
using SelfService.Services.Services.InternalJobLiveDashboardService.VacanciesRequestedForHiringService;
using SelfService.Services.Services.InternalJobLiveDashboardService.VacanciesRequestedForHiringService.Dto;
using System.Net;
using System.Threading.Tasks;
using Youxel;
using Youxel.Responses;

namespace SelfService.Api.Controllers
{
    [Route("api/live-dashboard")]
    [ApiController]
    public class InternalJobLiveDashboardController : IJusoorController
    {
        private readonly IInternalJobLiveDashboardService _internalJobLiveDashboardService;
        private readonly IOpenedVacanciesService _openedVacanciesService;
        private readonly IVacanciesRequestedForHiringService _vacanciesRequestedForHiringService;
        private readonly IVacanciesPostedService _vacanciesPostedService;
        private readonly IJobAppsService _jobAppsService;
        private readonly IAppsInCurrentManagerApprovalStageService _appsInCurrentManagerApprovalStageService;
        private readonly IAppsInRecruiterScreeningStageService _appsInRecruiterScreeningStageService;
        private readonly IAppsInInterviewStageService _appsInInterviewStageService;
        private readonly IAppsInAssessmentStageService _appsInAssessmentStageService;
        private readonly IAppsInBusinessLineApprovalStageService _appsInBusinessLineApprovalStageService;
        private readonly IAppsInSecurityClearanceStageService _appsInSecurityClearanceStageService;
        private readonly IAppsInCompensationStageService _appsInCompensationStageService;
        private readonly IAppsInFinalApprovalStageService _appsInFinalApprovalStageService;
        private readonly IAppsInHandoverRequestService _appsInHandoverRequestService;
        private readonly IConfiguration _configuration;


        public InternalJobLiveDashboardController(IInternalJobLiveDashboardService internalJobLiveDashboardService,
            IOpenedVacanciesService openedVacanciesService,
            IVacanciesRequestedForHiringService vacanciesRequestedForHiringService,
            IVacanciesPostedService vacanciesPostedService,
            IJobAppsService jobAppsService,
            IAppsInCurrentManagerApprovalStageService appsInCurrentManagerApprovalStageService,
            IAppsInRecruiterScreeningStageService appsInRecruiterScreeningStageService,
            IAppsInInterviewStageService appsInInterviewStageService,
            IAppsInAssessmentStageService appsInAssessmentStageService,
            IAppsInBusinessLineApprovalStageService appsInBusinessLineApprovalStageService,
            IAppsInSecurityClearanceStageService appsInSecurityClearanceStageService,
            IAppsInCompensationStageService appsInCompensationStageService,
            IAppsInFinalApprovalStageService appsInFinalApprovalStageService,
            IAppsInHandoverRequestService appsInHandoverRequestService, IConfiguration configuration)
        {
            _internalJobLiveDashboardService = internalJobLiveDashboardService;
            _openedVacanciesService = openedVacanciesService;
            _vacanciesRequestedForHiringService = vacanciesRequestedForHiringService;
            _vacanciesPostedService = vacanciesPostedService;
            _jobAppsService = jobAppsService;
            _appsInCurrentManagerApprovalStageService = appsInCurrentManagerApprovalStageService;
            _appsInRecruiterScreeningStageService = appsInRecruiterScreeningStageService;
            _appsInInterviewStageService = appsInInterviewStageService;
            _appsInAssessmentStageService = appsInAssessmentStageService;
            _appsInBusinessLineApprovalStageService = appsInBusinessLineApprovalStageService;
            _appsInSecurityClearanceStageService = appsInSecurityClearanceStageService;
            _appsInCompensationStageService = appsInCompensationStageService;
            _appsInFinalApprovalStageService = appsInFinalApprovalStageService;
            _appsInHandoverRequestService = appsInHandoverRequestService;
            _configuration = configuration;

        }
        [AllowAnonymous]
        [HttpGet("get-internal-jobs-cards-count/{role}")]
        [ProducesResponseType(typeof(InternalJobLiveDashboardListCounts), (int)HttpStatusCode.OK)]
        public async Task<IActionResult> GetAllCountsList(string role)
        {
            var userName = GetUserClaimByValue("user");
            string userEmail = userName + _configuration["MailDomainName"];
            var result = await _internalJobLiveDashboardService.GetAllCardsLiveDashboardCounts(role, userEmail);
            return Ok(new ApiResponse(result));
        }

        [AllowAnonymous]
        [HttpGet("get-positions-cards")]
        public async Task<IActionResult> GetAllPositionList()
        {
            var result = await _internalJobLiveDashboardService.GetAllPositions();
            return Ok(new ApiResponse(result));
        }

        #region open vacancy card
        [AllowAnonymous]
        [HttpPost("get-opened-vacancies")]
        [ProducesResponseType(typeof(GetFilterOpenedVacanciesResponse), (int)HttpStatusCode.OK)]
        public async Task<IActionResult> GetAllOpenedVacanciesList(GetFilterOpenedVacanciesRequest model)
        {
            var userEmail = GetUserClaimByValue("user");
            model.UserEmail = userEmail + _configuration["MailDomainName"];
            var result = await _openedVacanciesService.GetFilterOpenedVacanciesList(model);
            return Ok(new ApiResponse(result));
        }
        
        [AllowAnonymous]
        [HttpPost("export-opened-vacancies")]
        public async Task<IActionResult> ExportExcelOpenedVacanciesList([FromBody] ExcelReportOpenedVacanciesRequest filter)

        {
            var userEmail = GetUserClaimByValue("user");
            filter.UserEmail = userEmail + _configuration["MailDomainName"];
            var result = await _openedVacanciesService.ExportAllOpenedVacanciesList(filter);

            return Ok(new ApiResponse(result));
        }

        [AllowAnonymous]
        [HttpPost("custom-export-opened-vacancies")]
        public async Task<IActionResult> CustomExportAllOpenedVacanciesList([FromBody] CustomExportAllOpenedVacanciesRequest filter)

        {
            var userEmail = GetUserClaimByValue("user");
            filter.UserEmail = userEmail + _configuration["MailDomainName"];
            var result = await _openedVacanciesService.CustomExportAllOpenedVacanciesList(filter);

            return Ok(new ApiResponse(result));
        }
        #endregion
        #region vacanciesRequestedForHiring

        [AllowAnonymous]
        [HttpPost("get-vacancies-requested-for-hiring")]
        [ProducesResponseType(typeof(GetFilterVacanciesReqForHiringResponse), (int)HttpStatusCode.OK)]
        public async Task<IActionResult> GetAllVacanciesRequestedForHiring(GetFilterVacanciesReqForHiringRequest model)
        {
            var userEmail = GetUserClaimByValue("user");
            model.UserEmail = userEmail + _configuration["MailDomainName"];
            var result = await _vacanciesRequestedForHiringService.GetAllVacanciesRequestedForHiringList(model);
            return Ok(new ApiResponse(result));
        }

        [AllowAnonymous]
        [HttpPost("export-vacancies-requested-for-hiring")]
        public async Task<IActionResult> ExportExcelVacanciesRequestedForHiring([FromBody] ExcelReportVacanciesReqForHiringRequest filter)

        {
            var userEmail = GetUserClaimByValue("user");
            filter.UserEmail = userEmail + _configuration["MailDomainName"];
            var result = await _vacanciesRequestedForHiringService.ExportAllVacanciesRequestedForHiringList(filter);

            return Ok(new ApiResponse(result));
        }

        [AllowAnonymous]
        [HttpPost("custom-export-vacancies-requested-for-hiring")]
        public async Task<IActionResult> CustomExportVacanciesRequestedForHiring([FromBody] CustomExportVacanciesRequestedForHiringRequest filter)

        {
            var userEmail = GetUserClaimByValue("user");
            filter.UserEmail = userEmail + _configuration["MailDomainName"];
            var result = await _vacanciesRequestedForHiringService.CustomExportVacanciesRequestedForHiring(filter);

            return Ok(new ApiResponse(result));
        }
        #endregion
        #region vacanciesPosted

        [AllowAnonymous]
        [HttpPost("get-vacancies-posted")]
        [ProducesResponseType(typeof(GetFilterVacanciesPostedResponse), (int)HttpStatusCode.OK)]
        public async Task<IActionResult> GetAllVacanciesPosted(GetFilterVacanciesPostedRequest model)
        {
            var userEmail = GetUserClaimByValue("user");
            model.UserEmail = userEmail + _configuration["MailDomainName"];
            var result = await _vacanciesPostedService.GetFilterVacanciesPostedList(model);
            return Ok(new ApiResponse(result));
        }

        [AllowAnonymous]
        [HttpPost("export-vacancies-posted")]
        public async Task<IActionResult> ExportExcelVacanciesPosted([FromBody] ExcelReportVacanciesPostedRequest filter)

        {
            var userEmail = GetUserClaimByValue("user");
            filter.UserEmail = userEmail + _configuration["MailDomainName"];
            var result = await _vacanciesPostedService.ExportAllVacanciesPostedList(filter);

            return Ok(new ApiResponse(result));
        }

        [AllowAnonymous]
        [HttpPost("custom-export-vacancies-posted")]
        public async Task<IActionResult> CustomExportVacanciesPosted([FromBody] CustomExportVacanciesPostedRequest filter)
        {
            var userEmail = GetUserClaimByValue("user");
            filter.UserEmail = userEmail + _configuration["MailDomainName"];
            var result = await _vacanciesPostedService.CustomExportVacanciesPosted(filter);

            return Ok(new ApiResponse(result));
        }

        #endregion
        #region jobApplications

        [AllowAnonymous]
        [HttpPost("get-job-applications")]
        [ProducesResponseType(typeof(GetFilterJobApplicationsResponse), (int)HttpStatusCode.OK)]
        public async Task<IActionResult> GetAllJobApplications(GetFilterJobApplicationsRequest model)
        {
            var userEmail = GetUserClaimByValue("user");
            model.UserEmail = userEmail + _configuration["MailDomainName"];
            var result = await _jobAppsService.GetFilterJobApplicationsList(model);
            return Ok(new ApiResponse(result));
        }

        [AllowAnonymous]
        [HttpPost("export-job-applications")]
        public async Task<IActionResult> ExportExcelJobApplications([FromBody] ExcelReportJobApplicationsRequest filter)

        {
            var userEmail = GetUserClaimByValue("user");
            filter.UserEmail = userEmail + _configuration["MailDomainName"];
            var result = await _jobAppsService.ExportAllJobApplicationsList(filter);
            return Ok(new ApiResponse(result));
        }

        [AllowAnonymous]
        [HttpPost("custom-job-applications")]
        public async Task<IActionResult> CustomExportJobApplications([FromBody] CustomExportJobApplicationsRequest filter)

        {
            var userEmail = GetUserClaimByValue("user");
            filter.UserEmail = userEmail + _configuration["MailDomainName"];
            var result = await _jobAppsService.CustomExportJobApplications(filter);
            return Ok(new ApiResponse(result));
        }

        #endregion
        #region appsInCurrentManagerApprovalStage

        [AllowAnonymous]
        [HttpPost("get-apps-in-current-manager-approval-stage")]
        [ProducesResponseType(typeof(GetFilterAppsInCurrentManagerResponse), (int)HttpStatusCode.OK)]
        public async Task<IActionResult> GetAllAppsInCurrentManagerApprovalStage(GetFilterAppsInCurrentManagerRequest model)
        {
            var userEmail = GetUserClaimByValue("user");
            model.UserEmail = userEmail + _configuration["MailDomainName"];
            var result = await _appsInCurrentManagerApprovalStageService.GetFilterAppsInCurrentManagerApprovalStageList(model);
            return Ok(new ApiResponse(result));
        }

        [AllowAnonymous]
        [HttpGet("get-manager-name-apps-in-current-manager-approval-stage")]
        public async Task<IActionResult> GetAllManagersNameAppsInCurrentManagerApprovalStageList()
        {
            var result = await _appsInCurrentManagerApprovalStageService.GetAllManagersNameAppsInCurrentManagerApprovalStageList();
            return Ok(new ApiResponse(result));
        }

        [AllowAnonymous]
        [HttpGet("get-employees-name-apps-in-current-manager-approval-stage")]
        public async Task<IActionResult> GetAllEmployeesNameAppsInCurrentManagerApprovalStageList()
        {
            var result = await _appsInCurrentManagerApprovalStageService.GetAllEmployeesNameAppsInCurrentManagerApprovalStageList();
            return Ok(new ApiResponse(result));
        }

        [AllowAnonymous]
        [HttpPost("export-apps-in-current-manager-approval-stage")]
        public async Task<IActionResult> ExportAllAppsInCurrentManagerApprovalStage([FromBody] ExcelReportAppsInCurrentManagerRequest filter)

        {
            var userEmail = GetUserClaimByValue("user");
            filter.UserEmail = userEmail + _configuration["MailDomainName"];
            var result = await _appsInCurrentManagerApprovalStageService.ExportAllAppsInCurrentManagerApprovalStageList(filter);

            return Ok(new ApiResponse(result));
        }

        [AllowAnonymous]
        [HttpPost("custom-apps-in-current-manager-approval-stage")]
        public async Task<IActionResult> CustomExportAppsInCurrentManagerApprovalStageList([FromBody] CustomExportAppsInCurrentManagerApprovalStageRequest filter)

        {
            var userEmail = GetUserClaimByValue("user");
            filter.UserEmail = userEmail + _configuration["MailDomainName"];
            var result = await _appsInCurrentManagerApprovalStageService.CustomExportAppsInCurrentManagerApprovalStageList(filter);

            return Ok(new ApiResponse(result));
        }
        #endregion
        #region appsInRecruiterScreeningStage

        [AllowAnonymous]
        [HttpPost("get-apps-in-recruiter-screening-stage")]
        [ProducesResponseType(typeof(GetFilterAppsInRecruiterScreeningStgResponse), (int)HttpStatusCode.OK)]
        public async Task<IActionResult> GetAllAppsInRecruiterScreeningStageStage(GetFilterAppsInRecruiterScreeningStgRequest model)
        {
            var userEmail = GetUserClaimByValue("user");
            model.UserEmail = userEmail + _configuration["MailDomainName"];
            var result = await _appsInRecruiterScreeningStageService.GetFilterAppsInRecruiterScreeningStageList(model);
            return Ok(new ApiResponse(result));
        }

        [AllowAnonymous]
        [HttpPost("export-apps-in-recruiter-screening-stage")]
        public async Task<IActionResult> ExportAllAppsInRecruiterScreeningStageStage([FromBody] ExcelReportAppsInRecruiterScreeningStgRequest filter)

        {
            var userEmail = GetUserClaimByValue("user");
            filter.UserEmail = userEmail + _configuration["MailDomainName"];
            var result = await _appsInRecruiterScreeningStageService.ExportAllAppsInRecruiterScreeningStageList(filter);

            return Ok(new ApiResponse(result));
        }

        [AllowAnonymous]
        [HttpPost("custom-apps-in-recruiter-screening-stage")]
        public async Task<IActionResult> CustomExportAppsInRecruiterScreeningStageStage([FromBody] CustomExportAppsInRecruiterScreeningStageRequest filter)

        {
            var userEmail = GetUserClaimByValue("user");
            filter.UserEmail = userEmail + _configuration["MailDomainName"];
            var result = await _appsInRecruiterScreeningStageService.CustomExportAppsInRecruiterScreeningStage(filter);

            return Ok(new ApiResponse(result));
        }
        #endregion
        #region appsInInterviewStage

        [AllowAnonymous]
        [HttpPost("get-apps-in-interview-stage")]
        [ProducesResponseType(typeof(GetFilterAppsInInterviewStageResponse), (int)HttpStatusCode.OK)]
        public async Task<IActionResult> GetAllAppsInInterviewStage(GetFilterAppsInInterviewStageRequest model)
        {
            var userEmail = GetUserClaimByValue("user");
            model.UserEmail = userEmail + _configuration["MailDomainName"];
            var result = await _appsInInterviewStageService.GetFilterAppsInInterviewStageList(model);
            return Ok(new ApiResponse(result));
        }

        [AllowAnonymous]
        [HttpGet("get-recruiter-name-apps-in-interview-stage")]
        public async Task<IActionResult> GetAllRecruitersNameAppsInInterviewStageList()
        {
            var result = await _appsInInterviewStageService.GetAllRecruitersNameAppsInInterviewStageList();
            return Ok(new ApiResponse(result));
        }

        [AllowAnonymous]
        [HttpPost("export-apps-in-interview-stage")]
        public async Task<IActionResult> ExportAllAppsInInterviewStage([FromBody] ExcelReportAppsInInterviewStageRequest filter)

        {
            var userEmail = GetUserClaimByValue("user");
            filter.UserEmail = userEmail + _configuration["MailDomainName"];
            var result = await _appsInInterviewStageService.ExportAllAppsInInterviewStageList(filter);

            return Ok(new ApiResponse(result));
        }

        [AllowAnonymous]
        [HttpPost("custom-apps-in-interview-stage")]
        public async Task<IActionResult> CustomExportRecruitersNameAppsInInterviewStage([FromBody] CustomExportRecruitersNameAppsInInterviewStageRequest filter)

        {
            var userEmail = GetUserClaimByValue("user");
            filter.UserEmail = userEmail + _configuration["MailDomainName"];
            var result = await _appsInInterviewStageService.CustomExportRecruitersNameAppsInInterviewStage(filter);

            return Ok(new ApiResponse(result));
        }

        #endregion
        #region appsInAssesmentStage
        [AllowAnonymous]
        [HttpPost("get-apps-in-assessment-stage")]
        [ProducesResponseType(typeof(GetFilterAppsInAssessmentStageResponse), (int)HttpStatusCode.OK)]
        public async Task<IActionResult> GetAllAppsInAssesmentStage(GetFilterAppsInAssessmentStageRequest model)
        {
            var userEmail = GetUserClaimByValue("user");
            model.UserEmail = userEmail + _configuration["MailDomainName"];
            var result = await _appsInAssessmentStageService.GetFilterAppsInAssessmentStageList(model);
            return Ok(new ApiResponse(result));
        }
        [AllowAnonymous]
        [HttpPost("export-apps-in-assessment-stage")]
        public async Task<IActionResult> ExportAllAppsInAssesmentStage([FromBody] ExcelReportAppsInAssessmentStageRequest filter)

        {
            var userEmail = GetUserClaimByValue("user");
            filter.UserEmail = userEmail + _configuration["MailDomainName"];
            var result = await _appsInAssessmentStageService.ExportAllAppsInAssessmentStageList(filter);

            return Ok(new ApiResponse(result));
        }
        [AllowAnonymous]
        [HttpPost("custom-apps-in-assessment-stage")]
        public async Task<IActionResult> CustomExportAppsInAssessmentStage([FromBody] CustomExportAppsInAssessmentStageRequest filter)

        {
            var userEmail = GetUserClaimByValue("user");
            filter.UserEmail = userEmail + _configuration["MailDomainName"];
            var result = await _appsInAssessmentStageService.CustomExportAppsInAssessmentStage(filter);

            return Ok(new ApiResponse(result));
        }
        #endregion
        #region appsInBusinessLineApprovalStage

        [AllowAnonymous]
        [HttpPost("get-apps-in-business-line-approval-stage")]
        [ProducesResponseType(typeof(GetFilterAppsInBusinessLineApprovalStgResponse), (int)HttpStatusCode.OK)]
        public async Task<IActionResult> GetAllAppsInBusinessLineApprovalStage(GetFilterAppsInBusinessLineApprovalStgRequest model)
        {
            var userEmail = GetUserClaimByValue("user");
            model.UserEmail = userEmail + _configuration["MailDomainName"];
            var result = await _appsInBusinessLineApprovalStageService.GetFilterAppsInBusinessLineApprovalStgList(model);
            return Ok(new ApiResponse(result));
        }

        [AllowAnonymous]
        [HttpPost("export-apps-in-business-line-approval-stage")]
        public async Task<IActionResult> ExportAllAppsInBusinessLineApprovalStage([FromBody] ExcelReportAppsInBusinessLineApprovalStgRequest filter)
        {
            var userEmail = GetUserClaimByValue("user");
            filter.UserEmail = userEmail + _configuration["MailDomainName"];
            var result = await _appsInBusinessLineApprovalStageService.ExportAllAppsInBusinessLineApprovalStgList(filter);

            return Ok(new ApiResponse(result));
        }

        [AllowAnonymous]
        [HttpPost("custom-apps-in-business-line-approval-stage")]
        public async Task<IActionResult> CustomExportAppsInBusinessLineApprovalStage([FromBody] CustomExportAppsInBusinessLineApprovalStageRequest filter)
        {
            var userEmail = GetUserClaimByValue("user");
            filter.UserEmail = userEmail + _configuration["MailDomainName"];
            var result = await _appsInBusinessLineApprovalStageService.CustomExportAppsInBusinessLineApprovalStage(filter);

            return Ok(new ApiResponse(result));
        }
        #endregion
        #region appsInSecurityClearanceStage
        [AllowAnonymous]
        [HttpPost("get-apps-in-security-clearance-stage")]
        [ProducesResponseType(typeof(GetFilterAppsInSecurityClearanceStageResponse), (int)HttpStatusCode.OK)]
        public async Task<IActionResult> GetAllAppsInSecurityClearanceStage(GetFilterAppsInSecurityClearanceStageRequest model)
        {
            var userEmail = GetUserClaimByValue("user");
            model.UserEmail = userEmail + _configuration["MailDomainName"];
            var result = await _appsInSecurityClearanceStageService.GetFilterAppsInSecurityClearanceStageList(model);
            return Ok(new ApiResponse(result));
        }
        [AllowAnonymous]
        [HttpPost("export-apps-in-security-clearance-stage")]
        public async Task<IActionResult> ExportAllAppsInSecurityClearanceStage([FromBody] ExcelReportAppsInSecurityClearanceStageRequest filter)
        {
            var userEmail = GetUserClaimByValue("user");
            filter.UserEmail = userEmail + _configuration["MailDomainName"];
            var result = await _appsInSecurityClearanceStageService.ExportAllAppsInSecurityClearanceStageList(filter);
            return Ok(new ApiResponse(result));
        }
        [AllowAnonymous]
        [HttpPost("custom-apps-in-security-clearance-stage")]
        public async Task<IActionResult> CustomExportAppsInSecurityClearanceStage([FromBody] CustomExportAppsInSecurityClearanceStageRequest filter)
        {
            var userEmail = GetUserClaimByValue("user");
            filter.UserEmail = userEmail + _configuration["MailDomainName"];
            var result = await _appsInSecurityClearanceStageService.CustomExportAppsInSecurityClearanceStage(filter);

            return Ok(new ApiResponse(result));
        }
        #endregion
        #region appsInCompensationStage

        [AllowAnonymous]
        [HttpPost("get-apps-in-Compensation-stage")]
        [ProducesResponseType(typeof(GetFilterAppsInCompensationStageResponse), (int)HttpStatusCode.OK)]
        public async Task<IActionResult> GetAllAppsInCompensationStage(GetFilterAppsInCompensationStageRequest model)
        {
            var userEmail = GetUserClaimByValue("user");
            model.UserEmail = userEmail + _configuration["MailDomainName"];
            var result = await _appsInCompensationStageService.GetFilterAppsInCompensationStageList(model);
            return Ok(new ApiResponse(result));
        }

        [AllowAnonymous]
        [HttpPost("export-apps-in-Compensation-stage")]
        public async Task<IActionResult> ExportAllAppsInCompensationStage([FromBody] ExcelReportAppsInCompensationStageRequest filter)
        {
            var userEmail = GetUserClaimByValue("user");
            filter.UserEmail = userEmail + _configuration["MailDomainName"];
            var result = await _appsInCompensationStageService.ExportAllAppsInCompensationStageList(filter);

            return Ok(new ApiResponse(result));
        }

        [AllowAnonymous]
        [HttpPost("custom-apps-in-Compensation-stage")]
        public async Task<IActionResult> CustomExportAppsInCompensationStage([FromBody] CustomExportAppsInCompensationStageRequest filter)
        {
            var userEmail = GetUserClaimByValue("user");
            filter.UserEmail = userEmail + _configuration["MailDomainName"];
            var result = await _appsInCompensationStageService.CustomExportAppsInCompensationStage(filter);

            return Ok(new ApiResponse(result));
        }

        #endregion
        #region appsInFinalApprovalStage

        [AllowAnonymous]
        [HttpPost("get-apps-in-final-approval-stage")]
        [ProducesResponseType(typeof(GetFilterAppsInFinalApprovalStageResponse), (int)HttpStatusCode.OK)]
        public async Task<IActionResult> GetAllAppsInFinalApprovalStage(GetFilterAppsInFinalApprovalStageRequest model)
        {
            var userEmail = GetUserClaimByValue("user");
            model.UserEmail = userEmail + _configuration["MailDomainName"];
            var result = await _appsInFinalApprovalStageService.GetFilterAppsInFinalApprovalStageList(model);
            return Ok(new ApiResponse(result));
        }

        [AllowAnonymous]
        [HttpPost("export-apps-in-final-approval-stage")]
        public async Task<IActionResult> ExportAllAppsInFinalApprovalStage([FromBody] ExcelReportAppsInFinalApprovalStageRequest filter)

        {
            var userEmail = GetUserClaimByValue("user");
            filter.UserEmail = userEmail + _configuration["MailDomainName"];
            var result = await _appsInFinalApprovalStageService.ExportAllAppsInFinalApprovalStageList(filter);

            return Ok(new ApiResponse(result));
        }

        [AllowAnonymous]
        [HttpGet("get-approver-name-apps-in-final-approval-stage")]
        public async Task<IActionResult> GetAllApproversNameAppsInFinalApprovalStageList()
        {
            var result = await _appsInFinalApprovalStageService.GetAllApproversNameAppsInFinalApprovalStageList();
            return Ok(new ApiResponse(result));
        }

        [AllowAnonymous]
        [HttpPost("custom-apps-in-final-approval-stage")]
        public async Task<IActionResult> CustomExportApproversNameAppsInFinalApprovalStage([FromBody] CustomExportApproversNameAppsInFinalApprovalStageRequest filter)
        {
            var userEmail = GetUserClaimByValue("user");
            filter.UserEmail = userEmail + _configuration["MailDomainName"];
            var result = await _appsInFinalApprovalStageService.CustomExportApproversNameAppsInFinalApprovalStage(filter);

            return Ok(new ApiResponse(result));
        }

        #endregion
        #region appsInHandoverRequest

        [AllowAnonymous]
        [HttpPost("get-apps-in-handover")]
        [ProducesResponseType(typeof(GetFilterAppsInFinalApprovalStageResponse), (int)HttpStatusCode.OK)]
        public async Task<IActionResult> GetAllAppsInHandoverRequest(AppsInHandoverRequest model)
        {
            var result = await _appsInHandoverRequestService.GetFilterAppsInHandoverRequestList(model);
            return Ok(new ApiResponse(result));
        }

        [AllowAnonymous]
        [HttpPost("export-apps-in-handover")]
        public async Task<IActionResult> ExportAllAppsInHandoverRequest([FromBody] ExcelReportAppsInHandoverRequest filter)

        {
            var result = await _appsInHandoverRequestService.ExportAllAppsInHandoverRequestList(filter);

            return Ok(new ApiResponse(result));
        }
        [AllowAnonymous]
        [HttpPost("custom-export-apps-in-handover")]
        public async Task<IActionResult> CustomExportAllAppsInHandoverRequest([FromBody] CustomExcelReportAppsInHandoverRequest filter)

        {
            var result = await _appsInHandoverRequestService.CustomExportAllAppsInHandoverRequestList(filter);

            return Ok(new ApiResponse(result));
        }

        #endregion
    }
}
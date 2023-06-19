using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;
using Youxel.Responses;
using SelfService.Services.Services.InternalJobOverviewDashboardService.NumberOfApplicationsService.Dto;
using SelfService.Services.Services.InternalJobOverviewDashboardService.NumberOfApplicationsService;
using System.Net;
using SelfService.Services.Services.InternalJobOverviewDashboardService;
using SelfService.Services.Services.InternalJobOverviewDashboardService.InternalJobOverviewDashboardDto;
using Youxel;
using SelfService.Services.Services.InternalJobOverviewDashboardService.NumberOfJobsPostedService.Dto;
using SelfService.Services.Services.InternalJobOverviewDashboardService.NumberOfJobsPostedService;
using SelfService.Services.Services.InternalJobOverviewDashboardService.NumberOfPositionsClosedWithoutFilledService.Dto;
using SelfService.Services.Services.InternalJobOverviewDashboardService.NumberOfPositionsClosedWithoutFilledService;
using SelfService.Services.Services.InternalJobOverviewDashboardService.NumberOfPositionsFilledUsingJobPostingService;
using SelfService.Services.Services.InternalJobOverviewDashboardService.NumberOfPositionsFilledUsingJobPostingService.Dto;
using SelfService.Services.Services.InternalJobOverviewDashboardService.AverageTimeOfClosingPositionsService.Dto;
using SelfService.Services.Services.InternalJobOverviewDashboardService.AverageTimeOfClosingPositionsService;
using SelfService.Services.Services.InternalJobOverviewDashboardService.ApplicantsAverageYearsOfExperienceService.Dto;
using SelfService.Services.Services.InternalJobOverviewDashboardService.ApplicantsAverageYearsOfExperienceService;
using SelfService.Services.Services.InternalJobOverviewDashboardService.ApplicantsAverageTimeOfServiceInZatcaService.Dto;
using SelfService.Services.Services.InternalJobOverviewDashboardService.ApplicantsAverageTimeOfServiceInZatcaService;
using SelfService.Services.Services.InternalJobOverviewDashboardService.TotalNumOfRejectedAppByBusinessService.Dto;
using SelfService.Services.Services.InternalJobOverviewDashboardService.TotalNumOfAppRejectedByCurrentManagerService;
using SelfService.Services.Services.InternalJobOverviewDashboardService.TotalNumOfAppRejectedByCurrentManagerService.Dto;
using SelfService.Services.Services.InternalJobOverviewDashboardService.TotalNumberOfApplPerCurrentSectorService;
using SelfService.Services.Services.InternalJobOverviewDashboardService.TotalNumberOfApplPerCurrentSectorService.Dto;
using SelfService.Services.Services.InternalJobOverviewDashboardService.TotalNumberOfAppPerCurrentLocationService;
using SelfService.Services.Services.InternalJobOverviewDashboardService.TotalNumberOfAppPerCurrentLocationService.Dto;
using SelfService.Services.Services.InternalJobOverviewDashboardService.TotalNumberOfAppPerFutureSectorService.Dto;
using SelfService.Services.Services.InternalJobOverviewDashboardService.TotalNumberOfAppPerFutureSectorService;
using SelfService.Services.Services.InternalJobOverviewDashboardService.TotalNumberOfAppPerFutureLocationService.Dto;
using SelfService.Services.Services.InternalJobOverviewDashboardService.TotalNumberOfAppPerFutureLocationService;
using SelfService.Domain.DTO.OverviewDashboardDto;

namespace SelfService.Api.Controllers
{
    [Route("Api/internal-job-overview-dashboard")]

    [ApiController]
    public class InternalJobOverviewDashboardController : IJusoorController
    {
        private readonly INumberOfApplicationsService _numberOfApplicationsService;
        private readonly IInternalJobOverviewDashboardService _internalJobOverviewDashboardService;
        private readonly INumberOfJobsPostedService _numberOfJobsPostedService;

        private readonly INumberOfPositionsClosedWithoutFilledService _numberOfPositionsClosedWithoutFilledService;
        private readonly INumberOfPositionsFilledUsingJobPostingService _numberOfPositionsFilledUsingJobPostingService;

        private readonly IAverageTimeOfClosingPositionsService _averageTimeOfClosingPositionsService;
        private readonly IApplicantsAverageYearsOfExperienceService _applicantsAverageYearsOfExperienceService;
        private readonly IApplicantsAverageTimeOfServiceInZatcaService _applicantsAverageTimeOfServiceInZatcaService;
        private readonly ITotalNumOfRejectedAppByBusinessService _totalNumOfRejectedAppByBusinessService;
        private readonly ITotalNumOfAppRejectedByCurrentManagerService _totalNumOfAppRejectedByCurrentManagerService;
        private readonly ITotalNumberOfApplPerCurrentSectorService _totalNumberOfApplPerCurrentSectorService;
        private readonly ITotalNumberOfAppPerCurrentLocationService _totalNumberOfAppPerCurrentLocationService;
        private readonly ITotalNumberOfAppPerFutureSectorService _totalNumberOfAppPerFutureSectorService;
        private readonly ITotalNumberOfAppPerFutureLocationService _totalNumberOfAppPerFutureLocationService;

        public InternalJobOverviewDashboardController(INumberOfApplicationsService numberOfApplicationsService,
          IInternalJobOverviewDashboardService internalJobOverviewDashboardService, INumberOfJobsPostedService numberOfJobsPostedService,
          INumberOfPositionsClosedWithoutFilledService numberOfPositionsClosedWithoutFilledService,
          INumberOfPositionsFilledUsingJobPostingService numberOfPositionsFilledUsingJobPostingService,
          IAverageTimeOfClosingPositionsService averageTimeOfClosingPositionsService,
          IApplicantsAverageYearsOfExperienceService applicantsAverageYearsOfExperienceService,
          IApplicantsAverageTimeOfServiceInZatcaService applicantsAverageTimeOfServiceInZatcaService,
          ITotalNumOfRejectedAppByBusinessService totalNumOfRejectedAppByBusinessService,
          ITotalNumOfAppRejectedByCurrentManagerService totalNumOfAppRejectedByCurrentManagerService,
          ITotalNumberOfApplPerCurrentSectorService totalNumberOfApplPerCurrentSectorService,
          ITotalNumberOfAppPerCurrentLocationService totalNumberOfAppPerCurrentLocationService,
          ITotalNumberOfAppPerFutureSectorService totalNumberOfAppPerFutureSectorService,
          ITotalNumberOfAppPerFutureLocationService totalNumberOfAppPerFutureLocationService
          )
        {
            _numberOfApplicationsService = numberOfApplicationsService;
            _internalJobOverviewDashboardService = internalJobOverviewDashboardService;
            _numberOfJobsPostedService =  numberOfJobsPostedService;
            _numberOfPositionsClosedWithoutFilledService = numberOfPositionsClosedWithoutFilledService;
            _numberOfPositionsFilledUsingJobPostingService = numberOfPositionsFilledUsingJobPostingService;
            _averageTimeOfClosingPositionsService = averageTimeOfClosingPositionsService;
            _applicantsAverageYearsOfExperienceService = applicantsAverageYearsOfExperienceService;
            _applicantsAverageTimeOfServiceInZatcaService = applicantsAverageTimeOfServiceInZatcaService;
            _totalNumOfRejectedAppByBusinessService = totalNumOfRejectedAppByBusinessService;
            _totalNumOfAppRejectedByCurrentManagerService = totalNumOfAppRejectedByCurrentManagerService;
            _totalNumberOfApplPerCurrentSectorService = totalNumberOfApplPerCurrentSectorService;
            _totalNumberOfAppPerCurrentLocationService = totalNumberOfAppPerCurrentLocationService;
            _totalNumberOfAppPerFutureSectorService = totalNumberOfAppPerFutureSectorService;
            _totalNumberOfAppPerFutureLocationService = totalNumberOfAppPerFutureLocationService;
        }

        [AllowAnonymous]
        [HttpPost("get-overview-dashboard-cards-count")]
        [ProducesResponseType(typeof(InternalJobOverviewDashboardListCounts), (int)HttpStatusCode.OK)]
        public async Task<IActionResult> GetOverviewDashboardCardsCounts(InternalJobOverviewDashboardRequest filter)
        {
            var result = await _internalJobOverviewDashboardService.GetOverviewDashboardCardsCounts(filter);
            return Ok(new ApiResponse(result));
        }
        #region total number of application

        [AllowAnonymous]
        [HttpPost("get-number-of-applications")]
        [ProducesResponseType(typeof(GetFilterNumberOfApplicationsResponse), (int)HttpStatusCode.OK)]
        public async Task<IActionResult> GetNumberOfApplications(GetFilterNumberOfApplicationsRequest filter)
        {
            var result = await _numberOfApplicationsService.GetNumberOfApplications(filter);
            return Ok(new ApiResponse(result));
        }

        [AllowAnonymous]
        [HttpPost("export-all-number-of-applications")]
        public async Task<IActionResult> ExportAllNumberOfApplications([FromBody] ExcelNumberOfApplicationsRequest filter)
        {
            var result = await _numberOfApplicationsService.ExportAllNumberOfApplications(filter);

            return Ok(new ApiResponse(result));
        }

        [AllowAnonymous]
        [HttpPost("custom-export-number-of-applications")]
        public async Task<IActionResult> CustomExportAllNumberOfApplications([FromBody] CustomExcelNumberOfApplicationsRequest filter)

        {
            var result = await _numberOfApplicationsService.CustomExportAllNumberOfApplications(filter);

            return Ok(new ApiResponse(result));
        }
        #endregion//

        #region total number of posted jobs

        [AllowAnonymous]
        [HttpPost("get-number-of-posted-jobs")]
        [ProducesResponseType(typeof(GetFilterNumberOfJobsPostedResponse), (int)HttpStatusCode.OK)]
        public async Task<IActionResult> GetNumberOfPostedJobs(GetFilterNumberOfJobsPostedRequest filter)
        {
            var result = await _numberOfJobsPostedService.GetNumberOfPostedJobs(filter);
            return Ok(new ApiResponse(result));
        }

        [AllowAnonymous]
        [HttpPost("export-all-number-of-posted-jobs")]
        public async Task<IActionResult> ExportAllNumberOfPostedJobs([FromBody] ExcelNumberOfJobsPostedRequest filter)
        {
            var result = await _numberOfJobsPostedService.ExportAllNumberOfPostedJobs(filter);

            return Ok(new ApiResponse(result));
        }

        [AllowAnonymous]
        [HttpPost("custom-export-number-of-posted-jobs")]
        public async Task<IActionResult> CustomExportAllNumberOfPostedJobs([FromBody] CustomExcelNumberOfPostedJobsRequest filter)

        {
            var result = await _numberOfJobsPostedService.CustomExportAllNumberOfPostedJobs(filter);

            return Ok(new ApiResponse(result));
        }

        #endregion



        #region NumberOfPositionsClosedWithoutFilledService

        [AllowAnonymous]
        [HttpPost("get-number-of-positions-closed")]
        [ProducesResponseType(typeof(GetFilterNumberOfPositionsClosedResponse), (int)HttpStatusCode.OK)]
        public async Task<IActionResult> GetNumberOfPositionsClosed(GetFilterNumberOfPositionsClosedRequest filter)
        {
            var result = await _numberOfPositionsClosedWithoutFilledService.GetNumberOfPositionsClosed(filter);
            return Ok(new ApiResponse(result));
        }

        [AllowAnonymous]
        [HttpPost("export-all-number-of-positions-closed")]
        public async Task<IActionResult> ExportAllNumberOfPositionsClosed([FromBody] ExcelNumberOfPositionsClosedRequest filter)
        {
            var result = await _numberOfPositionsClosedWithoutFilledService.ExportAllNumberOfPositionsClosed(filter);

            return Ok(new ApiResponse(result));
        }

        [AllowAnonymous]
        [HttpPost("custom-export-number-of-positions-closed")]
        public async Task<IActionResult> CustomExportAllNumberOfPositionsClosed([FromBody] CustomNumberOfPositionsClosedRequest filter)

        {
            var result = await _numberOfPositionsClosedWithoutFilledService.CustomExportAllNumberOfPositionsClosed(filter);

            return Ok(new ApiResponse(result));
        }
        #endregion

        #region NumberOfPositionsFilledUsingJobPostingService

        [AllowAnonymous]
        [HttpPost("get-number-of-positions-filled-using-job-posting")]
        [ProducesResponseType(typeof(GetFilterPositionsFilledUsingJobPostingResponse), (int)HttpStatusCode.OK)]
        public async Task<IActionResult> GetNumberOfPositionsFilledUsingJobPosting(GetFilterPositionsFilledUsingJobPostingRequest filter)
        {
            var result = await _numberOfPositionsFilledUsingJobPostingService.GetNumberOfPositionsFilledUsingJobPosting(filter);
            return Ok(new ApiResponse(result));
        }

        [AllowAnonymous]
        [HttpPost("export-all-number-of-positions-filled-using-job-posting")]
        public async Task<IActionResult> ExportAllNumberOfPositionsFilledUsingJobPosting([FromBody] ExcelPositionsFilledUsingJobPostingRequest filter)
        {
            var result = await _numberOfPositionsFilledUsingJobPostingService.ExportAllNumberOfPositionsFilledUsingJobPosting(filter);

            return Ok(new ApiResponse(result));
        }

        [AllowAnonymous]
        [HttpPost("custom-export-number-of-positions-filled-using-job-posting")]
        public async Task<IActionResult> CustomExportAllNumberOfPositionsFilledUsingJobPosting([FromBody] CustomExcelNumberOfPositionsFilledUsingJobPostingRequest filter)

        {
            var result = await _numberOfPositionsFilledUsingJobPostingService.CustomExportAllNumberOfPositionsFilledUsingJobPosting(filter);

            return Ok(new ApiResponse(result));
        }

        #endregion


        #region AverageTimeOfClosingPositions

        [AllowAnonymous]
        [HttpPost("get-average-time-of-closing-positions")]
        [ProducesResponseType(typeof(GetFilterAverageTimeOfClosingPositionsResponse), (int)HttpStatusCode.OK)]
        public async Task<IActionResult> GetAverageTimeOfClosingPositions(GetFilterAverageTimeOfClosingPositionsRequest filter)
        {
            var result = await _averageTimeOfClosingPositionsService.GetAverageTimeOfClosingPositions(filter);
            return Ok(new ApiResponse(result));
        }

        [AllowAnonymous]
        [HttpPost("export-all-average-time-of-closing-positions")]
        public async Task<IActionResult> ExportAllAverageTimeOfClosingPositions([FromBody] ExcelAverageTimeOfClosingPositionsRequest filter)
        {
            var result = await _averageTimeOfClosingPositionsService.ExportAllAverageTimeOfClosingPositions(filter);

            return Ok(new ApiResponse(result));
        }

        [AllowAnonymous]
        [HttpPost("custom-export-average-time-of-closing-positions")]
        public async Task<IActionResult> CustomExportAverageTimeOfClosingPositions([FromBody] CustomExcelAverageTimeOfClosingPositionsRequest filter)

        {
            var result = await _averageTimeOfClosingPositionsService.CustomExportAverageTimeOfClosingPositions(filter);

            return Ok(new ApiResponse(result));
        }

        #endregion

        #region ApplicantsAverageYearsOfExperienceService

        [AllowAnonymous]
        [HttpPost("get-all-applicants-average-years-of-experience")]
        [ProducesResponseType(typeof(GetFilterApplicantsAvgYearsOfExpResponse), (int)HttpStatusCode.OK)]
        public async Task<IActionResult> GetAllApplicantsAverageYearsOfExperience(GetFilterApplicantsAvgYearsOfExpRequest filter)
        {
            var result = await _applicantsAverageYearsOfExperienceService.GetAllApplicantsAverageYearsOfExperience(filter);
            return Ok(new ApiResponse(result));
        }

        [AllowAnonymous]
        [HttpPost("export-all-applicants-average-years-of-experience")]
        public async Task<IActionResult> ExportAllApplicantsAverageYearsOfExperience([FromBody] ExcelApplicantsAvgYearsOfExpRequest filter)
        {
            var result = await _applicantsAverageYearsOfExperienceService.ExportAllApplicantsAverageYearsOfExperience(filter);

            return Ok(new ApiResponse(result));
        }

        [AllowAnonymous]
        [HttpPost("custom-export-applicants-average-years-of-experience")]
        public async Task<IActionResult> CustomExportApplicantsAverageYearsOfExperience([FromBody] CustomExcelAppAvgYearsOfExperienceRequest filter)

        {
            var result = await _applicantsAverageYearsOfExperienceService.CustomExportApplicantsAverageYearsOfExperience(filter);

            return Ok(new ApiResponse(result));
        }

        #endregion

        #region ApplicantsAverageTimeOfServiceInZatca

        [AllowAnonymous]
        [HttpPost("get-all-applicants-average-time-of-service-in-zatca")]
        [ProducesResponseType(typeof(GetFilterApplicantsAvgTimeOfServiceInZatcaResponse), (int)HttpStatusCode.OK)]
        public async Task<IActionResult> GetAllApplicantsAverageTimeOfServiceInZatca(GetFilterApplicantsAvgTimeOfServiceInZatcaRequest filter)
        {
            var result = await _applicantsAverageTimeOfServiceInZatcaService.GetAllApplicantsAverageTimeOfServiceInZatca(filter);
            return Ok(new ApiResponse(result));
        }

        [AllowAnonymous]
        [HttpPost("export-all-applicants-average-time-of-service-in-zatca")]
        public async Task<IActionResult> ExportAllApplicantsAverageTimeOfServiceInZatca([FromBody] ExcelApplicantsAvgTimeOfServiceInZatcaRequest filter)
        {
            var result = await _applicantsAverageTimeOfServiceInZatcaService.ExportAllApplicantsAverageTimeOfServiceInZatca(filter);

            return Ok(new ApiResponse(result));
        }

        [AllowAnonymous]
        [HttpPost("custom-export-Applicants-Average-time-of-service-in-zatca")]
        public async Task<IActionResult> CustomExportAllApplicantsAverageTimeOfServiceInZatca([FromBody] CustomExcelAppAvgTimeOfServiceInZatcaRequest filter)

        {
            var result = await _applicantsAverageTimeOfServiceInZatcaService.CustomExportAllApplicantsAverageTimeOfServiceInZatca(filter);

            return Ok(new ApiResponse(result));
        }

        #endregion

        #region TotalNumberOfApplicationsRejectedByTheBusiness

        [AllowAnonymous]
        [HttpPost("get-total-num-of-rejected-app-by-business")]
        [ProducesResponseType(typeof(GetFilterTotalNumOfRejectedAppByBusinessResponse), (int)HttpStatusCode.OK)]
        public async Task<IActionResult> GetTotalNumOfRejectedAppByBusiness(GetFilterTotalNumOfRejectedAppByBusinessRequest filter)
        {
            var result = await _totalNumOfRejectedAppByBusinessService.GetTotalNumOfRejectedAppByBusiness(filter);
            return Ok(new ApiResponse(result));
        }

        [AllowAnonymous]
        [HttpPost("export-total-num-of-rejected-app-by-business")]
        public async Task<IActionResult> ExportTotalNumOfRejectedAppByBusiness([FromBody] ExcelTotalNumOfRejectedAppByBusinessRequest filter)
        {
            var result = await _totalNumOfRejectedAppByBusinessService.ExportTotalNumOfRejectedAppByBusiness(filter);

            return Ok(new ApiResponse(result));
        }
        
        [AllowAnonymous]
        [HttpPost("custom-export-num-of-rejected-app-by-business")]
        public async Task<IActionResult> CustumExportNumOfRejectedAppByBusiness([FromBody] CustomExcelNumOfRejectedAppByBusinessRequest filter)

        {
            var result = await _totalNumOfRejectedAppByBusinessService.CustumExportNumOfRejectedAppByBusiness(filter);

            return Ok(new ApiResponse(result));
        }


        #endregion


        #region TotalNumberOfApplicationsRejectedByCurrentManager

        [AllowAnonymous]
        [HttpPost("get-total-num-of-rejected-app-by-current-manager")]
        [ProducesResponseType(typeof(GetFilterTotalNumOfRejectedAppByCurrentManagerResponse), (int)HttpStatusCode.OK)]
        public async Task<IActionResult> GetTotalNumOfAppRejectedByCurrentManager(GetFilterTotalNumOfRejectedAppByCurrentManagerRequest filter)
        {
            var result = await _totalNumOfAppRejectedByCurrentManagerService.GetTotalNumOfAppRejectedByCurrentManager(filter);
            return Ok(new ApiResponse(result));
        }
        
        [AllowAnonymous]
        [HttpPost("export-total-num-of-rejected-app-by-current-manager")]
        public async Task<IActionResult> ExportTotalNumOfAppRejectedByCurrentManager([FromBody] ExcelTotalNumOfRejectedAppByCurrentManagerRequest filter)
        {
            var result = await _totalNumOfAppRejectedByCurrentManagerService.ExportTotalNumOfAppRejectedByCurrentManager(filter);

            return Ok(new ApiResponse(result));
        }

        [AllowAnonymous]
        [HttpPost("custom-export-num-of-rejected-app-by-current-manager")]
        public async Task<IActionResult> CustumExportNumOfAppRejectedByCurrentManagerService([FromBody] CustomExcelNumOfAppRejectedByCurrentManagerRequest filter)

        {
            var result = await _totalNumOfAppRejectedByCurrentManagerService.CustumExportNumOfAppRejectedByCurrentManagerService(filter);

            return Ok(new ApiResponse(result));
        }
        #endregion

        #region TotalNumberOfApplicationPerCurrentSector

        [AllowAnonymous]
        [HttpPost("get-all-total-number-of-app-per-current-sector")]
        [ProducesResponseType(typeof(GetFilterNumOfApplPerCurrentSectorResponse), (int)HttpStatusCode.OK)]
        public async Task<IActionResult> GetAllTotalNumberOfAppPerCurrentSector(GetFilterNumOfApplPerCurrentSectorRequest filter)
        {
            var result = await _totalNumberOfApplPerCurrentSectorService.GetAllTotalNumberOfAppPerCurrentSector(filter);
            return Ok(new ApiResponse(result));
        }

        [AllowAnonymous]
        [HttpPost("export-all-total-number-of-app-per-current-sector")]
        public async Task<IActionResult> ExportAllTotalNumberOfAppPerCurrentSector([FromBody] ExcelNumOfApplPerCurrentSectorRequest filter)
        {
            var result = await _totalNumberOfApplPerCurrentSectorService.ExportAllTotalNumberOfAppPerCurrentSector(filter);

            return Ok(new ApiResponse(result));
        }

        [AllowAnonymous]
        [HttpPost("custom-export-all-total-number-of-app-per-current-sector")]
        public async Task<IActionResult> CustumExportAllTotalNumberOfAppPerCurrentSector([FromBody] CustomExcelNumOfApplPerCurrentSectorRequest filter)
        {
            var result = await _totalNumberOfApplPerCurrentSectorService.CustumExportAllTotalNumberOfAppPerCurrentSector(filter);

            return Ok(new ApiResponse(result));
        }

        #endregion

        #region TotalNumberOfApplicationPerCurrentlocation

        [AllowAnonymous]
        [HttpPost("get-all-total-number-of-app-per-current-location")]
        [ProducesResponseType(typeof(GetFilterNumOfAppPerCurrentLocationResponse), (int)HttpStatusCode.OK)]
        public async Task<IActionResult> GetAllTotalNumberOfApplicationsPerCurrentLocation(GetFilterNumOfAppPerCurrentLocationRequest filter)
        {
            var result = await _totalNumberOfAppPerCurrentLocationService.GetAllTotalNumberOfApplicationsPerCurrentLocation(filter);
            return Ok(new ApiResponse(result));
        }

        [AllowAnonymous]
        [HttpPost("export-all-total-number-of-app-per-current-location")]
        public async Task<IActionResult> ExportAllTotalNumberOfApplicationsPerCurrentLocation([FromBody] ExcelNumOfAppPerCurrentLocationRequest filter)
        {
            var result = await _totalNumberOfAppPerCurrentLocationService.ExportAllTotalNumberOfApplicationsPerCurrentLocation(filter);

            return Ok(new ApiResponse(result));
        }

        [AllowAnonymous]
        [HttpPost("custom-export-all-total-number-of-app-per-current-location")]
        public async Task<IActionResult> CustomExportAllTotalNumberOfApplicationsPerCurrentLocation([FromBody] CustomExcelNumOfApplPerCurrentLocationRequest filter)
        {
            var result = await _totalNumberOfAppPerCurrentLocationService.CustumExportAllTotalNumberOfAppPerCurrentLocation(filter);

            return Ok(new ApiResponse(result));
        }

        #endregion

        #region TotalNumberOfApplicationPerFutureSector

        [AllowAnonymous]
        [HttpPost("get-all-total-number-of-app-per-future-sector")]
        [ProducesResponseType(typeof(ExcelNumOfAppPerFutureSectorResponse), (int)HttpStatusCode.OK)]
        public async Task<IActionResult> GetAllTotalNumberOfAppPerFutureSector(GetFilterNumOfAppPerFutureSectorRequest filter)
        {
            var result = await _totalNumberOfAppPerFutureSectorService.GetAllTotalNumberOfAppPerFutureSector(filter);
            return Ok(new ApiResponse(result));
        }

        [AllowAnonymous]
        [HttpPost("export-all-total-number-of-app-per-future-sector")]
        public async Task<IActionResult> ExportAllTotalNumberOfAppPerFutureSector([FromBody] ExcelNumOfAppPerFutureSectorRequest filter)
        {
            var result = await _totalNumberOfAppPerFutureSectorService.ExportAllTotalNumberOfAppPerFutureSector(filter);

            return Ok(new ApiResponse(result));
        }

        [AllowAnonymous]
        [HttpPost("custom-export-all-total-number-of-app-per-future-sector")]
        public async Task<IActionResult> CustomExportAllTotalNumberOfAppPerFutureSector([FromBody] CustomExcelNumOfApplPerFutureSectorRequest filter)
        {
            var result = await _totalNumberOfAppPerFutureSectorService.CustumExportAllTotalNumberOfAppPerFutureSector(filter);

            return Ok(new ApiResponse(result));
        }

        #endregion

        #region TotalNumberOfApplicationPerFuturelocation

        [AllowAnonymous]
        [HttpPost("get-all-total-number-of-app-per-future-location")]
        [ProducesResponseType(typeof(GetFilterNumOfAppPerFutureLocationResponse), (int)HttpStatusCode.OK)]
        public async Task<IActionResult> GetAllTotalNumberOfApplicationsPerFutureLocation(GetFilterNumOfAppPerFutureLocationRequest filter)
        {
            var result = await _totalNumberOfAppPerFutureLocationService.GetAllTotalNumberOfApplicationsPerFutureLocation(filter);
            return Ok(new ApiResponse(result));
        }

        [AllowAnonymous]
        [HttpPost("export-all-total-number-of-app-per-future-location")]
        public async Task<IActionResult> ExportAllTotalNumberOfApplicationsPerFutureLocation([FromBody] ExcelNumOfAppPerFutureLocationRequest filter)
        {
            var result = await _totalNumberOfAppPerFutureLocationService.ExportAllTotalNumberOfApplicationsPerFutureLocation(filter);

            return Ok(new ApiResponse(result));
        }

        [AllowAnonymous]
        [HttpPost("custom-export-all-total-number-of-app-per-future-location")]
        public async Task<IActionResult> CustumExportAllTotalNumberOfAppPerFutureLocation([FromBody] CustomExcelNumOfApplPerFutureLocationRequest filter)
        {
            var result = await _totalNumberOfAppPerFutureLocationService.CustumExportAllTotalNumberOfAppPerFutureLocation(filter);

            return Ok(new ApiResponse(result));
        }

        #endregion

    }
}

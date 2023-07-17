using SelfService.Domain.DTO.AppsInHandoverRequestDto;
using SelfService.Domain.DTO.JobApplication;
using SelfService.Domain.DTO.LiveDashboardDto;
using SelfService.Domain.DTO.OverviewDashboardDto;
using SelfService.Entities.Entities;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Youxel.EntityFramework;

namespace SelfService.Domain.Abstraction
{
    public interface IJobApplicationRepository : IRepository<JobApplication>
    {
        System.Threading.Tasks.Task UpdateApplicationsAfterRecruiterScreening(SelectedAndUnselectedJobApplicationsFromRecruiterDto dto);
        System.Threading.Tasks.Task UpdateRequestFromBPM(Request request);
        System.Threading.Tasks.Task UpdateRequestStatusFromBPM(Request request);
        Task<(int, List<JobApplication>)> GetEmployeeApplicationJobVacanciesForRecruiterScreening(JobVacancyApplicationsForRecruiterScreeningFilterDto filterEntity);
        Task<List<JobApplication>> GetEmployeeApplicationJobVacanciesForRecruiterSettingInterview(JobVacancyApplicationsForRecruiterSettingInterviewFilterDto filter);
        Task<JobApplication> GetInterviewAndAssessmentResults(Guid id);
        Task<List<JobApplication>> GetjobVacancyApplicationsOrderByNewRank(string jobVacancyRequestOrder);
        Task<JobApplication> GetFirstJobApplication(string jobVacancyRequestOrder);
        Task<List<JobApplication>> GetjobVacancyApplicationsForExportation(string jobVacancyRequestOrder);
        #region Custom Export
        Task<List<dynamic>> CustomHandoveExpor(CustomExcelReportAppsInHandoverRequest customeExportHandoveRequest);
        Task<List<dynamic>> CustomAppNumberExport(CustomExcelNumberOfApplicationsRequest customeExportAppNumberRequest);
        Task<List<dynamic>> CustomAppAvgInZatcaExport(CustomExcelAppAvgTimeOfServiceInZatcaRequest customeExportAppAvgTimeOfServiceInZatcaRequest);
        Task<List<dynamic>> CustomAppAvgYearsOfExperienceExport(CustomExcelAppAvgYearsOfExperienceRequest customeExportAppAvgYearsOfExperienceRequest);
        Task<List<dynamic>> CustomAverageTimeOfClosingPositionsExport(CustomExcelAverageTimeOfClosingPositionsRequest customeExportAvgTimeOfClosingPositionsRequest);
        Task<List<dynamic>> CustomExportAllNumberOfPositionsFilledUsingJobPosting(CustomExcelNumberOfPositionsFilledUsingJobPostingRequest customExcelNumOfPosFilledJobPostingRequest);
        Task<List<dynamic>> CustumExportAllTotalNumberOfAppPerCurrentSector(CustomExcelNumOfApplPerCurrentSectorRequest customExcelNumOfApplPerCurrentSectorRequest);
        Task<List<dynamic>> CustumExportAllTotalNumberOfAppPerCurrentLocation(CustomExcelNumOfApplPerCurrentLocationRequest customExcelNumOfApplPerCurrentLocationRequest);
        Task<List<dynamic>> CustumExportAllTotalNumberOfAppPerFutureSector(CustomExcelNumOfApplPerFutureSectorRequest customExcelNumOfApplPerFutureSectorRequest);
        Task<List<dynamic>> CustumExportAllTotalNumberOfAppPerFutureLocation(CustomExcelNumOfApplPerFutureLocationRequest customExcelNumOfApplPerFutureLocationRequest);
        Task<List<dynamic>> CustumExportNumOfAppRejectedByCurrentManager(CustomExcelNumOfAppRejectedByCurrentManagerRequest customExcelNumOfAppRejectedByCurrentManagerRequest);
        Task<List<dynamic>> CustumExportNumOfRejectedAppByBusiness(CustomExcelNumOfRejectedAppByBusinessRequest customExcelNumOfRejectedAppByBusinessRequest);
        Task<List<dynamic>> CustomJobApplicationsExportForHiringManager(CustomExportJobApplicationsRequest customExcelJobApplicationsRequest);
        Task<List<dynamic>> CustomJobApplicationsExportForHRBP(CustomExportJobApplicationsRequest customExcelJobApplicationsRequest);
        Task<List<dynamic>> CustomJobApplicationsExportForRecruiter(CustomExportJobApplicationsRequest customExcelJobApplicationsRequest);
        Task<List<dynamic>> CustomJobApplicationsExportForGMOfHiringManager(CustomExportJobApplicationsRequest customExcelJobApplicationsRequest);
        Task<List<dynamic>> CustomJobApplicationsExportForDeputyGovernorOfHiringManager(CustomExportJobApplicationsRequest customExcelJobApplicationsRequest);
        Task<List<dynamic>> CustomAppsInCurrentManagerApprovalStageExportForHRBP(CustomExportAppsInCurrentManagerApprovalStageRequest customExcelAppsInCurrentManagerApprovalStageReque);
        Task<List<dynamic>> CustomExportAppsInInterviewStageExportForRecruiter(CustomExportRecruitersNameAppsInInterviewStageRequest customExcelRecruitersNameAppsInInterviewStageRequest);
        Task<List<dynamic>> CustomAppsInAssessmentStageExportForHiringManager(CustomExportAppsInAssessmentStageRequest customExcelAppsInAssessmentStageRequest);
        Task<List<dynamic>> CustomAppsInAssessmentStageExportForGMOfHiringManager(CustomExportAppsInAssessmentStageRequest customExcelAppsInAssessmentStageRequest);
        Task<List<dynamic>> CustomAppsInAssessmentStageExportForDeputyGovernorOfHiringManager(CustomExportAppsInAssessmentStageRequest customExcelAppsInAssessmentStageRequest);
        Task<List<dynamic>> CustomAppsInAssessmentStageExportForZatcaAcademy(CustomExportAppsInAssessmentStageRequest customExcelAppsInAssessmentStageRequest);
        Task<List<dynamic>> CustomAppsInAssessmentStageExportForEMSGMTalentManagementAndPerformance(CustomExportAppsInAssessmentStageRequest customExcelAppsInAssessmentStageRequest);
        Task<List<dynamic>> CustomAppsInAssessmentStageExportForEMSDeputyGovernorHR(CustomExportAppsInAssessmentStageRequest customExcelAppsInAssessmentStageRequest);
        Task<List<dynamic>> CustomExportAppsInBusinessLineApprovalStageForHRBP(CustomExportAppsInBusinessLineApprovalStageRequest customExcelAppsInBusinessLineApprovalStageRequest);
        Task<List<dynamic>> CustomExportAppsInBusinessLineApprovalStageForRecruiter(CustomExportAppsInBusinessLineApprovalStageRequest customExcelAppsInBusinessLineApprovalStageRequest);
        Task<List<dynamic>> CustomAppsInSecurityClearanceStageExportForRecruiter(CustomExportAppsInSecurityClearanceStageRequest customExcelAppsInSecurityClearanceStageRequest);
        Task<List<dynamic>> CustomAppsInSecurityClearanceStageExportForSecurity(CustomExportAppsInSecurityClearanceStageRequest customExcelAppsInSecurityClearanceStageRequest);
        Task<List<dynamic>> CustomExportAppsInCompensationStageForEMSCompensation(CustomExportAppsInCompensationStageRequest customExportAppsInCompensationStageRequest);
        Task<List<dynamic>> CustomExportAppsInCompensationStageForEMSCompensationTeamManager(CustomExportAppsInCompensationStageRequest customExportAppsInCompensationStageRequest);
        Task<List<dynamic>> CustomExportAppsInCompensationStageForEMSDeputyGovernorHR(CustomExportAppsInCompensationStageRequest customExportAppsInCompensationStageRequest);
        Task<List<dynamic>> CustomExportAppsInCompensationStageForGovernor(CustomExportAppsInCompensationStageRequest customExportAppsInCompensationStageRequest);
        Task<List<dynamic>> CustomApproversNameAppsInFinalApprovalStageExportForRecruiter(CustomExportApproversNameAppsInFinalApprovalStageRequest customExcelAppsInSecurityClearanceStageRequest);

        Task<List<dynamic>> CustomApproversNameAppsInFinalApprovalStageExportForHRBP(CustomExportApproversNameAppsInFinalApprovalStageRequest customExcelAppsInSecurityClearanceStageRequest);



        #endregion
    }
}

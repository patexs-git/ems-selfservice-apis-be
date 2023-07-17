using SelfService.Domain.DTO.EmployeesJobVacanciesDTO;
using SelfService.Domain.DTO.LiveDashboardDto;
using SelfService.Domain.DTO.OverviewDashboardDto;
using SelfService.Entities.Entities;
using System.Collections.Generic;
using Youxel.EntityFramework;
using SelfService.Domain.DTO.OverviewDashboardDto;
using System.Threading.Tasks;
using Youxel.EntityFramework;

namespace SelfService.Domain.Abstraction
{
    public interface IJobVacancyRepository : IRepository<JobVacancy>
    {
        List<JobVacanciesAndSmartMatchSetingDto> GetJobVacancies(int requestOrder);
        System.Threading.Tasks.Task UpdateRequestFromBPM(Request request);
        System.Threading.Tasks.Task UpdateRequestStatusFromBPM(Request request);
        JobVacanciesAndSmartMatchSetingDto GetJobVacancy(int requestOrder, string jobCode);

        Task<List<dynamic>> CustomNumberOfPostedJobsExport(CustomExcelNumberOfPostedJobsRequest customeExportNumberOfPostedJobsRequest);
        Task<List<dynamic>> CustomNumberOfPositionsClosedExport(CustomNumberOfPositionsClosedRequest customeExportNumberOfPositionsClosedRequest);
        Task<List<dynamic>> CustomOpenedVacanciesExportForHiringManager(CustomExportAllOpenedVacanciesRequest customeExportAllOpenedVacanciesRequest);
        Task<List<dynamic>> CustomOpenedVacanciesExportForHRBP(CustomExportAllOpenedVacanciesRequest customeExportAllOpenedVacanciesRequest);
        Task<List<dynamic>> CustomOpenedVacanciesExportForRecruiter(CustomExportAllOpenedVacanciesRequest customeExportAllOpenedVacanciesRequest);
        Task<List<dynamic>> CustomOpenedVacanciesExportForGMOfHiringManager(CustomExportAllOpenedVacanciesRequest customeExportAllOpenedVacanciesRequest);
        Task<List<dynamic>> CustomOpenedVacanciesExportForDeputyGovernorOfHiringManager(CustomExportAllOpenedVacanciesRequest customeExportAllOpenedVacanciesRequest);
        Task<List<dynamic>> CustomVacanciesRequestedForHiringExportForHiringManager(CustomExportVacanciesRequestedForHiringRequest customeExportVacanciesRequestedForHiringRequest);
        Task<List<dynamic>> CustomVacanciesRequestedForHiringExportForHRBP(CustomExportVacanciesRequestedForHiringRequest customeExportVacanciesRequestedForHiringRequest);
        Task<List<dynamic>> CustomVacanciesRequestedForHiringExportForRecruiter(CustomExportVacanciesRequestedForHiringRequest customeExportVacanciesRequestedForHiringRequest);
        Task<List<dynamic>> CustomVacanciesRequestedForHiringExportForGMOfHiringManager(CustomExportVacanciesRequestedForHiringRequest customeExportVacanciesRequestedForHiringRequest);
        Task<List<dynamic>> CustomVacanciesRequestedForHiringExportForDeputyGovernorOfHiringManager(CustomExportVacanciesRequestedForHiringRequest customeExportVacanciesRequestedForHiringRequest);
        Task<List<dynamic>> CustomVacanciesPostedExportForHiringManager(CustomExportVacanciesPostedRequest customeExportVacanciesPostedRequest);
        Task<List<dynamic>> CustomVacanciesPostedExportForHRBP(CustomExportVacanciesPostedRequest customeExportVacanciesPostedRequest);
        Task<List<dynamic>> CustomVacanciesPostedExportForRecruiter(CustomExportVacanciesPostedRequest customeExportVacanciesPostedRequest);
        Task<List<dynamic>> CustomVacanciesPostedExportForGMOfHiringManager(CustomExportVacanciesPostedRequest customeExportVacanciesPostedRequest);
        Task<List<dynamic>> CustomVacanciesPostedExportForDeputyGovernorOfHiringManager(CustomExportVacanciesPostedRequest customeExportVacanciesPostedRequest);
        Task<List<dynamic>> CustomAppsInRecruiterScreeningStageExportForHRBP(CustomExportAppsInRecruiterScreeningStageRequest customeAppsInRecruiterScreeningStageRequest);
        Task<List<dynamic>> CustomAppsInRecruiterScreeningStageExportForRecruiter(CustomExportAppsInRecruiterScreeningStageRequest customeAppsInRecruiterScreeningStageRequest);

    }
}

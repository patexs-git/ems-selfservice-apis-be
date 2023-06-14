using SelfService.Domain.DTO.EmployeesJobVacanciesDTO;
using SelfService.Entities.Entities;
using System.Collections.Generic;
using Youxel.EntityFramework;
using SelfService.Domain.DTO.OverviewDashboardDto;
using System.Threading.Tasks;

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
    }
}

using SelfService.Domain.DTO.AppsInHandoverRequestDto;
using SelfService.Domain.DTO.JobApplication;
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
        Task<List<dynamic>> CustomHandoveExpor(CustomExcelReportAppsInHandoverRequest customeExportHandoveRequest);
    }
}

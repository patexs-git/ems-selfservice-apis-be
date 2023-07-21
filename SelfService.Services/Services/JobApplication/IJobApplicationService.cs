using SelfService.Domain.DTO.JobApplication;
using SelfService.Services.Services.JobApplication.Dto;
using SelfService.Services.Services.JobApplication.Dto.Interview;
using System;
using System.Threading.Tasks;
using Youxel.BaseServices.Models;
using Youxel.Dtos;

namespace SelfService.Services.Services.JobApplication
{
    public interface IJobApplicationService
    {
        Task<ServiceOutput> IsAvailableForApplyingToVacancy(Guid jobVacancyId, string userEmail, Language languageCode);
        Task<ServiceOutput> UpdateJobApplicationScoringEngine(UpdateScoringEngineDTO Dto);
        Task<ServiceOutput> GetEmployeeApplicationJobVacancies(EmployeeAppJobVacencyFilterRequest filter, string userEmail);
        Task<ServiceOutput> GetJobVacancyApplicationsForRecruiterScreening(JobVacancyApplicationsForRecruiterScreeningFilterDto filter, string userEmail);
        Task<ServiceOutput> GetLocationsByJobVacancy(string jobVacancyRequestOrder);
        Task<ServiceOutput> GetJobTitlesByJobVacancy(string jobVacancyRequestOrder);
        Task<ServiceOutput> GetUnselectedTheHighestScoreApplicationsFromRecruiter(SelectedJobApplicationsFromRecruiterDto selectedApplications);
        Task<ServiceOutput> GetJobApplication(Guid id);
        Task<ServiceOutput> UpdateApplicationsAfterRecruiterScreening(SelectedAndUnselectedJobApplicationsFromRecruiterDto dto);
        Task<ServiceOutput> GetJobVacancyApplicationsForRecruiterSettingInterview(JobVacancyApplicationsForRecruiterSettingInterviewFilterDto filter, string userEmail);
        Task<ServiceOutput> GetJobVacancyApplicationsForHiringManager(string jobVacancyRequestOrder, string userEmail);
        Task<ServiceOutput> UpdateJobApplicationRank(UpdateJobApplicationRankDto dto);
        Task<ServiceOutput> RejectJobApplication(RejectJobApplicationDto dto, string userEmail, Language languageCode);
        Task<ServiceOutput> GetJobApplicationByRequestOrder(string requestOrder);
        Task<ServiceOutput> GetFirstApplication(string jobVacancyRequestOrder);
        Task<ServiceOutput> GetOtherApplications(string jobVacancyRequestOrder);
        Task<ServiceOutput> AddSecurityForm(AddSecurityFormDto dto);
        Task<ServiceOutput> GetSecurityForm(string jobVacancyRequestOrder);
        #region Job Application Interview
        Task<ServiceOutput> AddJobApplicationInterview(AddJobApplicationInterviewDto dto);
        Task<ServiceOutput> EditJobApplicationInterview(EditJobApplicationInterviewDto dto);
        Task<ServiceOutput> GetJobApplicationInterview(Guid jobApplicationId);
        Task<ServiceOutput> AddJobApplicationInterviewQuestionsResult(AddJobApplicationInterviewQuestionsResultDto dto, string userEmail, Language languageCode);
        Task<ServiceOutput> AddJobApplicationAssessmentResult(AddAssessmentResultDto dto, string userEmail, Language languageCode);
        Task<ServiceOutput> GetJobApplicationInterviewAndAssessmentResults(Guid id);
        #endregion
        Task<ServiceOutput> ExportJobApplicantsShortlisted(string jobVacancyRequestOrder);
    }
}

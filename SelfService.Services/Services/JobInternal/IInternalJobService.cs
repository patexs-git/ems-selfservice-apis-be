using SelfService.Domain.DTO.JobInternal;
using System.Threading.Tasks;
using Youxel.BaseServices.Models;
using SelfService.Domain.DTO.JobVacancy;
using System;
using SelfService.Services.Services.InterviewEvaluationTemplateService.Dto;

namespace SelfService.Services.Services.JobInternal
{
    public interface IInternalJobService
    {
        Task<ServiceOutput> GetAllJobVacancies(JobVacencyFilterRequest filter);
        Task<ServiceOutput> GetJobVacancyByCode(string JobCode);
        Task<ServiceOutput> GetEmployeeJobVacancies(EmployeeJobVacencyFilterRequest filter, string userEmail);
        Task<ServiceOutput> GetJobVacancyInterviewPanel(string requestOrder);
        Task<ServiceOutput> GetJobVacancyInterviewQuestions(GetInterviewEvaluationTemplateRequest request);
        Task<ServiceOutput> GetJobVacancyByRequestOrder(string requestOrder);
        Task<ServiceOutput> AddOrEditJobVacancy(JobVacacnyDataBPMModel jobVacancAddOrUpdateDto);
        Task<ServiceOutput> DeleteJobVacancy(string jobCode);
        Task<ServiceOutput> GetJobVacancyById(Guid id);
        Task<ServiceOutput> GetJobVacancyApplicationsForCompansation(string jobVacancyRequestOrder);
        //Task<ServiceOutput> AddCompensationJobVacancyApplications(CompensationJobVacancyApplicationsSubmitRequest compensationJobVacancyApplications);
        //Task<ServiceOutput> UpdateCompensationJobVacancyApplications(CompensationJobVacancyApplicationsUpdateRequest compensationJobVacancyApplications);
        //Task<ServiceOutput> GetJobVacancyApplicationsCompansationForManagerOrAfterManagerSendBack(Guid jobApplicationId);

        Task<ServiceOutput> BpmJobVacancySchedular();
        
    }
}

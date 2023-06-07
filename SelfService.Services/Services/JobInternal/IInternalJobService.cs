using SelfService.Domain.DTO.JobInternal;
using System.Threading.Tasks;
using Youxel.BaseServices.Models;

namespace SelfService.Services.Services.JobInternal
{
    public interface IInternalJobService
    {
        Task<ServiceOutput> GetAllJobVacancies(JobVacencyFilterRequest filter);
        Task<ServiceOutput> GetJobVacancyByCode(string JobCode);
        Task<ServiceOutput> GetEmployeeJobVacancies(EmployeeJobVacencyFilterRequest filter, string userEmail);
        Task<ServiceOutput> GetJobVacancyInterviewPanel(string requestOrder);
        Task<ServiceOutput> GetJobVacancyInterviewQuestions(string requestOrder, string userEmail);
        Task<ServiceOutput> GetJobVacancyByRequestOrder(string requestOrder);
    }
}

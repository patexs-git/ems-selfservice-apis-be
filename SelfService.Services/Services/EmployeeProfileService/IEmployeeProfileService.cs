using SelfService.Domain.DTO.EmployeeProfile;
using SelfService.Domain.DTO.JobVacancy;

using System.Threading.Tasks;
using Youxel.BaseServices.Models;

namespace SelfService.Services.Services.EmployeeProfileService
{
    public interface IEmployeeProfileService
    {
        Task<ServiceOutput> GetEmployeeProfile(string userEmail);
        Task<ServiceOutput> CreatEmployeeProfile(EmployeeProfileAddOrEditDto employeeProfileCreateRequest);
        Task<ServiceOutput> DeleteEmployeeProfile(string empCode);
    }
}

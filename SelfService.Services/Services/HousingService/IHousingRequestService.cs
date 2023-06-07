using System.Threading.Tasks; 
using Youxel.BaseServices.Models;
using Youxel.Dtos;

namespace SelfService.Services.Services.HousingRequestService
{
    public interface IHousingRequestService
    {
        Task<ServiceOutput> GetEmployeePerformanceEvaluationInformation(string employeeId, string userName);
        Task<ServiceOutput> GetHousingEmployeePerformanceEvaluationInformation(string employeeId, string userName);


        Task<ServiceOutput> GetEmployeeDisciplinarySanctionsInformation(string employeeId, string userName);
        Task<ServiceOutput> GetEmployeeEvaluations(string employeeId);
        
        }
}
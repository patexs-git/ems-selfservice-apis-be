using Youxel.BaseServices.Models;

namespace SelfService.Services.Services.EmployeesJobVacancies
{
    public  interface IEmployeesJobVacanciesService
    {
        System.Threading.Tasks.Task<ServiceOutput> MatchJobForeachEmp(string jobCode);
        System.Threading.Tasks.Task<ServiceOutput> MatchEmpForeachJob(string empCode);
        System.Threading.Tasks.Task<ServiceOutput> GetListOfEmployeesMatched(string jobCode);
    }
}

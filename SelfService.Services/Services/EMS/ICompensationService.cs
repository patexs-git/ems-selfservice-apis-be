using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using Youxel.BaseServices.Models;

namespace SelfService.Services.Services.EMS
{
    public interface ICompensationService
    {
        Task<ServiceOutput> GetSalaryCompensationForEmployeeByJobId(string employeeId, string jobCode);
        Task<ServiceOutput> GetFillVacancySalaryCompensation(string employeeId, string jobCode);
    }
}

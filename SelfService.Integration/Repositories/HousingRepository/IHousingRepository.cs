using SelfService.Integration.Repositories.HousingRepository.Dto;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using Youxel.BaseServices.Models;

namespace SelfService.Integration.Repositories.HousingRepository
{
    public interface IHousingRepository
    {
        Task<GetEmployeePerformanceEvaluationInformationDto> GetEmployeePerformanceEvaluationInformation(string employeeId);
        Task<GetEmployeeDisciplinarySanctionsInformation> GetEmployeeDisciplinarySanctionsInformation(string employeeId);
    }
}

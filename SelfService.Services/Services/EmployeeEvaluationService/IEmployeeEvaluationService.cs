using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using SelfService.Entities.Entities;
using SelfService.Services.Services.EmployeeEvaluationService.Dto;
using Youxel.BaseServices;
using Youxel.BaseServices.Models;

namespace SelfService.Services.Services.EmployeeEvaluationService
{
   public interface IEmployeeEvaluationService: ICrudService<EmployeeEvaluation, AddEmployeeEvaluationDto, EmployeeEvaluationDto>
    {
       Task<ServiceOutput> GetEmployeeEvaluations(string employeeId);
       Task<ServiceOutput> ValidateEmployeeGrievanceAndComplains(string employeeId);
   }
}

using Youxel.EntityFramework;
using SelfService.Entities.Entities;
using SelfService.Domain.DTO.EmployeesJobVacanciesDTO;
using System.Collections.Generic;

namespace SelfService.Domain.Abstraction
{
  public  interface IEmployeesJobVacanciesRepository : IRepository<EmployeesJobVacancies>
    {
        List<EmployeesJobVacanciesBridgDto> GetEmployeesJobVacancies();
    }
}

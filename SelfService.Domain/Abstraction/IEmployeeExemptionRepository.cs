using SelfService.Domain.DTO.EmployeeExemption;
using SelfService.Entities.Entities;
using System.Collections.Generic;
using System.Threading.Tasks;
using Youxel.EntityFramework;

namespace SelfService.Domain.Abstraction
{
    public interface IEmployeeExemptionRepository : IRepository<EmployeeExemption>
    {
        Task<List<EmployeeExemption>> GetEmployeeExemptions();
        Task<(int, List<EmployeeExemption>)> GetEmployeeExemptionsPaged(EmployeeExemptionFilter filter);
        Task<List<EmployeeExemption>> GetAllEmployeeExemptions(ExportEmployeeExemptionsFilter filter);
    }
}

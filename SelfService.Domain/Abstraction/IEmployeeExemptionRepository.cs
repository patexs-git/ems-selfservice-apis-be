using SelfService.Entities.Entities;
using System.Collections.Generic;
using System.Threading.Tasks;
using Youxel.EntityFramework;

namespace SelfService.Domain.Abstraction
{
    public interface IEmployeeExemptionRepository : IRepository<Entities.Entities.EmployeeExemption>
    {
        Task<List<EmployeeExemption>> GetEmployeeExemptions();
    }
}

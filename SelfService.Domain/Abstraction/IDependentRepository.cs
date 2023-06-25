using SelfService.Entities.Entities;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using Youxel.EntityFramework;

namespace SelfService.Domain.Abstraction
{
    public interface IDependentRepository : IRepository<Dependent>
    {
        Task<Guid> AddNewDependent(Dependent newDependent);
        Task<bool> DeleteDependent(Dependent dependent);
        Task<List<Dependent>> GetDependentList(List<string> relatedPersonIdExternalList);
        Task<bool> UpdateDependent(Dependent dependent);
    }
}

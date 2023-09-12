using SelfService.Entities.Entities;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using Youxel.EntityFramework;

namespace SelfService.Domain.Abstraction
{
    public interface IEmsRotationCandidateRepository: IRepository<EmsRotationCandidateDestination>
    {
        Task<IEnumerable<EmsRotationCandidateDestination>> GetEmployeesOfFRotationProcess(DateTime? FromDate, DateTime? ToDate);
        Task<List<EmsRotationCandidateDestination>> GetEmployeesRotatedExempted();
    }
}

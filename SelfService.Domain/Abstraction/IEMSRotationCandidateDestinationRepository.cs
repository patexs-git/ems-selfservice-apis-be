using SelfService.Entities.Entities;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Youxel.EntityFramework;

namespace SelfService.Domain.Abstraction
{
    public interface IEMSRotationCandidateDestinationRepository : IRepository<EMSRotationCandidateDestination>
    {
        Task<IEnumerable<EMSRotationCandidateDestination>> GetEmployeesOfFRotationProcess(DateTime? FromDate, DateTime? ToDate);
        Task<List<EMSRotationCandidateDestination>> GetEmployeesRotatedExempted();
        Task<IEnumerable<EMSRotationCandidateDestination>> GetEmployeesOfFRotationProcessFinanicalImpact(DateTime? FromDate, DateTime? ToDate);
    }
}

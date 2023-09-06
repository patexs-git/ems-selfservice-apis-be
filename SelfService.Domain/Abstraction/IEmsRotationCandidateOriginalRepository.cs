using SelfService.Domain.DTO.EmsReport;
using SelfService.Entities.Entities;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using Youxel.EntityFramework;

namespace SelfService.Domain.Abstraction
{
    public interface IEmsRotationCandidateOriginalRepository: IRepository<EmsRotationCandidateOriginal>
    {
        Task<IEnumerable<EmsRotationCandidateOriginal>> GetEmployeesOfFRotationProcess(DateTime? FromDate, DateTime? ToDate);

        Task<IEnumerable<EmsRotationCandidateOriginal>> GetRequestsOfFRotationProcessForGrade(DateTime? FromDate, DateTime? ToDate);
        Task<IEnumerable<EmsRotationCandidateOriginal>> GetRequestsOfRotationProcessByFinanicalImpact(DateTime? FromDate, DateTime? ToDate);

    }
}

using SelfService.Domain.DTO.RotationRequest;
using SelfService.Entities.Entities;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Youxel.EntityFramework;

namespace SelfService.Domain.Abstraction
{
    public interface IEMSRotationCandidateRepository : IRepository<EMSRotationCandidate>
    {
        Task<IEnumerable<EMSRotationCandidate>> GetEmployeesOfFRotationProcess(DateTime? FromDate, DateTime? ToDate);
        Task<IEnumerable<EMSRotationCandidate>> GetRequestsOfFRotationProcessForGrade(DateTime? FromDate, DateTime? ToDate);
        Task<IEnumerable<EMSRotationCandidate>> GetRequestsOfRotationProcessByFinanicalImpact(DateTime? FromDate, DateTime? ToDate);
        Task<List<DateTime>> GetRequestsOfRotationProcessByYear(int FromDate, int ToDate);
        Task<(int, IEnumerable<EMSRotationCandidate>)> GetAllRotationRequestCandidatesPaged(RotationCandidateFilterDto filter, string userId, List<string> usersDelegate);
    }
}

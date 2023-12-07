using SelfService.Domain.DTO.EmsReport;
using SelfService.Entities.Entities;
using System.Collections.Generic;
using System.Threading.Tasks;
using Youxel.EntityFramework;

namespace SelfService.Domain.Abstraction
{
    public interface IEMSRotationRequestRepository : IRepository<EMSRotationRequest>
    {
        Task<IEnumerable<EMSRotationRequest>> GetRequestsOfFRotationProcessForLog(EMSReportRotationRequest dto);
        Task<(int, IEnumerable<EMSRotationRequest>)> GetRequestsOfFGridRotationProcessForLog(EMSReportGridRotationRequest dto);
        System.Threading.Tasks.Task UpdateRequestFromBPM(Request request);
        System.Threading.Tasks.Task UpdateRequestStatusFromBPM(Request request);

    }
}

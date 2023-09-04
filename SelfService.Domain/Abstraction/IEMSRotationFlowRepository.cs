using SelfService.Domain.DTO.EmsReport;
using SelfService.Entities.Entities;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using Youxel.EntityFramework;

namespace SelfService.Domain.Abstraction
{
    public interface IEMSRotationFlowRepository : IRepository<EMSRotationFlow>
    {
        Task<IEnumerable<EMSRotationFlow>> GetRequestsOfFRotationProcessForLog(EMSReportRotationRequest dto);
        Task<IEnumerable<EMSRotationFlow>> GetRequestsOfFRotationProcessForGrade(DateTime? FromDate, DateTime? ToDate);

    }
}

using SelfService.Domain.DTO.EmsReport;
using SelfService.Entities.Entities;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using Youxel.EntityFramework;

namespace SelfService.Domain.Abstraction
{
    public interface IEMSTempAssignmentRequestsDashboardsRepository : IRepository<EMSTempAssignmentRequestsDashboard>
    {
        Task<IEnumerable<EMSTempAssignmentRequestsDashboard>> GetRequestsOfTemporaryAssign(DateTime? FromDate, DateTime? ToDate);
        Task<List<DateTime?>> GetRequestsOfTemporaryAssignByYear(int FromDate, int ToDate);
        Task<IEnumerable<EMSTempAssignmentRequestsDashboard>> GetRequestsOfTemporaryAssignByStatus(DateTime? FromDate, DateTime? ToDate);
        List<int> GetYears();

        Task<IEnumerable<EMSTempAssignmentRequestsDashboard>> GetRequestsOfTemporaryAssignForLog(EMSReportTempAssignRequest dto);

    }
}

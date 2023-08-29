using SelfService.Domain.DTO.EmsReport;
using SelfService.Entities.Entities;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using Youxel.EntityFramework;

namespace SelfService.Domain.Abstraction
{
    public interface IEMSTransferProcessDashboardRepositoy : IRepository<Entities.Entities.EMSTransferProcesRequestsDashboard>
    {
        Task<IEnumerable<EMSTransferProcesRequestsDashboard>> GetRequestsOfTransferProcess(DateTime? FromDate, DateTime? ToDate);
        Task<List<DateTime>> GetRequestsOfTransferProcesByYear(int FromDate, int ToDate);
        Task<IEnumerable<EMSTransferProcesRequestsDashboard>> GetRequestsOfTransferProcessFinanicalImapct(DateTime? FromDate, DateTime? ToDate);
        List<int> GetYears();
        Task<IEnumerable<EMSTransferProcesRequestsDashboard>> GetRequestsOfTransferProcessByStatus(DateTime? FromDate, DateTime? ToDate);
        Task<IEnumerable<EMSTransferProcesRequestsDashboard>> GetRequestsOfTransferProcessByLog(EMSReportTransferProcessRequest dto);

    }
}

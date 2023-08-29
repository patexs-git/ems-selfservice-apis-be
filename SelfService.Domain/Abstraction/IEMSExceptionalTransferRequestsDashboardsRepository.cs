using SelfService.Domain.DTO.EmsReport;
using SelfService.Entities.Entities;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using Youxel.EntityFramework;

namespace SelfService.Domain.Abstraction
{
    public interface IEMSExceptionalTransferRequestsDashboardsRepository : IRepository<EMSExceptionTransferRequestsDashboard>
    {
        Task<IEnumerable<EMSExceptionTransferRequestsDashboard>> GetRequestsOfExceptionalTransfer(DateTime? FromDate, DateTime? ToDate);
        Task<List<DateTime?>> GetRequestsOfExceptionalTransferByYear(int FromDate, int ToDate);
        Task<IEnumerable<EMSExceptionTransferRequestsDashboard>> GetRequestsOfExceptionalTransferByStatus(DateTime? FromDate, DateTime? ToDate);
        List<int> GetYears();
        Task<IEnumerable<EMSExceptionTransferRequestsDashboard>> GetRequestsOfExceptionalTransferByFinanicalImpact(DateTime? FromDate, DateTime? ToDate);
        Task<IEnumerable<EMSExceptionTransferRequestsDashboard>> GetRequestsOfExceptionalTransferForLog(EMSReportExceptionalTransferRequest dto);

    }
}

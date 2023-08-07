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
        Task<List<DateTime?>> GetRequestsOfExceptionalTransferByYear(DateTime? FromDate, DateTime? ToDate);
    }
}

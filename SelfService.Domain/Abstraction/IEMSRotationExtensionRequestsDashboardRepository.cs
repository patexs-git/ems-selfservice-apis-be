using SelfService.Domain.DTO.EmsReport;
using SelfService.Entities.Entities;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using Youxel.EntityFramework;

namespace SelfService.Domain.Abstraction
{
    public interface IEMSRotationExtensionRequestsDashboardRepository : IRepository<EMSRotationExtensionRequestsDashboard>
    {
        Task<IEnumerable<EMSRotationExtensionRequestsDashboard>> GetRequestsOfRotationExtension(DateTime? FromDate, DateTime? ToDate);
        Task<List<DateTime?>> GetRequestsOfRotationExtensionByYear(int FromDate, int ToDate);
        Task<IEnumerable<EMSRotationExtensionRequestsDashboard>> GetRequestsOfRotationExtensionForLog(EMSReportRotationExtensionRequest dto);
        List<int> GetYears();

    }
}

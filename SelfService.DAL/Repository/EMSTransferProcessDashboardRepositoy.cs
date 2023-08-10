using DocumentFormat.OpenXml.InkML;
using Microsoft.EntityFrameworkCore;
using SelfService.DAL.DataContext;
using SelfService.Domain.Abstraction;
using SelfService.Entities.Entities;
using ServiceStack;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Youxel.EntityFramework;

namespace SelfService.DAL.Repository
{
    public class EMSTransferProcessDashboardRepositoy : Repository<EMSTransferProcesRequestsDashboard>, IEMSTransferProcessDashboardRepositoy
    {
        public EMSTransferProcessDashboardRepositoy(DbContext dbContext) : base(dbContext)
        {
           
        }

        public async Task<IEnumerable<EMSTransferProcesRequestsDashboard>> GetRequestsOfTransferProcess(DateTime? FromDate, DateTime? ToDate)
        {
            var requests = await FindAllAsync(x =>
              (FromDate == null || x.CreatedDate >= FromDate)
              && (ToDate == null || x.CreatedDate <= ToDate),
              include: src => src.Include(x => x.Status));

            return requests;
        }

        public async Task<List<DateTime>> GetRequestsOfTransferProcesByYear(int FromDate, int ToDate)
        {
            var requests = await Query()
                 .Select(x => x.CreatedDate)
                 .Where(g => (String.IsNullOrEmpty(FromDate.ToString()) || g.Year >= FromDate)
                    && (String.IsNullOrEmpty(ToDate.ToString()) || g.Year <= ToDate))
                .ToListAsync();

            return requests;
        }
        public async Task<IEnumerable<EMSTransferProcesRequestsDashboard>> GetRequestsOfTransferProcessFinanicalImapct(DateTime? FromDate, DateTime? ToDate)
        {
            var requests = await FindAllAsync(x =>
             (FromDate == null || x.CreatedDate >= FromDate)
             && (ToDate == null || x.CreatedDate <= ToDate)
             && x.FinanicalImpact != null,
             include: src => src.Include(x => x.Status));

            return requests;
        }

        public List<int> GetYears()
        {
            var requests = Query().Select(x=>x.CreatedDate.Year).Distinct().ToList();
            return requests;
        }
    }
}

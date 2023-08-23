using Microsoft.EntityFrameworkCore;
using SelfService.DAL.DataContext;
using SelfService.Domain.Abstraction;
using SelfService.Entities.Entities;
using SelfService.Services.Helpers.EMS.EMSReport;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Youxel.EntityFramework;

namespace SelfService.DAL.Repository
{
    public class EMSMobilityFillVacancyRepository: Repository<EMSMobilityFillVacancy>, IEMSMobilityFillVacancyRepository
    {
        private DbContext _context;
        private SelfServiceDbContext _selfServiceDbContext;
        public EMSMobilityFillVacancyRepository(DbContext context) : base(context)
        {
            _context = context;
        }
        public async Task<IEnumerable<EMSMobilityFillVacancy>> GetRequestsOfFillVacancy(DateTime? FromDate, DateTime? ToDate)
        {
            var requests = await FindAllAsync(x =>
             (FromDate == null || x.CreatedDate >= FromDate)
             && (ToDate == null || x.CreatedDate <= ToDate)
             && ServicesTypes.FilteringStatus.Contains(x.Requests.Status.StatusCode),
             include: src => src.Include(x => x.Requests).ThenInclude(x => x.Status));

            return requests;    
        }
        public async Task<List<DateTime?>> GetRequestsOfFillVacancyByYear(int FromDate, int ToDate)
        {
            var requests = await Query()
                            .Select(x => x.CreatedDate)
                            .Where(g => (String.IsNullOrEmpty(FromDate.ToString()) || g.Value.Year >= FromDate)
                               && (String.IsNullOrEmpty(ToDate.ToString()) || g.Value.Year <= ToDate))
                           .ToListAsync();

            return requests;
        }
        public List<int> GetYears()
        {
            var requests = Query().Select(x => x.CreatedDate.Value.Year).Distinct().ToList();
            return requests;
        }
    }
}

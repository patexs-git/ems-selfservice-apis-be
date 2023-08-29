using DocumentFormat.OpenXml.InkML;
using Microsoft.EntityFrameworkCore;
using SelfService.DAL.DataContext;
using SelfService.Domain.Abstraction;
using SelfService.Entities.Entities;
using System.Collections.Generic;
using System.Linq.Dynamic.Core;
using Youxel.EntityFramework;
using System.Linq;

namespace SelfService.DAL.Repository
{
    public class EMSMobilityFillVacancyCandidateRepository : Repository<EMSMobilityFillVacancyCandidate>, IEMSMobilityFillVacancyCandidateRepository
    {
        private DbContext _context;
        private SelfServiceDbContext _selfServiceDbContext;
        public EMSMobilityFillVacancyCandidateRepository(DbContext context, SelfServiceDbContext selfServiceDbContext) : base(context)
        {
            _context = context;
            _selfServiceDbContext = selfServiceDbContext;
        }

        public void UpdateListItmes(List<EMSMobilityFillVacancyCandidate> model)
        {
            _context.UpdateRange(model);
            var eMSMobilityFillVacancies = _context.Set<EMSMobilityFillVacancy>().FirstOrDefault(c => c.RequestOrder == model[0].RequestOrder);
            eMSMobilityFillVacancies.CandidateStatusCode = 4;
            _context.Set<EMSMobilityFillVacancy>().Update(eMSMobilityFillVacancies);
            _context.SaveChanges();
        }
        
        public void DeleteBulk(List<EMSMobilityFillVacancyCandidate> model)
        {
            _context.RemoveRange(model);
            
            _context.SaveChanges();
        }
    }
}

using Youxel.EntityFramework;
using Microsoft.EntityFrameworkCore;
using SelfService.Domain.Abstraction;
using SelfService.Entities.Entities;

namespace SelfService.DAL.Repository
{
    public class SurveyStatusRepository : Repository<SurveysStatus>, ISurveyStatusRepository
    {
        private DbContext _context;
        public SurveyStatusRepository(DbContext context) : base(context)
        {
            _context = context;
        }
    }
}

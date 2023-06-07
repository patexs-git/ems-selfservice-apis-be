using Youxel.EntityFramework;
using Microsoft.EntityFrameworkCore;
using SelfService.Domain.Abstraction;
using SelfService.Entities.Entities;

namespace SelfService.DAL.Repository
{
    public class SurveysRepoForm : Repository<SurveysForms>, ISurveysFormRepo
    {
        private DbContext _context;
        public SurveysRepoForm(DbContext context) : base(context)
        {
            _context = context;
        }
    }
}

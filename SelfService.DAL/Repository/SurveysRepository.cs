using Youxel.EntityFramework;
using Microsoft.EntityFrameworkCore;
using SelfService.DAL.DataContext;
using SelfService.Domain.Abstraction;
using SelfService.Entities.Entities;
using Microsoft.Extensions.Configuration;

namespace SelfService.DAL.Repository
{
    public class SurveysRepository : Repository<Surveys>, ISurveysRepository
    {
        public SurveysRepository(SelfServiceDbContext context, IConfiguration configuration, DbContext dbContext) :
            base(dbContext)
        {
        }

    }
}

using Microsoft.EntityFrameworkCore;
using SelfService.DAL.DataContext;
using SelfService.Domain.Abstraction;
using SelfService.Entities.Entities;
using Youxel.EntityFramework;

namespace SelfService.DAL.Repository
{
    public class JobApplicationAssessmentResultRepository : Repository<JobApplicationAssessmentResult>, IJobApplicationAssessmentResultRepository
    {
        private readonly DbContext _dbContext;
        private SelfServiceDbContext _selfServiceDbContext;
        public JobApplicationAssessmentResultRepository(DbContext dbContext, SelfServiceDbContext selfServiceDbContext) : base(dbContext)
        {
            _dbContext = dbContext;
            _selfServiceDbContext = selfServiceDbContext;
        }

    }
}

using Microsoft.EntityFrameworkCore;
using SelfService.Domain.Abstraction;
using SelfService.Entities.Entities;
using Youxel.EntityFramework;

namespace SelfService.DAL.Repository
{
    public class JobApplicationCompensationDataRepository : Repository<JobApplicationCompensationData>, IJobApplicationCompensationDataRepository
    {
        public JobApplicationCompensationDataRepository(DbContext dbContext) : base(dbContext)
        {
        }

    }
}

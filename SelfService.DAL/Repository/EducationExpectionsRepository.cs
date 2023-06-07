using Youxel.EntityFramework;
using Microsoft.EntityFrameworkCore;
using SelfService.Domain.Abstraction;


namespace SelfService.DAL.Repository
{
    public class EducationExpectionsRepository : Repository<Entities.Entities.EducationExpection> , IEducationExpectionsRepository
    {
        public EducationExpectionsRepository( DbContext dbContext) : base(dbContext)
        {
        }
    }
}

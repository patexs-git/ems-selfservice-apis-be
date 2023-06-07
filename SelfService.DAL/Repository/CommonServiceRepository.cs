using Microsoft.EntityFrameworkCore;
using SelfService.Domain.Abstraction;
using SelfService.Entities.Entities;
using Youxel.EntityFramework;

namespace SelfService.DAL.Repository
{
    public class CommonServiceRepository : Repository<CommonService>, ICommonServiceRepository
    {

        public CommonServiceRepository(DbContext dbContext) : base(dbContext)
        {
        }


    }
}
